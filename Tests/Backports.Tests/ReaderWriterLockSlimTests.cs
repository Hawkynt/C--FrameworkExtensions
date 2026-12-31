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

using System;
using System.Threading;
using NUnit.Framework;

namespace Backports.Tests;

[TestFixture]
[Category("Unit")]
[Category("Backports")]
[Category("ReaderWriterLockSlim")]
public class ReaderWriterLockSlimTests {

  #region Constructor

  [Test]
  [Category("HappyPath")]
  public void ReaderWriterLockSlim_Constructor_DefaultPolicy_IsNoRecursion() {
    using var rwls = new ReaderWriterLockSlim();
    Assert.That(rwls.RecursionPolicy, Is.EqualTo(LockRecursionPolicy.NoRecursion));
  }

  [Test]
  [Category("HappyPath")]
  public void ReaderWriterLockSlim_Constructor_WithSupportsRecursion_SetsPolicy() {
    using var rwls = new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion);
    Assert.That(rwls.RecursionPolicy, Is.EqualTo(LockRecursionPolicy.SupportsRecursion));
  }

  #endregion

  #region Read Lock

  [Test]
  [Category("HappyPath")]
  public void ReaderWriterLockSlim_EnterReadLock_SetsIsReadLockHeld() {
    using var rwls = new ReaderWriterLockSlim();
    rwls.EnterReadLock();
    try {
      Assert.That(rwls.IsReadLockHeld, Is.True);
    } finally {
      rwls.ExitReadLock();
    }
  }

  [Test]
  [Category("HappyPath")]
  public void ReaderWriterLockSlim_ExitReadLock_ClearsIsReadLockHeld() {
    using var rwls = new ReaderWriterLockSlim();
    rwls.EnterReadLock();
    rwls.ExitReadLock();
    Assert.That(rwls.IsReadLockHeld, Is.False);
  }

  [Test]
  [Category("HappyPath")]
  public void ReaderWriterLockSlim_TryEnterReadLock_ReturnsTrue_WhenAvailable() {
    using var rwls = new ReaderWriterLockSlim();
    var result = rwls.TryEnterReadLock(1000);
    try {
      Assert.That(result, Is.True);
      Assert.That(rwls.IsReadLockHeld, Is.True);
    } finally {
      if (result)
        rwls.ExitReadLock();
    }
  }

  [Test]
  [Category("HappyPath")]
  public void ReaderWriterLockSlim_TryEnterReadLock_WithTimeSpan_ReturnsTrue() {
    using var rwls = new ReaderWriterLockSlim();
    var result = rwls.TryEnterReadLock(TimeSpan.FromSeconds(1));
    try {
      Assert.That(result, Is.True);
    } finally {
      if (result)
        rwls.ExitReadLock();
    }
  }

  [Test]
  [Category("Exception")]
  public void ReaderWriterLockSlim_EnterReadLock_RecursiveWithNoRecursion_Throws() {
    using var rwls = new ReaderWriterLockSlim(LockRecursionPolicy.NoRecursion);
    rwls.EnterReadLock();
    try {
      Assert.Throws<LockRecursionException>(() => rwls.EnterReadLock());
    } finally {
      rwls.ExitReadLock();
    }
  }

  [Test]
  [Category("HappyPath")]
  public void ReaderWriterLockSlim_EnterReadLock_RecursiveWithSupportsRecursion_Succeeds() {
    using var rwls = new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion);
    rwls.EnterReadLock();
    try {
      Assert.DoesNotThrow(() => rwls.EnterReadLock());
      rwls.ExitReadLock();
    } finally {
      rwls.ExitReadLock();
    }
  }

  #endregion

  #region Write Lock

  [Test]
  [Category("HappyPath")]
  public void ReaderWriterLockSlim_EnterWriteLock_SetsIsWriteLockHeld() {
    using var rwls = new ReaderWriterLockSlim();
    rwls.EnterWriteLock();
    try {
      Assert.That(rwls.IsWriteLockHeld, Is.True);
    } finally {
      rwls.ExitWriteLock();
    }
  }

  [Test]
  [Category("HappyPath")]
  public void ReaderWriterLockSlim_ExitWriteLock_ClearsIsWriteLockHeld() {
    using var rwls = new ReaderWriterLockSlim();
    rwls.EnterWriteLock();
    rwls.ExitWriteLock();
    Assert.That(rwls.IsWriteLockHeld, Is.False);
  }

  [Test]
  [Category("HappyPath")]
  public void ReaderWriterLockSlim_TryEnterWriteLock_ReturnsTrue_WhenAvailable() {
    using var rwls = new ReaderWriterLockSlim();
    var result = rwls.TryEnterWriteLock(1000);
    try {
      Assert.That(result, Is.True);
      Assert.That(rwls.IsWriteLockHeld, Is.True);
    } finally {
      if (result)
        rwls.ExitWriteLock();
    }
  }

  [Test]
  [Category("HappyPath")]
  public void ReaderWriterLockSlim_TryEnterWriteLock_WithTimeSpan_ReturnsTrue() {
    using var rwls = new ReaderWriterLockSlim();
    var result = rwls.TryEnterWriteLock(TimeSpan.FromSeconds(1));
    try {
      Assert.That(result, Is.True);
    } finally {
      if (result)
        rwls.ExitWriteLock();
    }
  }

  [Test]
  [Category("Exception")]
  public void ReaderWriterLockSlim_EnterWriteLock_RecursiveWithNoRecursion_Throws() {
    using var rwls = new ReaderWriterLockSlim(LockRecursionPolicy.NoRecursion);
    rwls.EnterWriteLock();
    try {
      Assert.Throws<LockRecursionException>(() => rwls.EnterWriteLock());
    } finally {
      rwls.ExitWriteLock();
    }
  }

  [Test]
  [Category("HappyPath")]
  public void ReaderWriterLockSlim_EnterWriteLock_RecursiveWithSupportsRecursion_Succeeds() {
    using var rwls = new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion);
    rwls.EnterWriteLock();
    try {
      Assert.DoesNotThrow(() => rwls.EnterWriteLock());
      rwls.ExitWriteLock();
    } finally {
      rwls.ExitWriteLock();
    }
  }

  #endregion

  #region Upgradeable Read Lock

  [Test]
  [Category("HappyPath")]
  public void ReaderWriterLockSlim_EnterUpgradeableReadLock_SetsIsUpgradeableReadLockHeld() {
    using var rwls = new ReaderWriterLockSlim();
    rwls.EnterUpgradeableReadLock();
    try {
      Assert.That(rwls.IsUpgradeableReadLockHeld, Is.True);
    } finally {
      rwls.ExitUpgradeableReadLock();
    }
  }

  [Test]
  [Category("HappyPath")]
  public void ReaderWriterLockSlim_ExitUpgradeableReadLock_ClearsIsUpgradeableReadLockHeld() {
    using var rwls = new ReaderWriterLockSlim();
    rwls.EnterUpgradeableReadLock();
    rwls.ExitUpgradeableReadLock();
    Assert.That(rwls.IsUpgradeableReadLockHeld, Is.False);
  }

  [Test]
  [Category("HappyPath")]
  public void ReaderWriterLockSlim_TryEnterUpgradeableReadLock_ReturnsTrue_WhenAvailable() {
    using var rwls = new ReaderWriterLockSlim();
    var result = rwls.TryEnterUpgradeableReadLock(1000);
    try {
      Assert.That(result, Is.True);
      Assert.That(rwls.IsUpgradeableReadLockHeld, Is.True);
    } finally {
      if (result)
        rwls.ExitUpgradeableReadLock();
    }
  }

  [Test]
  [Category("HappyPath")]
  public void ReaderWriterLockSlim_TryEnterUpgradeableReadLock_WithTimeSpan_ReturnsTrue() {
    using var rwls = new ReaderWriterLockSlim();
    var result = rwls.TryEnterUpgradeableReadLock(TimeSpan.FromSeconds(1));
    try {
      Assert.That(result, Is.True);
    } finally {
      if (result)
        rwls.ExitUpgradeableReadLock();
    }
  }

  [Test]
  [Category("Exception")]
  public void ReaderWriterLockSlim_EnterUpgradeableReadLock_RecursiveWithNoRecursion_Throws() {
    using var rwls = new ReaderWriterLockSlim(LockRecursionPolicy.NoRecursion);
    rwls.EnterUpgradeableReadLock();
    try {
      Assert.Throws<LockRecursionException>(() => rwls.EnterUpgradeableReadLock());
    } finally {
      rwls.ExitUpgradeableReadLock();
    }
  }

  [Test]
  [Category("HappyPath")]
  public void ReaderWriterLockSlim_EnterUpgradeableReadLock_RecursiveWithSupportsRecursion_Succeeds() {
    using var rwls = new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion);
    rwls.EnterUpgradeableReadLock();
    try {
      Assert.DoesNotThrow(() => rwls.EnterUpgradeableReadLock());
      rwls.ExitUpgradeableReadLock();
    } finally {
      rwls.ExitUpgradeableReadLock();
    }
  }

  #endregion

  #region Upgrading

  [Category("HappyPath")]
  [TestCase(LockRecursionPolicy.NoRecursion)]
  [TestCase(LockRecursionPolicy.SupportsRecursion)]
  public void ReaderWriterLockSlim_UpgradeableReadLock_CanBeUpgradedAndDowngraded(LockRecursionPolicy policy) {
    using var rwls = new ReaderWriterLockSlim(policy);
    rwls.EnterUpgradeableReadLock();

    // with a time-out, so that a lock waiting for its own thread fails instead of hanging the run
    Assert.That(rwls.TryEnterWriteLock(1000), Is.True);
    Assert.That(rwls.IsWriteLockHeld, Is.True);
    Assert.That(rwls.IsUpgradeableReadLockHeld, Is.True);
    Assert.That(_OnOtherThread(() => rwls.TryEnterReadLock(0)), Is.False);

    rwls.ExitWriteLock();
    Assert.That(rwls.IsWriteLockHeld, Is.False);
    Assert.That(rwls.IsUpgradeableReadLockHeld, Is.True);
    Assert.That(_OnOtherThread(() => _TryRead(rwls)), Is.True);
    Assert.That(_OnOtherThread(() => rwls.TryEnterUpgradeableReadLock(0)), Is.False);

    rwls.ExitUpgradeableReadLock();
    Assert.That(_OnOtherThread(() => _TryWrite(rwls)), Is.True);
  }

  [Test]
  [Category("EdgeCase")]
  public void ReaderWriterLockSlim_Upgrade_WithReadLockHeldByTheSameThread_Succeeds() {
    using var rwls = new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion);
    rwls.EnterUpgradeableReadLock();
    rwls.EnterReadLock();
    Assert.That(rwls.TryEnterWriteLock(1000), Is.True);
    rwls.ExitWriteLock();
    rwls.ExitReadLock();
    rwls.ExitUpgradeableReadLock();
    Assert.That(_OnOtherThread(() => _TryWrite(rwls)), Is.True);
  }

  [Test]
  [Category("Integration")]
  public void ReaderWriterLockSlim_Upgrade_WaitsForTheOtherReaders() {
    using var rwls = new ReaderWriterLockSlim();
    using var entered = new ManualResetEvent(false);
    using var leave = new ManualResetEvent(false);
    var reader = _Start(() => {
      rwls.EnterReadLock();
      entered.Set();
      leave.WaitOne();
      rwls.ExitReadLock();
    });
    entered.WaitOne();

    rwls.EnterUpgradeableReadLock();
    Assert.That(rwls.TryEnterWriteLock(50), Is.False);
    Assert.That(rwls.IsUpgradeableReadLockHeld, Is.True);
    leave.Set();
    Assert.That(rwls.TryEnterWriteLock(10000), Is.True);
    rwls.ExitWriteLock();
    rwls.ExitUpgradeableReadLock();
    Assert.That(reader.Join(10000), Is.True);
  }

  #endregion

  #region Independent locks

  [Test]
  [Category("HappyPath")]
  public void ReaderWriterLockSlim_TwoLocksOnOneThread_DoNotDisturbEachOther() {
    using var first = new ReaderWriterLockSlim();
    using var second = new ReaderWriterLockSlim();
    first.EnterReadLock();
    Assert.That(second.IsReadLockHeld, Is.False);
    Assert.That(second.RecursiveReadCount, Is.EqualTo(0));
    Assert.DoesNotThrow(() => second.EnterReadLock());
    second.ExitReadLock();
    Assert.That(first.RecursiveReadCount, Is.EqualTo(1));
    first.ExitReadLock();

    first.EnterWriteLock();
    Assert.DoesNotThrow(() => second.EnterWriteLock());
    second.ExitWriteLock();
    first.ExitWriteLock();

    first.EnterUpgradeableReadLock();
    Assert.That(second.IsUpgradeableReadLockHeld, Is.False);
    Assert.DoesNotThrow(() => second.EnterUpgradeableReadLock());
    second.ExitUpgradeableReadLock();
    first.ExitUpgradeableReadLock();
  }

  #endregion

  #region Forbidden orders

  private static void _Enter(ReaderWriterLockSlim rwls, char mode) {
    switch (mode) {
      case 'R':
        rwls.EnterReadLock();
        break;
      case 'U':
        rwls.EnterUpgradeableReadLock();
        break;
      default:
        rwls.EnterWriteLock();
        break;
    }
  }

  private static void _Exit(ReaderWriterLockSlim rwls, char mode) {
    switch (mode) {
      case 'R':
        rwls.ExitReadLock();
        break;
      case 'U':
        rwls.ExitUpgradeableReadLock();
        break;
      default:
        rwls.ExitWriteLock();
        break;
    }
  }

  [Category("Exception")]
  [TestCase(LockRecursionPolicy.NoRecursion, 'R', 'W')]
  [TestCase(LockRecursionPolicy.NoRecursion, 'R', 'U')]
  [TestCase(LockRecursionPolicy.NoRecursion, 'W', 'R')]
  [TestCase(LockRecursionPolicy.NoRecursion, 'W', 'U')]
  [TestCase(LockRecursionPolicy.SupportsRecursion, 'R', 'W')]
  [TestCase(LockRecursionPolicy.SupportsRecursion, 'R', 'U')]
  public void ReaderWriterLockSlim_ForbiddenOrder_ThrowsAndKeepsTheFirstLock(LockRecursionPolicy policy, char first, char second) {
    using var rwls = new ReaderWriterLockSlim(policy);
    Exception thrown = null;

    // on a thread of its own, so that a lock waiting for its own thread fails instead of hanging the run
    var thread = _Start(() => {
      _Enter(rwls, first);
      try {
        _Enter(rwls, second);
      } catch (Exception e) {
        thrown = e;
      }

      _Exit(rwls, first);
    });

    Assert.That(thread.Join(10000), Is.True);
    Assert.That(thrown, Is.InstanceOf<LockRecursionException>());
    Assert.That(_TryWrite(rwls), Is.True);
  }

  [Category("Exception")]
  [TestCase(LockRecursionPolicy.NoRecursion, 'R')]
  [TestCase(LockRecursionPolicy.NoRecursion, 'U')]
  [TestCase(LockRecursionPolicy.NoRecursion, 'W')]
  [TestCase(LockRecursionPolicy.SupportsRecursion, 'R')]
  [TestCase(LockRecursionPolicy.SupportsRecursion, 'U')]
  [TestCase(LockRecursionPolicy.SupportsRecursion, 'W')]
  public void ReaderWriterLockSlim_ExitWithoutEnter_ThrowsSynchronizationLockException(LockRecursionPolicy policy, char mode) {
    using var rwls = new ReaderWriterLockSlim(policy);
    Assert.Throws<SynchronizationLockException>(() => _Exit(rwls, mode));
    Assert.That(_TryWrite(rwls), Is.True);
  }

  [Test]
  [Category("Exception")]
  public void ReaderWriterLockSlim_TimeoutOutOfRange_Throws() {
    using var rwls = new ReaderWriterLockSlim();
    var tooLong = TimeSpan.FromMilliseconds((double)int.MaxValue + 1);
    Assert.Throws<ArgumentOutOfRangeException>(() => rwls.TryEnterReadLock(-2));
    Assert.Throws<ArgumentOutOfRangeException>(() => rwls.TryEnterWriteLock(-2));
    Assert.Throws<ArgumentOutOfRangeException>(() => rwls.TryEnterUpgradeableReadLock(-2));
    Assert.Throws<ArgumentOutOfRangeException>(() => rwls.TryEnterReadLock(tooLong));
    Assert.Throws<ArgumentOutOfRangeException>(() => rwls.TryEnterWriteLock(tooLong));
    Assert.Throws<ArgumentOutOfRangeException>(() => rwls.TryEnterUpgradeableReadLock(tooLong));
  }

  [Test]
  [Category("Exception")]
  public void ReaderWriterLockSlim_Dispose_WhileHeld_Throws() {
    using var rwls = new ReaderWriterLockSlim();
    rwls.EnterReadLock();
    Assert.Throws<SynchronizationLockException>(() => rwls.Dispose());
    rwls.ExitReadLock();
  }

  [Test]
  [Category("Exception")]
  public void ReaderWriterLockSlim_Enter_AfterDispose_Throws() {
    var rwls = new ReaderWriterLockSlim();
    rwls.Dispose();
    Assert.Throws<ObjectDisposedException>(() => rwls.EnterReadLock());
    Assert.Throws<ObjectDisposedException>(() => rwls.EnterWriteLock());
    Assert.Throws<ObjectDisposedException>(() => rwls.EnterUpgradeableReadLock());
  }

  #endregion

  #region Recursive Counts

  [Test]
  [Category("HappyPath")]
  public void ReaderWriterLockSlim_RecursiveReadCount_TracksReadLockAcquisitions() {
    using var rwls = new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion);
    Assert.That(rwls.RecursiveReadCount, Is.EqualTo(0));
    rwls.EnterReadLock();
    Assert.That(rwls.RecursiveReadCount, Is.EqualTo(1));
    rwls.EnterReadLock();
    Assert.That(rwls.RecursiveReadCount, Is.EqualTo(2));
    rwls.ExitReadLock();
    Assert.That(rwls.RecursiveReadCount, Is.EqualTo(1));
    rwls.ExitReadLock();
    Assert.That(rwls.RecursiveReadCount, Is.EqualTo(0));
  }

  [Test]
  [Category("HappyPath")]
  public void ReaderWriterLockSlim_RecursiveWriteCount_TracksWriteLockAcquisitions() {
    using var rwls = new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion);
    Assert.That(rwls.RecursiveWriteCount, Is.EqualTo(0));
    rwls.EnterWriteLock();
    Assert.That(rwls.RecursiveWriteCount, Is.EqualTo(1));
    rwls.EnterWriteLock();
    Assert.That(rwls.RecursiveWriteCount, Is.EqualTo(2));
    rwls.ExitWriteLock();
    Assert.That(rwls.RecursiveWriteCount, Is.EqualTo(1));
    rwls.ExitWriteLock();
    Assert.That(rwls.RecursiveWriteCount, Is.EqualTo(0));
  }

  [Test]
  [Category("HappyPath")]
  public void ReaderWriterLockSlim_RecursiveUpgradeCount_TracksUpgradeableLockAcquisitions() {
    using var rwls = new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion);
    Assert.That(rwls.RecursiveUpgradeCount, Is.EqualTo(0));
    rwls.EnterUpgradeableReadLock();
    Assert.That(rwls.RecursiveUpgradeCount, Is.EqualTo(1));
    rwls.EnterUpgradeableReadLock();
    Assert.That(rwls.RecursiveUpgradeCount, Is.EqualTo(2));
    rwls.ExitUpgradeableReadLock();
    Assert.That(rwls.RecursiveUpgradeCount, Is.EqualTo(1));
    rwls.ExitUpgradeableReadLock();
    Assert.That(rwls.RecursiveUpgradeCount, Is.EqualTo(0));
  }

  #endregion

  #region Dispose

  [Test]
  [Category("HappyPath")]
  public void ReaderWriterLockSlim_Dispose_CanBeCalledMultipleTimes() {
    var rwls = new ReaderWriterLockSlim();
    rwls.Dispose();
    try {
      rwls.Dispose();
    } catch (ObjectDisposedException) {
      Assert.Ignore("Native .NET Framework 3.5 ReaderWriterLockSlim.Dispose throws on second call - known BCL quirk");
    }
    Assert.Pass();
  }

  #endregion

  #region Thread Safety

  private static Thread _Start(ThreadStart action) {
    var result = new Thread(action) { IsBackground = true };
    result.Start();
    return result;
  }

  private static bool _OnOtherThread(Func<bool> action) {
    var result = false;
    Assert.That(_Start(() => result = action()).Join(10000), Is.True);
    return result;
  }

  private static bool _TryRead(ReaderWriterLockSlim rwls) {
    if (!rwls.TryEnterReadLock(0))
      return false;

    rwls.ExitReadLock();
    return true;
  }

  private static bool _TryWrite(ReaderWriterLockSlim rwls) {
    if (!rwls.TryEnterWriteLock(0))
      return false;

    rwls.ExitWriteLock();
    return true;
  }

  private static void _WaitUntil(Func<bool> condition) {
    for (var i = 0; i < 1000 && !condition(); ++i)
      Thread.Sleep(10);

    Assert.That(condition(), Is.True);
  }

  [Test]
  [Category("Integration")]
  public void ReaderWriterLockSlim_CurrentReadCount_CountsTheReadersOfAllThreads() {
    using var rwls = new ReaderWriterLockSlim();
    using var leave = new ManualResetEvent(false);
    var threads = new Thread[3];
    for (var i = 0; i < threads.Length; ++i)
      threads[i] = _Start(() => {
        rwls.EnterReadLock();
        leave.WaitOne();
        rwls.ExitReadLock();
      });

    _WaitUntil(() => rwls.CurrentReadCount == threads.Length);
    Assert.That(rwls.IsReadLockHeld, Is.False);
    rwls.EnterUpgradeableReadLock();
    Assert.That(rwls.CurrentReadCount, Is.EqualTo(threads.Length));
    rwls.ExitUpgradeableReadLock();

    leave.Set();
    foreach (var thread in threads)
      Assert.That(thread.Join(10000), Is.True);

    Assert.That(rwls.CurrentReadCount, Is.EqualTo(0));
  }

  [Test]
  [Category("Integration")]
  public void ReaderWriterLockSlim_WaitingWriter_HoldsBackNewReaders() {
    using var rwls = new ReaderWriterLockSlim();
    rwls.EnterReadLock();
    var written = false;
    var writer = _Start(() => {
      rwls.EnterWriteLock();
      written = true;
      rwls.ExitWriteLock();
    });
    _WaitUntil(() => rwls.WaitingWriteCount == 1);
    Assert.That(rwls.WaitingReadCount, Is.EqualTo(0));
    Assert.That(rwls.WaitingUpgradeCount, Is.EqualTo(0));
    Assert.That(_OnOtherThread(() => _TryRead(rwls)), Is.False);
    Assert.That(written, Is.False);

    rwls.ExitReadLock();
    Assert.That(writer.Join(10000), Is.True);
    Assert.That(written, Is.True);
    Assert.That(rwls.WaitingWriteCount, Is.EqualTo(0));
  }

  [Category("Integration")]
  [TestCase(LockRecursionPolicy.NoRecursion)]
  [TestCase(LockRecursionPolicy.SupportsRecursion)]
  public void ReaderWriterLockSlim_ReadersWritersAndUpgraders_LoseNoUpdate(LockRecursionPolicy policy) {
    const int THREADS = 6;
    const int ROUNDS = 600;
    using var rwls = new ReaderWriterLockSlim(policy);
    var first = 0;
    var second = 0;
    var torn = 0;
    var threads = new Thread[THREADS];
    for (var i = 0; i < THREADS; ++i) {
      var kind = i % 3;
      threads[i] = _Start(() => {
        for (var round = 0; round < ROUNDS; ++round)
          switch (kind) {
            case 0:
              rwls.EnterReadLock();
              if (first != second)
                Interlocked.Increment(ref torn);

              rwls.ExitReadLock();
              break;
            case 1:
              rwls.EnterWriteLock();
              ++first;
              ++second;
              rwls.ExitWriteLock();
              break;
            default:
              rwls.EnterUpgradeableReadLock();
              var seen = first;
              rwls.EnterWriteLock();
              first = seen + 1;
              ++second;
              rwls.ExitWriteLock();
              rwls.ExitUpgradeableReadLock();
              break;
          }
      });
    }

    foreach (var thread in threads)
      Assert.That(thread.Join(60000), Is.True);

    Assert.That(torn, Is.EqualTo(0));
    Assert.That(first, Is.EqualTo(THREADS / 3 * 2 * ROUNDS));
    Assert.That(second, Is.EqualTo(first));
  }

  [Test]
  [Category("Integration")]
  public void ReaderWriterLockSlim_MultipleReaders_CanAcquireConcurrently() {
    using var rwls = new ReaderWriterLockSlim();
    var readersActive = 0;
    var maxConcurrentReaders = 0;
    var threads = new Thread[5];

    for (var i = 0; i < 5; ++i) {
      threads[i] = new Thread(() => {
        rwls.EnterReadLock();
        try {
          var count = Interlocked.Increment(ref readersActive);
          lock (rwls) {
            if (count > maxConcurrentReaders)
              maxConcurrentReaders = count;
          }
          Thread.Sleep(50);
        } finally {
          Interlocked.Decrement(ref readersActive);
          rwls.ExitReadLock();
        }
      });
    }

    foreach (var thread in threads)
      thread.Start();
    foreach (var thread in threads)
      thread.Join();

    Assert.That(maxConcurrentReaders, Is.GreaterThan(1));
  }

  [Test]
  [Category("Integration")]
  public void ReaderWriterLockSlim_WriterExcludesReaders() {
    using var rwls = new ReaderWriterLockSlim();
    var writerHeld = false;
    var readerEnteredDuringWrite = false;

    var writerThread = new Thread(() => {
      rwls.EnterWriteLock();
      try {
        writerHeld = true;
        Thread.Sleep(100);
      } finally {
        writerHeld = false;
        rwls.ExitWriteLock();
      }
    });

    var readerThread = new Thread(() => {
      Thread.Sleep(20);
      rwls.EnterReadLock();
      try {
        if (writerHeld)
          readerEnteredDuringWrite = true;
      } finally {
        rwls.ExitReadLock();
      }
    });

    writerThread.Start();
    readerThread.Start();
    writerThread.Join();
    readerThread.Join();

    Assert.That(readerEnteredDuringWrite, Is.False);
  }

  #endregion

}
