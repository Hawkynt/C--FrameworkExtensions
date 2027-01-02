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

// Element-wise semantics of the members .NET 10 added to Vector64/128/256/512, shared by all four widths.
#if !SUPPORTS_VECTOR128STATIC_WAVE6

using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.X86;
using MethodImplOptions = Utilities.MethodImplOptions;

namespace System.Runtime.Intrinsics;

internal static partial class VectorElements {

  #region search

  /// <summary>One bit for each element that equals <paramref name="value"/>, the first element in the lowest bit; floating-point elements compare as numbers.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static ulong EqualsMask<T>(Vector64<T> vector, T value) where T : struct
#if SUPPORTS_VECTOR64STATIC_WAVE3
    => Vector64.ExtractMostSignificantBits(Vector64.Equals(vector, Vector64.Create(value)));
#else
    => _EqualsMask(ref Unsafe.As<Vector64<T>, T>(ref vector), Vector64<T>.Count, value);
#endif

  /// <inheritdoc cref="EqualsMask{T}(Vector64{T},T)"/>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static ulong EqualsMask<T>(Vector128<T> vector, T value) where T : struct {
#if SUPPORTS_VECTOR128STATIC_WAVE3
    return Vector128.ExtractMostSignificantBits(Vector128.Equals(vector, Vector128.Create(value)));
#else
#if SUPPORTS_VECTOR128STATIC_WAVE1
    if (Sse41.IsSupported)
      return _EqualsMaskSse(vector, value);

#endif
    return _EqualsMask(ref Unsafe.As<Vector128<T>, T>(ref vector), Vector128<T>.Count, value);
#endif
  }

  /// <inheritdoc cref="EqualsMask{T}(Vector64{T},T)"/>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static ulong EqualsMask<T>(Vector256<T> vector, T value) where T : struct {
#if SUPPORTS_VECTOR256STATIC_WAVE3
    return Vector256.ExtractMostSignificantBits(Vector256.Equals(vector, Vector256.Create(value)));
#else
#if SUPPORTS_VECTOR256STATIC_WAVE1
    if (Sse41.IsSupported)
      return _EqualsMaskSse(Unsafe.As<Vector256<T>, Vector128<T>>(ref vector), value) | (_EqualsMaskSse(Unsafe.Add(ref Unsafe.As<Vector256<T>, Vector128<T>>(ref vector), 1), value) << Vector128<T>.Count);

#endif
    return _EqualsMask(ref Unsafe.As<Vector256<T>, T>(ref vector), Vector256<T>.Count, value);
#endif
  }

  /// <inheritdoc cref="EqualsMask{T}(Vector64{T},T)"/>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static ulong EqualsMask<T>(Vector512<T> vector, T value) where T : struct
#if SUPPORTS_VECTOR512STATIC_WAVE1
    => Vector512.ExtractMostSignificantBits(Vector512.Equals(vector, Vector512.Create(value)));
#else
    => _EqualsMask(ref Unsafe.As<Vector512<T>, T>(ref vector), Vector512<T>.Count, value);
#endif

  /// <summary>One bit for each element with all bits set, the first element in the lowest bit; a NaN only counts if all its bits are set.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static ulong AllBitsSetMask<T>(Vector64<T> vector) where T : struct
#if SUPPORTS_VECTOR64STATIC_WAVE3
    => typeof(T) == typeof(float) ? EqualsMask(vector.AsInt32(), -1)
      : typeof(T) == typeof(double) ? EqualsMask(vector.AsInt64(), -1L)
      : EqualsMask(vector, Scalar<T>.AllBitsSet);
#else
    => _AllBitsSetMask(ref Unsafe.As<Vector64<T>, T>(ref vector), Vector64<T>.Count);
#endif

  /// <inheritdoc cref="AllBitsSetMask{T}(Vector64{T})"/>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static ulong AllBitsSetMask<T>(Vector128<T> vector) where T : struct
