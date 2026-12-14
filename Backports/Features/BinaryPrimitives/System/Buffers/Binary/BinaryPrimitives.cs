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

// BinaryPrimitives ships with System.Memory; frameworks that predate that package get it here.
#if !SUPPORTS_SPAN && !OFFICIAL_SPAN

using System.Runtime.CompilerServices;
using MethodImplOptions = Utilities.MethodImplOptions;

namespace System.Buffers.Binary;

/// <summary>
/// Reads bytes as primitives and writes primitives as bytes, with a specific endianness.
/// </summary>
/// <remarks>
/// Every member assembles or splits the value byte by byte, so the result is independent of the
/// machine's own byte order. The <c>Read</c>/<c>Write</c> members throw
/// <see cref="ArgumentOutOfRangeException"/> when the span is too short; the <c>Try</c> members return
/// <see langword="false"/> instead.
/// </remarks>
public static class BinaryPrimitives {
  /// <summary>Reverses the byte order of <paramref name="value"/>.</summary>
  /// <param name="value">The value to reverse.</param>
  /// <returns>The value with its bytes in the opposite order.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static short ReverseEndianness(short value) => unchecked((short)((((ushort)value) << 8) | (((ushort)value) >> 8)));

  /// <summary>Reverses the byte order of <paramref name="value"/>.</summary>
  /// <param name="value">The value to reverse.</param>
  /// <returns>The value with its bytes in the opposite order.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static ushort ReverseEndianness(ushort value) => unchecked((ushort)((((ushort)value) << 8) | (((ushort)value) >> 8)));

  /// <summary>Reverses the byte order of <paramref name="value"/>.</summary>
  /// <param name="value">The value to reverse.</param>
  /// <returns>The value with its bytes in the opposite order.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static int ReverseEndianness(int value) => unchecked((int)(((uint)value << 24) | (((uint)value & 0xFF00U) << 8) | (((uint)value >> 8) & 0xFF00U) | ((uint)value >> 24)));

  /// <summary>Reverses the byte order of <paramref name="value"/>.</summary>
  /// <param name="value">The value to reverse.</param>
  /// <returns>The value with its bytes in the opposite order.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static uint ReverseEndianness(uint value) => unchecked((uint)(((uint)value << 24) | (((uint)value & 0xFF00U) << 8) | (((uint)value >> 8) & 0xFF00U) | ((uint)value >> 24)));

  /// <summary>Reverses the byte order of <paramref name="value"/>.</summary>
  /// <param name="value">The value to reverse.</param>
  /// <returns>The value with its bytes in the opposite order.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static long ReverseEndianness(long value) => unchecked((long)(((ulong)ReverseEndianness((uint)(ulong)value) << 32) | ReverseEndianness((uint)((ulong)value >> 32))));

  /// <summary>Reverses the byte order of <paramref name="value"/>.</summary>
  /// <param name="value">The value to reverse.</param>
  /// <returns>The value with its bytes in the opposite order.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static ulong ReverseEndianness(ulong value) => unchecked((ulong)(((ulong)ReverseEndianness((uint)(ulong)value) << 32) | ReverseEndianness((uint)((ulong)value >> 32))));

  /// <summary>Reads a <see cref="short"/> from the start of <paramref name="source"/> as big-endian.</summary>
  /// <param name="source">At least 2 bytes.</param>
  /// <returns>The value read.</returns>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="source"/> is shorter than 2 bytes.</exception>
  public static short ReadInt16BigEndian(ReadOnlySpan<byte> source) {
    if (source.Length < 2)
      throw new ArgumentOutOfRangeException(nameof(source));
    return unchecked((short)((ushort)source[1] | ((ushort)source[0] << 8)));
  }

  /// <summary>Reads a <see cref="short"/> from the start of <paramref name="source"/> as big-endian, if it is long enough.</summary>
  /// <param name="source">The bytes to read.</param>
  /// <param name="value">The value read, or 0.</param>
  /// <returns><see langword="true"/> when <paramref name="source"/> held at least 2 bytes.</returns>
  public static bool TryReadInt16BigEndian(ReadOnlySpan<byte> source, out short value) {
    if (source.Length < 2) {
      value = 0;
      return false;
    }

    value = ReadInt16BigEndian(source);
    return true;
  }

