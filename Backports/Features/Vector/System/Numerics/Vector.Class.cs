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

#if !(SUPPORTS_VECTOR || OFFICIAL_VECTOR)

using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics;
using MethodImplOptions = Utilities.MethodImplOptions;

namespace System.Numerics;

/// <summary>
/// Provides a collection of static convenience methods for creating, manipulating, combining, and converting generic vectors.
/// </summary>
/// <remarks>
/// This is a polyfill for the frameworks that neither have <see cref="Vector"/> nor an official package with it; it calculates in software.
/// </remarks>
public static class Vector {

  /// <summary>Gets whether vector operations are accelerated by the processor: never, for they are calculated in software.</summary>
  public static bool IsHardwareAccelerated {
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    get => false;
  }

  #region comparisons

  /// <summary>Returns a vector with all bits set in the elements of <paramref name="left"/> that equal those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<T> Equals<T>(Vector<T> left, Vector<T> right) where T : struct => _Equal(left, right);

  /// <summary>Returns a vector with all bits set in the elements of <paramref name="left"/> that equal those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<int> Equals(Vector<int> left, Vector<int> right) => _Equal(left, right);

  /// <summary>Returns a vector with all bits set in the elements of <paramref name="left"/> that equal those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<long> Equals(Vector<long> left, Vector<long> right) => _Equal(left, right);

  /// <summary>Returns a vector with all bits set in the elements of <paramref name="left"/> that equal those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<int> Equals(Vector<float> left, Vector<float> right) => (Vector<int>)_Equal(left, right);

  /// <summary>Returns a vector with all bits set in the elements of <paramref name="left"/> that equal those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<long> Equals(Vector<double> left, Vector<double> right) => (Vector<long>)_Equal(left, right);

  /// <summary>Determines whether all elements of <paramref name="left"/> equal those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool EqualsAll<T>(Vector<T> left, Vector<T> right) where T : struct => _IsAll(_Equal(left, right));

  /// <summary>Determines whether any elements of <paramref name="left"/> equal those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool EqualsAny<T>(Vector<T> left, Vector<T> right) where T : struct => _IsAny(_Equal(left, right));

  /// <summary>Returns a vector with all bits set in the elements of <paramref name="left"/> that are greater than those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<T> GreaterThan<T>(Vector<T> left, Vector<T> right) where T : struct => _Greater(left, right);

  /// <summary>Returns a vector with all bits set in the elements of <paramref name="left"/> that are greater than those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<int> GreaterThan(Vector<int> left, Vector<int> right) => _Greater(left, right);

  /// <summary>Returns a vector with all bits set in the elements of <paramref name="left"/> that are greater than those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<long> GreaterThan(Vector<long> left, Vector<long> right) => _Greater(left, right);

  /// <summary>Returns a vector with all bits set in the elements of <paramref name="left"/> that are greater than those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<int> GreaterThan(Vector<float> left, Vector<float> right) => (Vector<int>)_Greater(left, right);

  /// <summary>Returns a vector with all bits set in the elements of <paramref name="left"/> that are greater than those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<long> GreaterThan(Vector<double> left, Vector<double> right) => (Vector<long>)_Greater(left, right);

  /// <summary>Determines whether all elements of <paramref name="left"/> are greater than those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool GreaterThanAll<T>(Vector<T> left, Vector<T> right) where T : struct => _IsAll(_Greater(left, right));

  /// <summary>Determines whether any elements of <paramref name="left"/> are greater than those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool GreaterThanAny<T>(Vector<T> left, Vector<T> right) where T : struct => _IsAny(_Greater(left, right));

  /// <summary>Returns a vector with all bits set in the elements of <paramref name="left"/> that are greater than or equal to those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<T> GreaterThanOrEqual<T>(Vector<T> left, Vector<T> right) where T : struct => _GreaterOrEqual(left, right);

  /// <summary>Returns a vector with all bits set in the elements of <paramref name="left"/> that are greater than or equal to those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<int> GreaterThanOrEqual(Vector<int> left, Vector<int> right) => _GreaterOrEqual(left, right);

  /// <summary>Returns a vector with all bits set in the elements of <paramref name="left"/> that are greater than or equal to those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<long> GreaterThanOrEqual(Vector<long> left, Vector<long> right) => _GreaterOrEqual(left, right);

  /// <summary>Returns a vector with all bits set in the elements of <paramref name="left"/> that are greater than or equal to those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<int> GreaterThanOrEqual(Vector<float> left, Vector<float> right) => (Vector<int>)_GreaterOrEqual(left, right);

  /// <summary>Returns a vector with all bits set in the elements of <paramref name="left"/> that are greater than or equal to those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<long> GreaterThanOrEqual(Vector<double> left, Vector<double> right) => (Vector<long>)_GreaterOrEqual(left, right);

  /// <summary>Determines whether all elements of <paramref name="left"/> are greater than or equal to those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool GreaterThanOrEqualAll<T>(Vector<T> left, Vector<T> right) where T : struct => _IsAll(_GreaterOrEqual(left, right));

