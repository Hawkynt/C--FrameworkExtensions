#region (c)2010-2042 Hawkynt

// This file is part of Hawkynt's .NET Framework extensions.
//
// Hawkynt's .NET Framework extensions are free software:
// you can redistribute and/or modify it under the terms
// given in the LICENSE file.
//
// Hawkynt's .NET Framework extensions is distributed in the hope that
// it will be useful, but WITHOUT ANY WARRANTY without even the implied
// warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.
// See the LICENSE file for more details.
//
// You should have received a copy of the License along with Hawkynt's
// .NET Framework extensions. If not, see
// <https://github.com/Hawkynt/C--FrameworkExtensions/blob/master/LICENSE>.

#endregion

// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#if !SUPPORTS_READERWRITERLOCKSLIM

using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using MethodImplOptions = Utilities.MethodImplOptions;

namespace System.Threading;

/// <summary>
/// Specifies the lock recursion policy for a <see cref="ReaderWriterLockSlim"/>.
/// </summary>
public enum LockRecursionPolicy {
  /// <summary>
  /// If a thread tries to enter a lock recursively, an exception is thrown.
  /// </summary>
  NoRecursion = 0,
  /// <summary>
  /// A thread can enter a lock recursively.
  /// </summary>
  SupportsRecursion = 1
}

/// <summary>
/// Represents a lock that is used to manage access to a resource, allowing multiple threads for reading
/// or exclusive access for writing.
/// </summary>
/// <remarks>
/// Port of .NET's own implementation for .NET Framework 2.0. Only one interlocked operation is taken for any lock
/// operation; the spin lock behind it is never held for more than a few instructions (in particular, no event API is
/// called while holding it).
/// </remarks>
public partial class ReaderWriterLockSlim : IDisposable {

  //
  // ReaderWriterCount tracks how many of each kind of lock is held by each thread.
  // We keep a linked list for each thread, attached to a ThreadStatic field.
  // These are reused wherever possible, so that a given thread will only
  // allocate N of these, where N is the maximum number of locks held simultaneously
  // by that thread.
  //
  private sealed class ReaderWriterCount {
    // Which lock does this object belong to?  This is a numeric ID for two reasons:
    // 1) We don't want this field to keep the lock object alive, and a WeakReference would
    //    be too expensive.
    // 2) Setting the value of a long is faster than setting the value of a reference.
    //    The "hot" paths in ReaderWriterLockSlim are short enough that this actually
    //    matters.
    public long lockId;

    // How many reader locks does this thread hold on this ReaderWriterLockSlim instance?
    public int readercount;

    // Ditto for writer/upgrader counts.  These are only used if the lock allows recursion.
    // But we have to have the fields on every ReaderWriterCount instance, because
    // we reuse it for different locks.
    public int writercount;
    public int upgradecount;

    // Next RWC in this thread's list.
    public ReaderWriterCount? next;
  }

  //
  // Common timeout support
  //
  private readonly struct TimeoutTracker {
    private readonly int _total;
    private readonly int _start;

    public TimeoutTracker(TimeSpan timeout) {
      var ltm = (long)timeout.TotalMilliseconds;
      ArgumentOutOfRangeException.ThrowIfLessThan(ltm, -1, nameof(timeout));
      ArgumentOutOfRangeException.ThrowIfGreaterThan(ltm, int.MaxValue, nameof(timeout));

      this._total = (int)ltm;
      if (this._total != -1 && this._total != 0)
        this._start = Environment.TickCount;
    }

    public TimeoutTracker(int millisecondsTimeout) {
      ArgumentOutOfRangeException.ThrowIfLessThan(millisecondsTimeout, -1);
      this._total = millisecondsTimeout;
      if (this._total != -1 && this._total != 0)
        this._start = Environment.TickCount;
    }

    public int RemainingMilliseconds {
      get {
        if (this._total == -1 || this._total == 0)
          return this._total;

        var elapsed = Environment.TickCount - this._start;
        // elapsed may be negative if TickCount has overflowed by 2^31 milliseconds.
        if (elapsed < 0 || elapsed >= this._total)
          return 0;

        return this._total - elapsed;
      }
    }

    public bool IsExpired => this.RemainingMilliseconds == 0;
  }

  [Flags]
  private enum WaiterStates : byte {
    None = 0x0,

    // Used for quick check when there are no waiters
    NoWaiters = 0x1,

    // Used to avoid signaling more than one waiter to wake up when only one can make progress, see _WaitOnEvent
    WriteWaiterSignaled = 0x2,
    UpgradeableReadWaiterSignaled = 0x4
    // Write upgrade waiters are excluded because there can only be one at any given time
  }

  private enum EnterLockType {
    Read,
    UpgradeableRead,
    Write,
    UpgradeToWrite
  }

  private const string _WRITE_AFTER_READ = "Write lock may not be acquired with read lock held. This pattern is prone to deadlocks. Please ensure that read locks are released before taking a write lock. If an upgrade is necessary, use an upgrade lock in place of the read lock.";
  private const string _UPGRADE_AFTER_READ = "Upgradeable lock may not be acquired with read lock held.";
  private const string _MISMATCHED_WRITE = "The write lock is being released without being held.";
  private const string _MISMATCHED_UPGRADE = "The upgradeable lock is being released without being held.";
  private const string _INCORRECT_DISPOSE = "The lock is being disposed while still being used. It either is being held by a thread and/or has active waiters waiting to acquire the lock.";

  private const int _MAX_SPIN_COUNT = 20;
  private static readonly bool _IS_SINGLE_PROCESSOR = Environment.ProcessorCount == 1;

  // Various R/W masks
  // Note:
  // The Uint is divided as follows:
  //
  // Writer-Owned  Waiting-Writers   Waiting Upgraders     Num-Readers
  //    31          30                 29                 28.......0
  //
  // Dividing the uint, allows to vastly simplify logic for checking if a
  // reader should go in etc. Setting the writer bit will automatically
  // make the value of the uint much larger than the max num of readers
  // allowed, thus causing the check for max_readers to fail.

  private const uint _WRITER_HELD = 0x80000000;
  private const uint _WAITING_WRITERS = 0x40000000;
  private const uint _WAITING_UPGRADER = 0x20000000;