#if SUPPORTS_VECTOR128STATIC_WAVE3
    => typeof(T) == typeof(float) ? EqualsMask(vector.AsInt32(), -1)
      : typeof(T) == typeof(double) ? EqualsMask(vector.AsInt64(), -1L)
      : EqualsMask(vector, Scalar<T>.AllBitsSet);
#elif SUPPORTS_VECTOR128STATIC_WAVE1
    => typeof(T) == typeof(float) ? EqualsMask(vector.AsUInt32(), uint.MaxValue)
      : typeof(T) == typeof(double) ? EqualsMask(vector.AsUInt64(), ulong.MaxValue)
      : EqualsMask(vector, Scalar<T>.AllBitsSet);
#else
    => _AllBitsSetMask(ref Unsafe.As<Vector128<T>, T>(ref vector), Vector128<T>.Count);
#endif

  /// <inheritdoc cref="AllBitsSetMask{T}(Vector64{T})"/>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static ulong AllBitsSetMask<T>(Vector256<T> vector) where T : struct
#if SUPPORTS_VECTOR256STATIC_WAVE3
    => typeof(T) == typeof(float) ? EqualsMask(vector.AsInt32(), -1)
      : typeof(T) == typeof(double) ? EqualsMask(vector.AsInt64(), -1L)
      : EqualsMask(vector, Scalar<T>.AllBitsSet);
#elif SUPPORTS_VECTOR256STATIC_WAVE1
    => typeof(T) == typeof(float) ? EqualsMask(vector.AsUInt32(), uint.MaxValue)
      : typeof(T) == typeof(double) ? EqualsMask(vector.AsUInt64(), ulong.MaxValue)
      : EqualsMask(vector, Scalar<T>.AllBitsSet);
#else
    => _AllBitsSetMask(ref Unsafe.As<Vector256<T>, T>(ref vector), Vector256<T>.Count);
#endif

  /// <inheritdoc cref="AllBitsSetMask{T}(Vector64{T})"/>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static ulong AllBitsSetMask<T>(Vector512<T> vector) where T : struct
#if SUPPORTS_VECTOR512STATIC_WAVE1
    => typeof(T) == typeof(float) ? EqualsMask(vector.AsInt32(), -1)
      : typeof(T) == typeof(double) ? EqualsMask(vector.AsInt64(), -1L)
      : EqualsMask(vector, Scalar<T>.AllBitsSet);
#else
    => _AllBitsSetMask(ref Unsafe.As<Vector512<T>, T>(ref vector), Vector512<T>.Count);
#endif

  /// <summary>The mask of a vector all of whose <paramref name="count"/> elements match.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static ulong FullMask(int count) => ulong.MaxValue >> (64 - count);

  /// <summary>The index of the first matching element, or -1.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static int FirstIndex(ulong mask) => mask == 0 ? -1 : Numerics.BitOperations.TrailingZeroCount(mask);

  /// <summary>The index of the last matching element, or -1.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static int LastIndex(ulong mask) => mask == 0 ? -1 : 63 - Numerics.BitOperations.LeadingZeroCount(mask);

#if SUPPORTS_VECTOR128STATIC_WAVE1 && !SUPPORTS_VECTOR128STATIC_WAVE3
  // The frameworks that have Vector128 but not yet its Equals have the processor's instructions for it.
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static ulong _EqualsMaskSse<T>(Vector128<T> vector, T value) where T : struct {
    if (typeof(T) == typeof(float))
      return (uint)Sse.MoveMask(Sse.CompareEqual(vector.AsSingle(), Vector128.Create(Unsafe.As<T, float>(ref value))));
    if (typeof(T) == typeof(double))
      return (uint)Sse2.MoveMask(Sse2.CompareEqual(vector.AsDouble(), Vector128.Create(Unsafe.As<T, double>(ref value))));
    if (typeof(T) == typeof(byte) || typeof(T) == typeof(sbyte))
      return (uint)Sse2.MoveMask(Sse2.CompareEqual(vector.AsByte(), Vector128.Create(Unsafe.As<T, byte>(ref value))));
    if (typeof(T) == typeof(short) || typeof(T) == typeof(ushort))
      return (uint)Sse2.MoveMask(Sse2.PackSignedSaturate(Sse2.CompareEqual(vector.AsInt16(), Vector128.Create(Unsafe.As<T, short>(ref value))), Vector128<short>.Zero));
    if (Vector128<T>.Count == 4)
      return (uint)Sse.MoveMask(Sse2.CompareEqual(vector.AsInt32(), Vector128.Create(Unsafe.As<T, int>(ref value))).AsSingle());

    return (uint)Sse2.MoveMask(Sse41.CompareEqual(vector.AsInt64(), Vector128.Create(Unsafe.As<T, long>(ref value))).AsDouble());
  }