  /// <summary>Writes <paramref name="value"/> to the start of <paramref name="destination"/> as big-endian.</summary>
  /// <param name="destination">At least 2 bytes.</param>
  /// <param name="value">The value to write.</param>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="destination"/> is shorter than 2 bytes.</exception>
  public static void WriteInt16BigEndian(Span<byte> destination, short value) {
    if (!TryWriteInt16BigEndian(destination, value))
      throw new ArgumentOutOfRangeException(nameof(destination));
  }

  /// <summary>Writes <paramref name="value"/> to the start of <paramref name="destination"/> as big-endian, if it is long enough.</summary>
  /// <param name="destination">The bytes to write to.</param>
  /// <param name="value">The value to write.</param>
  /// <returns><see langword="true"/> when <paramref name="destination"/> held at least 2 bytes.</returns>
  public static bool TryWriteInt16BigEndian(Span<byte> destination, short value) {
    if (destination.Length < 2)
      return false;

    var bits = unchecked((ushort)value);
    destination[1] = (byte)(bits >> 0);
    destination[0] = (byte)(bits >> 8);
    return true;
  }

  /// <summary>Reads a <see cref="short"/> from the start of <paramref name="source"/> as little-endian.</summary>
  /// <param name="source">At least 2 bytes.</param>
  /// <returns>The value read.</returns>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="source"/> is shorter than 2 bytes.</exception>
  public static short ReadInt16LittleEndian(ReadOnlySpan<byte> source) {
    if (source.Length < 2)
      throw new ArgumentOutOfRangeException(nameof(source));
    return unchecked((short)((ushort)source[0] | ((ushort)source[1] << 8)));
  }

  /// <summary>Reads a <see cref="short"/> from the start of <paramref name="source"/> as little-endian, if it is long enough.</summary>
  /// <param name="source">The bytes to read.</param>
  /// <param name="value">The value read, or 0.</param>
  /// <returns><see langword="true"/> when <paramref name="source"/> held at least 2 bytes.</returns>
  public static bool TryReadInt16LittleEndian(ReadOnlySpan<byte> source, out short value) {
    if (source.Length < 2) {
      value = 0;
      return false;
    }

    value = ReadInt16LittleEndian(source);
    return true;
  }

  /// <summary>Writes <paramref name="value"/> to the start of <paramref name="destination"/> as little-endian.</summary>
  /// <param name="destination">At least 2 bytes.</param>
  /// <param name="value">The value to write.</param>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="destination"/> is shorter than 2 bytes.</exception>
  public static void WriteInt16LittleEndian(Span<byte> destination, short value) {
    if (!TryWriteInt16LittleEndian(destination, value))
      throw new ArgumentOutOfRangeException(nameof(destination));
  }

  /// <summary>Writes <paramref name="value"/> to the start of <paramref name="destination"/> as little-endian, if it is long enough.</summary>
  /// <param name="destination">The bytes to write to.</param>
  /// <param name="value">The value to write.</param>
  /// <returns><see langword="true"/> when <paramref name="destination"/> held at least 2 bytes.</returns>
  public static bool TryWriteInt16LittleEndian(Span<byte> destination, short value) {
    if (destination.Length < 2)
      return false;

    var bits = unchecked((ushort)value);
    destination[0] = (byte)(bits >> 0);
    destination[1] = (byte)(bits >> 8);
    return true;
  }

  /// <summary>Reads a <see cref="ushort"/> from the start of <paramref name="source"/> as big-endian.</summary>
  /// <param name="source">At least 2 bytes.</param>
  /// <returns>The value read.</returns>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="source"/> is shorter than 2 bytes.</exception>
  public static ushort ReadUInt16BigEndian(ReadOnlySpan<byte> source) {
    if (source.Length < 2)
      throw new ArgumentOutOfRangeException(nameof(source));
    return unchecked((ushort)((ushort)source[1] | ((ushort)source[0] << 8)));
  }

