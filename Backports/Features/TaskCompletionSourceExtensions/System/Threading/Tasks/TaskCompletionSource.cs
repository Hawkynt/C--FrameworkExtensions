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

// TrySetCanceled(CancellationToken) was added in .NET 4.6
#if !SUPPORTS_TASKCOMPLETIONSOURCE_TRYSETCANCELED_TOKEN

using System.Runtime.CompilerServices;
using Guard;
using MethodImplOptions = Utilities.MethodImplOptions;

namespace System.Threading.Tasks;

public static partial class TaskCompletionSourcePolyfills {

  extension<TResult>(TaskCompletionSource<TResult> @this) {

    /// <summary>
    /// Attempts to transition the underlying <see cref="Task{TResult}"/> into the <see cref="TaskStatus.Canceled"/> state.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token with which to cancel the <see cref="Task{TResult}"/>.</param>
    /// <returns><see langword="true"/> if the operation was successful; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TrySetCanceled(CancellationToken cancellationToken) {
      Against.ThisIsNull(@this);

#if SUPPORTS_ASYNC
      // The framework's own source: 4.0 and 4.5 cannot take the token, but the running framework may be 4.6 or later.
      return NativeCancel<TResult>.TrySetCanceled?.Invoke(@this, cancellationToken) ?? @this.TrySetCanceled();
#else
      return @this.TrySetCanceled(cancellationToken);
#endif
    }

  }

#if SUPPORTS_ASYNC

  private static class NativeCancel<TResult> {

    /// <summary>
    /// The method of the running framework, or <see langword="null"/> before .NET Framework 4.6.
    /// </summary>
    public static readonly Func<TaskCompletionSource<TResult>, CancellationToken, bool>? TrySetCanceled = _Find();

    private static Func<TaskCompletionSource<TResult>, CancellationToken, bool>? _Find() {
      var method = typeof(TaskCompletionSource<TResult>).GetMethod("TrySetCanceled", [typeof(CancellationToken)]);
      return method == null
        ? null
        : (Func<TaskCompletionSource<TResult>, CancellationToken, bool>)Delegate.CreateDelegate(typeof(Func<TaskCompletionSource<TResult>, CancellationToken, bool>), method);
    }

  }

#endif

}

#endif