#endif

  // The element type is looked at once, before the loop: older JIT compilers do not resolve it in advance.
  private static ulong _EqualsMask<T>(ref T first, int count, T value) {
    if (typeof(T) == typeof(float))
      return _EqualsMask(ref Unsafe.As<T, float>(ref first), count, Unsafe.As<T, float>(ref value));
    if (typeof(T) == typeof(double))
      return _EqualsMask(ref Unsafe.As<T, double>(ref first), count, Unsafe.As<T, double>(ref value));
    if (typeof(T) != typeof(Half))
      switch (Unsafe.SizeOf<T>()) {
        case 1: return _EqualsMask(ref Unsafe.As<T, byte>(ref first), count, Unsafe.As<T, byte>(ref value));
        case 2: return _EqualsMask(ref Unsafe.As<T, ushort>(ref first), count, Unsafe.As<T, ushort>(ref value));
        case 4: return _EqualsMask(ref Unsafe.As<T, uint>(ref first), count, Unsafe.As<T, uint>(ref value));
        case 8: return _EqualsMask(ref Unsafe.As<T, ulong>(ref first), count, Unsafe.As<T, ulong>(ref value));
      }

    var result = 0UL;
    for (var i = 0; i < count; ++i)
      if (AreEqual(Unsafe.Add(ref first, i), value))
        result |= 1UL << i;

    return result;
  }

  private static ulong _EqualsMask(ref float first, int count, float value) {
    var result = 0UL;
    for (var i = count - 1; i >= 0; --i)
      result = (result << 1) | (Unsafe.Add(ref first, i) == value ? 1UL : 0UL);

    return result;
  }

  private static ulong _EqualsMask(ref double first, int count, double value) {
    var result = 0UL;
    for (var i = count - 1; i >= 0; --i)
      result = (result << 1) | (Unsafe.Add(ref first, i) == value ? 1UL : 0UL);

    return result;
  }

  private static ulong _EqualsMask(ref byte first, int count, byte value) {
    var result = 0UL;
    for (var i = count - 1; i >= 0; --i)
      result = (result << 1) | (Unsafe.Add(ref first, i) == value ? 1UL : 0UL);

    return result;
  }

  private static ulong _EqualsMask(ref ushort first, int count, ushort value) {
    var result = 0UL;
    for (var i = count - 1; i >= 0; --i)
      result = (result << 1) | (Unsafe.Add(ref first, i) == value ? 1UL : 0UL);

    return result;
  }

  private static ulong _EqualsMask(ref uint first, int count, uint value) {
    var result = 0UL;
    for (var i = count - 1; i >= 0; --i)
      result = (result << 1) | (Unsafe.Add(ref first, i) == value ? 1UL : 0UL);

    return result;
  }

  private static ulong _EqualsMask(ref ulong first, int count, ulong value) {
    var result = 0UL;
    for (var i = count - 1; i >= 0; --i)
      result = (result << 1) | (Unsafe.Add(ref first, i) == value ? 1UL : 0UL);

    return result;
  }

  private static ulong _AllBitsSetMask<T>(ref T first, int count) {
    switch (Unsafe.SizeOf<T>()) {
      case 1: return _EqualsMask(ref Unsafe.As<T, byte>(ref first), count, byte.MaxValue);
      case 2: return _EqualsMask(ref Unsafe.As<T, ushort>(ref first), count, ushort.MaxValue);
      case 4: return _EqualsMask(ref Unsafe.As<T, uint>(ref first), count, uint.MaxValue);
      case 8: return _EqualsMask(ref Unsafe.As<T, ulong>(ref first), count, ulong.MaxValue);
    }

    var result = 0UL;
    for (var i = 0; i < count; ++i) {
      ref var element = ref Unsafe.Add(ref first, i);
      if ((_Low(ref element) & _High(ref element)) == ulong.MaxValue)
        result |= 1UL << i;
    }

    return result;
  }

  /// <summary>Whether two elements are the same number: NaN differs from itself, -0 equals +0.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool AreEqual<T>(T left, T right) {
    if (typeof(T) == typeof(float))
      return Unsafe.As<T, float>(ref left) == Unsafe.As<T, float>(ref right);
    if (typeof(T) == typeof(double))
      return Unsafe.As<T, double>(ref left) == Unsafe.As<T, double>(ref right);
    if (typeof(T) == typeof(Half))
      return Unsafe.As<T, Half>(ref left) == Unsafe.As<T, Half>(ref right);

    return Unsafe.SizeOf<T>() switch {
      1 => Unsafe.As<T, byte>(ref left) == Unsafe.As<T, byte>(ref right),
      2 => Unsafe.As<T, ushort>(ref left) == Unsafe.As<T, ushort>(ref right),
      4 => Unsafe.As<T, uint>(ref left) == Unsafe.As<T, uint>(ref right),
      8 => Unsafe.As<T, ulong>(ref left) == Unsafe.As<T, ulong>(ref right),
      _ => _Low(ref left) == _Low(ref right) && _High(ref left) == _High(ref right)
    };
  }

  /// <summary>The first half of an element of 16 bytes.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static ulong _Low<T>(ref T element) => Unsafe.As<T, ulong>(ref element);

  /// <summary>The second half of an element of 16 bytes.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static ulong _High<T>(ref T element) => Unsafe.Add(ref Unsafe.As<T, ulong>(ref element), 1);

  #endregion

  #region classification

  /// <summary>A question about the bits of a single element.</summary>
  public interface IElementTest {

    /// <summary>Answers for a floating-point element.</summary>
    /// <param name="bits">The bits of the element.</param>
    /// <param name="exponentMask">The bits of the exponent; a finite number never has all of them set.</param>
    /// <param name="fractionBits">The number of bits below the exponent.</param>
    bool TestFloat(ulong bits, ulong exponentMask, int fractionBits);

    /// <summary>Answers for a whole number.</summary>
    bool TestInteger(bool isZero, bool isOdd);
  }

  public readonly struct IsFinite : IElementTest {
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TestFloat(ulong bits, ulong exponentMask, int fractionBits) => (bits & exponentMask) != exponentMask;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TestInteger(bool isZero, bool isOdd) => true;
  }

  public readonly struct IsInfinity : IElementTest {
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TestFloat(ulong bits, ulong exponentMask, int fractionBits) => _Magnitude(bits, exponentMask, fractionBits) == exponentMask;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TestInteger(bool isZero, bool isOdd) => false;
  }

  public readonly struct IsNegativeInfinity : IElementTest {
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TestFloat(ulong bits, ulong exponentMask, int fractionBits) => bits != exponentMask && _Magnitude(bits, exponentMask, fractionBits) == exponentMask;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TestInteger(bool isZero, bool isOdd) => false;
  }

  public readonly struct IsNormal : IElementTest {
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TestFloat(ulong bits, ulong exponentMask, int fractionBits) {
      var exponent = bits & exponentMask;
      return exponent != 0 && exponent != exponentMask;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TestInteger(bool isZero, bool isOdd) => !isZero;
  }

  public readonly struct IsSubnormal : IElementTest {
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TestFloat(ulong bits, ulong exponentMask, int fractionBits) => (bits & exponentMask) == 0 && _Magnitude(bits, exponentMask, fractionBits) != 0;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TestInteger(bool isZero, bool isOdd) => false;
  }

  public readonly struct IsInteger : IElementTest {
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TestFloat(ulong bits, ulong exponentMask, int fractionBits) => _IsInteger(bits, exponentMask, fractionBits, out _);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TestInteger(bool isZero, bool isOdd) => true;
  }

  public readonly struct IsEvenInteger : IElementTest {
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TestFloat(ulong bits, ulong exponentMask, int fractionBits) => _IsInteger(bits, exponentMask, fractionBits, out var isOdd) && !isOdd;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TestInteger(bool isZero, bool isOdd) => !isOdd;
  }

  public readonly struct IsOddInteger : IElementTest {
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TestFloat(ulong bits, ulong exponentMask, int fractionBits) => _IsInteger(bits, exponentMask, fractionBits, out var isOdd) && isOdd;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TestInteger(bool isZero, bool isOdd) => isOdd;
  }

  /// <summary>Sets all bits of each element that passes the test and clears those of the others.</summary>
  public static TVector Classify<TVector, T, TTest>(TVector vector, int count) where TVector : struct where TTest : struct, IElementTest {
    ref var first = ref Unsafe.As<TVector, T>(ref vector);
    var allBitsSet = Scalar<T>.AllBitsSet;
    for (var i = 0; i < count; ++i) {
      ref var element = ref Unsafe.Add(ref first, i);
      element = _Test<T, TTest>(element) ? allBitsSet : default;
    }

    return vector;
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static bool _Test<T, TTest>(T element) where TTest : struct, IElementTest {
    if (typeof(T) == typeof(float))
      return default(TTest).TestFloat(Unsafe.As<T, uint>(ref element), 0x7F800000, 23);
    if (typeof(T) == typeof(double))
      return default(TTest).TestFloat(Unsafe.As<T, ulong>(ref element), 0x7FF0000000000000, 52);
    if (typeof(T) == typeof(Half))
      return default(TTest).TestFloat(Unsafe.As<T, ushort>(ref element), 0x7C00, 10);

    var bits = Unsafe.SizeOf<T>() switch {
      1 => Unsafe.As<T, byte>(ref element),
      2 => Unsafe.As<T, ushort>(ref element),
      4 => Unsafe.As<T, uint>(ref element),
      _ => Unsafe.As<T, ulong>(ref element)
    };
    return default(TTest).TestInteger(bits == 0 && (Unsafe.SizeOf<T>() != 16 || _High(ref element) == 0), (bits & 1) != 0);
  }

  /// <summary>The bits without the sign.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static ulong _Magnitude(ulong bits, ulong exponentMask, int fractionBits) => bits & (exponentMask | ((1UL << fractionBits) - 1));

  /// <summary>Whether a floating-point number has no fraction; <paramref name="isOdd"/> is only of use if it has none.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static bool _IsInteger(ulong bits, ulong exponentMask, int fractionBits, out bool isOdd) {
    isOdd = false;
    var exponent = (int)((bits & exponentMask) >> fractionBits);
    var maximum = (int)(exponentMask >> fractionBits);
    if (exponent == maximum)
      return false;

    // the number of bits behind the binary point
    var places = fractionBits + (maximum >> 1) - exponent;
    if (places < 0)
      return true;
    if (places > fractionBits)
      return _Magnitude(bits, exponentMask, fractionBits) == 0;

    var significand = (bits & ((1UL << fractionBits) - 1)) | (1UL << fractionBits);
    isOdd = ((significand >> places) & 1) != 0;
    return (significand & ((1UL << places) - 1)) == 0;
  }

  #endregion

  #region saturation

  /// <summary>Adds element by element; a whole number that leaves the range of its type becomes the smallest or largest one.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> AddSaturate<T>(Vector64<T> left, Vector64<T> right) where T : struct {
#if SUPPORTS_VECTOR64STATIC_WAVE3
    var result = left + right;
    if (typeof(T) == typeof(float) || typeof(T) == typeof(double))
      return result;
    if (Scalar<T>.IsUnsigned)
      return result | Vector64.LessThan(result, left);

    // the sign is wrong where both operands have the other one
    var isOutOfRange = Vector64.LessThan((left ^ result) & (right ^ result), Vector64<T>.Zero);
    var limit = Vector64.LessThan(left, Vector64<T>.Zero) ^ ~(Vector64<T>.AllBitsSet << (Unsafe.SizeOf<T>() * 8 - 1));
    return Vector64.ConditionalSelect(isOutOfRange, limit, result);
#else
    _AddSaturate(ref Unsafe.As<Vector64<T>, T>(ref left), ref Unsafe.As<Vector64<T>, T>(ref right), Vector64<T>.Count);
    return left;
#endif
  }

  /// <inheritdoc cref="AddSaturate{T}(Vector64{T},Vector64{T})"/>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector128<T> AddSaturate<T>(Vector128<T> left, Vector128<T> right) where T : struct {