  /// <summary>Reads a <see cref="ushort"/> from the start of <paramref name="source"/> as big-endian, if it is long enough.</summary>
  /// <param name="source">The bytes to read.</param>
  /// <param name="value">The value read, or 0.</param>
  /// <returns><see langword="true"/> when <paramref name="source"/> held at least 2 bytes.</returns>
  public static bool TryReadUInt16BigEndian(ReadOnlySpan<byte> source, out ushort value) {
    if (source.Length < 2) {
      value = 0;
      return false;
    }

    value = ReadUInt16BigEndian(source);
    return true;
  }

  /// <summary>Writes <paramref name="value"/> to the start of <paramref name="destination"/> as big-endian.</summary>
  /// <param name="destination">At least 2 bytes.</param>
  /// <param name="value">The value to write.</param>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="destination"/> is shorter than 2 bytes.</exception>
  public static void WriteUInt16BigEndian(Span<byte> destination, ushort value) {
    if (!TryWriteUInt16BigEndian(destination, value))
      throw new ArgumentOutOfRangeException(nameof(destination));
  }

  /// <summary>Writes <paramref name="value"/> to the start of <paramref name="destination"/> as big-endian, if it is long enough.</summary>
  /// <param name="destination">The bytes to write to.</param>
  /// <param name="value">The value to write.</param>
  /// <returns><see langword="true"/> when <paramref name="destination"/> held at least 2 bytes.</returns>
  public static bool TryWriteUInt16BigEndian(Span<byte> destination, ushort value) {
    if (destination.Length < 2)
      return false;

    var bits = unchecked((ushort)value);
    destination[1] = (byte)(bits >> 0);
    destination[0] = (byte)(bits >> 8);
    return true;
  }

  /// <summary>Reads a <see cref="ushort"/> from the start of <paramref name="source"/> as little-endian.</summary>
  /// <param name="source">At least 2 bytes.</param>
  /// <returns>The value read.</returns>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="source"/> is shorter than 2 bytes.</exception>
  public static ushort ReadUInt16LittleEndian(ReadOnlySpan<byte> source) {
    if (source.Length < 2)
      throw new ArgumentOutOfRangeException(nameof(source));
    return unchecked((ushort)((ushort)source[0] | ((ushort)source[1] << 8)));
  }

  /// <summary>Reads a <see cref="ushort"/> from the start of <paramref name="source"/> as little-endian, if it is long enough.</summary>
  /// <param name="source">The bytes to read.</param>
  /// <param name="value">The value read, or 0.</param>
  /// <returns><see langword="true"/> when <paramref name="source"/> held at least 2 bytes.</returns>
  public static bool TryReadUInt16LittleEndian(ReadOnlySpan<byte> source, out ushort value) {
    if (source.Length < 2) {
      value = 0;
      return false;
    }

    value = ReadUInt16LittleEndian(source);
    return true;
  }

  /// <summary>Writes <paramref name="value"/> to the start of <paramref name="destination"/> as little-endian.</summary>
  /// <param name="destination">At least 2 bytes.</param>
  /// <param name="value">The value to write.</param>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="destination"/> is shorter than 2 bytes.</exception>
  public static void WriteUInt16LittleEndian(Span<byte> destination, ushort value) {
    if (!TryWriteUInt16LittleEndian(destination, value))
      throw new ArgumentOutOfRangeException(nameof(destination));
  }

  /// <summary>Writes <paramref name="value"/> to the start of <paramref name="destination"/> as little-endian, if it is long enough.</summary>
  /// <param name="destination">The bytes to write to.</param>
  /// <param name="value">The value to write.</param>
  /// <returns><see langword="true"/> when <paramref name="destination"/> held at least 2 bytes.</returns>
  public static bool TryWriteUInt16LittleEndian(Span<byte> destination, ushort value) {
    if (destination.Length < 2)
      return false;

    var bits = unchecked((ushort)value);
    destination[0] = (byte)(bits >> 0);
    destination[1] = (byte)(bits >> 8);
    return true;
  }