  /// <summary>Determines whether any elements of <paramref name="left"/> are greater than or equal to those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool GreaterThanOrEqualAny<T>(Vector<T> left, Vector<T> right) where T : struct => _IsAny(_GreaterOrEqual(left, right));

  /// <summary>Returns a vector with all bits set in the elements of <paramref name="left"/> that are less than those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<T> LessThan<T>(Vector<T> left, Vector<T> right) where T : struct => _Greater(right, left);

  /// <summary>Returns a vector with all bits set in the elements of <paramref name="left"/> that are less than those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<int> LessThan(Vector<int> left, Vector<int> right) => _Greater(right, left);

  /// <summary>Returns a vector with all bits set in the elements of <paramref name="left"/> that are less than those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<long> LessThan(Vector<long> left, Vector<long> right) => _Greater(right, left);

  /// <summary>Returns a vector with all bits set in the elements of <paramref name="left"/> that are less than those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<int> LessThan(Vector<float> left, Vector<float> right) => (Vector<int>)_Greater(right, left);

  /// <summary>Returns a vector with all bits set in the elements of <paramref name="left"/> that are less than those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<long> LessThan(Vector<double> left, Vector<double> right) => (Vector<long>)_Greater(right, left);

  /// <summary>Determines whether all elements of <paramref name="left"/> are less than those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool LessThanAll<T>(Vector<T> left, Vector<T> right) where T : struct => _IsAll(_Greater(right, left));

  /// <summary>Determines whether any elements of <paramref name="left"/> are less than those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool LessThanAny<T>(Vector<T> left, Vector<T> right) where T : struct => _IsAny(_Greater(right, left));

  /// <summary>Returns a vector with all bits set in the elements of <paramref name="left"/> that are less than or equal to those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<T> LessThanOrEqual<T>(Vector<T> left, Vector<T> right) where T : struct => _GreaterOrEqual(right, left);

  /// <summary>Returns a vector with all bits set in the elements of <paramref name="left"/> that are less than or equal to those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<int> LessThanOrEqual(Vector<int> left, Vector<int> right) => _GreaterOrEqual(right, left);

  /// <summary>Returns a vector with all bits set in the elements of <paramref name="left"/> that are less than or equal to those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<long> LessThanOrEqual(Vector<long> left, Vector<long> right) => _GreaterOrEqual(right, left);

  /// <summary>Returns a vector with all bits set in the elements of <paramref name="left"/> that are less than or equal to those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<int> LessThanOrEqual(Vector<float> left, Vector<float> right) => (Vector<int>)_GreaterOrEqual(right, left);

  /// <summary>Returns a vector with all bits set in the elements of <paramref name="left"/> that are less than or equal to those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<long> LessThanOrEqual(Vector<double> left, Vector<double> right) => (Vector<long>)_GreaterOrEqual(right, left);

  /// <summary>Determines whether all elements of <paramref name="left"/> are less than or equal to those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool LessThanOrEqualAll<T>(Vector<T> left, Vector<T> right) where T : struct => _IsAll(_GreaterOrEqual(right, left));

  /// <summary>Determines whether any elements of <paramref name="left"/> are less than or equal to those of <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool LessThanOrEqualAny<T>(Vector<T> left, Vector<T> right) where T : struct => _IsAny(_GreaterOrEqual(right, left));

  #endregion

  #region arithmetic

  /// <summary>Adds the elements of two vectors; integers wrap around.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<T> Add<T>(Vector<T> left, Vector<T> right) where T : struct => left + right;

  /// <summary>Subtracts the elements of the second vector from those of the first; integers wrap around.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<T> Subtract<T>(Vector<T> left, Vector<T> right) where T : struct => left - right;

  /// <summary>Multiplies the elements of two vectors; integers wrap around.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<T> Multiply<T>(Vector<T> left, Vector<T> right) where T : struct => left * right;

  /// <summary>Multiplies each element of a vector by a value.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<T> Multiply<T>(Vector<T> left, T right) where T : struct => left * right;

  /// <summary>Multiplies each element of a vector by a value.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<T> Multiply<T>(T left, Vector<T> right) where T : struct => left * right;

  /// <summary>Divides the elements of the first vector by those of the second.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<T> Divide<T>(Vector<T> left, Vector<T> right) where T : struct => left / right;

  /// <summary>Negates each element; that of a floating-point number changes its sign only, so zero becomes negative zero.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<T> Negate<T>(Vector<T> value) where T : struct => -value;

  /// <summary>Returns the absolute value of each element; the smallest value of a signed integer stays as it is.</summary>
  public static Vector<T> Abs<T>(Vector<T> value) where T : struct {
    if (Vector<T>._IsFloatingPoint)
      return new(value._lower & ~Vector<T>._SignBits, value._upper & ~Vector<T>._SignBits);
    if (Scalar<T>.IsUnsigned)
      return value;

    return ConditionalSelect(_Greater(default, value), -value, value);
  }