#if SUPPORTS_VECTOR128STATIC_WAVE3
    var result = left + right;
    if (typeof(T) == typeof(float) || typeof(T) == typeof(double))
      return result;
    if (Scalar<T>.IsUnsigned)
      return result | Vector128.LessThan(result, left);

    // the sign is wrong where both operands have the other one
    var isOutOfRange = Vector128.LessThan((left ^ result) & (right ^ result), Vector128<T>.Zero);
    var limit = Vector128.LessThan(left, Vector128<T>.Zero) ^ ~(Vector128<T>.AllBitsSet << (Unsafe.SizeOf<T>() * 8 - 1));
    return Vector128.ConditionalSelect(isOutOfRange, limit, result);
#else
    _AddSaturate(ref Unsafe.As<Vector128<T>, T>(ref left), ref Unsafe.As<Vector128<T>, T>(ref right), Vector128<T>.Count);
    return left;
#endif
  }

  /// <inheritdoc cref="AddSaturate{T}(Vector64{T},Vector64{T})"/>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector256<T> AddSaturate<T>(Vector256<T> left, Vector256<T> right) where T : struct {
#if SUPPORTS_VECTOR256STATIC_WAVE3
    var result = left + right;
    if (typeof(T) == typeof(float) || typeof(T) == typeof(double))
      return result;
    if (Scalar<T>.IsUnsigned)
      return result | Vector256.LessThan(result, left);

    // the sign is wrong where both operands have the other one
    var isOutOfRange = Vector256.LessThan((left ^ result) & (right ^ result), Vector256<T>.Zero);
    var limit = Vector256.LessThan(left, Vector256<T>.Zero) ^ ~(Vector256<T>.AllBitsSet << (Unsafe.SizeOf<T>() * 8 - 1));
    return Vector256.ConditionalSelect(isOutOfRange, limit, result);