  /// <summary>Reads a <see cref="int"/> from the start of <paramref name="source"/> as big-endian.</summary>
  /// <param name="source">At least 4 bytes.</param>
  /// <returns>The value read.</returns>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="source"/> is shorter than 4 bytes.</exception>
  public static int ReadInt32BigEndian(ReadOnlySpan<byte> source) {
    if (source.Length < 4)
      throw new ArgumentOutOfRangeException(nameof(source));
    return unchecked((int)((uint)source[3] | ((uint)source[2] << 8) | ((uint)source[1] << 16) | ((uint)source[0] << 24)));
  }

  /// <summary>Reads a <see cref="int"/> from the start of <paramref name="source"/> as big-endian, if it is long enough.</summary>
  /// <param name="source">The bytes to read.</param>
  /// <param name="value">The value read, or 0.</param>
  /// <returns><see langword="true"/> when <paramref name="source"/> held at least 4 bytes.</returns>
  public static bool TryReadInt32BigEndian(ReadOnlySpan<byte> source, out int value) {
    if (source.Length < 4) {
      value = 0;
      return false;
    }

    value = ReadInt32BigEndian(source);
    return true;
  }

  /// <summary>Writes <paramref name="value"/> to the start of <paramref name="destination"/> as big-endian.</summary>
  /// <param name="destination">At least 4 bytes.</param>
  /// <param name="value">The value to write.</param>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="destination"/> is shorter than 4 bytes.</exception>
  public static void WriteInt32BigEndian(Span<byte> destination, int value) {
    if (!TryWriteInt32BigEndian(destination, value))
      throw new ArgumentOutOfRangeException(nameof(destination));
  }

  /// <summary>Writes <paramref name="value"/> to the start of <paramref name="destination"/> as big-endian, if it is long enough.</summary>
  /// <param name="destination">The bytes to write to.</param>
  /// <param name="value">The value to write.</param>
  /// <returns><see langword="true"/> when <paramref name="destination"/> held at least 4 bytes.</returns>
  public static bool TryWriteInt32BigEndian(Span<byte> destination, int value) {
    if (destination.Length < 4)
      return false;

    var bits = unchecked((uint)value);
    destination[3] = (byte)(bits >> 0);
    destination[2] = (byte)(bits >> 8);
    destination[1] = (byte)(bits >> 16);
    destination[0] = (byte)(bits >> 24);
    return true;
  }

  /// <summary>Reads a <see cref="int"/> from the start of <paramref name="source"/> as little-endian.</summary>
  /// <param name="source">At least 4 bytes.</param>
  /// <returns>The value read.</returns>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="source"/> is shorter than 4 bytes.</exception>
  public static int ReadInt32LittleEndian(ReadOnlySpan<byte> source) {
    if (source.Length < 4)
      throw new ArgumentOutOfRangeException(nameof(source));
    return unchecked((int)((uint)source[0] | ((uint)source[1] << 8) | ((uint)source[2] << 16) | ((uint)source[3] << 24)));
  }

  /// <summary>Reads a <see cref="int"/> from the start of <paramref name="source"/> as little-endian, if it is long enough.</summary>
  /// <param name="source">The bytes to read.</param>
  /// <param name="value">The value read, or 0.</param>
  /// <returns><see langword="true"/> when <paramref name="source"/> held at least 4 bytes.</returns>
  public static bool TryReadInt32LittleEndian(ReadOnlySpan<byte> source, out int value) {
    if (source.Length < 4) {
      value = 0;
      return false;
    }

    value = ReadInt32LittleEndian(source);
    return true;
  }

  /// <summary>Writes <paramref name="value"/> to the start of <paramref name="destination"/> as little-endian.</summary>
  /// <param name="destination">At least 4 bytes.</param>
  /// <param name="value">The value to write.</param>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="destination"/> is shorter than 4 bytes.</exception>
  public static void WriteInt32LittleEndian(Span<byte> destination, int value) {
    if (!TryWriteInt32LittleEndian(destination, value))
      throw new ArgumentOutOfRangeException(nameof(destination));
  }