  /// <summary>Returns the lesser of each pair of elements; NaN wins, and negative zero is less than zero.</summary>
  public static Vector<T> Min<T>(Vector<T> left, Vector<T> right) where T : struct {
    if (!Vector<T>._IsFloatingPoint)
      return ConditionalSelect(_Greater(left, right), right, left);

    // what neither condition takes are equal numbers, which differ at most in the sign of a zero
    var takeLeft = ~_Equal(left, left) | _Greater(right, left);
    var takeRight = ~_Equal(right, right) | _Greater(left, right);
    return ConditionalSelect(takeLeft, left, ConditionalSelect(takeRight, right, left | right));
  }

  /// <summary>Returns the greater of each pair of elements; NaN wins, and negative zero is less than zero.</summary>
  public static Vector<T> Max<T>(Vector<T> left, Vector<T> right) where T : struct {
    if (!Vector<T>._IsFloatingPoint)
      return ConditionalSelect(_Greater(right, left), right, left);

    // what neither condition takes are equal numbers, which differ at most in the sign of a zero
    var takeLeft = ~_Equal(left, left) | _Greater(left, right);
    var takeRight = ~_Equal(right, right) | _Greater(right, left);
    return ConditionalSelect(takeLeft, left, ConditionalSelect(takeRight, right, left & right));
  }

  /// <summary>Returns the square root of each element; integers drop the fraction, and a negative integer has the root 0.</summary>
  public static Vector<T> SquareRoot<T>(Vector<T> value) where T : struct {
    if (Vector<T>._IsInteger)
      return new(_IntegerRoots<T>(value._lower), _IntegerRoots<T>(value._upper));

    if (typeof(T) == typeof(float)) {
      ref var single = ref Unsafe.As<Vector<T>, float>(ref value);
      single = (float)Math.Sqrt(single);
      Unsafe.Add(ref single, 1) = (float)Math.Sqrt(Unsafe.Add(ref single, 1));
      Unsafe.Add(ref single, 2) = (float)Math.Sqrt(Unsafe.Add(ref single, 2));
      Unsafe.Add(ref single, 3) = (float)Math.Sqrt(Unsafe.Add(ref single, 3));
      return value;
    }

    if (typeof(T) == typeof(double)) {
      ref var number = ref Unsafe.As<Vector<T>, double>(ref value);
      number = Math.Sqrt(number);
      Unsafe.Add(ref number, 1) = Math.Sqrt(Unsafe.Add(ref number, 1));
      return value;
    }

    ref var first = ref Vector<T>._First(ref value);
    for (var i = 0; i < Vector<T>.Count; ++i)
      Unsafe.Add(ref first, i) = Scalar<T>.Sqrt(Unsafe.Add(ref first, i));

    return value;
  }

  /// <summary>Returns the sum of all elements; integers wrap around.</summary>
  public static T Sum<T>(Vector<T> value) where T : struct {
    if (Vector<T>._IsInteger) {
      var signs = Vector<T>._SignBits;
      var sum = Vector<T>._AddLanes(value._lower, value._upper, signs);
      for (var shift = 32; shift >= Unsafe.SizeOf<T>() * 8; shift >>= 1)
        sum = Vector<T>._AddLanes(sum, sum >> shift, signs);

      return Unsafe.As<ulong, T>(ref sum);
    }

    // neighbours first, then their sums: the order of .NET, which decides about the last digits
    if (typeof(T) == typeof(float)) {
      ref var single = ref Unsafe.As<Vector<T>, float>(ref value);
      single = (float)(single + Unsafe.Add(ref single, 1)) + (float)(Unsafe.Add(ref single, 2) + Unsafe.Add(ref single, 3));
      return Unsafe.As<float, T>(ref single);
    }

    ref var first = ref Vector<T>._First(ref value);
    for (var count = Vector<T>.Count >> 1; count > 0; count >>= 1)
      for (var i = 0; i < count; ++i)
        Unsafe.Add(ref first, i) = Scalar<T>.Add(Unsafe.Add(ref first, 2 * i), Unsafe.Add(ref first, 2 * i + 1));

    return first;
  }

  /// <summary>Returns the sum of the products of each pair of elements.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static T Dot<T>(Vector<T> left, Vector<T> right) where T : struct => Sum(left * right);

  #endregion

  #region bits

  /// <summary>Combines the bits of two vectors with and.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<T> BitwiseAnd<T>(Vector<T> left, Vector<T> right) where T : struct => left & right;

  /// <summary>Combines the bits of two vectors with or.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<T> BitwiseOr<T>(Vector<T> left, Vector<T> right) where T : struct => left | right;

  /// <summary>Combines the bits of two vectors with exclusive or.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<T> Xor<T>(Vector<T> left, Vector<T> right) where T : struct => left ^ right;

  /// <summary>Returns the bits of <paramref name="left"/> that are not set in <paramref name="right"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<T> AndNot<T>(Vector<T> left, Vector<T> right) where T : struct => left & ~right;

  /// <summary>Inverts all bits of a vector.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<T> OnesComplement<T>(Vector<T> value) where T : struct => ~value;

  /// <summary>Takes the bits of <paramref name="left"/> where those of <paramref name="condition"/> are set, and the bits of <paramref name="right"/> elsewhere.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<T> ConditionalSelect<T>(Vector<T> condition, Vector<T> left, Vector<T> right) where T : struct => (left & condition) | (right & ~condition);