#else
    _AddSaturate(ref Unsafe.As<Vector256<T>, T>(ref left), ref Unsafe.As<Vector256<T>, T>(ref right), Vector256<T>.Count);
    return left;
#endif
  }

  /// <inheritdoc cref="AddSaturate{T}(Vector64{T},Vector64{T})"/>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector512<T> AddSaturate<T>(Vector512<T> left, Vector512<T> right) where T : struct {
#if SUPPORTS_VECTOR512STATIC_WAVE1
    var result = left + right;
    if (typeof(T) == typeof(float) || typeof(T) == typeof(double))
      return result;
    if (Scalar<T>.IsUnsigned)
      return result | Vector512.LessThan(result, left);

    // the sign is wrong where both operands have the other one
    var isOutOfRange = Vector512.LessThan((left ^ result) & (right ^ result), Vector512<T>.Zero);
    var limit = Vector512.LessThan(left, Vector512<T>.Zero) ^ ~(Vector512<T>.AllBitsSet << (Unsafe.SizeOf<T>() * 8 - 1));
    return Vector512.ConditionalSelect(isOutOfRange, limit, result);
#else
    _AddSaturate(ref Unsafe.As<Vector512<T>, T>(ref left), ref Unsafe.As<Vector512<T>, T>(ref right), Vector512<T>.Count);
    return left;
