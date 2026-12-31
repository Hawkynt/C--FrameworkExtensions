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

#if !SUPPORTS_ZLIB_STREAM

namespace System.IO.Compression.Internal;

/// <summary>The checksum of RFC 1950, section 8.2.</summary>
internal static class Adler32 {

  /// <summary>The checksum of no data.</summary>
  public const uint Initial = 1;

  private const uint _MODULUS = 65521;

  /// <summary>The longest run whose sums fit 32 bits.</summary>
  private const int _MAX_RUN = 5552;

  public static uint Append(uint checksum, byte[] buffer, int offset, int count) {
    var a = checksum & 0xFFFF;
    var b = checksum >> 16;
    while (count > 0) {
      var end = offset + Math.Min(count, _MAX_RUN);
      count -= end - offset;
      for (; offset < end; ++offset) {
        a += buffer[offset];
        b += a;
      }

      a %= _MODULUS;
      b %= _MODULUS;
    }

    return b << 16 | a;
  }

}

#endif