  /// <summary>Takes the bits of <paramref name="left"/> where those of <paramref name="condition"/> are set, and the bits of <paramref name="right"/> elsewhere.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<float> ConditionalSelect(Vector<int> condition, Vector<float> left, Vector<float> right) => ConditionalSelect((Vector<float>)condition, left, right);

  /// <summary>Takes the bits of <paramref name="left"/> where those of <paramref name="condition"/> are set, and the bits of <paramref name="right"/> elsewhere.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<double> ConditionalSelect(Vector<long> condition, Vector<double> left, Vector<double> right) => ConditionalSelect((Vector<double>)condition, left, right);

  /// <summary>Takes the bits of a vector for those of a vector with another element type.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<TTo> As<TFrom, TTo>(Vector<TFrom> vector) where TFrom : struct where TTo : struct => new(vector._lower, vector._upper);

  /// <summary>Takes the bits of a vector for those of a vector of <see cref="byte"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<byte> AsVectorByte<T>(Vector<T> value) where T : struct => new(value._lower, value._upper);

  /// <summary>Takes the bits of a vector for those of a vector of <see cref="sbyte"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<sbyte> AsVectorSByte<T>(Vector<T> value) where T : struct => new(value._lower, value._upper);

  /// <summary>Takes the bits of a vector for those of a vector of <see cref="short"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<short> AsVectorInt16<T>(Vector<T> value) where T : struct => new(value._lower, value._upper);

  /// <summary>Takes the bits of a vector for those of a vector of <see cref="ushort"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<ushort> AsVectorUInt16<T>(Vector<T> value) where T : struct => new(value._lower, value._upper);

  /// <summary>Takes the bits of a vector for those of a vector of <see cref="int"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<int> AsVectorInt32<T>(Vector<T> value) where T : struct => new(value._lower, value._upper);

  /// <summary>Takes the bits of a vector for those of a vector of <see cref="uint"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<uint> AsVectorUInt32<T>(Vector<T> value) where T : struct => new(value._lower, value._upper);

  /// <summary>Takes the bits of a vector for those of a vector of <see cref="long"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<long> AsVectorInt64<T>(Vector<T> value) where T : struct => new(value._lower, value._upper);

  /// <summary>Takes the bits of a vector for those of a vector of <see cref="ulong"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<ulong> AsVectorUInt64<T>(Vector<T> value) where T : struct => new(value._lower, value._upper);

  /// <summary>Takes the bits of a vector for those of a vector of <see cref="float"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<float> AsVectorSingle<T>(Vector<T> value) where T : struct => new(value._lower, value._upper);

  /// <summary>Takes the bits of a vector for those of a vector of <see cref="double"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<double> AsVectorDouble<T>(Vector<T> value) where T : struct => new(value._lower, value._upper);

  #endregion

  #region conversions

  /// <summary>Converts each element to the nearest <see cref="float"/>.</summary>
  public static Vector<float> ConvertToSingle(Vector<int> value) {
    Vector<float> result = default;
    for (var i = 0; i < Vector<float>.Count; ++i)
      Unsafe.Add(ref Vector<float>._First(ref result), i) = (float)(double)Unsafe.Add(ref Vector<int>._First(ref value), i);

    return result;
  }

  /// <summary>Converts each element to the nearest <see cref="float"/>.</summary>
  public static Vector<float> ConvertToSingle(Vector<uint> value) {
    Vector<float> result = default;
    for (var i = 0; i < Vector<float>.Count; ++i)
      Unsafe.Add(ref Vector<float>._First(ref result), i) = (float)(double)Unsafe.Add(ref Vector<uint>._First(ref value), i);

    return result;
  }

  /// <summary>Converts each element to the nearest <see cref="double"/>.</summary>
  public static Vector<double> ConvertToDouble(Vector<long> value) {
    Vector<double> result = default;
    for (var i = 0; i < Vector<double>.Count; ++i)
      Unsafe.Add(ref Vector<double>._First(ref result), i) = (double)Unsafe.Add(ref Vector<long>._First(ref value), i);

    return result;
  }

  /// <summary>Converts each element to the nearest <see cref="double"/>.</summary>
  public static Vector<double> ConvertToDouble(Vector<ulong> value) {
    Vector<double> result = default;
    for (var i = 0; i < Vector<double>.Count; ++i)
      Unsafe.Add(ref Vector<double>._First(ref result), i) = _ToDouble(Unsafe.Add(ref Vector<ulong>._First(ref value), i));

    return result;
  }

  /// <summary>Converts each element to <see cref="int"/> without its fraction; NaN becomes 0, and a number out of range the limit next to it.</summary>
  public static Vector<int> ConvertToInt32(Vector<float> value) {
    Vector<int> result = default;
    for (var i = 0; i < Vector<int>.Count; ++i)
      Unsafe.Add(ref Vector<int>._First(ref result), i) = _ToInt32(Unsafe.Add(ref Vector<float>._First(ref value), i));

    return result;
  }