  /// <summary>Writes <paramref name="value"/> to the start of <paramref name="destination"/> as little-endian, if it is long enough.</summary>
  /// <param name="destination">The bytes to write to.</param>
  /// <param name="value">The value to write.</param>
  /// <returns><see langword="true"/> when <paramref name="destination"/> held at least 4 bytes.</returns>
  public static bool TryWriteInt32LittleEndian(Span<byte> destination, int value) {
    if (destination.Length < 4)
      return false;

    var bits = unchecked((uint)value);
    destination[0] = (byte)(bits >> 0);
    destination[1] = (byte)(bits >> 8);
    destination[2] = (byte)(bits >> 16);
    destination[3] = (byte)(bits >> 24);
    return true;
  }

  /// <summary>Reads a <see cref="uint"/> from the start of <paramref name="source"/> as big-endian.</summary>
  /// <param name="source">At least 4 bytes.</param>
  /// <returns>The value read.</returns>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="source"/> is shorter than 4 bytes.</exception>
  public static uint ReadUInt32BigEndian(ReadOnlySpan<byte> source) {
    if (source.Length < 4)
      throw new ArgumentOutOfRangeException(nameof(source));
    return unchecked((uint)((uint)source[3] | ((uint)source[2] << 8) | ((uint)source[1] << 16) | ((uint)source[0] << 24)));
  }

  /// <summary>Reads a <see cref="uint"/> from the start of <paramref name="source"/> as big-endian, if it is long enough.</summary>
  /// <param name="source">The bytes to read.</param>
  /// <param name="value">The value read, or 0.</param>
  /// <returns><see langword="true"/> when <paramref name="source"/> held at least 4 bytes.</returns>
  public static bool TryReadUInt32BigEndian(ReadOnlySpan<byte> source, out uint value) {
    if (source.Length < 4) {
      value = 0;
      return false;
    }

    value = ReadUInt32BigEndian(source);
    return true;
  }

  /// <summary>Writes <paramref name="value"/> to the start of <paramref name="destination"/> as big-endian.</summary>
  /// <param name="destination">At least 4 bytes.</param>
  /// <param name="value">The value to write.</param>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="destination"/> is shorter than 4 bytes.</exception>
  public static void WriteUInt32BigEndian(Span<byte> destination, uint value) {
    if (!TryWriteUInt32BigEndian(destination, value))
      throw new ArgumentOutOfRangeException(nameof(destination));
  }

  /// <summary>Writes <paramref name="value"/> to the start of <paramref name="destination"/> as big-endian, if it is long enough.</summary>
  /// <param name="destination">The bytes to write to.</param>
  /// <param name="value">The value to write.</param>
  /// <returns><see langword="true"/> when <paramref name="destination"/> held at least 4 bytes.</returns>
  public static bool TryWriteUInt32BigEndian(Span<byte> destination, uint value) {
    if (destination.Length < 4)
      return false;

    var bits = unchecked((uint)value);
    destination[3] = (byte)(bits >> 0);
    destination[2] = (byte)(bits >> 8);
    destination[1] = (byte)(bits >> 16);
    destination[0] = (byte)(bits >> 24);
    return true;
  }

  /// <summary>Reads a <see cref="uint"/> from the start of <paramref name="source"/> as little-endian.</summary>
  /// <param name="source">At least 4 bytes.</param>
  /// <returns>The value read.</returns>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="source"/> is shorter than 4 bytes.</exception>
  public static uint ReadUInt32LittleEndian(ReadOnlySpan<byte> source) {
    if (source.Length < 4)
      throw new ArgumentOutOfRangeException(nameof(source));
    return unchecked((uint)((uint)source[0] | ((uint)source[1] << 8) | ((uint)source[2] << 16) | ((uint)source[3] << 24)));
  }

  /// <summary>Reads a <see cref="uint"/> from the start of <paramref name="source"/> as little-endian, if it is long enough.</summary>
  /// <param name="source">The bytes to read.</param>
  /// <param name="value">The value read, or 0.</param>
  /// <returns><see langword="true"/> when <paramref name="source"/> held at least 4 bytes.</returns>
  public static bool TryReadUInt32LittleEndian(ReadOnlySpan<byte> source, out uint value) {
    if (source.Length < 4) {
      value = 0;
      return false;
    }

    value = ReadUInt32LittleEndian(source);
    return true;
  }

