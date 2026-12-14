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

// RandomNumberGenerator.GetBytes(int) arrived with .NET 6.
#if !SUPPORTS_RNG_GETBYTES_COUNT

namespace System.Security.Cryptography;

public static partial class RandomNumberGeneratorGetBytesPolyfills {

  extension(RandomNumberGenerator) {

    /// <summary>Creates an array of cryptographically strong random bytes.</summary>
    /// <param name="count">The number of bytes to create.</param>
    /// <returns>An array of <paramref name="count"/> random bytes.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> is negative.</exception>
    public static byte[] GetBytes(int count) {
      if (count < 0)
        throw new ArgumentOutOfRangeException(nameof(count));

      var result = new byte[count];
      if (count == 0)
        return result;

#if NEEDS_RNG_DISPOSE
      using var rng = new RNGCryptoServiceProvider();
      rng.GetBytes(result);
#else
      new RNGCryptoServiceProvider().GetBytes(result);
#endif
      return result;
    }

  }
}

#endif