  /// <summary>Converts each element to <see cref="uint"/> without its fraction; NaN becomes 0, and a number out of range the limit next to it.</summary>
  public static Vector<uint> ConvertToUInt32(Vector<float> value) {
    Vector<uint> result = default;
    for (var i = 0; i < Vector<uint>.Count; ++i)
      Unsafe.Add(ref Vector<uint>._First(ref result), i) = _ToUInt32(Unsafe.Add(ref Vector<float>._First(ref value), i));

    return result;
  }

  /// <summary>Converts each element to <see cref="long"/> without its fraction; NaN becomes 0, and a number out of range the limit next to it.</summary>
  public static Vector<long> ConvertToInt64(Vector<double> value) {
    Vector<long> result = default;
    for (var i = 0; i < Vector<long>.Count; ++i)
      Unsafe.Add(ref Vector<long>._First(ref result), i) = _ToInt64(Unsafe.Add(ref Vector<double>._First(ref value), i));

    return result;
  }

  /// <summary>Converts each element to <see cref="ulong"/> without its fraction; NaN becomes 0, and a number out of range the limit next to it.</summary>
  public static Vector<ulong> ConvertToUInt64(Vector<double> value) {
    Vector<ulong> result = default;
    for (var i = 0; i < Vector<ulong>.Count; ++i)
      Unsafe.Add(ref Vector<ulong>._First(ref result), i) = _ToUInt64(Unsafe.Add(ref Vector<double>._First(ref value), i));

    return result;
  }

  /// <summary>Narrows the elements of two vectors to <see cref="sbyte"/>, those of <paramref name="low"/> first; the higher bits are lost.</summary>
  public static Vector<sbyte> Narrow(Vector<short> low, Vector<short> high) {
    Vector<sbyte> result = default;
    ref var target = ref Vector<sbyte>._First(ref result);
    for (var i = 0; i < Vector<short>.Count; ++i) {
      Unsafe.Add(ref target, i) = unchecked((sbyte)Unsafe.Add(ref Vector<short>._First(ref low), i));
      Unsafe.Add(ref target, i + Vector<short>.Count) = unchecked((sbyte)Unsafe.Add(ref Vector<short>._First(ref high), i));
    }

    return result;
  }

  /// <summary>Narrows the elements of two vectors to <see cref="byte"/>, those of <paramref name="low"/> first; the higher bits are lost.</summary>
  public static Vector<byte> Narrow(Vector<ushort> low, Vector<ushort> high) {
    Vector<byte> result = default;
    ref var target = ref Vector<byte>._First(ref result);
    for (var i = 0; i < Vector<ushort>.Count; ++i) {
      Unsafe.Add(ref target, i) = unchecked((byte)Unsafe.Add(ref Vector<ushort>._First(ref low), i));
      Unsafe.Add(ref target, i + Vector<ushort>.Count) = unchecked((byte)Unsafe.Add(ref Vector<ushort>._First(ref high), i));
    }

    return result;
  }

  /// <summary>Narrows the elements of two vectors to <see cref="short"/>, those of <paramref name="low"/> first; the higher bits are lost.</summary>
  public static Vector<short> Narrow(Vector<int> low, Vector<int> high) {
    Vector<short> result = default;
    ref var target = ref Vector<short>._First(ref result);
    for (var i = 0; i < Vector<int>.Count; ++i) {
      Unsafe.Add(ref target, i) = unchecked((short)Unsafe.Add(ref Vector<int>._First(ref low), i));
      Unsafe.Add(ref target, i + Vector<int>.Count) = unchecked((short)Unsafe.Add(ref Vector<int>._First(ref high), i));
    }

    return result;
  }

  /// <summary>Narrows the elements of two vectors to <see cref="ushort"/>, those of <paramref name="low"/> first; the higher bits are lost.</summary>
  public static Vector<ushort> Narrow(Vector<uint> low, Vector<uint> high) {
    Vector<ushort> result = default;
    ref var target = ref Vector<ushort>._First(ref result);
    for (var i = 0; i < Vector<uint>.Count; ++i) {
      Unsafe.Add(ref target, i) = unchecked((ushort)Unsafe.Add(ref Vector<uint>._First(ref low), i));
      Unsafe.Add(ref target, i + Vector<uint>.Count) = unchecked((ushort)Unsafe.Add(ref Vector<uint>._First(ref high), i));
    }

    return result;
  }

  /// <summary>Narrows the elements of two vectors to <see cref="int"/>, those of <paramref name="low"/> first; the higher bits are lost.</summary>
  public static Vector<int> Narrow(Vector<long> low, Vector<long> high) {
    Vector<int> result = default;
    ref var target = ref Vector<int>._First(ref result);
    for (var i = 0; i < Vector<long>.Count; ++i) {
      Unsafe.Add(ref target, i) = unchecked((int)Unsafe.Add(ref Vector<long>._First(ref low), i));
      Unsafe.Add(ref target, i + Vector<long>.Count) = unchecked((int)Unsafe.Add(ref Vector<long>._First(ref high), i));
    }

    return result;
  }

