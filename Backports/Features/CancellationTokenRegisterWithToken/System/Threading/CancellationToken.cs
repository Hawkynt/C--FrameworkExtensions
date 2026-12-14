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

// The CancellationToken.Register overloads whose callback receives the token arrived with .NET 6.
#if !SUPPORTS_CANCELLATIONTOKEN_REGISTER_WITH_TOKEN

namespace System.Threading;

public static partial class CancellationTokenPolyfills {

  extension(CancellationToken @this) {

    /// <summary>Registers a delegate that is called with the token when it is canceled.</summary>
    /// <param name="callback">The delegate to execute when the token is canceled.</param>
    /// <param name="state">The state to pass to <paramref name="callback"/>.</param>
    /// <returns>The registration, which can be disposed to unregister the callback.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="callback"/> is <see langword="null"/>.</exception>
    public CancellationTokenRegistration Register(Action<object?, CancellationToken> callback, object? state) {
      if (callback == null)
        throw new ArgumentNullException(nameof(callback));

      var token = @this;
      return @this.Register(s => callback(s, token), state);
    }

  }
}

#endif
