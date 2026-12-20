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

#if !SUPPORTS_XXHASH128 && !OFFICIAL_XXHASH128

using System.Runtime.CompilerServices;
using MethodImplOptions = Utilities.MethodImplOptions;

namespace System.IO.Hashing;

/// <summary>
/// Provides an implementation of the XXH128 (XXH3 128-bit) hash algorithm.
/// </summary>
/// <remarks>
/// This is a polyfill for runtimes without <c>System.IO.Hashing</c>. It follows the reference XXH3
/// implementation (https://github.com/Cyan4973/xxHash, BSD-2-Clause) and writes the hash as the
/// framework type does: the high 64 bits first, each half most significant byte first.
/// </remarks>
public sealed class XxHash128 {
  private const uint _PRIME32_1 = 0x9E3779B1U;
  private const uint _PRIME32_2 = 0x85EBCA77U;
  private const uint _PRIME32_3 = 0xC2B2AE3DU;
  private const ulong _PRIME64_1 = 0x9E3779B185EBCA87UL;
  private const ulong _PRIME64_2 = 0xC2B2AE3D27D4EB4FUL;
  private const ulong _PRIME64_3 = 0x165667B19E3779F9UL;
  private const ulong _PRIME64_4 = 0x85EBCA77C2B2AE63UL;
  private const ulong _PRIME64_5 = 0x27D4EB2F165667C5UL;
  private const ulong _PRIME_MX1 = 0x165667919E3779F9UL;
  private const ulong _PRIME_MX2 = 0x9FB21C651E98DF25UL;

  private const int _STRIPE_LEN = 64;
  private const int _SECRET_CONSUME_RATE = 8;
  private const int _ACC_NB = 8;
  private const int _SECRET_SIZE = 192;
  private const int _SECRET_LASTACC_START = 7;
  private const int _SECRET_MERGEACCS_START = 11;
  private const int _MIDSIZE_MAX = 240;
  private const int _MIDSIZE_STARTOFFSET = 3;
  private const int _MIDSIZE_LASTOFFSET = 17;
  private const int _SECRET_SIZE_MIN = 136;
  private const int _STRIPES_PER_BLOCK = (_SECRET_SIZE - _STRIPE_LEN) / _SECRET_CONSUME_RATE;
  private const int _BLOCK_LEN = _STRIPE_LEN * _STRIPES_PER_BLOCK;
  private const int _BUFFER_SIZE = 256;
  private const int _STRIPES_PER_BUFFER = _BUFFER_SIZE / _STRIPE_LEN;