  /// <summary>Writes <paramref name="value"/> to the start of <paramref name="destination"/> as little-endian.</summary>
  /// <param name="destination">At least 4 bytes.</param>
  /// <param name="value">The value to write.</param>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="destination"/> is shorter than 4 bytes.</exception>
  public static void WriteUInt32LittleEndian(Span<byte> destination, uint value) {
    if (!TryWriteUInt32LittleEndian(destination, value))
      throw new ArgumentOutOfRangeException(nameof(destination));
  }

  /// <summary>Writes <paramref name="value"/> to the start of <paramref name="destination"/> as little-endian, if it is long enough.</summary>
  /// <param name="destination">The bytes to write to.</param>
  /// <param name="value">The value to write.</param>
  /// <returns><see langword="true"/> when <paramref name="destination"/> held at least 4 bytes.</returns>
  public static bool TryWriteUInt32LittleEndian(Span<byte> destination, uint value) {
    if (destination.Length < 4)
      return false;

    var bits = unchecked((uint)value);
    destination[0] = (byte)(bits >> 0);
    destination[1] = (byte)(bits >> 8);
    destination[2] = (byte)(bits >> 16);
    destination[3] = (byte)(bits >> 24);
    return true;
  }

  /// <summary>Reads a <see cref="long"/> from the start of <paramref name="source"/> as big-endian.</summary>
  /// <param name="source">At least 8 bytes.</param>
  /// <returns>The value read.</returns>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="source"/> is shorter than 8 bytes.</exception>
  public static long ReadInt64BigEndian(ReadOnlySpan<byte> source) {
    if (source.Length < 8)
      throw new ArgumentOutOfRangeException(nameof(source));
    return unchecked((long)((ulong)source[7] | ((ulong)source[6] << 8) | ((ulong)source[5] << 16) | ((ulong)source[4] << 24) | ((ulong)source[3] << 32) | ((ulong)source[2] << 40) | ((ulong)source[1] << 48) | ((ulong)source[0] << 56)));
  }

  /// <summary>Reads a <see cref="long"/> from the start of <paramref name="source"/> as big-endian, if it is long enough.</summary>
  /// <param name="source">The bytes to read.</param>
  /// <param name="value">The value read, or 0.</param>
  /// <returns><see langword="true"/> when <paramref name="source"/> held at least 8 bytes.</returns>
  public static bool TryReadInt64BigEndian(ReadOnlySpan<byte> source, out long value) {
    if (source.Length < 8) {
      value = 0;
      return false;
    }

    value = ReadInt64BigEndian(source);
    return true;
  }

  /// <summary>Writes <paramref name="value"/> to the start of <paramref name="destination"/> as big-endian.</summary>
  /// <param name="destination">At least 8 bytes.</param>
  /// <param name="value">The value to write.</param>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="destination"/> is shorter than 8 bytes.</exception>
  public static void WriteInt64BigEndian(Span<byte> destination, long value) {
    if (!TryWriteInt64BigEndian(destination, value))
      throw new ArgumentOutOfRangeException(nameof(destination));
  }

  /// <summary>Writes <paramref name="value"/> to the start of <paramref name="destination"/> as big-endian, if it is long enough.</summary>
  /// <param name="destination">The bytes to write to.</param>
  /// <param name="value">The value to write.</param>
  /// <returns><see langword="true"/> when <paramref name="destination"/> held at least 8 bytes.</returns>
  public static bool TryWriteInt64BigEndian(Span<byte> destination, long value) {
    if (destination.Length < 8)
      return false;

    var bits = unchecked((ulong)value);
    destination[7] = (byte)(bits >> 0);
    destination[6] = (byte)(bits >> 8);
    destination[5] = (byte)(bits >> 16);
    destination[4] = (byte)(bits >> 24);
    destination[3] = (byte)(bits >> 32);
    destination[2] = (byte)(bits >> 40);
    destination[1] = (byte)(bits >> 48);
    destination[0] = (byte)(bits >> 56);
    return true;
  }