#endif
  }

  /// <summary>Subtracts element by element; a whole number that leaves the range of its type becomes the smallest or largest one.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> SubtractSaturate<T>(Vector64<T> left, Vector64<T> right) where T : struct {
#if SUPPORTS_VECTOR64STATIC_WAVE3
    var result = left - right;
    if (typeof(T) == typeof(float) || typeof(T) == typeof(double))
      return result;
    if (Scalar<T>.IsUnsigned)
      return Vector64.AndNot(result, Vector64.LessThan(left, right));

    // the sign is wrong where the operands have different ones and the result does not have that of the left one
    var isOutOfRange = Vector64.LessThan((left ^ right) & (left ^ result), Vector64<T>.Zero);
    var limit = Vector64.LessThan(left, Vector64<T>.Zero) ^ ~(Vector64<T>.AllBitsSet << (Unsafe.SizeOf<T>() * 8 - 1));
    return Vector64.ConditionalSelect(isOutOfRange, limit, result);
#else
    _SubtractSaturate(ref Unsafe.As<Vector64<T>, T>(ref left), ref Unsafe.As<Vector64<T>, T>(ref right), Vector64<T>.Count);
    return left;
#endif
  }

  /// <inheritdoc cref="SubtractSaturate{T}(Vector64{T},Vector64{T})"/>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector128<T> SubtractSaturate<T>(Vector128<T> left, Vector128<T> right) where T : struct {