  /// <summary>Narrows the elements of two vectors to <see cref="uint"/>, those of <paramref name="low"/> first; the higher bits are lost.</summary>
  public static Vector<uint> Narrow(Vector<ulong> low, Vector<ulong> high) {
    Vector<uint> result = default;
    ref var target = ref Vector<uint>._First(ref result);
    for (var i = 0; i < Vector<ulong>.Count; ++i) {
      Unsafe.Add(ref target, i) = unchecked((uint)Unsafe.Add(ref Vector<ulong>._First(ref low), i));
      Unsafe.Add(ref target, i + Vector<ulong>.Count) = unchecked((uint)Unsafe.Add(ref Vector<ulong>._First(ref high), i));
    }

    return result;
  }

  /// <summary>Narrows the elements of two vectors to <see cref="float"/>, those of <paramref name="low"/> first; to the nearest number.</summary>
  public static Vector<float> Narrow(Vector<double> low, Vector<double> high) {
    Vector<float> result = default;
    ref var target = ref Vector<float>._First(ref result);
    for (var i = 0; i < Vector<double>.Count; ++i) {
      Unsafe.Add(ref target, i) = (float)Unsafe.Add(ref Vector<double>._First(ref low), i);
      Unsafe.Add(ref target, i + Vector<double>.Count) = (float)Unsafe.Add(ref Vector<double>._First(ref high), i);
    }

    return result;
  }

  /// <summary>Widens the elements of a vector to <see cref="short"/>: the first half into <paramref name="low"/>, the second into <paramref name="high"/>.</summary>
  public static void Widen(Vector<sbyte> source, out Vector<short> low, out Vector<short> high) {
    low = default;
    high = default;
    ref var first = ref Vector<sbyte>._First(ref source);
    for (var i = 0; i < Vector<short>.Count; ++i) {
      Unsafe.Add(ref Vector<short>._First(ref low), i) = Unsafe.Add(ref first, i);
      Unsafe.Add(ref Vector<short>._First(ref high), i) = Unsafe.Add(ref first, i + Vector<short>.Count);
    }
  }

  /// <summary>Widens the elements of a vector to <see cref="ushort"/>: the first half into <paramref name="low"/>, the second into <paramref name="high"/>.</summary>
  public static void Widen(Vector<byte> source, out Vector<ushort> low, out Vector<ushort> high) {
    low = default;
    high = default;
    ref var first = ref Vector<byte>._First(ref source);
    for (var i = 0; i < Vector<ushort>.Count; ++i) {
      Unsafe.Add(ref Vector<ushort>._First(ref low), i) = Unsafe.Add(ref first, i);
      Unsafe.Add(ref Vector<ushort>._First(ref high), i) = Unsafe.Add(ref first, i + Vector<ushort>.Count);
    }
  }

  /// <summary>Widens the elements of a vector to <see cref="int"/>: the first half into <paramref name="low"/>, the second into <paramref name="high"/>.</summary>
  public static void Widen(Vector<short> source, out Vector<int> low, out Vector<int> high) {
    low = default;
    high = default;
    ref var first = ref Vector<short>._First(ref source);
    for (var i = 0; i < Vector<int>.Count; ++i) {
      Unsafe.Add(ref Vector<int>._First(ref low), i) = Unsafe.Add(ref first, i);
      Unsafe.Add(ref Vector<int>._First(ref high), i) = Unsafe.Add(ref first, i + Vector<int>.Count);
    }
  }

  /// <summary>Widens the elements of a vector to <see cref="uint"/>: the first half into <paramref name="low"/>, the second into <paramref name="high"/>.</summary>
  public static void Widen(Vector<ushort> source, out Vector<uint> low, out Vector<uint> high) {
    low = default;
    high = default;
    ref var first = ref Vector<ushort>._First(ref source);
    for (var i = 0; i < Vector<uint>.Count; ++i) {
      Unsafe.Add(ref Vector<uint>._First(ref low), i) = Unsafe.Add(ref first, i);
      Unsafe.Add(ref Vector<uint>._First(ref high), i) = Unsafe.Add(ref first, i + Vector<uint>.Count);
    }
  }

  /// <summary>Widens the elements of a vector to <see cref="long"/>: the first half into <paramref name="low"/>, the second into <paramref name="high"/>.</summary>
  public static void Widen(Vector<int> source, out Vector<long> low, out Vector<long> high) {
    low = default;
    high = default;
    ref var first = ref Vector<int>._First(ref source);
    for (var i = 0; i < Vector<long>.Count; ++i) {
      Unsafe.Add(ref Vector<long>._First(ref low), i) = Unsafe.Add(ref first, i);
      Unsafe.Add(ref Vector<long>._First(ref high), i) = Unsafe.Add(ref first, i + Vector<long>.Count);
    }
  }

  /// <summary>Widens the elements of a vector to <see cref="ulong"/>: the first half into <paramref name="low"/>, the second into <paramref name="high"/>.</summary>
  public static void Widen(Vector<uint> source, out Vector<ulong> low, out Vector<ulong> high) {
    low = default;
    high = default;
    ref var first = ref Vector<uint>._First(ref source);
    for (var i = 0; i < Vector<ulong>.Count; ++i) {
      Unsafe.Add(ref Vector<ulong>._First(ref low), i) = Unsafe.Add(ref first, i);
      Unsafe.Add(ref Vector<ulong>._First(ref high), i) = Unsafe.Add(ref first, i + Vector<ulong>.Count);
    }
  }