  /// <summary>The reference implementation's default secret (kSecret).</summary>
  private static readonly byte[] _defaultSecret = {
    0xb8, 0xfe, 0x6c, 0x39, 0x23, 0xa4, 0x4b, 0xbe, 0x7c, 0x01, 0x81, 0x2c, 0xf7, 0x21, 0xad, 0x1c,
    0xde, 0xd4, 0x6d, 0xe9, 0x83, 0x90, 0x97, 0xdb, 0x72, 0x40, 0xa4, 0xa4, 0xb7, 0xb3, 0x67, 0x1f,
    0xcb, 0x79, 0xe6, 0x4e, 0xcc, 0xc0, 0xe5, 0x78, 0x82, 0x5a, 0xd0, 0x7d, 0xcc, 0xff, 0x72, 0x21,
    0xb8, 0x08, 0x46, 0x74, 0xf7, 0x43, 0x24, 0x8e, 0xe0, 0x35, 0x90, 0xe6, 0x81, 0x3a, 0x26, 0x4c,
    0x3c, 0x28, 0x52, 0xbb, 0x91, 0xc3, 0x00, 0xcb, 0x88, 0xd0, 0x65, 0x8b, 0x1b, 0x53, 0x2e, 0xa3,
    0x71, 0x64, 0x48, 0x97, 0xa2, 0x0d, 0xf9, 0x4e, 0x38, 0x19, 0xef, 0x46, 0xa9, 0xde, 0xac, 0xd8,
    0xa8, 0xfa, 0x76, 0x3f, 0xe3, 0x9c, 0x34, 0x3f, 0xf9, 0xdc, 0xbb, 0xc7, 0xc7, 0x0b, 0x4f, 0x1d,
    0x8a, 0x51, 0xe0, 0x4b, 0xcd, 0xb4, 0x59, 0x31, 0xc8, 0x9f, 0x7e, 0xc9, 0xd9, 0x78, 0x73, 0x64,
    0xea, 0xc5, 0xac, 0x83, 0x34, 0xd3, 0xeb, 0xc3, 0xc5, 0x81, 0xa0, 0xff, 0xfa, 0x13, 0x63, 0xeb,
    0x17, 0x0d, 0xdd, 0x51, 0xb7, 0xf0, 0xda, 0x49, 0xd3, 0x16, 0x55, 0x26, 0x29, 0xd4, 0x68, 0x9e,
    0x2b, 0x16, 0xbe, 0x58, 0x7d, 0x47, 0xa1, 0xfc, 0x8f, 0xf8, 0xb8, 0xd1, 0x7a, 0xd0, 0x31, 0xce,
    0x45, 0xcb, 0x3a, 0x8f, 0x95, 0x16, 0x04, 0x28, 0xaf, 0xd7, 0xfb, 0xca, 0xbb, 0x4b, 0x40, 0x7e,
  };

  private readonly long _seed;
  private readonly byte[] _secret;
  private readonly ulong[] _acc = new ulong[_ACC_NB];
  private readonly byte[] _buffer = new byte[_BUFFER_SIZE];
  private int _bufferLength;
  private ulong _totalLength;
  private int _stripesSoFar;

  /// <summary>
  /// Initializes a new instance of the <see cref="XxHash128"/> class with seed 0.
  /// </summary>
  public XxHash128() : this(0) { }

  /// <summary>
  /// Initializes a new instance of the <see cref="XxHash128"/> class with the specified seed.
  /// </summary>
  /// <param name="seed">The seed value for the hash computation.</param>
  public XxHash128(long seed) {
    this._seed = seed;
    this._secret = _DeriveSecret((ulong)seed);
    this.Reset();
  }