  /// <summary>Reads a <see cref="long"/> from the start of <paramref name="source"/> as little-endian.</summary>
  /// <param name="source">At least 8 bytes.</param>
  /// <returns>The value read.</returns>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="source"/> is shorter than 8 bytes.</exception>
  public static long ReadInt64LittleEndian(ReadOnlySpan<byte> source) {
    if (source.Length < 8)
      throw new ArgumentOutOfRangeException(nameof(source));
    return unchecked((long)((ulong)source[0] | ((ulong)source[1] << 8) | ((ulong)source[2] << 16) | ((ulong)source[3] << 24) | ((ulong)source[4] << 32) | ((ulong)source[5] << 40) | ((ulong)source[6] << 48) | ((ulong)source[7] << 56)));
  }

  /// <summary>Reads a <see cref="long"/> from the start of <paramref name="source"/> as little-endian, if it is long enough.</summary>
  /// <param name="source">The bytes to read.</param>
  /// <param name="value">The value read, or 0.</param>
  /// <returns><see langword="true"/> when <paramref name="source"/> held at least 8 bytes.</returns>
  public static bool TryReadInt64LittleEndian(ReadOnlySpan<byte> source, out long value) {
    if (source.Length < 8) {
      value = 0;
      return false;
    }

    value = ReadInt64LittleEndian(source);
    return true;
  }

  /// <summary>Writes <paramref name="value"/> to the start of <paramref name="destination"/> as little-endian.</summary>
  /// <param name="destination">At least 8 bytes.</param>
  /// <param name="value">The value to write.</param>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="destination"/> is shorter than 8 bytes.</exception>
  public static void WriteInt64LittleEndian(Span<byte> destination, long value) {
    if (!TryWriteInt64LittleEndian(destination, value))
      throw new ArgumentOutOfRangeException(nameof(destination));
  }

  /// <summary>Writes <paramref name="value"/> to the start of <paramref name="destination"/> as little-endian, if it is long enough.</summary>
  /// <param name="destination">The bytes to write to.</param>
  /// <param name="value">The value to write.</param>
  /// <returns><see langword="true"/> when <paramref name="destination"/> held at least 8 bytes.</returns>
  public static bool TryWriteInt64LittleEndian(Span<byte> destination, long value) {
    if (destination.Length < 8)
      return false;

    var bits = unchecked((ulong)value);
    destination[0] = (byte)(bits >> 0);
    destination[1] = (byte)(bits >> 8);
    destination[2] = (byte)(bits >> 16);
    destination[3] = (byte)(bits >> 24);
    destination[4] = (byte)(bits >> 32);
    destination[5] = (byte)(bits >> 40);
    destination[6] = (byte)(bits >> 48);
    destination[7] = (byte)(bits >> 56);
    return true;
  }

  /// <summary>Reads a <see cref="ulong"/> from the start of <paramref name="source"/> as big-endian.</summary>
  /// <param name="source">At least 8 bytes.</param>
  /// <returns>The value read.</returns>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="source"/> is shorter than 8 bytes.</exception>
  public static ulong ReadUInt64BigEndian(ReadOnlySpan<byte> source) {
    if (source.Length < 8)
      throw new ArgumentOutOfRangeException(nameof(source));
    return unchecked((ulong)((ulong)source[7] | ((ulong)source[6] << 8) | ((ulong)source[5] << 16) | ((ulong)source[4] << 24) | ((ulong)source[3] << 32) | ((ulong)source[2] << 40) | ((ulong)source[1] << 48) | ((ulong)source[0] << 56)));
  }

  /// <summary>Reads a <see cref="ulong"/> from the start of <paramref name="source"/> as big-endian, if it is long enough.</summary>
  /// <param name="source">The bytes to read.</param>
  /// <param name="value">The value read, or 0.</param>
  /// <returns><see langword="true"/> when <paramref name="source"/> held at least 8 bytes.</returns>
  public static bool TryReadUInt64BigEndian(ReadOnlySpan<byte> source, out ulong value) {
    if (source.Length < 8) {
      value = 0;
      return false;
    }

    value = ReadUInt64BigEndian(source);
    return true;
  }

