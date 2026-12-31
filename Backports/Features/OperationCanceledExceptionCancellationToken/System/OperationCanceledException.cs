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

// OperationCanceledException.CancellationToken was added in .NET Framework 4.0, together with the token itself
#if !SUPPORTS_CANCELLATIONTOKENSOURCE

using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Guard;

namespace System;

public static partial class OperationCanceledExceptionPolyfills {

  /// <summary>
  /// Holds a token, as the values of a <see cref="ConditionalWeakTable{TKey,TValue}"/> have to be references.
  /// </summary>
  private sealed class TokenHolder(CancellationToken token) {
    public readonly CancellationToken Token = token;
  }

  // The framework's exception has no room for a token, and a derived class would change the type callers see.
  private static readonly ConditionalWeakTable<OperationCanceledException, TokenHolder> _TOKENS = new();

  extension(OperationCanceledException @this) {

    /// <summary>
    /// Gets the token associated with the operation that was canceled.
    /// </summary>
    /// <value>The token, or <see cref="CancellationToken.None"/> if the exception was created without one.</value>
    /// <remarks>
    /// Before .NET Framework 4.0 the exception has no constructor that takes a token, and none can be added from outside:
    /// call <see cref="CancellationToken.ThrowIfCancellationRequested"/> to throw one that carries its token.
    /// </remarks>
    /// <example>
    /// <code>
    /// try {
    ///   token.ThrowIfCancellationRequested();
    /// } catch (OperationCanceledException e) when (e.CancellationToken == token) {
    ///   // canceled by us, not by somebody else
    /// }
    /// </code>
    /// </example>
    public CancellationToken CancellationToken {
      get {
        Against.ThisIsNull(@this);

        if (@this is TaskCanceledException taskCanceled)
          return taskCanceled._cancellationToken;

        return _TOKENS.TryGetValue(@this, out var holder) ? holder!.Token : default;
      }
    }

  }

  /// <summary>
  /// Creates the exception for a wait or an operation that was canceled by the given token.
  /// </summary>
  internal static OperationCanceledException _Create(CancellationToken token) {
    var result = new OperationCanceledException("The operation was canceled.");
    if (token.CanBeCanceled)
      _TOKENS.Add(result, new(token));

    return result;
  }

}

#endif