  /// <summary>
  /// Appends the contents of the source to the data already processed.
  /// </summary>
  /// <param name="source">The data to process.</param>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public void Append(byte[] source) {
    ArgumentNullException.ThrowIfNull(source);
    this.Append(source.AsSpan());
  }

  /// <summary>
  /// Appends the contents of the source to the data already processed.
  /// </summary>
  /// <param name="source">The data to process.</param>
  public void Append(ReadOnlySpan<byte> source) {
    this._totalLength += (ulong)source.Length;

    // A stripe is only consumed once more input follows it: the last stripe of the whole input is
    // handled by the digest, exactly as the one-shot hash does.
    while (source.Length > 0) {
      if (this._bufferLength == _BUFFER_SIZE) {
        _ConsumeStripes(this._acc, ref this._stripesSoFar, this._buffer, 0, _STRIPES_PER_BUFFER, this._secret);
        this._bufferLength = 0;
      }

      if (this._bufferLength == 0 && source.Length > _BUFFER_SIZE) {
        var bufferRuns = (source.Length - 1) / _BUFFER_SIZE;
        var consumed = bufferRuns * _BUFFER_SIZE;
        _ConsumeStripes(this._acc, ref this._stripesSoFar, source, 0, bufferRuns * _STRIPES_PER_BUFFER, this._secret);

        // Keep the last consumed stripe where the digest looks for it when fewer than 64 bytes follow.
        source.Slice(consumed - _STRIPE_LEN, _STRIPE_LEN).CopyTo(this._buffer.AsSpan(_BUFFER_SIZE - _STRIPE_LEN));
        source = source.Slice(consumed);
      }

      var count = Math.Min(_BUFFER_SIZE - this._bufferLength, source.Length);
      source.Slice(0, count).CopyTo(this._buffer.AsSpan(this._bufferLength));
      this._bufferLength += count;
      source = source.Slice(count);
    }
  }

  /// <summary>
  /// Resets the hash computation to its initial state.
  /// </summary>
  public void Reset() {
    _InitAccumulators(this._acc);
    this._bufferLength = 0;
    this._totalLength = 0;
    this._stripesSoFar = 0;
  }

  /// <summary>
  /// Gets the current computed hash value as a byte array.
  /// </summary>
  /// <returns>The hash value as a 16-byte array.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public byte[] GetCurrentHash() {
    this._Digest(out var high, out var low);
    return _ToBigEndianBytes(high, low);
  }

  /// <summary>
  /// Gets the current computed hash value.
  /// </summary>
  /// <returns>The hash value.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public UInt128 GetCurrentHashAsUInt128() {
    this._Digest(out var high, out var low);
    return new(high, low);
  }

  /// <summary>
  /// Computes the XXH128 hash for the input data.
  /// </summary>
  /// <param name="source">The data to compute the hash for.</param>
  /// <returns>The computed hash.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static byte[] Hash(byte[] source) => Hash(source, 0);

  /// <summary>
  /// Computes the XXH128 hash for the input data with the specified seed.
  /// </summary>
  /// <param name="source">The data to compute the hash for.</param>
  /// <param name="seed">The seed value.</param>
  /// <returns>The computed hash.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static byte[] Hash(byte[] source, long seed) {
    ArgumentNullException.ThrowIfNull(source);
    return Hash(source.AsSpan(), seed);
  }

  /// <summary>
  /// Computes the XXH128 hash for the input data.
  /// </summary>
  /// <param name="source">The data to compute the hash for.</param>
  /// <returns>The computed hash.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static byte[] Hash(ReadOnlySpan<byte> source) => Hash(source, 0);

  /// <summary>
  /// Computes the XXH128 hash for the input data with the specified seed.
  /// </summary>
  /// <param name="source">The data to compute the hash for.</param>
  /// <param name="seed">The seed value.</param>
  /// <returns>The computed hash.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static byte[] Hash(ReadOnlySpan<byte> source, long seed) {
    _ComputeHash(source, (ulong)seed, out var high, out var low);
    return _ToBigEndianBytes(high, low);
  }

  /// <summary>
  /// Computes the XXH128 hash for the input data.
  /// </summary>
  /// <param name="source">The data to compute the hash for.</param>
  /// <param name="seed">The seed value.</param>
  /// <returns>The computed hash.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static UInt128 HashToUInt128(ReadOnlySpan<byte> source, long seed = 0) {
    _ComputeHash(source, (ulong)seed, out var high, out var low);
    return new(high, low);
  }

  private void _Digest(out ulong high, out ulong low) {
    var length = this._totalLength;
    if (length <= _MIDSIZE_MAX) {
      _ComputeHash(this._buffer.AsSpan(0, (int)length), (ulong)this._seed, out high, out low);
      return;
    }

    // Finish on copies so the instance can keep appending afterwards.
    var acc = new ulong[_ACC_NB];
    Array.Copy(this._acc, acc, _ACC_NB);
    var stripesSoFar = this._stripesSoFar;
    var secret = this._secret;
    var buffered = this._bufferLength;
    var lastAccSecret = _SECRET_SIZE - _STRIPE_LEN - _SECRET_LASTACC_START;

    if (buffered >= _STRIPE_LEN) {
      _ConsumeStripes(acc, ref stripesSoFar, this._buffer, 0, (buffered - 1) / _STRIPE_LEN, secret);
      _Accumulate512(acc, this._buffer, buffered - _STRIPE_LEN, secret, lastAccSecret);
    } else {
      var lastStripe = new byte[_STRIPE_LEN];
      var catchUp = _STRIPE_LEN - buffered;
      Array.Copy(this._buffer, _BUFFER_SIZE - catchUp, lastStripe, 0, catchUp);
      Array.Copy(this._buffer, 0, lastStripe, catchUp, buffered);
      _Accumulate512(acc, lastStripe, 0, secret, lastAccSecret);
    }

    _MergeLong(acc, secret, length, out high, out low);
  }

  private static void _ComputeHash(ReadOnlySpan<byte> input, ulong seed, out ulong high, out ulong low) {
    var length = input.Length;
    if (length <= 16)
      _Len0To16(input, seed, out high, out low);
    else if (length <= 128)
      _Len17To128(input, seed, out high, out low);
    else if (length <= _MIDSIZE_MAX)
      _Len129To240(input, seed, out high, out low);
    else
      _HashLong(input, seed, out high, out low);
  }

  private static void _Len0To16(ReadOnlySpan<byte> input, ulong seed, out ulong high, out ulong low) {
    var length = input.Length;
    if (length > 8) {
      _Len9To16(input, seed, out high, out low);
      return;
    }

    if (length >= 4) {
      _Len4To8(input, seed, out high, out low);
      return;
    }

    if (length > 0) {
      _Len1To3(input, seed, out high, out low);
      return;
    }

    var secret = _defaultSecret;
    low = _Xxh64Avalanche(seed ^ _ReadUInt64(secret, 64) ^ _ReadUInt64(secret, 72));
    high = _Xxh64Avalanche(seed ^ _ReadUInt64(secret, 80) ^ _ReadUInt64(secret, 88));
  }

  private static void _Len1To3(ReadOnlySpan<byte> input, ulong seed, out ulong high, out ulong low) {
    var length = input.Length;
    var secret = _defaultSecret;
    uint c1 = input[0];
    uint c2 = input[length >> 1];
    uint c3 = input[length - 1];
    var combinedLow = (c1 << 16) | (c2 << 24) | c3 | ((uint)length << 8);
    var combinedHigh = _RotateLeft32(_Swap32(combinedLow), 13);
    var bitflipLow = (ulong)(_ReadUInt32(secret, 0) ^ _ReadUInt32(secret, 4)) + seed;
    var bitflipHigh = (ulong)(_ReadUInt32(secret, 8) ^ _ReadUInt32(secret, 12)) - seed;
    low = _Xxh64Avalanche(combinedLow ^ bitflipLow);
    high = _Xxh64Avalanche(combinedHigh ^ bitflipHigh);
  }

  private static void _Len4To8(ReadOnlySpan<byte> input, ulong seed, out ulong high, out ulong low) {
    var length = input.Length;
    var secret = _defaultSecret;
    seed ^= (ulong)_Swap32((uint)seed) << 32;
    var inputLow = _ReadUInt32(input, 0);
    var inputHigh = _ReadUInt32(input, length - 4);
    var input64 = inputLow + ((ulong)inputHigh << 32);
    var bitflip = (_ReadUInt64(secret, 16) ^ _ReadUInt64(secret, 24)) + seed;
    var keyed = input64 ^ bitflip;

    var mLow = _Multiply64To128(keyed, _PRIME64_1 + ((ulong)length << 2), out var mHigh);
    mHigh += mLow << 1;
    mLow ^= mHigh >> 3;
    mLow = _XorShift64(mLow, 35);
    mLow *= _PRIME_MX2;
    mLow = _XorShift64(mLow, 28);
    low = mLow;
    high = _Xxh3Avalanche(mHigh);
  }

  private static void _Len9To16(ReadOnlySpan<byte> input, ulong seed, out ulong high, out ulong low) {
    var length = input.Length;
    var secret = _defaultSecret;
    var bitflipLow = (_ReadUInt64(secret, 32) ^ _ReadUInt64(secret, 40)) - seed;
    var bitflipHigh = (_ReadUInt64(secret, 48) ^ _ReadUInt64(secret, 56)) + seed;
    var inputLow = _ReadUInt64(input, 0);
    var inputHigh = _ReadUInt64(input, length - 8);

    var mLow = _Multiply64To128(inputLow ^ inputHigh ^ bitflipLow, _PRIME64_1, out var mHigh);
    mLow += (ulong)(length - 1) << 54;
    inputHigh ^= bitflipHigh;
    mHigh += inputHigh + (ulong)(uint)inputHigh * (_PRIME32_2 - 1);
    mLow ^= _Swap64(mHigh);

    var hLow = _Multiply64To128(mLow, _PRIME64_2, out var hHigh);
    hHigh += mHigh * _PRIME64_2;
    low = _Xxh3Avalanche(hLow);
    high = _Xxh3Avalanche(hHigh);
  }

  private static void _Len17To128(ReadOnlySpan<byte> input, ulong seed, out ulong high, out ulong low) {
    var length = input.Length;
    var secret = _defaultSecret;
    var accLow = (ulong)length * _PRIME64_1;
    var accHigh = 0UL;

    if (length > 32) {
      if (length > 64) {
        if (length > 96)
          _Mix32B(ref accLow, ref accHigh, input, 48, length - 64, secret, 96, seed);

        _Mix32B(ref accLow, ref accHigh, input, 32, length - 48, secret, 64, seed);
      }

      _Mix32B(ref accLow, ref accHigh, input, 16, length - 32, secret, 32, seed);
    }

    _Mix32B(ref accLow, ref accHigh, input, 0, length - 16, secret, 0, seed);
    _FinishMidsize(accLow, accHigh, (ulong)length, seed, out high, out low);
  }

  private static void _Len129To240(ReadOnlySpan<byte> input, ulong seed, out ulong high, out ulong low) {
    var length = input.Length;
    var secret = _defaultSecret;
    var accLow = (ulong)length * _PRIME64_1;
    var accHigh = 0UL;

    for (var i = 32; i < 160; i += 32)
      _Mix32B(ref accLow, ref accHigh, input, i - 32, i - 16, secret, i - 32, seed);

    accLow = _Xxh3Avalanche(accLow);
    accHigh = _Xxh3Avalanche(accHigh);

    for (var i = 160; i <= length; i += 32)
      _Mix32B(ref accLow, ref accHigh, input, i - 32, i - 16, secret, _MIDSIZE_STARTOFFSET + i - 160, seed);

    _Mix32B(ref accLow, ref accHigh, input, length - 16, length - 32, secret, _SECRET_SIZE_MIN - _MIDSIZE_LASTOFFSET - 16, 0UL - seed);
    _FinishMidsize(accLow, accHigh, (ulong)length, seed, out high, out low);
  }

  private static void _FinishMidsize(ulong accLow, ulong accHigh, ulong length, ulong seed, out ulong high, out ulong low) {
    low = _Xxh3Avalanche(accLow + accHigh);
    high = 0UL - _Xxh3Avalanche(accLow * _PRIME64_1 + accHigh * _PRIME64_4 + (length - seed) * _PRIME64_2);
  }

  private static void _Mix32B(ref ulong accLow, ref ulong accHigh, ReadOnlySpan<byte> input, int first, int second, byte[] secret, int secretOffset, ulong seed) {
    accLow += _Mix16B(input, first, secret, secretOffset, seed);
    accLow ^= _ReadUInt64(input, second) + _ReadUInt64(input, second + 8);
    accHigh += _Mix16B(input, second, secret, secretOffset + 16, seed);
    accHigh ^= _ReadUInt64(input, first) + _ReadUInt64(input, first + 8);
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static ulong _Mix16B(ReadOnlySpan<byte> input, int offset, byte[] secret, int secretOffset, ulong seed)
    => _Multiply128Fold64(
      _ReadUInt64(input, offset) ^ (_ReadUInt64(secret, secretOffset) + seed),
      _ReadUInt64(input, offset + 8) ^ (_ReadUInt64(secret, secretOffset + 8) - seed)
    );

  private static void _HashLong(ReadOnlySpan<byte> input, ulong seed, out ulong high, out ulong low) {
    var length = input.Length;
    var secret = _DeriveSecret(seed);
    var acc = new ulong[_ACC_NB];
    _InitAccumulators(acc);

    var blocks = (length - 1) / _BLOCK_LEN;
    for (var n = 0; n < blocks; ++n) {
      for (var s = 0; s < _STRIPES_PER_BLOCK; ++s)
        _Accumulate512(acc, input, n * _BLOCK_LEN + s * _STRIPE_LEN, secret, s * _SECRET_CONSUME_RATE);

      _ScrambleAccumulators(acc, secret, _SECRET_SIZE - _STRIPE_LEN);
    }

    var stripes = (length - 1 - _BLOCK_LEN * blocks) / _STRIPE_LEN;
    for (var s = 0; s < stripes; ++s)
      _Accumulate512(acc, input, blocks * _BLOCK_LEN + s * _STRIPE_LEN, secret, s * _SECRET_CONSUME_RATE);

    _Accumulate512(acc, input, length - _STRIPE_LEN, secret, _SECRET_SIZE - _STRIPE_LEN - _SECRET_LASTACC_START);
    _MergeLong(acc, secret, (ulong)length, out high, out low);
  }

  private static void _MergeLong(ulong[] acc, byte[] secret, ulong length, out ulong high, out ulong low) {
    low = _MergeAccumulators(acc, secret, _SECRET_MERGEACCS_START, length * _PRIME64_1);
    high = _MergeAccumulators(acc, secret, _SECRET_SIZE - _STRIPE_LEN - _SECRET_MERGEACCS_START, ~(length * _PRIME64_2));
  }

  private static void _ConsumeStripes(ulong[] acc, ref int stripesSoFar, ReadOnlySpan<byte> data, int offset, int stripes, byte[] secret) {
    for (var s = 0; s < stripes; ++s) {
      _Accumulate512(acc, data, offset + s * _STRIPE_LEN, secret, stripesSoFar * _SECRET_CONSUME_RATE);
      if (++stripesSoFar < _STRIPES_PER_BLOCK)
        continue;

      _ScrambleAccumulators(acc, secret, _SECRET_SIZE - _STRIPE_LEN);
      stripesSoFar = 0;
    }
  }

  private static void _Accumulate512(ulong[] acc, ReadOnlySpan<byte> input, int offset, byte[] secret, int secretOffset) {
    for (var i = 0; i < _ACC_NB; ++i) {
      var value = _ReadUInt64(input, offset + 8 * i);
      var key = value ^ _ReadUInt64(secret, secretOffset + 8 * i);
      acc[i ^ 1] += value;
      acc[i] += (ulong)(uint)key * (key >> 32);
    }
  }

  private static void _ScrambleAccumulators(ulong[] acc, byte[] secret, int secretOffset) {
    for (var i = 0; i < _ACC_NB; ++i) {
      var value = _XorShift64(acc[i], 47) ^ _ReadUInt64(secret, secretOffset + 8 * i);
      acc[i] = value * _PRIME32_1;
    }
  }

  private static ulong _MergeAccumulators(ulong[] acc, byte[] secret, int secretOffset, ulong start) {
    var result = start;
    for (var i = 0; i < 4; ++i)
      result += _Multiply128Fold64(
        acc[2 * i] ^ _ReadUInt64(secret, secretOffset + 16 * i),
        acc[2 * i + 1] ^ _ReadUInt64(secret, secretOffset + 16 * i + 8)
      );

    return _Xxh3Avalanche(result);
  }

  private static void _InitAccumulators(ulong[] acc) {
    acc[0] = _PRIME32_3;
    acc[1] = _PRIME64_1;
    acc[2] = _PRIME64_2;
    acc[3] = _PRIME64_3;
    acc[4] = _PRIME64_4;
    acc[5] = _PRIME32_2;
    acc[6] = _PRIME64_5;
    acc[7] = _PRIME32_1;
  }

  /// <summary>The secret a seeded long input uses: the default secret with the seed added to and taken from alternate words.</summary>
  private static byte[] _DeriveSecret(ulong seed) {
    var secret = new byte[_SECRET_SIZE];
    for (var i = 0; i < _SECRET_SIZE / 16; ++i) {
      _WriteUInt64(secret, 16 * i, _ReadUInt64(_defaultSecret, 16 * i) + seed);
      _WriteUInt64(secret, 16 * i + 8, _ReadUInt64(_defaultSecret, 16 * i + 8) - seed);
    }

    return secret;
  }

  private static byte[] _ToBigEndianBytes(ulong high, ulong low) {
    var result = new byte[16];
    for (var i = 7; i >= 0; --i) {
      result[i] = (byte)high;
      result[i + 8] = (byte)low;
      high >>= 8;
      low >>= 8;
    }

    return result;
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static ulong _Xxh64Avalanche(ulong hash) {
    hash ^= hash >> 33;
    hash *= _PRIME64_2;
    hash ^= hash >> 29;
    hash *= _PRIME64_3;
    hash ^= hash >> 32;
    return hash;
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static ulong _Xxh3Avalanche(ulong hash) {
    hash = _XorShift64(hash, 37);
    hash *= _PRIME_MX1;
    return _XorShift64(hash, 32);
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static ulong _XorShift64(ulong value, int shift) => value ^ (value >> shift);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static ulong _Multiply128Fold64(ulong left, ulong right) {
    var lowPart = _Multiply64To128(left, right, out var highPart);
    return lowPart ^ highPart;
  }

  /// <summary>The full 128-bit product of two 64-bit values, built from 32-bit halves so every runtime gets the same result.</summary>
  private static ulong _Multiply64To128(ulong left, ulong right, out ulong high) {
    var lowLow = (left & 0xFFFFFFFFUL) * (right & 0xFFFFFFFFUL);
    var highLow = (left >> 32) * (right & 0xFFFFFFFFUL);
    var lowHigh = (left & 0xFFFFFFFFUL) * (right >> 32);
    var highHigh = (left >> 32) * (right >> 32);
    var cross = (lowLow >> 32) + (highLow & 0xFFFFFFFFUL) + lowHigh;
    high = (highLow >> 32) + (cross >> 32) + highHigh;
    return (cross << 32) | (lowLow & 0xFFFFFFFFUL);
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static uint _RotateLeft32(uint value, int offset) => (value << offset) | (value >> (32 - offset));

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static uint _Swap32(uint x) => (x << 24) | ((x << 8) & 0x00FF0000U) | ((x >> 8) & 0x0000FF00U) | (x >> 24);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static ulong _Swap64(ulong x) => ((ulong)_Swap32((uint)x) << 32) | _Swap32((uint)(x >> 32));

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static ulong _ReadUInt64(ReadOnlySpan<byte> source, int offset)
    => _ReadUInt32(source, offset) | ((ulong)_ReadUInt32(source, offset + 4) << 32);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static uint _ReadUInt32(ReadOnlySpan<byte> source, int offset)
    => source[offset]
       | ((uint)source[offset + 1] << 8)
       | ((uint)source[offset + 2] << 16)
       | ((uint)source[offset + 3] << 24);

  private static void _WriteUInt64(byte[] destination, int offset, ulong value) {
    for (var i = 0; i < 8; ++i) {
      destination[offset + i] = (byte)value;
      value >>= 8;
    }
  }
}

#endif