  /// <summary>Widens the elements of a vector to <see cref="double"/>: the first half into <paramref name="low"/>, the second into <paramref name="high"/>.</summary>
  public static void Widen(Vector<float> source, out Vector<double> low, out Vector<double> high) {
    low = default;
    high = default;
    ref var first = ref Vector<float>._First(ref source);
    for (var i = 0; i < Vector<double>.Count; ++i) {
      Unsafe.Add(ref Vector<double>._First(ref low), i) = Unsafe.Add(ref first, i);
      Unsafe.Add(ref Vector<double>._First(ref high), i) = Unsafe.Add(ref first, i + Vector<double>.Count);
    }
  }

  #endregion

  #region helpers

  // The comparisons: all bits of an element are set where it holds. Half and the types of 128 bits, which only this polyfill has, go the slow way.
  private static Vector<T> _Equal<T>(Vector<T> left, Vector<T> right) where T : struct {
    if (Vector<T>._IsInteger) {
      var signs = Vector<T>._SignBits;
      return new(_FillLanes<T>(_ZeroLanes(left._lower ^ right._lower, signs)), _FillLanes<T>(_ZeroLanes(left._upper ^ right._upper, signs)));
    }

    if (typeof(T) == typeof(float)) {
      ref var l = ref Unsafe.As<Vector<T>, float>(ref left);
      ref var r = ref Unsafe.As<Vector<T>, float>(ref right);
      return new(
        (l == r ? 0x00000000FFFFFFFFul : 0) | (Unsafe.Add(ref l, 1) == Unsafe.Add(ref r, 1) ? 0xFFFFFFFF00000000ul : 0),
        (Unsafe.Add(ref l, 2) == Unsafe.Add(ref r, 2) ? 0x00000000FFFFFFFFul : 0) | (Unsafe.Add(ref l, 3) == Unsafe.Add(ref r, 3) ? 0xFFFFFFFF00000000ul : 0)
      );
    }

    if (typeof(T) == typeof(double)) {
      ref var l = ref Unsafe.As<Vector<T>, double>(ref left);
      ref var r = ref Unsafe.As<Vector<T>, double>(ref right);
      return new(l == r ? ulong.MaxValue : 0, Unsafe.Add(ref l, 1) == Unsafe.Add(ref r, 1) ? ulong.MaxValue : 0);
    }

    var mask = 0u;
    for (var i = 0; i < Vector<T>.Count; ++i)
      if (_AreEqual(Unsafe.Add(ref Vector<T>._First(ref left), i), Unsafe.Add(ref Vector<T>._First(ref right), i)))
        mask |= 1u << i;

    return _FromMask<T>(mask);
  }

  private static Vector<T> _Greater<T>(Vector<T> left, Vector<T> right) where T : struct {
    if (Vector<T>._IsInteger) {
      var signs = Vector<T>._SignBits;
      var flip = Scalar<T>.IsUnsigned || typeof(T) == typeof(char) ? 0 : signs;
      return new(
        _FillLanes<T>(_GreaterLanes(left._lower ^ flip, right._lower ^ flip, signs)),
        _FillLanes<T>(_GreaterLanes(left._upper ^ flip, right._upper ^ flip, signs))
      );
    }

    if (typeof(T) == typeof(float)) {
      ref var l = ref Unsafe.As<Vector<T>, float>(ref left);
      ref var r = ref Unsafe.As<Vector<T>, float>(ref right);
      return new(
        (l > r ? 0x00000000FFFFFFFFul : 0) | (Unsafe.Add(ref l, 1) > Unsafe.Add(ref r, 1) ? 0xFFFFFFFF00000000ul : 0),
        (Unsafe.Add(ref l, 2) > Unsafe.Add(ref r, 2) ? 0x00000000FFFFFFFFul : 0) | (Unsafe.Add(ref l, 3) > Unsafe.Add(ref r, 3) ? 0xFFFFFFFF00000000ul : 0)
      );
    }

    if (typeof(T) == typeof(double)) {
      ref var l = ref Unsafe.As<Vector<T>, double>(ref left);
      ref var r = ref Unsafe.As<Vector<T>, double>(ref right);
      return new(l > r ? ulong.MaxValue : 0, Unsafe.Add(ref l, 1) > Unsafe.Add(ref r, 1) ? ulong.MaxValue : 0);
    }

    var mask = 0u;
    for (var i = 0; i < Vector<T>.Count; ++i)
      if (Scalar<T>.GreaterThan(Unsafe.Add(ref Vector<T>._First(ref left), i), Unsafe.Add(ref Vector<T>._First(ref right), i)))
        mask |= 1u << i;

    return _FromMask<T>(mask);
  }

