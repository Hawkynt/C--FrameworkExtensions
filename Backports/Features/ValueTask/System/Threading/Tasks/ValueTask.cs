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

#if !SUPPORTS_VALUE_TASK && !OFFICIAL_VALUETASK

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks.Sources;
using Utilities;

namespace System.Threading.Tasks;

/// <summary>
/// Provides an awaitable result of an asynchronous operation.
/// </summary>
/// <remarks>
/// Backed by nothing (completed), a <see cref="Task"/>, or an <see cref="IValueTaskSource"/> and its token;
/// the last is what async iterators and other allocation-free sources hand out.
/// </remarks>
[StructLayout(LayoutKind.Auto)]
[AsyncMethodBuilder(typeof(AsyncValueTaskMethodBuilder))]
public readonly struct ValueTask : IEquatable<ValueTask> {
  private static readonly Task _completedTask = _CreateCompletedTask();

  private static Task _CreateCompletedTask() {
    var tcs = new TaskCompletionSource<object?>();
    tcs.SetResult(null);
    return tcs.Task;
  }

  private readonly object? _obj;
  private readonly short _token;

  /// <summary>
  /// Initializes a new instance of the <see cref="ValueTask"/> structure using the supplied task that represents the operation.
  /// </summary>
  /// <param name="task">The task that represents the operation.</param>
  public ValueTask(Task task) {
    this._obj = task ?? throw new ArgumentNullException(nameof(task));
    this._token = 0;
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="ValueTask"/> structure with an <see cref="IValueTaskSource"/> object that represents the operation.
  /// </summary>
  /// <param name="source">The source.</param>
  /// <param name="token">An opaque value that is passed through to the <see cref="IValueTaskSource"/>.</param>
  public ValueTask(IValueTaskSource source, short token) {
    this._obj = source ?? throw new ArgumentNullException(nameof(source));
    this._token = token;
  }

  private ValueTaskSourceStatus _SourceStatus => ((IValueTaskSource)this._obj!).GetStatus(this._token);

  /// <summary>
  /// Gets a value that indicates whether the operation has completed.
  /// </summary>
  public bool IsCompleted => this._obj switch {
    null => true,
    Task task => task.IsCompleted,
    _ => this._SourceStatus != ValueTaskSourceStatus.Pending
  };

  /// <summary>
  /// Gets a value that indicates whether the operation completed successfully.
  /// </summary>
  public bool IsCompletedSuccessfully => this._obj switch {
    null => true,
    Task task => task.Status == TaskStatus.RanToCompletion,
    _ => this._SourceStatus == ValueTaskSourceStatus.Succeeded
  };

  /// <summary>
  /// Gets a value that indicates whether the operation completed with an exception.
  /// </summary>
  public bool IsFaulted => this._obj switch {
    null => false,
    Task task => task.IsFaulted,
    _ => this._SourceStatus == ValueTaskSourceStatus.Faulted
  };

  /// <summary>
  /// Gets a value that indicates whether the operation was canceled.
  /// </summary>
  public bool IsCanceled => this._obj switch {
    null => false,
    Task task => task.IsCanceled,
    _ => this._SourceStatus == ValueTaskSourceStatus.Canceled
  };

  /// <summary>
  /// Retrieves a <see cref="Task"/> object that represents this <see cref="ValueTask"/>.
  /// </summary>
  /// <returns>The <see cref="Task"/> object that is wrapped in this <see cref="ValueTask"/> if one exists, or a new <see cref="Task"/> object that represents the result.</returns>
  /// <remarks>A <see cref="ValueTask"/> backed by a source may be turned into a task, like awaited, only once.</remarks>
  public Task AsTask() => this._obj switch {
    null => _completedTask,
    Task task => task,
    _ => _SourceToTask((IValueTaskSource)this._obj, this._token)
  };

  /// <summary>
  /// Gets a <see cref="ValueTask"/> that may be used at any point in the future.
  /// </summary>
  /// <returns>This instance if it is not backed by a source, otherwise one backed by a task.</returns>
  public ValueTask Preserve() => this._obj is IValueTaskSource ? new(this.AsTask()) : this;

  /// <summary>
  /// Creates an awaiter used to await this <see cref="ValueTask"/>.
  /// </summary>
  /// <returns>The awaiter instance.</returns>
  public ValueTaskAwaiter GetAwaiter() => new(this);

  /// <summary>
  /// Configures an awaiter used to await this <see cref="ValueTask"/>.
  /// </summary>
  /// <param name="continueOnCapturedContext">true to attempt to marshal the continuation back to the original context captured; otherwise, false.</param>
  /// <returns>The configured awaiter.</returns>
  public ConfiguredValueTaskAwaitable ConfigureAwait(bool continueOnCapturedContext) => new(this, continueOnCapturedContext);

  internal bool _IsTaskBacked => this._obj is Task;

  /// <summary>Ends the await: rethrows the operation's exception, if any.</summary>
  internal void _GetResult() {
    switch (this._obj) {
      case null:
        return;
      case Task task:
        task.GetAwaiter().GetResult();
        return;
      default:
        ((IValueTaskSource)this._obj).GetResult(this._token);
        return;
    }
  }

  /// <summary>Schedules <paramref name="continuation"/> for when the operation completes.</summary>
  internal void _OnCompleted(Action continuation, bool continueOnCapturedContext, bool flowExecutionContext) {
    ArgumentNullException.ThrowIfNull(continuation);
    switch (this._obj) {
      case IValueTaskSource source:
        source.OnCompleted(ValueTaskSourceContinuation.Invoke, continuation, this._token, ValueTaskSourceContinuation.Flags(continueOnCapturedContext, flowExecutionContext));
        return;
      default:
        this.AsTask().ContinueWith(_ => continuation(), continueOnCapturedContext ? TaskScheduler.Current : TaskScheduler.Default);
        return;
    }
  }

  private static Task _SourceToTask(IValueTaskSource source, short token) {
    var completion = new TaskCompletionSource<object?>();
    if (source.GetStatus(token) == ValueTaskSourceStatus.Pending)
      source.OnCompleted(static state => ((SourceCompletion)state!).Complete(), new SourceCompletion(source, token, completion), token, ValueTaskSourceOnCompletedFlags.None);
    else
      new SourceCompletion(source, token, completion).Complete();

    return completion.Task;
  }

  private sealed class SourceCompletion(IValueTaskSource source, short token, TaskCompletionSource<object?> completion) {
    public void Complete() {
      try {
        source.GetResult(token);
        completion.TrySetResult(null);
      } catch (OperationCanceledException e) {
        TaskCancellation.TryCancel(completion, e.CancellationToken, e);
      } catch (Exception e) {
        completion.TrySetException(e);
      }
    }
  }

  /// <inheritdoc />
  public override bool Equals(object? obj) => obj is ValueTask other && this.Equals(other);

  /// <inheritdoc />
  public bool Equals(ValueTask other) => this._obj == other._obj && this._token == other._token;

  /// <inheritdoc />
  public override int GetHashCode() => this._obj?.GetHashCode() ?? 0;

  /// <summary>Determines whether two <see cref="ValueTask"/> values are equal.</summary>
  public static bool operator ==(ValueTask left, ValueTask right) => left.Equals(right);

  /// <summary>Determines whether two <see cref="ValueTask"/> values are not equal.</summary>
  public static bool operator !=(ValueTask left, ValueTask right) => !left.Equals(right);
}

/// <summary>
/// Provides a value type that wraps a <see cref="Task{TResult}"/>, an <see cref="IValueTaskSource{TResult}"/> or a <typeparamref name="TResult"/>,
/// only one of which is used.
/// </summary>
/// <typeparam name="TResult">The type of the result.</typeparam>
[StructLayout(LayoutKind.Auto)]
[AsyncMethodBuilder(typeof(AsyncValueTaskMethodBuilder<>))]
public readonly struct ValueTask<TResult> : IEquatable<ValueTask<TResult>> {
  private readonly object? _obj;
  private readonly TResult? _result;
  private readonly short _token;

  /// <summary>
  /// Initializes a new instance of the <see cref="ValueTask{TResult}"/> structure using the supplied result of a successful operation.
  /// </summary>
  /// <param name="result">The result.</param>
  public ValueTask(TResult result) {
    this._result = result;
    this._obj = null;
    this._token = 0;
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="ValueTask{TResult}"/> structure using the supplied task that represents the operation.
  /// </summary>
  /// <param name="task">The task that represents the operation.</param>
  public ValueTask(Task<TResult> task) {
    this._obj = task ?? throw new ArgumentNullException(nameof(task));
    this._result = default;
    this._token = 0;
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="ValueTask{TResult}"/> structure with an <see cref="IValueTaskSource{TResult}"/> object that represents the operation.
  /// </summary>
  /// <param name="source">The source.</param>
  /// <param name="token">An opaque value that is passed through to the <see cref="IValueTaskSource{TResult}"/>.</param>
  public ValueTask(IValueTaskSource<TResult> source, short token) {
    this._obj = source ?? throw new ArgumentNullException(nameof(source));
    this._result = default;
    this._token = token;
  }

  private ValueTaskSourceStatus _SourceStatus => ((IValueTaskSource<TResult>)this._obj!).GetStatus(this._token);

  /// <summary>
  /// Gets the result of the operation.
  /// </summary>
  public TResult Result => this._obj switch {
    null => this._result!,
    Task<TResult> task => task.Result,
    _ => ((IValueTaskSource<TResult>)this._obj).GetResult(this._token)
  };

  /// <summary>
  /// Gets a value that indicates whether the operation has completed.
  /// </summary>
  public bool IsCompleted => this._obj switch {
    null => true,
    Task<TResult> task => task.IsCompleted,
    _ => this._SourceStatus != ValueTaskSourceStatus.Pending
  };

  /// <summary>
  /// Gets a value that indicates whether the operation completed successfully.
  /// </summary>
  public bool IsCompletedSuccessfully => this._obj switch {
    null => true,
    Task<TResult> task => task.Status == TaskStatus.RanToCompletion,
    _ => this._SourceStatus == ValueTaskSourceStatus.Succeeded
  };

  /// <summary>
  /// Gets a value that indicates whether the operation completed with an exception.
  /// </summary>
  public bool IsFaulted => this._obj switch {
    null => false,
    Task<TResult> task => task.IsFaulted,
    _ => this._SourceStatus == ValueTaskSourceStatus.Faulted
  };

  /// <summary>
  /// Gets a value that indicates whether the operation was canceled.
  /// </summary>
  public bool IsCanceled => this._obj switch {
    null => false,
    Task<TResult> task => task.IsCanceled,
    _ => this._SourceStatus == ValueTaskSourceStatus.Canceled
  };

  /// <summary>
  /// Retrieves a <see cref="Task{TResult}"/> object that represents this <see cref="ValueTask{TResult}"/>.
  /// </summary>
  /// <returns>The <see cref="Task{TResult}"/> object that is wrapped in this <see cref="ValueTask{TResult}"/> if one exists, or a new <see cref="Task{TResult}"/> object that represents the result.</returns>
  /// <remarks>A <see cref="ValueTask{TResult}"/> backed by a source may be turned into a task, like awaited, only once.</remarks>
  public Task<TResult> AsTask() => this._obj switch {
    null => Task.FromResult(this._result!),
    Task<TResult> task => task,
    _ => _SourceToTask((IValueTaskSource<TResult>)this._obj, this._token)
  };

  /// <summary>
  /// Gets a <see cref="ValueTask{TResult}"/> that may be used at any point in the future.
  /// </summary>
  /// <returns>This instance if it is not backed by a source, otherwise one backed by a task.</returns>
  public ValueTask<TResult> Preserve() => this._obj is IValueTaskSource<TResult> ? new(this.AsTask()) : this;

  /// <summary>
  /// Creates an awaiter used to await this <see cref="ValueTask{TResult}"/>.
  /// </summary>
  /// <returns>The awaiter instance.</returns>
  public ValueTaskAwaiter<TResult> GetAwaiter() => new(this);

  /// <summary>
  /// Configures an awaiter used to await this <see cref="ValueTask{TResult}"/>.
  /// </summary>
  /// <param name="continueOnCapturedContext">true to attempt to marshal the continuation back to the original context captured; otherwise, false.</param>
  /// <returns>The configured awaiter.</returns>
  public ConfiguredValueTaskAwaitable<TResult> ConfigureAwait(bool continueOnCapturedContext) => new(this, continueOnCapturedContext);

  internal bool _IsTaskBacked => this._obj is Task<TResult>;

  /// <summary>Ends the await: returns the result or rethrows the operation's exception.</summary>
  internal TResult _GetResult() => this._obj switch {
    null => this._result!,
    Task<TResult> task => task.GetAwaiter().GetResult(),
    _ => ((IValueTaskSource<TResult>)this._obj).GetResult(this._token)
  };

  /// <summary>Schedules <paramref name="continuation"/> for when the operation completes.</summary>
  internal void _OnCompleted(Action continuation, bool continueOnCapturedContext, bool flowExecutionContext) {
    ArgumentNullException.ThrowIfNull(continuation);
    switch (this._obj) {
      case IValueTaskSource<TResult> source:
        source.OnCompleted(ValueTaskSourceContinuation.Invoke, continuation, this._token, ValueTaskSourceContinuation.Flags(continueOnCapturedContext, flowExecutionContext));
        return;
      default:
        this.AsTask().ContinueWith(_ => continuation(), continueOnCapturedContext ? TaskScheduler.Current : TaskScheduler.Default);
        return;
    }
  }

  private static Task<TResult> _SourceToTask(IValueTaskSource<TResult> source, short token) {
    var completion = new TaskCompletionSource<TResult>();
    if (source.GetStatus(token) == ValueTaskSourceStatus.Pending)
      source.OnCompleted(static state => ((SourceCompletion)state!).Complete(), new SourceCompletion(source, token, completion), token, ValueTaskSourceOnCompletedFlags.None);
    else
      new SourceCompletion(source, token, completion).Complete();

    return completion.Task;
  }

  private sealed class SourceCompletion(IValueTaskSource<TResult> source, short token, TaskCompletionSource<TResult> completion) {
    public void Complete() {
      try {
        completion.TrySetResult(source.GetResult(token));
      } catch (OperationCanceledException e) {
        TaskCancellation.TryCancel(completion, e.CancellationToken, e);
      } catch (Exception e) {
        completion.TrySetException(e);
      }
    }
  }

  /// <inheritdoc />
  public override bool Equals(object? obj) => obj is ValueTask<TResult> other && this.Equals(other);

  /// <inheritdoc />
  public bool Equals(ValueTask<TResult> other) =>
    this._obj != null || other._obj != null
      ? this._obj == other._obj && this._token == other._token
      : EqualityComparer<TResult>.Default.Equals(this._result!, other._result!);

  /// <inheritdoc />
  public override int GetHashCode() => this._obj?.GetHashCode() ?? (this._result?.GetHashCode() ?? 0);

  /// <summary>Determines whether two <see cref="ValueTask{TResult}"/> values are equal.</summary>
  public static bool operator ==(ValueTask<TResult> left, ValueTask<TResult> right) => left.Equals(right);

  /// <summary>Determines whether two <see cref="ValueTask{TResult}"/> values are not equal.</summary>
  public static bool operator !=(ValueTask<TResult> left, ValueTask<TResult> right) => !left.Equals(right);
}

/// <summary>Hands an awaiter's continuation to an <see cref="IValueTaskSource"/>.</summary>
internal static class ValueTaskSourceContinuation {
  public static readonly Action<object?> Invoke = static state => ((Action)state!)();

  public static ValueTaskSourceOnCompletedFlags Flags(bool continueOnCapturedContext, bool flowExecutionContext)
    => (continueOnCapturedContext ? ValueTaskSourceOnCompletedFlags.UseSchedulingContext : ValueTaskSourceOnCompletedFlags.None)
       | (flowExecutionContext ? ValueTaskSourceOnCompletedFlags.FlowExecutionContext : ValueTaskSourceOnCompletedFlags.None);
}

#endif