#if SUPPORTS_VECTOR128STATIC_WAVE3
    var result = left - right;
    if (typeof(T) == typeof(float) || typeof(T) == typeof(double))
      return result;
    if (Scalar<T>.IsUnsigned)
      return Vector128.AndNot(result, Vector128.LessThan(left, right));

    // the sign is wrong where the operands have different ones and the result does not have that of the left one
    var isOutOfRange = Vector128.LessThan((left ^ right) & (left ^ result), Vector128<T>.Zero);
    var limit = Vector128.LessThan(left, Vector128<T>.Zero) ^ ~(Vector128<T>.AllBitsSet << (Unsafe.SizeOf<T>() * 8 - 1));
    return Vector128.ConditionalSelect(isOutOfRange, limit, result);
#else
    _SubtractSaturate(ref Unsafe.As<Vector128<T>, T>(ref left), ref Unsafe.As<Vector128<T>, T>(ref right), Vector128<T>.Count);
    return left;
#endif
  }

  /// <inheritdoc cref="SubtractSaturate{T}(Vector64{T},Vector64{T})"/>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector256<T> SubtractSaturate<T>(Vector256<T> left, Vector256<T> right) where T : struct {
#if SUPPORTS_VECTOR256STATIC_WAVE3
    var result = left - right;
    if (typeof(T) == typeof(float) || typeof(T) == typeof(double))
      return result;
    if (Scalar<T>.IsUnsigned)
      return Vector256.AndNot(result, Vector256.LessThan(left, right));

    // the sign is wrong where the operands have different ones and the result does not have that of the left one
    var isOutOfRange = Vector256.LessThan((left ^ right) & (left ^ result), Vector256<T>.Zero);
    var limit = Vector256.LessThan(left, Vector256<T>.Zero) ^ ~(Vector256<T>.AllBitsSet << (Unsafe.SizeOf<T>() * 8 - 1));
    return Vector256.ConditionalSelect(isOutOfRange, limit, result);
#else
    _SubtractSaturate(ref Unsafe.As<Vector256<T>, T>(ref left), ref Unsafe.As<Vector256<T>, T>(ref right), Vector256<T>.Count);
    return left;
#endif
  }

  /// <inheritdoc cref="SubtractSaturate{T}(Vector64{T},Vector64{T})"/>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector512<T> SubtractSaturate<T>(Vector512<T> left, Vector512<T> right) where T : struct {