  // The max readers is actually one less then its theoretical max.
  // This is done in order to prevent reader count overflows. If the reader
  // count reaches max, other readers will wait.
  private const uint _MAX_READER = 0x10000000 - 2;

  private const uint _READER_MASK = 0x10000000 - 1;

  // Every lock instance has a unique ID, which is used by ReaderWriterCount to associate itself with the lock
  // without holding a reference to it.
  private static long _lastLockId;

  // See comments on ReaderWriterCount.
  [ThreadStatic]
  private static ReaderWriterCount? _threadCounts;

  private readonly long _lockId = Interlocked.Increment(ref _lastLockId);

  // Specifying if the lock can be reacquired recursively.
  private readonly bool _isReentrant;

  // Lock specification for _spinLock:  This lock protects exactly the local fields associated with this
  // instance of ReaderWriterLockSlim.  It does NOT protect the memory associated with
  // the events that are raised by this lock (eg writeEvent, readEvent upgradeEvent).
  private InnerSpinLock _spinLock;

  // These variables allow use to avoid Setting events (which is expensive) if we don't have to.
  private uint _numWriteWaiters; // maximum number of threads that can be doing a WaitOne on the writeEvent
  private uint _numReadWaiters; // maximum number of threads that can be doing a WaitOne on the readEvent
  private uint _numWriteUpgradeWaiters; // maximum number of threads that can be doing a WaitOne on the upgradeEvent (at most 1).
  private uint _numUpgradeWaiters;

  private WaiterStates _waiterStates = WaiterStates.NoWaiters;

  private int _upgradeLockOwnerId = -1;
  private int _writeLockOwnerId = -1;

  // conditions we wait on.
  private EventWaitHandle? _writeEvent; // threads waiting to acquire a write lock go here.
  private EventWaitHandle? _readEvent; // threads waiting to acquire a read lock go here (will be released in bulk)
  private EventWaitHandle? _upgradeEvent; // thread waiting to acquire the upgrade lock
  private EventWaitHandle? _waitUpgradeEvent; // thread waiting to upgrade from the upgrade lock to a write lock go here (at most one)

  // The uint, that contains info like if the writer lock is held, num of
  // readers etc.
  private uint _owners;

  private bool _upgradeThreadHoldsRead;
  private bool _isDisposed;

  private bool _HasNoWaiters {
    get => (this._waiterStates & WaiterStates.NoWaiters) != WaiterStates.None;
    set {
      if (value)
        this._waiterStates |= WaiterStates.NoWaiters;
      else
        this._waiterStates &= ~WaiterStates.NoWaiters;
    }
  }

  /// <summary>Gets the recursion policy for this lock.</summary>
  public LockRecursionPolicy RecursionPolicy => this._isReentrant ? LockRecursionPolicy.SupportsRecursion : LockRecursionPolicy.NoRecursion;

  /// <summary>Gets a value indicating whether the current thread has entered the lock in read mode.</summary>
  public bool IsReadLockHeld => this.RecursiveReadCount > 0;

  /// <summary>Gets a value indicating whether the current thread has entered the lock in upgradeable mode.</summary>
  public bool IsUpgradeableReadLockHeld => this.RecursiveUpgradeCount > 0;

  /// <summary>Gets a value indicating whether the current thread has entered the lock in write mode.</summary>
  public bool IsWriteLockHeld => this.RecursiveWriteCount > 0;

  /// <summary>Gets the total number of threads that have entered the lock in read mode.</summary>
  public int CurrentReadCount => (int)this._GetNumReaders() - (this._upgradeLockOwnerId == -1 ? 0 : 1);

  /// <summary>Gets the number of times the current thread has entered the lock in read mode.</summary>
  public int RecursiveReadCount => this._GetThreadRWCount(dontAllocate: true)?.readercount ?? 0;

  /// <summary>Gets the number of times the current thread has entered the lock in upgradeable mode.</summary>
  public int RecursiveUpgradeCount => this._isReentrant
    ? this._GetThreadRWCount(dontAllocate: true)?.upgradecount ?? 0
    : Environment.CurrentManagedThreadId == this._upgradeLockOwnerId ? 1 : 0
    ;

  /// <summary>Gets the number of times the current thread has entered the lock in write mode.</summary>
  public int RecursiveWriteCount => this._isReentrant
    ? this._GetThreadRWCount(dontAllocate: true)?.writercount ?? 0
    : Environment.CurrentManagedThreadId == this._writeLockOwnerId ? 1 : 0
    ;

  /// <summary>Gets the total number of threads that are waiting to enter the lock in read mode.</summary>
  public int WaitingReadCount => (int)this._numReadWaiters;

  /// <summary>Gets the total number of threads that are waiting to enter the lock in upgradeable mode.</summary>
  public int WaitingUpgradeCount => (int)this._numUpgradeWaiters;

  /// <summary>Gets the total number of threads that are waiting to enter the lock in write mode, an upgrading one included.</summary>
  public int WaitingWriteCount => (int)this._numWriteWaiters + (int)this._numWriteUpgradeWaiters;

  /// <summary>Initializes a new instance with default (NoRecursion) policy.</summary>
  public ReaderWriterLockSlim() : this(LockRecursionPolicy.NoRecursion) { }

  /// <summary>Initializes a new instance with the specified recursion policy.</summary>
  /// <param name="recursionPolicy">The lock recursion policy.</param>
  public ReaderWriterLockSlim(LockRecursionPolicy recursionPolicy)
    => this._isReentrant = recursionPolicy == LockRecursionPolicy.SupportsRecursion
    ;

  /// <summary>Releases all resources used by the current instance.</summary>
  /// <exception cref="SynchronizationLockException">The current thread holds the lock, or a thread waits for it.</exception>
  public void Dispose() {
    if (this._isDisposed)
      return;

    if (this.WaitingReadCount > 0 || this.WaitingUpgradeCount > 0 || this.WaitingWriteCount > 0)
      throw new SynchronizationLockException(_INCORRECT_DISPOSE);

    if (this.IsReadLockHeld || this.IsUpgradeableReadLockHeld || this.IsWriteLockHeld)
      throw new SynchronizationLockException(_INCORRECT_DISPOSE);

    this._writeEvent?.Close();
    this._writeEvent = null;
    this._readEvent?.Close();
    this._readEvent = null;
    this._upgradeEvent?.Close();
    this._upgradeEvent = null;
    this._waitUpgradeEvent?.Close();
    this._waitUpgradeEvent = null;
    this._isDisposed = true;
    GC.SuppressFinalize(this);
  }

