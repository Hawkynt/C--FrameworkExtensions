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

// System.IO.Hashing 11 ships no .NET 8 or 9 build: there it is the netstandard2.0 one, which has no
// UInt128 and so neither of these. Backports keeps that version (libraries built against it reference
// 11.0), and adds them from the 128-bit big-endian hash the package does have, as its own builds do.
#if OFFICIAL_XXHASH128_WITHOUT_UINT128

using System.Buffers.Binary;

namespace System.IO.Hashing;

public static partial class XxHash128Polyfills {

  extension(XxHash128 @this) {

    /// <summary>
    /// Gets the current computed hash value.
    /// </summary>
    /// <returns>The hash value.</returns>
    public UInt128 GetCurrentHashAsUInt128() {
      Span<byte> hash = stackalloc byte[16];
      @this.GetCurrentHash(hash);
      return _FromBigEndian(hash);
    }

  }

  extension(XxHash128) {

    /// <summary>
    /// Computes the XXH128 hash for the input data.
    /// </summary>
    /// <param name="source">The data to compute the hash for.</param>
    /// <param name="seed">The seed value.</param>
    /// <returns>The computed hash.</returns>
    public static UInt128 HashToUInt128(ReadOnlySpan<byte> source, long seed = 0) {
      Span<byte> hash = stackalloc byte[16];
      XxHash128.Hash(source, hash, seed);
      return _FromBigEndian(hash);
    }

  }

  private static UInt128 _FromBigEndian(ReadOnlySpan<byte> hash)
    => new(BinaryPrimitives.ReadUInt64BigEndian(hash), BinaryPrimitives.ReadUInt64BigEndian(hash.Slice(8)));

}

#endif
