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

// From .NET Framework 4.5 on the tasks, their awaiters and the async methods do all of this themselves.
#if !SUPPORTS_TASK_AWAITER

using System;
#if SUPPORTS_ASYNC
using System.Runtime.CompilerServices;
#endif
using System.Threading;
using System.Threading.Tasks;

namespace Utilities;

/// <summary>
/// Cancels tasks together with the exception that led there: <c>await</c> throws that very exception again.
/// </summary>
internal static class TaskCancellation {

#if SUPPORTS_ASYNC

  // The tasks of .NET Framework 4.0 have no room for the exception.
  private static readonly ConditionalWeakTable<Task, OperationCanceledException> _REASONS = new();

  /// <summary>
  /// Cancels the task of a source nobody else completes.
  /// </summary>
  public static bool TryCancel<TResult>(TaskCompletionSource<TResult> source, CancellationToken token, OperationCanceledException? reason) {
    if (reason != null)
      _REASONS.GetValue(source.Task, _ => reason);

    return source.TrySetCanceled(token);
  }

  private static OperationCanceledException? _ReasonOf(Task task) => _REASONS.TryGetValue(task, out var result) ? result : null;

#else

  /// <summary>
  /// Cancels the task of a source nobody else completes.
  /// </summary>
  public static bool TryCancel<TResult>(TaskCompletionSource<TResult> source, CancellationToken token, OperationCanceledException? reason)
    => source.TrySetCanceled(token, reason);

  private static OperationCanceledException? _ReasonOf(Task task) => task.CancellationReason;

#endif

  /// <summary>
  /// Cancels the task of a source nobody else completes for the same reason and with the same token as another one.
  /// </summary>
  public static bool TryCancelLike<TResult>(TaskCompletionSource<TResult> source, Task canceled)
    => TryCancel(source, new TaskCanceledException(canceled).CancellationToken, _ReasonOf(canceled));

  /// <summary>
  /// Gets what <c>await</c> throws for a canceled task.
  /// </summary>
  public static OperationCanceledException GetException(Task canceled) => _ReasonOf(canceled) ?? new TaskCanceledException(canceled);

}

#endif