  /// <summary>Writes <paramref name="value"/> to the start of <paramref name="destination"/> as big-endian.</summary>
  /// <param name="destination">At least 8 bytes.</param>
  /// <param name="value">The value to write.</param>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="destination"/> is shorter than 8 bytes.</exception>
  public static void WriteUInt64BigEndian(Span<byte> destination, ulong value) {
    if (!TryWriteUInt64BigEndian(destination, value))
      throw new ArgumentOutOfRangeException(nameof(destination));
  }

  /// <summary>Writes <paramref name="value"/> to the start of <paramref name="destination"/> as big-endian, if it is long enough.</summary>
  /// <param name="destination">The bytes to write to.</param>
  /// <param name="value">The value to write.</param>
  /// <returns><see langword="true"/> when <paramref name="destination"/> held at least 8 bytes.</returns>
  public static bool TryWriteUInt64BigEndian(Span<byte> destination, ulong value) {
    if (destination.Length < 8)
      return false;

    var bits = unchecked((ulong)value);
    destination[7] = (byte)(bits >> 0);
    destination[6] = (byte)(bits >> 8);
    destination[5] = (byte)(bits >> 16);
    destination[4] = (byte)(bits >> 24);
    destination[3] = (byte)(bits >> 32);
    destination[2] = (byte)(bits >> 40);
    destination[1] = (byte)(bits >> 48);
    destination[0] = (byte)(bits >> 56);
    return true;
  }

  /// <summary>Reads a <see cref="ulong"/> from the start of <paramref name="source"/> as little-endian.</summary>
  /// <param name="source">At least 8 bytes.</param>
  /// <returns>The value read.</returns>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="source"/> is shorter than 8 bytes.</exception>
  public static ulong ReadUInt64LittleEndian(ReadOnlySpan<byte> source) {
    if (source.Length < 8)
      throw new ArgumentOutOfRangeException(nameof(source));
    return unchecked((ulong)((ulong)source[0] | ((ulong)source[1] << 8) | ((ulong)source[2] << 16) | ((ulong)source[3] << 24) | ((ulong)source[4] << 32) | ((ulong)source[5] << 40) | ((ulong)source[6] << 48) | ((ulong)source[7] << 56)));
  }

  /// <summary>Reads a <see cref="ulong"/> from the start of <paramref name="source"/> as little-endian, if it is long enough.</summary>
  /// <param name="source">The bytes to read.</param>
  /// <param name="value">The value read, or 0.</param>
  /// <returns><see langword="true"/> when <paramref name="source"/> held at least 8 bytes.</returns>
  public static bool TryReadUInt64LittleEndian(ReadOnlySpan<byte> source, out ulong value) {
    if (source.Length < 8) {
      value = 0;
      return false;
    }

    value = ReadUInt64LittleEndian(source);
    return true;
  }

  /// <summary>Writes <paramref name="value"/> to the start of <paramref name="destination"/> as little-endian.</summary>
  /// <param name="destination">At least 8 bytes.</param>
  /// <param name="value">The value to write.</param>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="destination"/> is shorter than 8 bytes.</exception>
  public static void WriteUInt64LittleEndian(Span<byte> destination, ulong value) {
    if (!TryWriteUInt64LittleEndian(destination, value))
      throw new ArgumentOutOfRangeException(nameof(destination));
  }

  /// <summary>Writes <paramref name="value"/> to the start of <paramref name="destination"/> as little-endian, if it is long enough.</summary>
  /// <param name="destination">The bytes to write to.</param>
  /// <param name="value">The value to write.</param>
  /// <returns><see langword="true"/> when <paramref name="destination"/> held at least 8 bytes.</returns>
  public static bool TryWriteUInt64LittleEndian(Span<byte> destination, ulong value) {
    if (destination.Length < 8)
      return false;

    var bits = unchecked((ulong)value);
    destination[0] = (byte)(bits >> 0);
    destination[1] = (byte)(bits >> 8);
    destination[2] = (byte)(bits >> 16);
    destination[3] = (byte)(bits >> 24);
    destination[4] = (byte)(bits >> 32);
    destination[5] = (byte)(bits >> 40);
    destination[6] = (byte)(bits >> 48);
    destination[7] = (byte)(bits >> 56);
    return true;
  }

}

#endif