  private static bool _IsRWEntryEmpty(ReaderWriterCount rwc)
    => rwc.lockId == 0 || (rwc.readercount == 0 && rwc.writercount == 0 && rwc.upgradecount == 0)
    ;

  private bool _IsRwHashEntryChanged(ReaderWriterCount lrwc) => lrwc.lockId != this._lockId;

  /// <summary>
  /// This routine retrieves/sets the per-thread counts needed to enforce the
  /// various rules related to acquiring the lock.
  ///
  /// DontAllocate is set to true if the caller just wants to get an existing
  /// entry for this thread, but doesn't want to add one if an existing one
  /// could not be found.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private ReaderWriterCount? _GetThreadRWCount(bool dontAllocate) {
    var rwc = _threadCounts;
    ReaderWriterCount? empty = null;
    while (rwc != null) {
      if (rwc.lockId == this._lockId)
        return rwc;

      if (!dontAllocate && empty == null && _IsRWEntryEmpty(rwc))
        empty = rwc;

      rwc = rwc.next;
    }

    if (dontAllocate)
      return null;

    if (empty == null) {
      empty = new ReaderWriterCount();
      empty.next = _threadCounts;
      _threadCounts = empty;
    }

    empty.lockId = this._lockId;
    return empty;
  }

  /// <summary>Enters the lock in read mode, waiting as long as it takes.</summary>
  /// <exception cref="LockRecursionException">The thread already holds the lock in read or write mode although recursion is not allowed.</exception>
  /// <exception cref="ObjectDisposedException">The lock was disposed.</exception>
  public void EnterReadLock() => this.TryEnterReadLock(Timeout.Infinite);

  /// <summary>Tries to enter the lock in read mode, waiting no longer than the given time.</summary>
  /// <param name="timeout">The time to wait, or -1 milliseconds to wait without a limit.</param>
  /// <returns><see langword="true"/> if the lock was entered; otherwise, <see langword="false"/>.</returns>
  /// <exception cref="LockRecursionException">The thread already holds the lock in read or write mode although recursion is not allowed.</exception>
  /// <exception cref="ArgumentOutOfRangeException">The time is negative but not -1 milliseconds, or above <see cref="int.MaxValue"/> milliseconds.</exception>
  /// <exception cref="ObjectDisposedException">The lock was disposed.</exception>
  public bool TryEnterReadLock(TimeSpan timeout) => this._TryEnterReadLockCore(new(timeout));

  /// <summary>Tries to enter the lock in read mode, waiting no longer than the given time.</summary>
  /// <param name="millisecondsTimeout">The milliseconds to wait, or -1 to wait without a limit.</param>
  /// <returns><see langword="true"/> if the lock was entered; otherwise, <see langword="false"/>.</returns>
  /// <exception cref="LockRecursionException">The thread already holds the lock in read or write mode although recursion is not allowed.</exception>
  /// <exception cref="ArgumentOutOfRangeException">The time is negative but not -1 milliseconds, or above <see cref="int.MaxValue"/> milliseconds.</exception>
  /// <exception cref="ObjectDisposedException">The lock was disposed.</exception>
  public bool TryEnterReadLock(int millisecondsTimeout) => this._TryEnterReadLockCore(new(millisecondsTimeout));

  private bool _TryEnterReadLockCore(TimeoutTracker timeout) {
    ObjectDisposedException.ThrowIf(this._isDisposed, this);

    ReaderWriterCount lrwc;
    var id = Environment.CurrentManagedThreadId;

    if (!this._isReentrant) {
      if (id == this._writeLockOwnerId) {
        // Check for AW->AR
        throw new LockRecursionException("A read lock may not be acquired with the write lock held in this mode.");
      }

      this._spinLock.Enter(EnterSpinLockReason.EnterAnyRead);

      lrwc = this._GetThreadRWCount(dontAllocate: false)!;

      // Check if the reader lock is already acquired. Note, we could
      // check the presence of a reader by not allocating rwc (But that
      // would lead to two lookups in the common case. It's better to keep
      // a count in the structure).
      if (lrwc.readercount > 0) {
        this._spinLock.Exit();
        throw new LockRecursionException("Recursive read lock acquisitions not allowed in this mode.");
      } else if (id == this._upgradeLockOwnerId) {
        // The upgrade lock is already held.
        // Update the global read counts and exit.

        ++lrwc.readercount;
        ++this._owners;
        this._spinLock.Exit();
        return true;
      }
    } else {
      this._spinLock.Enter(EnterSpinLockReason.EnterAnyRead);
      lrwc = this._GetThreadRWCount(dontAllocate: false)!;
      if (lrwc.readercount > 0) {
        ++lrwc.readercount;
        this._spinLock.Exit();
        return true;
      } else if (id == this._upgradeLockOwnerId) {
        // The upgrade lock is already held.
        // Update the global read counts and exit.
        ++lrwc.readercount;
        ++this._owners;
        this._spinLock.Exit();
        this._upgradeThreadHoldsRead = true;
        return true;
      } else if (id == this._writeLockOwnerId) {
        // The write lock is already held.
        // Update global read counts here,
        ++lrwc.readercount;
        ++this._owners;
        this._spinLock.Exit();
        return true;
      }
    }

    var retVal = true;
    var spinCount = 0;

    for (;;) {
      // We can enter a read lock if there are only read-locks have been given out
      // and a writer is not trying to get in.

      if (this._owners < _MAX_READER) {
        // Good case, there is no contention, we are basically done
        ++this._owners; // Indicate we have another reader
        ++lrwc.readercount;
        break;
      }

      if (timeout.IsExpired) {
        this._spinLock.Exit();
        return false;
      }

      if (spinCount < _MAX_SPIN_COUNT && this._ShouldSpinForEnterAnyRead()) {
        this._spinLock.Exit();
        ++spinCount;
        _SpinWait(spinCount);
        this._spinLock.Enter(EnterSpinLockReason.EnterAnyRead);
        // The per-thread structure may have been recycled as the lock is acquired (due to message pumping), load again.
        if (this._IsRwHashEntryChanged(lrwc))
          lrwc = this._GetThreadRWCount(dontAllocate: false)!;
        continue;
      }

      // Drat, we need to wait.  Mark that we have waiters and wait.
      if (this._readEvent == null) { // Create the needed event
        this._LazyCreateEvent(ref this._readEvent, EnterLockType.Read);
        if (this._IsRwHashEntryChanged(lrwc))
          lrwc = this._GetThreadRWCount(dontAllocate: false)!;
        continue; // since we left the lock, start over.
      }

      retVal = this._WaitOnEvent(this._readEvent, ref this._numReadWaiters, timeout, EnterLockType.Read);
      if (!retVal)
        return false;
      if (this._IsRwHashEntryChanged(lrwc))
        lrwc = this._GetThreadRWCount(dontAllocate: false)!;
    }

    this._spinLock.Exit();
    return retVal;
  }

  /// <summary>Enters the lock in write mode, waiting as long as it takes.</summary>
  /// <exception cref="LockRecursionException">The thread holds the lock in read mode, or already in write mode although recursion is not allowed.</exception>
  /// <exception cref="ObjectDisposedException">The lock was disposed.</exception>
  public void EnterWriteLock() => this.TryEnterWriteLock(Timeout.Infinite);

  /// <summary>Tries to enter the lock in write mode, waiting no longer than the given time.</summary>
  /// <param name="timeout">The time to wait, or -1 milliseconds to wait without a limit.</param>
  /// <returns><see langword="true"/> if the lock was entered; otherwise, <see langword="false"/>.</returns>
  /// <exception cref="LockRecursionException">The thread holds the lock in read mode, or already in write mode although recursion is not allowed.</exception>
  /// <exception cref="ArgumentOutOfRangeException">The time is negative but not -1 milliseconds, or above <see cref="int.MaxValue"/> milliseconds.</exception>
  /// <exception cref="ObjectDisposedException">The lock was disposed.</exception>
  public bool TryEnterWriteLock(TimeSpan timeout) => this._TryEnterWriteLockCore(new(timeout));

  /// <summary>Tries to enter the lock in write mode, waiting no longer than the given time.</summary>
  /// <param name="millisecondsTimeout">The milliseconds to wait, or -1 to wait without a limit.</param>
  /// <returns><see langword="true"/> if the lock was entered; otherwise, <see langword="false"/>.</returns>
  /// <exception cref="LockRecursionException">The thread holds the lock in read mode, or already in write mode although recursion is not allowed.</exception>
  /// <exception cref="ArgumentOutOfRangeException">The time is negative but not -1 milliseconds, or above <see cref="int.MaxValue"/> milliseconds.</exception>
  /// <exception cref="ObjectDisposedException">The lock was disposed.</exception>
  public bool TryEnterWriteLock(int millisecondsTimeout) => this._TryEnterWriteLockCore(new(millisecondsTimeout));

  private bool _TryEnterWriteLockCore(TimeoutTracker timeout) {
    ObjectDisposedException.ThrowIf(this._isDisposed, this);

    var id = Environment.CurrentManagedThreadId;
    ReaderWriterCount? lrwc;
    var upgradingToWrite = false;

    if (!this._isReentrant) {
      EnterSpinLockReason enterMyLockReason;
      if (id == this._writeLockOwnerId) {
        // Check for AW->AW
        throw new LockRecursionException("Recursive write lock acquisitions not allowed in this mode.");
      } else if (id == this._upgradeLockOwnerId) {
        // AU->AW case is allowed once.
        upgradingToWrite = true;
        enterMyLockReason = EnterSpinLockReason.UpgradeToWrite;
      } else
        enterMyLockReason = EnterSpinLockReason.EnterWrite;
      this._spinLock.Enter(enterMyLockReason);

      lrwc = this._GetThreadRWCount(dontAllocate: true);

      // Can't acquire write lock with reader lock held.
      if (lrwc != null && lrwc.readercount > 0) {
        this._spinLock.Exit();
        throw new LockRecursionException(_WRITE_AFTER_READ);
      }
    } else {
      EnterSpinLockReason enterMyLockReason;
      if (id == this._writeLockOwnerId) {
        enterMyLockReason = EnterSpinLockReason.EnterRecursiveWrite;
      } else if (id == this._upgradeLockOwnerId) {
        enterMyLockReason = EnterSpinLockReason.UpgradeToWrite;
      } else
        enterMyLockReason = EnterSpinLockReason.EnterWrite;
      this._spinLock.Enter(enterMyLockReason);

      lrwc = this._GetThreadRWCount(dontAllocate: false)!;

      if (id == this._writeLockOwnerId) {
        ++lrwc.writercount;
        this._spinLock.Exit();
        return true;
      } else if (id == this._upgradeLockOwnerId) {
        upgradingToWrite = true;
      } else if (lrwc.readercount > 0) {
        // Write locks may not be acquired if only read locks have been
        // acquired.
        this._spinLock.Exit();
        throw new LockRecursionException(_WRITE_AFTER_READ);
      }
    }

    bool retVal;
    var spinCount = 0;

    for (;;) {
      if (this._IsWriterAcquired()) {
        // Good case, there is no contention, we are basically done
        this._SetWriterAcquired();
        break;
      }

      // Check if there is just one upgrader, and no readers.
      // Assumption: Only one thread can have the upgrade lock, so the
      // following check will fail for all other threads that may sneak in
      // when the upgrading thread is waiting.

      if (upgradingToWrite) {
        var readercount = this._GetNumReaders();

        if (readercount == 1) {
          // Good case again, there is just one upgrader, and no readers.
          this._SetWriterAcquired(); // indicate we have a writer.
          break;
        } else if (readercount == 2) {
          if (lrwc != null) {
            if (this._IsRwHashEntryChanged(lrwc))
              lrwc = this._GetThreadRWCount(dontAllocate: false)!;

            if (lrwc.readercount > 0) {
              // This check is needed for EU->ER->EW case, as the owner count will be two.
              Debug.Assert(this._isReentrant);
              Debug.Assert(this._upgradeThreadHoldsRead);

              // Good case again, there is just one upgrader, and no readers.
              this._SetWriterAcquired(); // indicate we have a writer.
              break;
            }
          }
        }
      }

      if (timeout.IsExpired) {
        this._spinLock.Exit();
        return false;
      }

      if (spinCount < _MAX_SPIN_COUNT && this._ShouldSpinForEnterAnyWrite(upgradingToWrite)) {
        this._spinLock.Exit();
        ++spinCount;
        _SpinWait(spinCount);
        this._spinLock.Enter(upgradingToWrite ? EnterSpinLockReason.UpgradeToWrite : EnterSpinLockReason.EnterWrite);
        continue;
      }

      if (upgradingToWrite) {
        if (this._waitUpgradeEvent == null) { // Create the needed event
          this._LazyCreateEvent(ref this._waitUpgradeEvent, EnterLockType.UpgradeToWrite);
          continue; // since we left the lock, start over.
        }

        Debug.Assert(this._numWriteUpgradeWaiters == 0, "There can be at most one thread with the upgrade lock held.");

        retVal = this._WaitOnEvent(this._waitUpgradeEvent, ref this._numWriteUpgradeWaiters, timeout, EnterLockType.UpgradeToWrite);

        // The lock is not held in case of failure.
        if (!retVal)
          return false;
      } else {
        // Drat, we need to wait.  Mark that we have waiters and wait.
        if (this._writeEvent == null) { // create the needed event.
          this._LazyCreateEvent(ref this._writeEvent, EnterLockType.Write);
          continue; // since we left the lock, start over.
        }

        retVal = this._WaitOnEvent(this._writeEvent, ref this._numWriteWaiters, timeout, EnterLockType.Write);
        // The lock is not held in case of failure.
        if (!retVal)
          return false;
      }
    }

    Debug.Assert((this._owners & _WRITER_HELD) > 0);

    if (this._isReentrant) {
      Debug.Assert(lrwc != null, "Initialized based on _isReentrant earlier in the method");
      if (this._IsRwHashEntryChanged(lrwc!))
        lrwc = this._GetThreadRWCount(dontAllocate: false)!;
      ++lrwc!.writercount;
    }

    this._spinLock.Exit();

    this._writeLockOwnerId = id;

    return true;
  }

  /// <summary>Enters the lock in upgradeable mode, waiting as long as it takes.</summary>
  /// <exception cref="LockRecursionException">The thread holds the lock in read mode, or already in write or upgradeable mode although recursion is not allowed.</exception>
  /// <exception cref="ObjectDisposedException">The lock was disposed.</exception>
  public void EnterUpgradeableReadLock() => this.TryEnterUpgradeableReadLock(Timeout.Infinite);

  /// <summary>Tries to enter the lock in upgradeable mode, waiting no longer than the given time.</summary>
  /// <param name="timeout">The time to wait, or -1 milliseconds to wait without a limit.</param>
  /// <returns><see langword="true"/> if the lock was entered; otherwise, <see langword="false"/>.</returns>
  /// <exception cref="LockRecursionException">The thread holds the lock in read mode, or already in write or upgradeable mode although recursion is not allowed.</exception>
  /// <exception cref="ArgumentOutOfRangeException">The time is negative but not -1 milliseconds, or above <see cref="int.MaxValue"/> milliseconds.</exception>
  /// <exception cref="ObjectDisposedException">The lock was disposed.</exception>
  public bool TryEnterUpgradeableReadLock(TimeSpan timeout) => this._TryEnterUpgradeableReadLockCore(new(timeout));

  /// <summary>Tries to enter the lock in upgradeable mode, waiting no longer than the given time.</summary>
  /// <param name="millisecondsTimeout">The milliseconds to wait, or -1 to wait without a limit.</param>
  /// <returns><see langword="true"/> if the lock was entered; otherwise, <see langword="false"/>.</returns>
  /// <exception cref="LockRecursionException">The thread holds the lock in read mode, or already in write or upgradeable mode although recursion is not allowed.</exception>
  /// <exception cref="ArgumentOutOfRangeException">The time is negative but not -1 milliseconds, or above <see cref="int.MaxValue"/> milliseconds.</exception>
  /// <exception cref="ObjectDisposedException">The lock was disposed.</exception>
  public bool TryEnterUpgradeableReadLock(int millisecondsTimeout) => this._TryEnterUpgradeableReadLockCore(new(millisecondsTimeout));

  private bool _TryEnterUpgradeableReadLockCore(TimeoutTracker timeout) {
    ObjectDisposedException.ThrowIf(this._isDisposed, this);

    var id = Environment.CurrentManagedThreadId;
    ReaderWriterCount? lrwc;

    if (!this._isReentrant) {
      if (id == this._upgradeLockOwnerId) {
        // Check for AU->AU
        throw new LockRecursionException("Recursive upgradeable lock acquisitions not allowed in this mode.");
      } else if (id == this._writeLockOwnerId) {
        // Check for AU->AW
        throw new LockRecursionException("Upgradeable lock may not be acquired with write lock held in this mode. Acquiring Upgradeable lock gives the ability to read along with an option to upgrade to a writer.");
      }

      this._spinLock.Enter(EnterSpinLockReason.EnterAnyRead);
      lrwc = this._GetThreadRWCount(dontAllocate: true);
      // Can't acquire upgrade lock with reader lock held.
      if (lrwc != null && lrwc.readercount > 0) {
        this._spinLock.Exit();
        throw new LockRecursionException(_UPGRADE_AFTER_READ);
      }
    } else {
      this._spinLock.Enter(EnterSpinLockReason.EnterAnyRead);
      lrwc = this._GetThreadRWCount(dontAllocate: false)!;

      if (id == this._upgradeLockOwnerId) {
        ++lrwc.upgradecount;
        this._spinLock.Exit();
        return true;
      } else if (id == this._writeLockOwnerId) {
        // Write lock is already held, Just update the global state
        // to show presence of upgrader.
        Debug.Assert((this._owners & _WRITER_HELD) > 0);
        ++this._owners;
        this._upgradeLockOwnerId = id;
        ++lrwc.upgradecount;
        if (lrwc.readercount > 0)
          this._upgradeThreadHoldsRead = true;
        this._spinLock.Exit();
        return true;
      } else if (lrwc.readercount > 0) {
        // Upgrade locks may not be acquired if only read locks have been
        // acquired.
        this._spinLock.Exit();
        throw new LockRecursionException(_UPGRADE_AFTER_READ);
      }
    }

    var spinCount = 0;

    for (;;) {
      // Once an upgrade lock is taken, it's like having a reader lock held
      // until upgrade or downgrade operations are performed.

      if ((this._upgradeLockOwnerId == -1) && (this._owners < _MAX_READER)) {
        ++this._owners;
        this._upgradeLockOwnerId = id;
        break;
      }

      if (timeout.IsExpired) {
        this._spinLock.Exit();
        return false;
      }

      if (spinCount < _MAX_SPIN_COUNT && this._ShouldSpinForEnterAnyRead()) {
        this._spinLock.Exit();
        ++spinCount;
        _SpinWait(spinCount);
        this._spinLock.Enter(EnterSpinLockReason.EnterAnyRead);
        continue;
      }

      // Drat, we need to wait.  Mark that we have waiters and wait.
      if (this._upgradeEvent == null) { // Create the needed event
        this._LazyCreateEvent(ref this._upgradeEvent, EnterLockType.UpgradeableRead);
        continue; // since we left the lock, start over.
      }

      // Only one thread with the upgrade lock held can proceed.
      var retVal = this._WaitOnEvent(this._upgradeEvent, ref this._numUpgradeWaiters, timeout, EnterLockType.UpgradeableRead);
      if (!retVal)
        return false;
    }

    if (this._isReentrant) {
      // The lock may have been dropped getting here, so make a quick check to see whether some other
      // thread did not grab the entry.
      Debug.Assert(lrwc != null, "Initialized based on _isReentrant earlier in the method");
      if (this._IsRwHashEntryChanged(lrwc!))
        lrwc = this._GetThreadRWCount(dontAllocate: false)!;
      ++lrwc!.upgradecount;
    }

    this._spinLock.Exit();

    return true;
  }

  /// <summary>Leaves read mode; a lock entered recursively is left with the last call only.</summary>
  /// <exception cref="SynchronizationLockException">The thread does not hold the lock in read mode.</exception>
  public void ExitReadLock() {
    this._spinLock.Enter(EnterSpinLockReason.ExitAnyRead);

    var lrwc = this._GetThreadRWCount(dontAllocate: true);

    if (lrwc == null || lrwc.readercount < 1) {
      // You have to be holding the read lock to make this call.
      this._spinLock.Exit();
      throw new SynchronizationLockException("The read lock is being released without being held.");
    }

    if (this._isReentrant) {
      if (lrwc.readercount > 1) {
        --lrwc.readercount;
        this._spinLock.Exit();
        return;
      }

      if (Environment.CurrentManagedThreadId == this._upgradeLockOwnerId)
        this._upgradeThreadHoldsRead = false;
    }

    Debug.Assert(this._owners > 0, "ReleasingReaderLock: releasing lock and no read lock taken");

    --this._owners;

    Debug.Assert(lrwc.readercount == 1);
    --lrwc.readercount;

    this._ExitAndWakeUpAppropriateWaiters();
  }

  /// <summary>Leaves write mode; a lock entered recursively is left with the last call only.</summary>
  /// <exception cref="SynchronizationLockException">The thread does not hold the lock in write mode.</exception>
  public void ExitWriteLock() {
    ReaderWriterCount lrwc;
    if (!this._isReentrant) {
      if (Environment.CurrentManagedThreadId != this._writeLockOwnerId) {
        // You have to be holding the write lock to make this call.
        throw new SynchronizationLockException(_MISMATCHED_WRITE);
      }
      this._spinLock.Enter(EnterSpinLockReason.ExitAnyWrite);
    } else {
      this._spinLock.Enter(EnterSpinLockReason.ExitAnyWrite);
      lrwc = this._GetThreadRWCount(dontAllocate: false)!;

      if (lrwc == null) {
        this._spinLock.Exit();
        throw new SynchronizationLockException(_MISMATCHED_WRITE);
      }

      if (lrwc.writercount < 1) {
        this._spinLock.Exit();
        throw new SynchronizationLockException(_MISMATCHED_WRITE);
      }

      --lrwc.writercount;

      if (lrwc.writercount > 0) {
        this._spinLock.Exit();
        return;
      }
    }

    Debug.Assert((this._owners & _WRITER_HELD) > 0, "Calling ReleaseWriterLock when no write lock is held");

    this._ClearWriterAcquired();

    this._writeLockOwnerId = -1;

    this._ExitAndWakeUpAppropriateWaiters();
  }

  /// <summary>Leaves upgradeable mode; a lock entered recursively is left with the last call only.</summary>
  /// <exception cref="SynchronizationLockException">The thread does not hold the lock in upgradeable mode.</exception>
  public void ExitUpgradeableReadLock() {
    ReaderWriterCount? lrwc;
    if (!this._isReentrant) {
      if (Environment.CurrentManagedThreadId != this._upgradeLockOwnerId) {
        // You have to be holding the upgrade lock to make this call.
        throw new SynchronizationLockException(_MISMATCHED_UPGRADE);
      }
      this._spinLock.Enter(EnterSpinLockReason.ExitAnyRead);
    } else {
      this._spinLock.Enter(EnterSpinLockReason.ExitAnyRead);
      lrwc = this._GetThreadRWCount(dontAllocate: true);

      if (lrwc == null) {
        this._spinLock.Exit();
        throw new SynchronizationLockException(_MISMATCHED_UPGRADE);
      }

      if (lrwc.upgradecount < 1) {
        this._spinLock.Exit();
        throw new SynchronizationLockException(_MISMATCHED_UPGRADE);
      }

      --lrwc.upgradecount;

      if (lrwc.upgradecount > 0) {
        this._spinLock.Exit();
        return;
      }

      this._upgradeThreadHoldsRead = false;
    }

    --this._owners;
    this._upgradeLockOwnerId = -1;

    this._ExitAndWakeUpAppropriateWaiters();
  }

  /// <summary>
  /// A routine for lazily creating a event outside the lock (so if errors
  /// happen they are outside the lock and that we don't do much work
  /// while holding a spin lock).  If all goes well, reenter the lock and
  /// set 'waitEvent'
  /// </summary>
  private void _LazyCreateEvent([NotNull] ref EventWaitHandle? waitEvent, EnterLockType enterLockType) {
    this._spinLock.Exit();

    var newEvent =
      new EventWaitHandle(
        false,
        enterLockType == EnterLockType.Read ? EventResetMode.ManualReset : EventResetMode.AutoReset);

    EnterSpinLockReason enterMyLockReason;
    switch (enterLockType) {
      case EnterLockType.Read:
      case EnterLockType.UpgradeableRead:
        enterMyLockReason = EnterSpinLockReason.EnterAnyRead | EnterSpinLockReason.Wait;
        break;

      case EnterLockType.Write:
        enterMyLockReason = EnterSpinLockReason.EnterWrite | EnterSpinLockReason.Wait;
        break;

      default:
        Debug.Assert(enterLockType == EnterLockType.UpgradeToWrite);
        enterMyLockReason = EnterSpinLockReason.UpgradeToWrite | EnterSpinLockReason.Wait;
        break;
    }
    this._spinLock.Enter(enterMyLockReason);

    if (waitEvent == null)          // maybe someone snuck in.
      waitEvent = newEvent;
    else
      newEvent.Close();
  }

  /// <summary>
  /// Waits on 'waitEvent' with a timeout
  /// Before the wait 'numWaiters' is incremented and is restored before leaving this routine.
  /// </summary>
  private bool _WaitOnEvent(
    EventWaitHandle waitEvent,
    ref uint numWaiters,
    TimeoutTracker timeout,
    EnterLockType enterLockType) {
    var waiterSignaledState = WaiterStates.None;
    EnterSpinLockReason enterMyLockReason;
    switch (enterLockType) {
      case EnterLockType.UpgradeableRead:
        waiterSignaledState = WaiterStates.UpgradeableReadWaiterSignaled;
        goto case EnterLockType.Read;

      case EnterLockType.Read:
        enterMyLockReason = EnterSpinLockReason.EnterAnyRead;
        break;

      case EnterLockType.Write:
        waiterSignaledState = WaiterStates.WriteWaiterSignaled;
        enterMyLockReason = EnterSpinLockReason.EnterWrite;
        break;

      default:
        Debug.Assert(enterLockType == EnterLockType.UpgradeToWrite);
        enterMyLockReason = EnterSpinLockReason.UpgradeToWrite;
        break;
    }

    // It was not possible to acquire the RW lock because some other thread was holding some type of lock. The other
    // thread, when it releases its lock, will wake appropriate waiters. Along with resetting the wait event, clear the
    // waiter signaled bit for this type of waiter if applicable, to indicate that a waiter of this type is no longer
    // signaled.
    //
    // If the waiter signaled bit is not updated upon event reset, the following scenario would lead to deadlock:
    //   - Thread T0 signals the write waiter event or the upgradeable read waiter event to wake a waiter
    //   - There are no threads waiting on the event, but T1 is in _WaitOnEvent() after exiting the spin lock and before
    //     actually waiting on the event (that is, it's recorded that there is one waiter for the event). It remains in
    //     this region for a while, in the repro case it typically gets context-switched out.
    //   - T2 acquires the RW lock in some fashion that blocks T0 or T3 from acquiring the RW lock
    //   - T0 or T3 fails to acquire the RW lock enough times for it to enter _WaitOnEvent for the same event as T1
    //   - T0 or T3 resets the event
    //   - T2 releases the RW lock and does not wake a waiter because the reset at the previous step lost a signal but
    //     _waiterStates was not updated to reflect that
    //   - T1 and other threads begin waiting on the event, but there's no longer any thread that would wake them
    if (waiterSignaledState != WaiterStates.None && (this._waiterStates & waiterSignaledState) != WaiterStates.None)
      this._waiterStates &= ~waiterSignaledState;
    waitEvent.Reset();

    ++numWaiters;
    this._HasNoWaiters = false;

    // Setting these bits will prevent new readers from getting in.
    if (this._numWriteWaiters == 1)
      this._SetWritersWaiting();
    if (this._numWriteUpgradeWaiters == 1)
      this._SetUpgraderWaiting();

    var waitSuccessful = false;
    this._spinLock.Exit(); // Do the wait outside of any lock

    try {
      waitSuccessful = waitEvent.WaitOne(timeout.RemainingMilliseconds, false);
    } finally {
      this._spinLock.Enter(enterMyLockReason);

      --numWaiters;

      if (waitSuccessful &&
        waiterSignaledState != WaiterStates.None &&
        (this._waiterStates & waiterSignaledState) != WaiterStates.None) {
        // Indicate that a signaled waiter of this type has woken. Since non-read waiters are signaled to wake one
        // at a time, we avoid waking up more than one waiter of that type upon successive enter/exit loops until
        // the signaled thread actually wakes up. For example, if there are multiple write waiters and one thread is
        // repeatedly entering and exiting a write lock, every exit would otherwise signal a different write waiter
        // to wake up unnecessarily when only one woken waiter may actually succeed in entering the write lock.
        this._waiterStates &= ~waiterSignaledState;
      }

      if (this._numWriteWaiters == 0 && this._numWriteUpgradeWaiters == 0 && this._numUpgradeWaiters == 0 && this._numReadWaiters == 0)
        this._HasNoWaiters = true;

      if (this._numWriteWaiters == 0)
        this._ClearWritersWaiting();
      if (this._numWriteUpgradeWaiters == 0)
        this._ClearUpgraderWaiting();

      if (!waitSuccessful) { // We may also be about to throw for some reason.  Exit myLock.
        if (enterLockType >= EnterLockType.Write) {
          // Write waiters block read waiters from acquiring the lock. Since this was the last write waiter, try
          // to wake up the appropriate read waiters.
          this._ExitAndWakeUpAppropriateReadWaiters();
        } else
          this._spinLock.Exit();
      }
    }
    return waitSuccessful;
  }

  /// <summary>
  /// Determines the appropriate events to set, leaves the locks, and sets the events.
  /// </summary>
  private void _ExitAndWakeUpAppropriateWaiters() {
    if (this._HasNoWaiters) {
      this._spinLock.Exit();
      return;
    }

    this._ExitAndWakeUpAppropriateWaitersPreferringWriters();
  }

  private void _ExitAndWakeUpAppropriateWaitersPreferringWriters() {
    var readercount = this._GetNumReaders();

    // We need this case for EU->ER->EW case, as the read count will be 2 in
    // that scenario.
    if (this._isReentrant) {
      if (this._numWriteUpgradeWaiters > 0 && this._upgradeThreadHoldsRead && readercount == 2) {
        this._spinLock.Exit(); // Exit before signaling to improve efficiency (wakee will need the lock)
        this._waitUpgradeEvent!.Set(); // release all upgraders (however there can be at most one).  Known non-null because _numWriteUpgradeWaiters > 0.
        return;
      }
    }

    if (readercount == 1 && this._numWriteUpgradeWaiters > 0) {
      // We have to be careful now, as we are dropping the lock.
      // No new writes should be allowed to sneak in if an upgrade
      // was pending.

      this._spinLock.Exit(); // Exit before signaling to improve efficiency (wakee will need the lock)
      this._waitUpgradeEvent!.Set(); // release all upgraders (however there can be at most one). Known non-null because _numWriteUpgradeWaiters > 0.
    } else if (readercount == 0 && this._numWriteWaiters > 0) {
      // Check if a waiter of the same type has already been signaled but hasn't woken yet. If so, avoid signaling
      // and waking another waiter unnecessarily.
      var signaled = this._waiterStates & WaiterStates.WriteWaiterSignaled;
      if (signaled == WaiterStates.None)
        this._waiterStates |= WaiterStates.WriteWaiterSignaled;

      this._spinLock.Exit(); // Exit before signaling to improve efficiency (wakee will need the lock)

      if (signaled == WaiterStates.None) {
        this._writeEvent!.Set(); // release one writer.  Known non-null because _numWriteWaiters > 0.
      }
    } else
      this._ExitAndWakeUpAppropriateReadWaiters();
  }

  private void _ExitAndWakeUpAppropriateReadWaiters() {
    if (this._numWriteWaiters != 0 || this._numWriteUpgradeWaiters != 0 || this._HasNoWaiters) {
      this._spinLock.Exit();
      return;
    }

    Debug.Assert(this._numReadWaiters != 0 || this._numUpgradeWaiters != 0);

    var setReadEvent = this._numReadWaiters != 0;
    var setUpgradeEvent = this._numUpgradeWaiters != 0 && this._upgradeLockOwnerId == -1;
    if (setUpgradeEvent) {
      // Check if a waiter of the same type has already been signaled but hasn't woken yet. If so, avoid signaling
      // and waking another waiter unnecessarily.
      if ((this._waiterStates & WaiterStates.UpgradeableReadWaiterSignaled) == WaiterStates.None)
        this._waiterStates |= WaiterStates.UpgradeableReadWaiterSignaled;
      else
        setUpgradeEvent = false;
    }

    this._spinLock.Exit(); // Exit before signaling to improve efficiency (wakee will need the lock)

    if (setReadEvent)
      this._readEvent!.Set(); // release all readers. Known non-null because _numUpgradeWaiters != 0.

    if (setUpgradeEvent)
      this._upgradeEvent!.Set(); // release one upgrader.
  }

  private bool _IsWriterAcquired() => (this._owners & ~_WAITING_WRITERS) == 0;
  private void _SetWriterAcquired() => this._owners |= _WRITER_HELD;
  private void _ClearWriterAcquired() => this._owners &= ~_WRITER_HELD;
  private void _SetWritersWaiting() => this._owners |= _WAITING_WRITERS;
  private void _ClearWritersWaiting() => this._owners &= ~_WAITING_WRITERS;
  private void _SetUpgraderWaiting() => this._owners |= _WAITING_UPGRADER;
  private void _ClearUpgraderWaiting() => this._owners &= ~_WAITING_UPGRADER;
  private uint _GetNumReaders() => this._owners & _READER_MASK;

  private bool _ShouldSpinForEnterAnyRead() {
    // If there is a write waiter or write upgrade waiter, the waiter would block a reader from acquiring the RW lock
    // because the waiter takes precedence. In that case, the reader is not likely to make progress by spinning.
    // Although another thread holding a write lock would prevent this thread from acquiring a read lock, it is by
    // itself not a good enough reason to skip spinning.
    return this._HasNoWaiters || (this._numWriteWaiters == 0 && this._numWriteUpgradeWaiters == 0);
  }

  private bool _ShouldSpinForEnterAnyWrite(bool isUpgradeToWrite) {
    // If there is a write upgrade waiter, the waiter would block a writer from acquiring the RW lock because the waiter
    // holds a read lock. In that case, the writer is not likely to make progress by spinning. Regarding upgrading to a
    // write lock, there is no type of waiter that would block the upgrade from happening. Although another thread
    // holding a read or write lock would prevent this thread from acquiring the write lock, it is by itself not a good
    // enough reason to skip spinning.
    return isUpgradeToWrite || this._numWriteUpgradeWaiters == 0;
  }

  private static void _SpinWait(int spinCount) {
    const int _LOCK_SPIN_CYCLES = 20;

    // Exponential back-off
    if (spinCount < 5 && !_IS_SINGLE_PROCESSOR)
      Thread.SpinWait(_LOCK_SPIN_CYCLES * spinCount);
    else
      Thread.Sleep(0);

    // Don't want to Sleep(1) in this spin wait:
    //   - Don't want to spin for that long, since a proper wait will follow when the spin wait fails. The artificial
    //     delay introduced by Sleep(1) will in some cases be much longer than desired.
    //   - Sleep(1) would put the thread into a wait state, and a proper wait will follow when the spin wait fails
    //     anyway, so it's preferable to put the thread into the proper wait state
  }

}

#endif
