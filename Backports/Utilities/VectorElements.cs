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

// Element-wise semantics of the generic vector operators, for the frameworks whose own Vector64/128/256 lack them.
#if SUPPORTS_VECTOR128_WAVE1 && !SUPPORTS_VECTOR128_WAVE5

using System.Runtime.CompilerServices;
using MethodImplOptions = Utilities.MethodImplOptions;

namespace System.Runtime.Intrinsics;

internal static class VectorElements {

  /// <summary>Whether <typeparamref name="T"/> is an element type the generic vector types support.</summary>
  public static bool IsSupported<T>()
    => typeof(T) == typeof(byte)
       || typeof(T) == typeof(sbyte)
       || typeof(T) == typeof(short)
       || typeof(T) == typeof(ushort)
       || typeof(T) == typeof(int)
       || typeof(T) == typeof(uint)
       || typeof(T) == typeof(long)
       || typeof(T) == typeof(ulong)
       || typeof(T) == typeof(float)
       || typeof(T) == typeof(double)
       || typeof(T) == typeof(nint)
       || typeof(T) == typeof(nuint);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static void ThrowIfNotSupported<T>() {
    if (!IsSupported<T>())
      _ThrowNotSupported();
  }

  [MethodImpl(MethodImplOptions.NoInlining)]
  private static void _ThrowNotSupported() => throw new NotSupportedException("Specified type is not supported");

  [MethodImpl(MethodImplOptions.NoInlining)]
  private static void _ThrowIndexOutOfRange() => throw new ArgumentOutOfRangeException("index");

  [MethodImpl(MethodImplOptions.NoInlining)]
  private static void _ThrowStartIndexOutOfRange() => throw new ArgumentOutOfRangeException("startIndex", "Index was out of range. Must be non-negative and less than the size of the collection.");

  [MethodImpl(MethodImplOptions.NoInlining)]
  private static void _ThrowDestinationTooShort() => throw new ArgumentException("Destination is too short.", "destination");

  /// <summary>The element at <paramref name="index"/> of the <paramref name="count"/> elements starting at <paramref name="first"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static T GetElement<T>(ref T first, int count, int index) {
    ThrowIfNotSupported<T>();
    if ((uint)index >= (uint)count)
      _ThrowIndexOutOfRange();

