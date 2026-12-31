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
using System.Runtime.CompilerServices;
using MethodImplOptions = Utilities.MethodImplOptions;

namespace System.Threading;

partial class ReaderWriterLockSlim {

  private enum EnterSpinLockReason {
    EnterAnyRead = 0,
    ExitAnyRead = 1,
    EnterWrite = 2,
    UpgradeToWrite = 3,
    EnterRecursiveWrite = 4,
    ExitAnyWrite = 5,

    OperationMask = 0x7,

    Wait = 0x8
  }

  private struct InnerSpinLock {
    private int _isLocked;

    /// <summary>
    /// Used to deprioritize threads attempting to enter the lock when they would not make progress after doing so.
    /// <see cref="_EnterSpin(EnterSpinLockReason)"/> avoids acquiring the lock as long as the operation for which it
    /// was called is deprioritized.
    ///
    /// Layout:
    /// - Low 16 bits: Number of threads that have deprioritized an enter-any-write operation
    /// - High 16 bits: Number of threads that have deprioritized an enter-any-read operation
    /// </summary>
    private int _enterDeprioritizationState;

    // Layout-specific constants for _enterDeprioritizationState
    private const int _DEPRIORITIZE_ENTER_ANY_READ_INCREMENT = 1 << 16;
    private const int _DEPRIORITIZE_ENTER_ANY_WRITE_INCREMENT = 1;

    // The variables controlling spinning behavior of this spin lock
    private const int _LOCK_SPIN_CYCLES = 20;
    private const int _LOCK_SLEEP0_SPIN_THRESHOLD = 10;
    private const int _REPRIORITIZE_LOCK_SPIN_THRESHOLD = _LOCK_SLEEP0_SPIN_THRESHOLD + 60;

    private static int _GetEnterDeprioritizationStateChange(EnterSpinLockReason reason) {
      var operation = reason & EnterSpinLockReason.OperationMask;
      switch (operation) {
        case EnterSpinLockReason.EnterAnyRead:
          return 0;

        case EnterSpinLockReason.ExitAnyRead:
          // A read lock is held until this thread is able to exit it, so deprioritize enter-write threads as they
          // will not be able to make progress
          return _DEPRIORITIZE_ENTER_ANY_WRITE_INCREMENT;

        case EnterSpinLockReason.EnterWrite:
          // Writers are typically much less frequent and much less in number than readers. Waiting writers take
          // precedence over new read attempts in order to let current readers release their lock and allow a
          // writer to obtain the lock. Before a writer can register as a waiter though, the presence of just
          // relatively few enter-read spins can easily starve the enter-write from even entering this lock,
          // delaying its spin loop for an unreasonable duration.
          //
          // Deprioritize enter-read to preference enter-write. This makes it easier for enter-write threads to
          // starve enter-read threads. However, writers can already by design starve readers. A waiting writer
          // blocks enter-read threads and a new enter-write that needs to wait will be given precedence over
          // previously waiting enter-read threads. So this is not a new problem, and the RW lock is designed for
          // scenarios where writers are rare compared to readers.
          return _DEPRIORITIZE_ENTER_ANY_READ_INCREMENT;

        default:
          Debug.Assert(
            operation == EnterSpinLockReason.UpgradeToWrite ||
            operation == EnterSpinLockReason.EnterRecursiveWrite ||
            operation == EnterSpinLockReason.ExitAnyWrite);

          // UpgradeToWrite:
          // - A read lock is held and an exit-read is not nearby, so deprioritize enter-write threads as they
          //   will not be able to make progress. This thread also intends to enter a write lock, so deprioritize
          //   enter -read threads as well, see case EnterSpinLockReason.EnterWrite for the rationale.
          // EnterRecursiveWrite, ExitAnyWrite:
          // - In both cases, a write lock is held until this thread is able to exit it, so deprioritize
          //   enter -read and enter-write threads as they will not be able to make progress
          return _DEPRIORITIZE_ENTER_ANY_READ_INCREMENT + _DEPRIORITIZE_ENTER_ANY_WRITE_INCREMENT;
      }
    }

    private ushort _EnterForEnterAnyReadDeprioritizedCount {
      get {
        Debug.Assert(_DEPRIORITIZE_ENTER_ANY_READ_INCREMENT == (1 << 16));
        return (ushort)((uint)this._enterDeprioritizationState >> 16);
      }
    }

    private ushort _EnterForEnterAnyWriteDeprioritizedCount {
      get {
        Debug.Assert(_DEPRIORITIZE_ENTER_ANY_WRITE_INCREMENT == 1);
        return (ushort)this._enterDeprioritizationState;
      }
    }

