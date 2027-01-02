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

using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Text;
using MethodImplOptions = Utilities.MethodImplOptions;

namespace System.Numerics;

/// <summary>
/// Represents a single vector of a specified numeric type that is suitable for low-level optimization of parallel algorithms.
/// </summary>
/// <typeparam name="T">The type of the elements in the vector. T can be any primitive numeric type.</typeparam>
/// <remarks>
/// This is a polyfill for the frameworks that neither have <see cref="Vector{T}"/> nor an official package with it.
/// It has the members of .NET Core 3.1 a library can rely on everywhere, 128 bits like a <see cref="Vector128{T}"/>, and the results of the
/// current .NET, also where earlier versions differ (NaN, negative zero, conversions out of range).
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
public readonly struct Vector<T> : IEquatable<Vector<T>>, IFormattable where T : struct {

  /// <summary>The size of every vector in bytes.</summary>
  private const int _SIZE_IN_BYTES = 16;

  /// <summary>The first and the last 64 bits, the first element in the lowest bits.</summary>
  internal readonly ulong _lower;
  internal readonly ulong _upper;

  #region static properties

  /// <summary>Gets the number of elements stored in the vector.</summary>
  public static int Count {
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    get => _SIZE_IN_BYTES / Unsafe.SizeOf<T>();
  }

  /// <summary>Gets a vector whose elements are all zero.</summary>
  public static Vector<T> Zero {
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    get => default;
  }

  /// <summary>Gets a vector whose elements are all one.</summary>
  public static Vector<T> One {
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    get => new(Scalar<T>.One);
  }

  /// <summary>Gets a vector with all bits set.</summary>
  public static Vector<T> AllBitsSet {
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    get => new(~0ul, ~0ul);
  }

  /// <summary>Whether the elements have NaN and negative zero.</summary>
  internal static bool _IsFloatingPoint {
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    get => typeof(T) == typeof(float) || typeof(T) == typeof(double) || typeof(T) == typeof(Half);
  }

  /// <summary>Whether the elements are integers of up to 64 bits, whose lanes can be calculated with inside a <see cref="ulong"/>.</summary>
  internal static bool _IsInteger {
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    get => !_IsFloatingPoint && Unsafe.SizeOf<T>() <= 8;
  }

  /// <summary>The highest bit of each element within 64 bits.</summary>
  internal static ulong _SignBits {
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    get => Unsafe.SizeOf<T>() switch {
      1 => 0x8080808080808080,
      2 => 0x8000800080008000,
      4 => 0x8000000080000000,
      _ => 0x8000000000000000
    };
  }

  #endregion

  #region constructors

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  internal Vector(ulong lower, ulong upper) {
    this._lower = lower;
    this._upper = upper;
  }

  /// <summary>Creates a vector whose elements all have the given value.</summary>
  /// <param name="value">The value of all elements.</param>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public Vector(T value) {
    switch (Unsafe.SizeOf<T>()) {
      case 1:
        this._lower = this._upper = Unsafe.As<T, byte>(ref value) * 0x0101010101010101ul;
        return;
      case 2:
        this._lower = this._upper = Unsafe.As<T, ushort>(ref value) * 0x0001000100010001ul;
        return;
      case 4:
        this._lower = this._upper = Unsafe.As<T, uint>(ref value) * 0x0000000100000001ul;
        return;
      case 8:
        this._lower = this._upper = Unsafe.As<T, ulong>(ref value);
        return;
      default:
        this = Unsafe.As<T, Vector<T>>(ref value);
        return;
    }
  }

  /// <summary>Creates a vector from the first elements of an array.</summary>
  /// <param name="values">The elements.</param>
  /// <exception cref="ArgumentOutOfRangeException">The array has fewer elements than the vector.</exception>
  public Vector(T[] values) : this(values, 0) { }

  /// <summary>Creates a vector from the elements of an array that start at a position.</summary>
  /// <param name="values">The elements; <see langword="null"/> is a <see cref="NullReferenceException"/>, as in .NET.</param>
  /// <param name="index">The position of the first element.</param>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is negative or fewer elements than needed follow it.</exception>
  public Vector(T[] values, int index) {
    if (index < 0 || values.Length - index < Count)
      _ThrowOutOfRange(nameof(index));

    this = Unsafe.ReadUnaligned<Vector<T>>(ref Unsafe.As<T, byte>(ref values[index]));
  }

  /// <summary>Creates a vector from the first elements of a span.</summary>
  /// <param name="values">The elements.</param>
  /// <exception cref="ArgumentOutOfRangeException">The span has fewer elements than the vector.</exception>
  public Vector(ReadOnlySpan<T> values) {
    if (values.Length < Count)
      _ThrowOutOfRange(nameof(values));

    this = Unsafe.ReadUnaligned<Vector<T>>(ref Unsafe.As<T, byte>(ref MemoryMarshal.GetReference(values)));
  }

  #endregion

  #region operators

  /// <summary>Adds the elements of two vectors; integers wrap around.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<T> operator +(Vector<T> left, Vector<T> right) {
    if (typeof(T) == typeof(float)) {
      ref var l = ref Unsafe.As<Vector<T>, float>(ref left);
      ref var r = ref Unsafe.As<Vector<T>, float>(ref right);
      l += r;
      Unsafe.Add(ref l, 1) += Unsafe.Add(ref r, 1);
      Unsafe.Add(ref l, 2) += Unsafe.Add(ref r, 2);
      Unsafe.Add(ref l, 3) += Unsafe.Add(ref r, 3);
      return left;
    }

    if (typeof(T) == typeof(double)) {
      ref var l = ref Unsafe.As<Vector<T>, double>(ref left);
      ref var r = ref Unsafe.As<Vector<T>, double>(ref right);
      l += r;
      Unsafe.Add(ref l, 1) += Unsafe.Add(ref r, 1);
      return left;
    }

    if (_IsInteger) {
      var signs = _SignBits;
      return new(_AddLanes(left._lower, right._lower, signs), _AddLanes(left._upper, right._upper, signs));
    }

    Vector<T> result = default;
    ref var target = ref _First(ref result);
    ref var leftElement = ref _First(ref left);
    ref var rightElement = ref _First(ref right);
    for (var i = 0; i < Count; ++i)
      Unsafe.Add(ref target, i) = Scalar<T>.Add(Unsafe.Add(ref leftElement, i), Unsafe.Add(ref rightElement, i));

    return result;
  }

  /// <summary>Subtracts the elements of the second vector from those of the first; integers wrap around.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<T> operator -(Vector<T> left, Vector<T> right) {
    if (typeof(T) == typeof(float)) {
      ref var l = ref Unsafe.As<Vector<T>, float>(ref left);
      ref var r = ref Unsafe.As<Vector<T>, float>(ref right);
      l -= r;
      Unsafe.Add(ref l, 1) -= Unsafe.Add(ref r, 1);
      Unsafe.Add(ref l, 2) -= Unsafe.Add(ref r, 2);
      Unsafe.Add(ref l, 3) -= Unsafe.Add(ref r, 3);
      return left;
    }

    if (typeof(T) == typeof(double)) {
      ref var l = ref Unsafe.As<Vector<T>, double>(ref left);
      ref var r = ref Unsafe.As<Vector<T>, double>(ref right);
      l -= r;
      Unsafe.Add(ref l, 1) -= Unsafe.Add(ref r, 1);
      return left;
    }

    if (_IsInteger) {
      var signs = _SignBits;
      return new(_SubtractLanes(left._lower, right._lower, signs), _SubtractLanes(left._upper, right._upper, signs));
    }

    Vector<T> result = default;
    ref var target = ref _First(ref result);
    ref var leftElement = ref _First(ref left);
    ref var rightElement = ref _First(ref right);
    for (var i = 0; i < Count; ++i)
      Unsafe.Add(ref target, i) = Scalar<T>.Subtract(Unsafe.Add(ref leftElement, i), Unsafe.Add(ref rightElement, i));

    return result;
  }

  /// <summary>Multiplies the elements of two vectors; integers wrap around.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<T> operator *(Vector<T> left, Vector<T> right) {
    if (typeof(T) == typeof(float)) {
      ref var l = ref Unsafe.As<Vector<T>, float>(ref left);
      ref var r = ref Unsafe.As<Vector<T>, float>(ref right);
      l *= r;
      Unsafe.Add(ref l, 1) *= Unsafe.Add(ref r, 1);
      Unsafe.Add(ref l, 2) *= Unsafe.Add(ref r, 2);
      Unsafe.Add(ref l, 3) *= Unsafe.Add(ref r, 3);
      return left;
    }

    if (typeof(T) == typeof(double)) {
      ref var l = ref Unsafe.As<Vector<T>, double>(ref left);
      ref var r = ref Unsafe.As<Vector<T>, double>(ref right);
      l *= r;
      Unsafe.Add(ref l, 1) *= Unsafe.Add(ref r, 1);
      return left;
    }

    if (_IsInteger)
      return new(_MultiplyLanes(left._lower, right._lower), _MultiplyLanes(left._upper, right._upper));

    Vector<T> result = default;
    ref var target = ref _First(ref result);
    ref var leftElement = ref _First(ref left);
    ref var rightElement = ref _First(ref right);
    for (var i = 0; i < Count; ++i)
      Unsafe.Add(ref target, i) = Scalar<T>.Multiply(Unsafe.Add(ref leftElement, i), Unsafe.Add(ref rightElement, i));

    return result;
  }

  /// <summary>Multiplies each element of a vector by a value.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<T> operator *(Vector<T> value, T factor) => value * new Vector<T>(factor);

  /// <summary>Multiplies each element of a vector by a value.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<T> operator *(T factor, Vector<T> value) => value * new Vector<T>(factor);

  /// <summary>Divides the elements of the first vector by those of the second.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<T> operator /(Vector<T> left, Vector<T> right) {
    if (typeof(T) == typeof(float)) {
      ref var l = ref Unsafe.As<Vector<T>, float>(ref left);
      ref var r = ref Unsafe.As<Vector<T>, float>(ref right);
      l /= r;
      Unsafe.Add(ref l, 1) /= Unsafe.Add(ref r, 1);
      Unsafe.Add(ref l, 2) /= Unsafe.Add(ref r, 2);
      Unsafe.Add(ref l, 3) /= Unsafe.Add(ref r, 3);
      return left;
    }

    if (typeof(T) == typeof(double)) {
      ref var l = ref Unsafe.As<Vector<T>, double>(ref left);
      ref var r = ref Unsafe.As<Vector<T>, double>(ref right);
      l /= r;
      Unsafe.Add(ref l, 1) /= Unsafe.Add(ref r, 1);
      return left;
    }

    Vector<T> result = default;
    ref var target = ref _First(ref result);
    ref var leftElement = ref _First(ref left);
    ref var rightElement = ref _First(ref right);
    for (var i = 0; i < Count; ++i)
      Unsafe.Add(ref target, i) = Scalar<T>.Divide(Unsafe.Add(ref leftElement, i), Unsafe.Add(ref rightElement, i));

    return result;
  }

  /// <summary>Negates each element; that of a floating-point number changes its sign only, so zero becomes negative zero.</summary>
  public static Vector<T> operator -(Vector<T> value) => _IsFloatingPoint ? new(value._lower ^ _SignBits, value._upper ^ _SignBits) : default(Vector<T>) - value;

  /// <summary>Combines the bits of two vectors with and.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<T> operator &(Vector<T> left, Vector<T> right) => new(left._lower & right._lower, left._upper & right._upper);

  /// <summary>Combines the bits of two vectors with or.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<T> operator |(Vector<T> left, Vector<T> right) => new(left._lower | right._lower, left._upper | right._upper);

  /// <summary>Combines the bits of two vectors with exclusive or.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<T> operator ^(Vector<T> left, Vector<T> right) => new(left._lower ^ right._lower, left._upper ^ right._upper);

  /// <summary>Inverts all bits of a vector.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector<T> operator ~(Vector<T> value) => new(~value._lower, ~value._upper);

  /// <summary>Determines whether all elements of two vectors are equal; NaN equals nothing.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool operator ==(Vector<T> left, Vector<T> right) => _IsInteger ? left._lower == right._lower && left._upper == right._upper : Vector.EqualsAll(left, right);

  /// <summary>Determines whether any elements of two vectors differ; NaN differs from everything.</summary>
  public static bool operator !=(Vector<T> left, Vector<T> right) => !(left == right);

  /// <summary>Takes the bits of a vector for those of a vector of <see cref="byte"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static explicit operator Vector<byte>(Vector<T> value) => new(value._lower, value._upper);

  /// <summary>Takes the bits of a vector for those of a vector of <see cref="sbyte"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static explicit operator Vector<sbyte>(Vector<T> value) => new(value._lower, value._upper);

  /// <summary>Takes the bits of a vector for those of a vector of <see cref="short"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static explicit operator Vector<short>(Vector<T> value) => new(value._lower, value._upper);

  /// <summary>Takes the bits of a vector for those of a vector of <see cref="ushort"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static explicit operator Vector<ushort>(Vector<T> value) => new(value._lower, value._upper);

  /// <summary>Takes the bits of a vector for those of a vector of <see cref="int"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static explicit operator Vector<int>(Vector<T> value) => new(value._lower, value._upper);

  /// <summary>Takes the bits of a vector for those of a vector of <see cref="uint"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static explicit operator Vector<uint>(Vector<T> value) => new(value._lower, value._upper);

  /// <summary>Takes the bits of a vector for those of a vector of <see cref="long"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static explicit operator Vector<long>(Vector<T> value) => new(value._lower, value._upper);

  /// <summary>Takes the bits of a vector for those of a vector of <see cref="ulong"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static explicit operator Vector<ulong>(Vector<T> value) => new(value._lower, value._upper);

  /// <summary>Takes the bits of a vector for those of a vector of <see cref="float"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static explicit operator Vector<float>(Vector<T> value) => new(value._lower, value._upper);

  /// <summary>Takes the bits of a vector for those of a vector of <see cref="double"/>.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static explicit operator Vector<double>(Vector<T> value) => new(value._lower, value._upper);

  #endregion

  /// <summary>Gets the element at a position.</summary>
  /// <param name="index">The position.</param>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is negative or not less than <see cref="Count"/>.</exception>
  public T this[int index] {
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    get {
      if ((uint)index >= (uint)Count)
        _ThrowOutOfRange(nameof(index));

      var self = this;
      return Unsafe.Add(ref _First(ref self), index);
    }
  }

  /// <summary>Copies the elements to the start of an array.</summary>
  /// <param name="destination">The array; <see langword="null"/> is a <see cref="NullReferenceException"/>, as in .NET.</param>
  /// <exception cref="ArgumentException">The array has fewer elements than the vector.</exception>
  public void CopyTo(T[] destination) {
    if (destination.Length < Count)
      _ThrowTooShort();

    Unsafe.WriteUnaligned(ref Unsafe.As<T, byte>(ref destination[0]), this);
  }

  /// <summary>Copies the elements to an array, from a position on.</summary>
  /// <param name="destination">The array; <see langword="null"/> is a <see cref="NullReferenceException"/>, as in .NET.</param>
  /// <param name="startIndex">The position of the first element.</param>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="startIndex"/> is no position in the array.</exception>
  /// <exception cref="ArgumentException">There is not enough room from <paramref name="startIndex"/> on.</exception>
  public void CopyTo(T[] destination, int startIndex) {
    if ((uint)startIndex >= (uint)destination.Length)
      _ThrowOutOfRange(nameof(startIndex));
    if (destination.Length - startIndex < Count)
      _ThrowTooShort();

    Unsafe.WriteUnaligned(ref Unsafe.As<T, byte>(ref destination[startIndex]), this);
  }

  /// <summary>Copies the elements to the start of a span.</summary>
  /// <param name="destination">The span.</param>
  /// <exception cref="ArgumentException">The span has fewer elements than the vector.</exception>
  public void CopyTo(Span<T> destination) {
    if (destination.Length < Count)
      _ThrowTooShort();

    Unsafe.WriteUnaligned(ref Unsafe.As<T, byte>(ref MemoryMarshal.GetReference(destination)), this);
  }

  /// <summary>Determines whether all elements equal those of another vector; unlike for <c>==</c>, NaN equals NaN.</summary>
  public bool Equals(Vector<T> other) {
    if (_IsInteger)
      return this._lower == other._lower && this._upper == other._upper;

    if (!_IsFloatingPoint)
      return Vector.EqualsAll(this, other);

    var bothNaN = ~(Vector.Equals(this, this) | Vector.Equals(other, other));
    var equal = Vector.Equals(this, other) | bothNaN;
    return (equal._lower & equal._upper) == ulong.MaxValue;
  }

  /// <inheritdoc/>
  public override bool Equals(object? obj) => obj is Vector<T> other && this.Equals(other);

  /// <inheritdoc/>
  public override int GetHashCode() {
    if (Unsafe.SizeOf<T>() > 8)
      return this[0].GetHashCode();

    // equal elements need equal hash codes: one for all NaN, one for both zeros
    var value = this;
    if (_IsFloatingPoint)
      value = Vector.ConditionalSelect(Vector.Equals(value, value), Vector.AndNot(value, Vector.Equals(value, default)), AllBitsSet);

    return unchecked((17 * 31 + value._lower.GetHashCode()) * 31 + value._upper.GetHashCode());
  }

  /// <summary>Returns the elements as text, in the general format of the current culture.</summary>
  public override string ToString() => this.ToString("G", CultureInfo.CurrentCulture);

  /// <summary>Returns the elements as text, in the given format of the current culture.</summary>
  /// <param name="format">The format of each element.</param>
  public string ToString(string? format) => this.ToString(format, CultureInfo.CurrentCulture);

  /// <summary>Returns the elements as text: in angle brackets, separated by the group separator of the numbers and a space.</summary>
  /// <param name="format">The format of each element.</param>
  /// <param name="formatProvider">The culture, or <see langword="null"/> for the current one.</param>
  public string ToString(string? format, IFormatProvider? formatProvider) {
    var separator = NumberFormatInfo.GetInstance(formatProvider).NumberGroupSeparator;
    StringBuilder result = new();
    result.Append('<');
    for (var i = 0; i < Count; ++i) {
      if (i > 0)
        result.Append(separator).Append(' ');

      var element = this[i];
      result.Append(element is IFormattable formattable ? formattable.ToString(format, formatProvider) : element.ToString());
    }

    return result.Append('>').ToString();
  }

  #region helpers

  /// <summary>The first element of a vector; the others follow it.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  internal static ref T _First(ref Vector<T> vector) => ref Unsafe.As<Vector<T>, T>(ref vector);

  // The sign bits are kept out of the calculation, so that no carry reaches the next lane, and are added without one.
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  internal static ulong _AddLanes(ulong left, ulong right, ulong signs) => unchecked((left & ~signs) + (right & ~signs)) ^ ((left ^ right) & signs);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  internal static ulong _SubtractLanes(ulong left, ulong right, ulong signs) => unchecked((left | signs) - (right & ~signs)) ^ ((left ^ ~right) & signs);

  // The lower bits of a product depend neither on the sign nor on the higher bits of the factors.
  private static ulong _MultiplyLanes(ulong left, ulong right) {
    var bits = Unsafe.SizeOf<T>() * 8;
    var element = ulong.MaxValue >> (64 - bits);
    var result = 0ul;
    for (var shift = 0; shift < 64; shift += bits)
      result |= (unchecked((left >> shift) * (right >> shift)) & element) << shift;

    return result;
  }

  [MethodImpl(MethodImplOptions.NoInlining)]
  private static void _ThrowOutOfRange(string parameterName) => throw new ArgumentOutOfRangeException(parameterName);

  [MethodImpl(MethodImplOptions.NoInlining)]
  private static void _ThrowTooShort() => throw new ArgumentException("Destination is too short.", "destination");

  #endregion

}

#endif