    return Unsafe.Add(ref first, index);
  }

  /// <summary>Whether every element equals its counterpart; floating-point elements compare as numbers (NaN differs from itself, -0 equals +0).</summary>
  public static bool EqualsAll<T>(ref T left, ref T right, int count) {
    ThrowIfNotSupported<T>();
    for (var i = 0; i < count; ++i)
      if (!AreEqual(Unsafe.Add(ref left, i), Unsafe.Add(ref right, i)))
        return false;

    return true;
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool AreEqual<T>(T left, T right) {
    if (typeof(T) == typeof(float))
      return Unsafe.As<T, float>(ref left) == Unsafe.As<T, float>(ref right);
    if (typeof(T) == typeof(double))
      return Unsafe.As<T, double>(ref left) == Unsafe.As<T, double>(ref right);

    return Unsafe.SizeOf<T>() switch {
      1 => Unsafe.As<T, byte>(ref left) == Unsafe.As<T, byte>(ref right),
      2 => Unsafe.As<T, ushort>(ref left) == Unsafe.As<T, ushort>(ref right),
      4 => Unsafe.As<T, uint>(ref left) == Unsafe.As<T, uint>(ref right),
      _ => Unsafe.As<T, ulong>(ref left) == Unsafe.As<T, ulong>(ref right)
    };
  }

  /// <summary>Shifts each element left; the count is masked to the element's bit width, floating-point elements shift their bits.</summary>
  public static void ShiftLeft<T>(ref T values, int count, int shiftCount) {
    ThrowIfNotSupported<T>();
    for (var i = 0; i < count; ++i) {
      ref var value = ref Unsafe.Add(ref values, i);
      switch (Unsafe.SizeOf<T>()) {
        case 1: Unsafe.As<T, byte>(ref value) = (byte)(Unsafe.As<T, byte>(ref value) << (shiftCount & 7)); break;
        case 2: Unsafe.As<T, ushort>(ref value) = (ushort)(Unsafe.As<T, ushort>(ref value) << (shiftCount & 15)); break;
        case 4: Unsafe.As<T, uint>(ref value) <<= shiftCount; break;
        default: Unsafe.As<T, ulong>(ref value) <<= shiftCount; break;
      }
    }
  }

  /// <summary>Shifts each element right, filling with zeros; the count is masked to the element's bit width.</summary>
  public static void ShiftRightLogical<T>(ref T values, int count, int shiftCount) {
    ThrowIfNotSupported<T>();
    for (var i = 0; i < count; ++i) {
      ref var value = ref Unsafe.Add(ref values, i);
      switch (Unsafe.SizeOf<T>()) {
        case 1: Unsafe.As<T, byte>(ref value) = (byte)(Unsafe.As<T, byte>(ref value) >> (shiftCount & 7)); break;
        case 2: Unsafe.As<T, ushort>(ref value) = (ushort)(Unsafe.As<T, ushort>(ref value) >> (shiftCount & 15)); break;
        case 4: Unsafe.As<T, uint>(ref value) >>= shiftCount; break;
        default: Unsafe.As<T, ulong>(ref value) >>= shiftCount; break;
      }
    }
  }

  /// <summary>Shifts each element right, filling with the sign bit for signed and floating-point elements and with zeros for unsigned ones.</summary>
  public static void ShiftRightArithmetic<T>(ref T values, int count, int shiftCount) {
    if (typeof(T) == typeof(byte) || typeof(T) == typeof(ushort) || typeof(T) == typeof(uint) || typeof(T) == typeof(ulong) || typeof(T) == typeof(nuint)) {
      ShiftRightLogical(ref values, count, shiftCount);
      return;
    }

    ThrowIfNotSupported<T>();
    for (var i = 0; i < count; ++i) {
      ref var value = ref Unsafe.Add(ref values, i);
      switch (Unsafe.SizeOf<T>()) {
        case 1: Unsafe.As<T, sbyte>(ref value) = (sbyte)(Unsafe.As<T, sbyte>(ref value) >> (shiftCount & 7)); break;
        case 2: Unsafe.As<T, short>(ref value) = (short)(Unsafe.As<T, short>(ref value) >> (shiftCount & 15)); break;
        case 4: Unsafe.As<T, int>(ref value) >>= shiftCount; break;
        default: Unsafe.As<T, long>(ref value) >>= shiftCount; break;
      }
    }
  }

  /// <summary>Copies <paramref name="count"/> elements to <paramref name="destination"/>; a <see langword="null"/> array throws <see cref="NullReferenceException"/>, as the framework does.</summary>
  public static void CopyTo<T>(ref T values, int count, T[] destination) {
    ThrowIfNotSupported<T>();
    if (destination.Length < count)
      _ThrowDestinationTooShort();

    Unsafe.CopyBlockUnaligned(ref Unsafe.As<T, byte>(ref destination[0]), ref Unsafe.As<T, byte>(ref values), (uint)(count * Unsafe.SizeOf<T>()));
  }

  /// <summary>Copies <paramref name="count"/> elements to <paramref name="destination"/> from <paramref name="startIndex"/> on.</summary>
  public static void CopyTo<T>(ref T values, int count, T[] destination, int startIndex) {
    ThrowIfNotSupported<T>();
    if ((uint)startIndex >= (uint)destination.Length)
      _ThrowStartIndexOutOfRange();
    if (destination.Length - startIndex < count)
      _ThrowDestinationTooShort();

    Unsafe.CopyBlockUnaligned(ref Unsafe.As<T, byte>(ref destination[startIndex]), ref Unsafe.As<T, byte>(ref values), (uint)(count * Unsafe.SizeOf<T>()));
  }

  /// <summary>Copies <paramref name="count"/> elements to <paramref name="destination"/>, or returns <see langword="false"/> when it is too short.</summary>
  public static bool TryCopyTo<T>(ref T values, int count, Span<T> destination) {
    ThrowIfNotSupported<T>();
    if ((uint)destination.Length < (uint)count)
      return false;

    Unsafe.CopyBlockUnaligned(ref Unsafe.As<T, byte>(ref Runtime.InteropServices.MemoryMarshal.GetReference(destination)), ref Unsafe.As<T, byte>(ref values), (uint)(count * Unsafe.SizeOf<T>()));
    return true;
  }

  /// <summary>Copies <paramref name="count"/> elements to <paramref name="destination"/>, throwing when it is too short.</summary>
  public static void CopyTo<T>(ref T values, int count, Span<T> destination) {
    if (!TryCopyTo(ref values, count, destination))
      _ThrowDestinationTooShort();
  }

  /// <summary>Sets each of the <paramref name="count"/> elements to its index.</summary>
  public static void FillIndices<T>(ref T values, int count) {
    ThrowIfNotSupported<T>();
    for (var i = 0; i < count; ++i) {
      ref var value = ref Unsafe.Add(ref values, i);
      if (typeof(T) == typeof(float))
        Unsafe.As<T, float>(ref value) = i;
      else if (typeof(T) == typeof(double))
        Unsafe.As<T, double>(ref value) = i;
      else
        switch (Unsafe.SizeOf<T>()) {
          case 1: Unsafe.As<T, byte>(ref value) = (byte)i; break;
          case 2: Unsafe.As<T, ushort>(ref value) = (ushort)i; break;
          case 4: Unsafe.As<T, uint>(ref value) = (uint)i; break;
          default: Unsafe.As<T, ulong>(ref value) = (ulong)i; break;
        }
    }
  }

}

#endif
