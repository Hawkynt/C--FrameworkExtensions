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

// ValueTask.FromException/FromResult/FromCanceled/CompletedTask arrived with .NET 5.
#if !SUPPORTS_VALUETASK_FROMEXCEPTION

namespace System.Threading.Tasks;

public static partial class ValueTaskPolyfills {

  extension(ValueTask) {

    /// <summary>Gets a task that has already completed successfully.</summary>
    public static ValueTask CompletedTask => default;

    /// <summary>Creates a <see cref="ValueTask"/> that has completed with the specified exception.</summary>
    /// <param name="exception">The exception with which to complete the task.</param>
    /// <returns>The faulted task.</returns>
    public static ValueTask FromException(Exception exception) => new(_Faulted<bool>(exception));

    /// <summary>Creates a <see cref="ValueTask{TResult}"/> that has completed with the specified exception.</summary>
    /// <typeparam name="TResult">The type of the result.</typeparam>
    /// <param name="exception">The exception with which to complete the task.</param>
    /// <returns>The faulted task.</returns>
    public static ValueTask<TResult> FromException<TResult>(Exception exception) => new(_Faulted<TResult>(exception));

    /// <summary>Creates a <see cref="ValueTask{TResult}"/> that has completed successfully with the specified result.</summary>
    /// <typeparam name="TResult">The type of the result.</typeparam>
    /// <param name="result">The result.</param>
    /// <returns>The completed task.</returns>
    public static ValueTask<TResult> FromResult<TResult>(TResult result) => new(result);

    /// <summary>Creates a <see cref="ValueTask"/> that has completed due to cancellation with the specified token.</summary>
    /// <param name="cancellationToken">The token with which to complete the task.</param>
    /// <returns>The canceled task.</returns>
    public static ValueTask FromCanceled(CancellationToken cancellationToken) => new(_Canceled<bool>(cancellationToken));

    /// <summary>Creates a <see cref="ValueTask{TResult}"/> that has completed due to cancellation with the specified token.</summary>
    /// <typeparam name="TResult">The type of the result.</typeparam>
    /// <param name="cancellationToken">The token with which to complete the task.</param>
    /// <returns>The canceled task.</returns>
    public static ValueTask<TResult> FromCanceled<TResult>(CancellationToken cancellationToken) => new(_Canceled<TResult>(cancellationToken));

  }

  private static Task<TResult> _Faulted<TResult>(Exception exception) {
    if (exception == null)
      throw new ArgumentNullException(nameof(exception));

    var source = new TaskCompletionSource<TResult>();
    source.SetException(exception);
    return source.Task;
  }

  private static Task<TResult> _Canceled<TResult>(CancellationToken cancellationToken) {
    if (!cancellationToken.IsCancellationRequested)
      throw new ArgumentOutOfRangeException(nameof(cancellationToken));

    var source = new TaskCompletionSource<TResult>();
    source.TrySetCanceled(cancellationToken);
    return source.Task;
  }
}

#endif