#if SUPPORTS_VECTOR512STATIC_WAVE1
    var result = left - right;
    if (typeof(T) == typeof(float) || typeof(T) == typeof(double))
      return result;
    if (Scalar<T>.IsUnsigned)
      return Vector512.AndNot(result, Vector512.LessThan(left, right));

    // the sign is wrong where the operands have different ones and the result does not have that of the left one
    var isOutOfRange = Vector512.LessThan((left ^ right) & (left ^ result), Vector512<T>.Zero);
    var limit = Vector512.LessThan(left, Vector512<T>.Zero) ^ ~(Vector512<T>.AllBitsSet << (Unsafe.SizeOf<T>() * 8 - 1));
    return Vector512.ConditionalSelect(isOutOfRange, limit, result);
#else
    _SubtractSaturate(ref Unsafe.As<Vector512<T>, T>(ref left), ref Unsafe.As<Vector512<T>, T>(ref right), Vector512<T>.Count);
    return left;
#endif
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static void _AddSaturate<T>(ref T left, ref T right, int count) {
    for (var i = 0; i < count; ++i) {
      ref var element = ref Unsafe.Add(ref left, i);
      element = Scalar<T>.AddSaturate(element, Unsafe.Add(ref right, i));
    }
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static void _SubtractSaturate<T>(ref T left, ref T right, int count) {
    for (var i = 0; i < count; ++i) {
      ref var element = ref Unsafe.Add(ref left, i);
      element = Scalar<T>.SubtractSaturate(element, Unsafe.Add(ref right, i));
    }
  }

  /// <summary>Converts the elements of both vectors to the type of half their size; what does not fit becomes its smallest or largest value.</summary>
  public static TResult NarrowWithSaturation<TSource, TFrom, TResult, TTo>(TSource lower, TSource upper) where TSource : struct where TResult : struct {
    TResult result = default;
    ref var source = ref Unsafe.As<TSource, TFrom>(ref lower);
    ref var secondSource = ref Unsafe.As<TSource, TFrom>(ref upper);
    ref var target = ref Unsafe.As<TResult, TTo>(ref result);
    var count = Unsafe.SizeOf<TSource>() / Unsafe.SizeOf<TFrom>();
    for (var i = 0; i < count; ++i) {
      Unsafe.Add(ref target, i) = _Narrow<TFrom, TTo>(Unsafe.Add(ref source, i));
      Unsafe.Add(ref target, count + i) = _Narrow<TFrom, TTo>(Unsafe.Add(ref secondSource, i));
    }

    return result;
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static TTo _Narrow<TFrom, TTo>(TFrom value) {
    if (typeof(TFrom) == typeof(short)) {
      var result = (sbyte)Math.Max(sbyte.MinValue, Math.Min(sbyte.MaxValue, Unsafe.As<TFrom, short>(ref value)));
      return Unsafe.As<sbyte, TTo>(ref result);
    }

    if (typeof(TFrom) == typeof(ushort)) {
      var result = (byte)Math.Min(byte.MaxValue, Unsafe.As<TFrom, ushort>(ref value));
      return Unsafe.As<byte, TTo>(ref result);
    }

    if (typeof(TFrom) == typeof(int)) {
      var result = (short)Math.Max(short.MinValue, Math.Min(short.MaxValue, Unsafe.As<TFrom, int>(ref value)));
      return Unsafe.As<short, TTo>(ref result);
    }

    if (typeof(TFrom) == typeof(uint)) {
      var result = (ushort)Math.Min(ushort.MaxValue, Unsafe.As<TFrom, uint>(ref value));
      return Unsafe.As<ushort, TTo>(ref result);
    }

    if (typeof(TFrom) == typeof(long)) {
      var result = (int)Math.Max(int.MinValue, Math.Min(int.MaxValue, Unsafe.As<TFrom, long>(ref value)));
      return Unsafe.As<int, TTo>(ref result);
    }

    if (typeof(TFrom) == typeof(ulong)) {
      var result = (uint)Math.Min(uint.MaxValue, Unsafe.As<TFrom, ulong>(ref value));
      return Unsafe.As<uint, TTo>(ref result);
    }

    // a double too large for a float becomes infinity
    var single = (float)Unsafe.As<TFrom, double>(ref value);
    return Unsafe.As<float, TTo>(ref single);
  }

  #endregion

}

#endif