  private static Vector<T> _GreaterOrEqual<T>(Vector<T> left, Vector<T> right) where T : struct {
    if (Vector<T>._IsInteger)
      return ~_Greater(right, left);

    if (typeof(T) == typeof(float)) {
      ref var l = ref Unsafe.As<Vector<T>, float>(ref left);
      ref var r = ref Unsafe.As<Vector<T>, float>(ref right);
      return new(
        (l >= r ? 0x00000000FFFFFFFFul : 0) | (Unsafe.Add(ref l, 1) >= Unsafe.Add(ref r, 1) ? 0xFFFFFFFF00000000ul : 0),
        (Unsafe.Add(ref l, 2) >= Unsafe.Add(ref r, 2) ? 0x00000000FFFFFFFFul : 0) | (Unsafe.Add(ref l, 3) >= Unsafe.Add(ref r, 3) ? 0xFFFFFFFF00000000ul : 0)
      );
    }

    if (typeof(T) == typeof(double)) {
      ref var l = ref Unsafe.As<Vector<T>, double>(ref left);
      ref var r = ref Unsafe.As<Vector<T>, double>(ref right);
      return new(l >= r ? ulong.MaxValue : 0, Unsafe.Add(ref l, 1) >= Unsafe.Add(ref r, 1) ? ulong.MaxValue : 0);
    }

    var mask = 0u;
    for (var i = 0; i < Vector<T>.Count; ++i)
      if (Scalar<T>.GreaterThanOrEqual(Unsafe.Add(ref Vector<T>._First(ref left), i), Unsafe.Add(ref Vector<T>._First(ref right), i)))
        mask |= 1u << i;

    return _FromMask<T>(mask);
  }

  /// <summary>The sign bit of each lane that is zero.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static ulong _ZeroLanes(ulong value, ulong signs) => ~(unchecked((value & ~signs) + ~signs) | value) & signs;

  /// <summary>The sign bit of each lane in which the left unsigned number is greater: where the right minus the left one borrows.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static ulong _GreaterLanes(ulong left, ulong right, ulong signs)
    => ((left & ~right) | (~(left ^ right) & Vector<ulong>._SubtractLanes(right, left, signs))) & signs;

  /// <summary>Sets all bits of each lane whose sign bit is set.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static ulong _FillLanes<T>(ulong signs) {
    var bits = Unsafe.SizeOf<T>() * 8;
    return unchecked((signs >> (bits - 1)) * (ulong.MaxValue >> (64 - bits)));
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static bool _IsAll<T>(Vector<T> mask) where T : struct => (mask._lower & mask._upper) == ulong.MaxValue;

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static bool _IsAny<T>(Vector<T> mask) where T : struct => (mask._lower | mask._upper) != 0;

  // Equal decimals can have different bits.
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static bool _AreEqual<T>(T left, T right) => typeof(T) == typeof(decimal) ? Scalar<T>.ObjectEquals(left, right) : VectorElements.AreEqual(left, right);

  /// <summary>All bits of the elements whose bit is set in the mask.</summary>
  private static Vector<T> _FromMask<T>(uint mask) where T : struct {
    var bits = Unsafe.SizeOf<T>() * 8;
    if (bits > 64)
      return mask == 0 ? default : Vector<T>.AllBitsSet;

    var element = ulong.MaxValue >> (64 - bits);
    var lower = 0ul;
    var upper = 0ul;
    for (var shift = 0; shift < 64; shift += bits, mask >>= 1) {
      if ((mask & 1) != 0)
        lower |= element << shift;
      if ((mask >> (64 / bits) & 1) != 0)
        upper |= element << shift;
    }

    return new(lower, upper);
  }

  private static ulong _IntegerRoots<T>(ulong lanes) {
    var bits = Unsafe.SizeOf<T>() * 8;
    var element = ulong.MaxValue >> (64 - bits);
    var largest = Scalar<T>.IsUnsigned || typeof(T) == typeof(char) ? element : element >> 1;
    var result = 0ul;
    for (var shift = 0; shift < 64; shift += bits) {
      var value = (lanes >> shift) & element;
      if (value <= largest)
        result |= (ulong)(long)Math.Sqrt(_ToDouble(value)) << shift;
    }

    return result;
  }

  // Both halves are exact, so only the addition rounds; older JIT compilers convert an ulong in two steps.
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static double _ToDouble(ulong value) => (uint)(value >> 32) * 4294967296d + (uint)value;

  // The C# conversions of NaN and of numbers out of range depend on the processor.
  private static int _ToInt32(float value) => value switch {
    >= 2147483648f => int.MaxValue,
    > -2147483648f => (int)value,
    float.NaN => 0,
    _ => int.MinValue
  };

  private static uint _ToUInt32(float value) => value switch {
    >= 4294967296f => uint.MaxValue,
    > 0f => (uint)(long)value,
    _ => 0
  };

  private static long _ToInt64(double value) => value switch {
    >= 9223372036854775808d => long.MaxValue,
    > -9223372036854775808d => (long)value,
    double.NaN => 0,
    _ => long.MinValue
  };

  private static ulong _ToUInt64(double value) => value switch {
    >= 18446744073709551616d => ulong.MaxValue,
    >= 9223372036854775808d => (ulong)(long)(value - 9223372036854775808d) + 9223372036854775808ul,
    > 0d => (ulong)(long)value,
    _ => 0
  };

  #endregion

}

#endif