    private bool _IsEnterDeprioritized(EnterSpinLockReason reason) {
      Debug.Assert((reason & EnterSpinLockReason.Wait) != 0 || reason == (reason & EnterSpinLockReason.OperationMask));
      Debug.Assert(
        (reason & EnterSpinLockReason.Wait) == 0 ||
        (reason & EnterSpinLockReason.OperationMask) == EnterSpinLockReason.EnterAnyRead ||
        (reason & EnterSpinLockReason.OperationMask) == EnterSpinLockReason.EnterWrite ||
        (reason & EnterSpinLockReason.OperationMask) == EnterSpinLockReason.UpgradeToWrite);

      switch (reason) {
        default:
          Debug.Assert(
            (reason & EnterSpinLockReason.Wait) != 0 ||
            reason == EnterSpinLockReason.ExitAnyRead ||
            reason == EnterSpinLockReason.EnterRecursiveWrite ||
            reason == EnterSpinLockReason.ExitAnyWrite);
          return false;

        case EnterSpinLockReason.EnterAnyRead:
          return this._EnterForEnterAnyReadDeprioritizedCount != 0;

        case EnterSpinLockReason.EnterWrite:
          Debug.Assert((_GetEnterDeprioritizationStateChange(reason) & _DEPRIORITIZE_ENTER_ANY_WRITE_INCREMENT) == 0);
          return this._EnterForEnterAnyWriteDeprioritizedCount != 0;

        case EnterSpinLockReason.UpgradeToWrite:
          Debug.Assert((_GetEnterDeprioritizationStateChange(reason) & _DEPRIORITIZE_ENTER_ANY_WRITE_INCREMENT) != 0);
          return this._EnterForEnterAnyWriteDeprioritizedCount > 1;
      }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool TryEnter() {
      return Interlocked.Exchange(ref this._isLocked, 1) == 0;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Enter(EnterSpinLockReason reason) {
      if (!this.TryEnter())
        this._EnterSpin(reason);
    }

    private void _EnterSpin(EnterSpinLockReason reason) {
      var deprioritizationStateChange = _GetEnterDeprioritizationStateChange(reason);
      if (deprioritizationStateChange != 0)
        Interlocked.Add(ref this._enterDeprioritizationState, deprioritizationStateChange);

      for (uint spinIndex = 0; ; ++spinIndex) {
        // - Spin-wait until the Sleep(0) threshold
        // - Beyond the Sleep(0) threshold, alternate between sleeping and spinning. Avoid using only Sleep(0), as
        //   it may be ineffective when there are no other threads waiting to run. Thread.SpinWait() is not used
        //   where there is a single processor since it would be unlikely for a meaningful change in state to occur
        //   during that.
        // - Don't Sleep(1) here, as it can lead to long latencies in the reader/writer lock operations
        if ((spinIndex < _LOCK_SLEEP0_SPIN_THRESHOLD || (spinIndex - _LOCK_SLEEP0_SPIN_THRESHOLD) % 2 != 0) &&
          !_IS_SINGLE_PROCESSOR) {
          Thread.SpinWait(
            _LOCK_SPIN_CYCLES *
            (spinIndex < _LOCK_SLEEP0_SPIN_THRESHOLD ? (int)spinIndex + 1 : _LOCK_SLEEP0_SPIN_THRESHOLD));
        } else
          Thread.Sleep(0);

        if (!this._IsEnterDeprioritized(reason)) {
          if (this._isLocked == 0 && this.TryEnter()) {
            if (deprioritizationStateChange != 0)
              Interlocked.Add(ref this._enterDeprioritizationState, -deprioritizationStateChange);
            return;
          }
          continue;
        }

        // It's possible for an Enter thread to be deprioritized for an extended duration. It's undesirable for a
        // deprioritized thread to keep spin-waiting for the lock when a large number of such threads are involved.
        // After a threshold, ignore the deprioritization and enter this lock to allow this thread to stop spinning
        // and hopefully enter a proper wait state.
        Debug.Assert(
          reason == EnterSpinLockReason.EnterAnyRead ||
          reason == EnterSpinLockReason.EnterWrite ||
          reason == EnterSpinLockReason.UpgradeToWrite);
        if (spinIndex >= _REPRIORITIZE_LOCK_SPIN_THRESHOLD) {
          reason |= EnterSpinLockReason.Wait;
          spinIndex = uint.MaxValue;
        }
      }
    }

    public void Exit() {
      Debug.Assert(this._isLocked != 0, "Exiting spin lock that is not held");
      Volatile.Write(ref this._isLocked, 0);
    }
  }

}

#endif
