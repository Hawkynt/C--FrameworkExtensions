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

// The framework's and the official package's own Vector differ from today's .NET in NaN, negative zero, conversions out of range and exceptions.
#if NET10_0_OR_GREATER || !(NET45_OR_GREATER || NETSTANDARD || NETCOREAPP)
#define CURRENT_SEMANTICS
#endif

using System;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics;
using NUnit.Framework;

namespace Backports.Tests;

/// <summary>
///   System.Numerics.Vector and Vector&lt;T&gt;: the polyfill before .NET Framework 4.5, the official package or the framework's own elsewhere.
/// </summary>
[TestFixture]
[Category("Unit")]
public class NumericsVectorTests {

  /// <summary>An array as long as a vector, with the given elements repeated as often as needed.</summary>
  private static T[] _Repeat<T>(params T[] elements) where T : struct {
    var result = new T[Vector<T>.Count];
    for (var i = 0; i < result.Length; ++i)
      result[i] = elements[i % elements.Length];

    return result;
  }

  private static Vector<T> _Vector<T>(params T[] elements) where T : struct => new(_Repeat(elements));

  private static T[] _Elements<T>(Vector<T> vector) where T : struct {
    var result = new T[Vector<T>.Count];
    vector.CopyTo(result);
    return result;
  }

  private static void _AreElements<T>(Vector<T> actual, params T[] expected) where T : struct
    => Assert.That(_Elements(actual), Is.EqualTo(_Repeat(expected)));

  /// <summary>Each element must have all bits set where <paramref name="expected"/> is true, and none elsewhere.</summary>
  private static void _IsMask<T>(Vector<T> actual, params bool[] expected) where T : struct {
    var size = Unsafe.SizeOf<T>();
    var bytes = _Elements(Vector.AsVectorByte(actual));
    for (var i = 0; i < bytes.Length; ++i)
      Assert.That(bytes[i], Is.EqualTo(expected[i / size % expected.Length] ? byte.MaxValue : byte.MinValue), $"element {i / size}");
  }

  private static bool _IsNegativeZero(double value) => BitConverter.DoubleToInt64Bits(value) == long.MinValue;

  #region Vector<T>

  [Test]
  public void Count_TimesSize_IsTheSameForEveryType() {
    Assert.That(Vector<byte>.Count, Is.GreaterThanOrEqualTo(16));
    Assert.That(Vector<short>.Count * 2, Is.EqualTo(Vector<byte>.Count));
    Assert.That(Vector<float>.Count * 4, Is.EqualTo(Vector<byte>.Count));
    Assert.That(Vector<ulong>.Count * 8, Is.EqualTo(Vector<byte>.Count));
  }

  [Test]
  public void Constructor_Value_FillsEveryElement() {
    _AreElements(new Vector<sbyte>(-3), (sbyte)-3);
    _AreElements(new Vector<ushort>(0xABCD), (ushort)0xABCD);
    _AreElements(new Vector<int>(int.MinValue), int.MinValue);
    _AreElements(new Vector<double>(-1.5), -1.5);
    _AreElements(Vector<float>.One, 1f);
    _AreElements(Vector<long>.Zero, 0L);
  }

  [Test]
  public void Constructor_ArrayAndIndex_StartsThere() {
    var values = Enumerable.Range(0, Vector<int>.Count + 2).ToArray();
    Assert.That(_Elements(new Vector<int>(values)), Is.EqualTo(values.Take(Vector<int>.Count).ToArray()));
    Assert.That(_Elements(new Vector<int>(values, 2)), Is.EqualTo(values.Skip(2).ToArray()));
  }

  [Test]
  public void CopyTo_ArrayAndIndex_LeavesTheRest() {
    var target = new short[Vector<short>.Count + 2];
    new Vector<short>(7).CopyTo(target, 1);
    Assert.That(target[0], Is.Zero);
    Assert.That(target[target.Length - 1], Is.Zero);
    Assert.That(target.Count(x => x == 7), Is.EqualTo(Vector<short>.Count));
  }

  [Test]
  public void CopyTo_Span_CopiesElementsOrBytes() {
    var vector = _Vector(1, -2);
    var elements = new int[Vector<int>.Count + 1];
    vector.CopyTo(elements.AsSpan());
    Assert.That(elements.Take(Vector<int>.Count).ToArray(), Is.EqualTo(_Repeat(1, -2)));
    Assert.That(elements[Vector<int>.Count], Is.Zero);

    var bytes = new byte[Vector<byte>.Count];
    vector.CopyTo(bytes.AsSpan());
    Assert.That(BitConverter.ToInt32(bytes, 4), Is.EqualTo(-2));

    Assert.Throws<ArgumentException>(() => _Vector(1).CopyTo(new int[Vector<int>.Count - 1].AsSpan()));
    Assert.Throws<ArgumentException>(() => _Vector(1).CopyTo(new byte[Vector<byte>.Count - 1].AsSpan()));
  }

  [Test]
  public void TryCopyTo_Span_TellsWhetherThereWasRoom() {
    var bytes = new byte[Vector<byte>.Count];
    Assert.That(_Vector<byte>(1, 2).TryCopyTo(bytes.AsSpan()), Is.True);
    Assert.That(bytes, Is.EqualTo(_Repeat<byte>(1, 2)));
    Assert.That(_Vector(3L).TryCopyTo(bytes.AsSpan()), Is.True);
    Assert.That(BitConverter.ToInt64(bytes, 8), Is.EqualTo(3));

    var tooShort = new long[Vector<long>.Count - 1];
    Assert.That(_Vector(3L).TryCopyTo(tooShort.AsSpan()), Is.False);
    Assert.That(_Vector(3L).TryCopyTo(bytes.AsSpan(1)), Is.False);
    Assert.That(tooShort, Is.All.Zero);
  }

#if CURRENT_SEMANTICS

  [Test]
  public void ArrayMembers_WrongArguments_Throw() {
    var count = Vector<int>.Count;
    Assert.Throws<NullReferenceException>(() => _ = new Vector<int>((int[])null));
    Assert.Throws<ArgumentOutOfRangeException>(() => _ = new Vector<int>(new int[count - 1]));
    Assert.Throws<ArgumentOutOfRangeException>(() => _ = new Vector<int>(new int[count], 1));
    Assert.Throws<ArgumentOutOfRangeException>(() => _ = new Vector<int>(new int[count], -1));
    Assert.Throws<NullReferenceException>(() => Vector<int>.One.CopyTo((int[])null));
    Assert.Throws<ArgumentException>(() => Vector<int>.One.CopyTo(new int[count - 1]));
    Assert.Throws<ArgumentException>(() => Vector<int>.One.CopyTo(new int[count], 1));
    Assert.Throws<ArgumentOutOfRangeException>(() => Vector<int>.One.CopyTo(new int[count], -1));
    Assert.Throws<ArgumentOutOfRangeException>(() => Vector<int>.One.CopyTo(new int[count], count));
    Assert.Throws<ArgumentOutOfRangeException>(() => _ = Vector<int>.One[-1]);
    Assert.Throws<ArgumentOutOfRangeException>(() => _ = Vector<int>.One[count]);
  }

#endif

  [Test]
  public void AddAndSubtract_Integers_WrapAroundWithoutCarry() {
    _AreElements(_Vector<byte>(255, 1, 128) + _Vector<byte>(1, 2, 128), _Elements(_Vector<byte>(0, 3, 0)));
    _AreElements(_Vector<byte>(0, 5) - _Vector<byte>(1, 3), (byte)255, (byte)2);
    _AreElements(_Vector<short>(short.MaxValue, -1) + _Vector<short>(1, 1), short.MinValue, (short)0);
    _AreElements(_Vector<short>(short.MinValue, 0) - _Vector<short>(1, -1), short.MaxValue, (short)1);
    _AreElements(_Vector(int.MaxValue, -1) + _Vector(1, 1), int.MinValue, 0);
    _AreElements(_Vector(0u, 7u) - _Vector(1u, 7u), uint.MaxValue, 0u);
    _AreElements(_Vector(long.MinValue, 1) - _Vector(1L, 2L), long.MaxValue, -1L);
    _AreElements(Vector.Add(_Vector(1.5f, -2f), _Vector(1f, 2f)), 2.5f, 0f);
    _AreElements(Vector.Subtract(_Vector(1.5, 2), _Vector(1d, 3d)), 0.5, -1);
  }

  [Test]
  public void Multiply_VectorsAndValue() {
    _AreElements(_Vector<byte>(200, 3) * _Vector<byte>(2, 5), (byte)144, (byte)15);
    _AreElements(_Vector(1, -2) * 3, 3, -6);
    _AreElements(3L * _Vector(1L, -2L), 3L, -6L);
    _AreElements(Vector.Multiply(2f, _Vector(1.5f, -2f)), 3f, -4f);
    _AreElements(Vector.Multiply(_Vector(1.5, -2), 2d), 3d, -4d);
  }

  [Test]
  public void Divide_Integers_CutsAndThrowsForZero() {
    _AreElements(_Vector(7, -7) / _Vector(2, 2), 3, -3);
    _AreElements(Vector.Divide(_Vector(1f, -1f), _Vector(0f, 0f)), float.PositiveInfinity, float.NegativeInfinity);
    Assert.Throws<DivideByZeroException>(() => _ = Vector<int>.One / Vector<int>.Zero);
  }

  [Test]
  public void BitOperators_CombineBits() {
    var left = _Vector(0b1100);
    var right = _Vector(0b1010);
    _AreElements(left & right, 0b1000);
    _AreElements(left | right, 0b1110);
    _AreElements(left ^ right, 0b0110);
    _AreElements(~left, ~0b1100);
  }

  [Test]
  public void ExplicitCast_TakesTheBits() {
    _AreElements((Vector<int>)_Vector(1f), 0x3F800000);
    _AreElements((Vector<byte>)_Vector(0x04030201u), (byte)1, (byte)2, (byte)3, (byte)4);
    _AreElements((Vector<double>)_Vector(0x3FF0000000000000L), 1d);
    _AreElements((Vector<ulong>)_Vector<sbyte>(-1), ulong.MaxValue);
  }

  [Test]
  public void Equality_ComparesElements() {
    Assert.That(_Vector(1, 2) == _Vector(1, 2), Is.True);
    Assert.That(_Vector(1, 2) != _Vector(1, 3), Is.True);
    Assert.That(_Vector(1, 2).Equals((object)_Vector(1, 2)), Is.True);
    Assert.That(_Vector(1).Equals((object)_Vector(1u)), Is.False);
    Assert.That(_Vector(1).Equals(null), Is.False);
    Assert.That(_Vector(0d) == _Vector(-0d), Is.True);
    Assert.That(_Vector(double.NaN) == _Vector(double.NaN), Is.False);
    Assert.That(_Vector(double.NaN) != _Vector(double.NaN), Is.True);
  }

#if CURRENT_SEMANTICS

  [Test]
  public void Equals_NaNAndZeros_AreEqualWithEqualHashCodes() {
    Assert.That(_Vector(double.NaN, 0d).Equals(_Vector(-double.NaN, -0d)), Is.True);
    Assert.That(_Vector(double.NaN, 0d).GetHashCode(), Is.EqualTo(_Vector(-double.NaN, -0d).GetHashCode()));
    Assert.That(_Vector(float.NaN, 0f).Equals(_Vector(-float.NaN, -0f)), Is.True);
    Assert.That(_Vector(float.NaN, 0f).GetHashCode(), Is.EqualTo(_Vector(-float.NaN, -0f).GetHashCode()));
  }

  [Test]
  public void Negate_Zero_IsNegativeZero() {
    Assert.That(_IsNegativeZero((-Vector<double>.Zero)[0]), Is.True);
    Assert.That(_IsNegativeZero(Vector.Negate(Vector<float>.Zero)[1]), Is.True);
  }

#endif

  [Test]
  public void Negate_ChangesTheSign() {
    _AreElements(-_Vector<short>(1, short.MinValue), (short)-1, short.MinValue);
    _AreElements(-_Vector<byte>(1, 0), (byte)255, (byte)0);
    _AreElements(-_Vector(1.5, -2), -1.5, 2);
  }

  [Test]
  public void ToString_UsesFormatAndGroupSeparatorOfTheCulture() {
    var german = new CultureInfo("de-DE");
    Assert.That(_Vector(1234.5).ToString("N1", CultureInfo.InvariantCulture), Is.EqualTo("<" + string.Join(", ", _Repeat(1234.5).Select(_ => "1,234.5").ToArray()) + ">"));
    Assert.That(_Vector(1234.5).ToString("N1", german), Is.EqualTo("<" + string.Join(". ", _Repeat(1234.5).Select(_ => "1.234,5").ToArray()) + ">"));
    Assert.That(_Vector(7).ToString(), Is.EqualTo(_Vector(7).ToString("G")));
    Assert.That(_Vector(7).ToString("G", null), Is.EqualTo(_Vector(7).ToString()));
  }

  #endregion

  #region comparisons

  [Test]
  public void Comparisons_Integers_RespectTheSign() {
    _IsMask(Vector.GreaterThan(_Vector<byte>(200, 1), _Vector<byte>(100, 1)), true, false);
    _IsMask(Vector.GreaterThan(_Vector<sbyte>(-56, 1), _Vector<sbyte>(100, 0)), false, true);
    _IsMask(Vector.LessThan(_Vector(-1, 5), _Vector(0, 5)), true, false);
    _IsMask(Vector.LessThanOrEqual(_Vector(-1L, 6L), _Vector(-1L, 5L)), true, false);
    _IsMask(Vector.GreaterThanOrEqual(_Vector(ulong.MaxValue, 0ul), _Vector(1ul, 1ul)), true, false);
    _IsMask(Vector.Equals(_Vector(1, 2), _Vector(1, 3)), true, false);
  }

  [Test]
  public void Comparisons_FloatingPoint_ReturnIntegersAndNeverMatchNaN() {
    var left = _Vector(1f, float.NaN);
    Vector<int> equal = Vector.Equals(left, left);
    Vector<int> less = Vector.LessThan(left, _Vector(2f));
    Vector<int> lessOrEqual = Vector.LessThanOrEqual(left, left);
    Vector<int> greater = Vector.GreaterThan(left, _Vector(0f));
    Vector<int> greaterOrEqual = Vector.GreaterThanOrEqual(left, left);
    foreach (var mask in new[] { equal, less, lessOrEqual, greater, greaterOrEqual })
      _AreElements(mask, -1, 0);

    var wide = _Vector(double.NaN, 0d);
    Vector<long> wideEqual = Vector.Equals(wide, _Vector(double.NaN, -0d));
    Vector<long> wideLess = Vector.LessThan(wide, _Vector(1d));
    _AreElements(wideEqual, 0L, -1L);
    _AreElements(wideLess, 0L, -1L);
  }

  [Test]
  public void AllAndAny_LookAtEveryElement() {
    var mixed = _Vector(1, 2);
    Assert.That(Vector.EqualsAny(mixed, _Vector(2)), Is.True);
    Assert.That(Vector.EqualsAll(mixed, _Vector(2)), Is.False);
    Assert.That(Vector.GreaterThanAll(mixed, _Vector(0)), Is.True);
    Assert.That(Vector.GreaterThanAny(mixed, _Vector(2)), Is.False);
    Assert.That(Vector.GreaterThanOrEqualAll(mixed, _Vector(1)), Is.True);
    Assert.That(Vector.GreaterThanOrEqualAny(mixed, _Vector(3)), Is.False);
    Assert.That(Vector.LessThanAll(mixed, _Vector(2)), Is.False);
    Assert.That(Vector.LessThanAny(mixed, _Vector(2)), Is.True);
    Assert.That(Vector.LessThanOrEqualAll(mixed, _Vector(2)), Is.True);
    Assert.That(Vector.LessThanOrEqualAny(mixed, _Vector(0)), Is.False);
  }

  [Test]
  public void EqualsAllAndAny_NaN_IsNotEqual() {
    Assert.That(Vector.EqualsAll(_Vector(float.NaN), _Vector(float.NaN)), Is.False);
    Assert.That(Vector.EqualsAny(_Vector(double.NaN), _Vector(double.NaN)), Is.False);
    Assert.That(Vector.EqualsAll(_Vector(0f), _Vector(-0f)), Is.True);
  }

  #endregion

  #region arithmetic and bits

  [Test]
  public void AndNot_KeepsTheBitsOfTheFirst() => _AreElements(Vector.AndNot(_Vector(0b1100), _Vector(0b1010)), 0b0100);

  [Test]
  public void ConditionalSelect_TakesBits() {
    _AreElements(Vector.ConditionalSelect(_Vector(-1, 0), _Vector(1f), _Vector(2f)), 1f, 2f);
    _AreElements(Vector.ConditionalSelect(_Vector(-1L, 0L), _Vector(1d), _Vector(2d)), 1d, 2d);
    _AreElements(Vector.ConditionalSelect(_Vector(0xF0), _Vector(0xAB), _Vector(0xCD)), 0xAD);
  }

  [Test]
  public void MinAndMax_Integers() {
    _AreElements(Vector.Min(_Vector<byte>(200, 1), _Vector<byte>(100, 2)), (byte)100, (byte)1);
    _AreElements(Vector.Max(_Vector(-5, 1), _Vector(3, 0)), 3, 1);
    _AreElements(Vector.Max(_Vector(ulong.MaxValue, 0ul), _Vector(1ul, 1ul)), ulong.MaxValue, 1ul);
    _AreElements(Vector.Min(_Vector(1.5f, -1f), _Vector(1f, 2f)), 1f, -1f);
  }

#if CURRENT_SEMANTICS

  [Test]
  public void MinAndMax_NaNWinsAndNegativeZeroIsLess() {
    _AreElements(Vector.Min(_Vector(double.NaN, 1d), _Vector(1d, double.NaN)), double.NaN);
    _AreElements(Vector.Max(_Vector(float.NaN, 1f), _Vector(1f, float.NaN)), float.NaN);
    Assert.That(_IsNegativeZero(Vector.Min(_Vector(0d), _Vector(-0d))[0]), Is.True);
    Assert.That(_IsNegativeZero(Vector.Min(_Vector(-0d), _Vector(0d))[0]), Is.True);
    Assert.That(_IsNegativeZero(Vector.Max(_Vector(0d), _Vector(-0d))[0]), Is.False);
    Assert.That(_IsNegativeZero(Vector.Max(_Vector(-0d), _Vector(0d))[0]), Is.False);
  }

  [Test]
  public void Abs_SmallestInteger_StaysAsItIs() {
    _AreElements(Vector.Abs(_Vector(int.MinValue, -5)), int.MinValue, 5);
    _AreElements(Vector.Abs(_Vector<sbyte>(sbyte.MinValue, -5)), sbyte.MinValue, (sbyte)5);
  }

#endif

  [Test]
  public void Abs_DropsTheSign() {
    _AreElements(Vector.Abs(_Vector(-1L, 2L)), 1L, 2L);
    _AreElements(Vector.Abs(_Vector<byte>(200)), (byte)200);
    _AreElements(Vector.Abs(_Vector(-1.5f, float.NegativeInfinity)), 1.5f, float.PositiveInfinity);
  }

  [Test]
  public void SquareRoot_IntegersCutTheFraction() {
    _AreElements(Vector.SquareRoot(_Vector<byte>(255, 9)), (byte)15, (byte)3);
    _AreElements(Vector.SquareRoot(_Vector(99, 0)), 9, 0);
    _AreElements(Vector.SquareRoot(_Vector(2.25, 4)), 1.5, 2);
  }

  [Test]
  public void Dot_SumsTheProducts() {
    Assert.That(Vector.Dot(_Vector(1, 2), _Vector(3, -4)), Is.EqualTo(-5 * (Vector<int>.Count / 2)));
    Assert.That(Vector.Dot(_Vector(1.5, 2), _Vector(2d, 1d)), Is.EqualTo(5d * (Vector<double>.Count / 2)));
  }

#if CURRENT_SEMANTICS

  [Test]
  public void NativeIntegers_AreSupported() {
    _AreElements(_Vector<nint>(-7, 3) * _Vector<nint>(2, 2), (nint)(-14), (nint)6);
    _AreElements(_Vector<nint>(-7, 9) / _Vector<nint>(2, 3), (nint)(-3), (nint)3);
    _AreElements(_Vector<nuint>(7, 9) / _Vector<nuint>(2, 3), (nuint)3, (nuint)3);
    _AreElements(Vector.SquareRoot(_Vector<nuint>(17, 9)), (nuint)4, (nuint)3);

    var narrow = Vector128.Create(6L).AsNInt();
    Assert.That((narrow * narrow).ToScalar(), Is.EqualTo((nint)36));
    Assert.That((narrow / narrow).ToScalar(), Is.EqualTo((nint)1));
  }

#endif

  #endregion

  #region conversions

  [Test]
  public void AsVector_TakesTheBits() {
    _AreElements(Vector.AsVectorSByte(_Vector<byte>(255)), (sbyte)-1);
    _AreElements(Vector.AsVectorInt16(_Vector(0x00020001)), (short)1, (short)2);
    _AreElements(Vector.AsVectorUInt16(_Vector(0x00020001)), (ushort)1, (ushort)2);
    _AreElements(Vector.AsVectorUInt32(_Vector(-1)), uint.MaxValue);
    _AreElements(Vector.AsVectorUInt64(_Vector(-1)), ulong.MaxValue);
    _AreElements(Vector.AsVectorSingle(_Vector(0x3F800000)), 1f);
  }

  [Test]
  public void ConvertToFloatingPoint_IsTheNearestNumber() {
    _AreElements(Vector.ConvertToSingle(_Vector(16777217, int.MinValue)), 16777216f, -2147483648f);
    _AreElements(Vector.ConvertToSingle(_Vector(uint.MaxValue, 3u)), 4294967296f, 3f);
    _AreElements(Vector.ConvertToDouble(_Vector(-3L, long.MaxValue)), -3d, 9223372036854775808d);
    _AreElements(Vector.ConvertToDouble(_Vector(ulong.MaxValue, 9007199254740993ul)), 18446744073709551616d, 9007199254740992d);
  }

  [Test]
  public void ConvertToInteger_CutsTheFraction() {
    _AreElements(Vector.ConvertToInt32(_Vector(2.9f, -2.9f)), 2, -2);
    _AreElements(Vector.ConvertToUInt32(_Vector(2.9f, 3000000000f)), 2u, 3000000000u);
    _AreElements(Vector.ConvertToInt64(_Vector(2.9, -4611686018427387904d)), 2L, -4611686018427387904L);
    _AreElements(Vector.ConvertToUInt64(_Vector(2.9, 9223372036854777856d)), 2ul, 9223372036854777856ul);
  }

#if CURRENT_SEMANTICS

  [Test]
  public void ConvertToInteger_OutOfRange_IsTheLimit() {
    _AreElements(Vector.ConvertToInt32(_Vector(float.NaN, 1E10f)), 0, int.MaxValue);
    _AreElements(Vector.ConvertToInt32(_Vector(float.NegativeInfinity, 2147483520f)), int.MinValue, 2147483520);
    _AreElements(Vector.ConvertToUInt32(_Vector(-1f, 1E10f)), 0u, uint.MaxValue);
    _AreElements(Vector.ConvertToInt64(_Vector(double.NaN, 1E30)), 0L, long.MaxValue);
    _AreElements(Vector.ConvertToUInt64(_Vector(-1d, 1E30)), 0ul, ulong.MaxValue);
  }

#endif

  [Test]
  public void Narrow_CutsAndKeepsTheOrder() {
    var half = Vector<sbyte>.Count / 2;
    var narrow = _Elements(Vector.Narrow(_Vector<short>(0x0102), _Vector<short>(-1)));
    Assert.That(narrow.Take(half), Is.All.EqualTo((sbyte)2));
    Assert.That(narrow.Skip(half), Is.All.EqualTo((sbyte)-1));

    Assert.That(Vector.Narrow(_Vector<ushort>(0x0102), _Vector<ushort>(3))[0], Is.EqualTo((byte)2));
    Assert.That(Vector.Narrow(_Vector(0x10002), _Vector(3))[0], Is.EqualTo((short)2));
    Assert.That(Vector.Narrow(_Vector(0x10002u), _Vector(3u))[0], Is.EqualTo((ushort)2));
    Assert.That(Vector.Narrow(_Vector(0x100000002L), _Vector(3L))[0], Is.EqualTo(2));
    Assert.That(Vector.Narrow(_Vector(0x100000002ul), _Vector(3ul))[Vector<uint>.Count - 1], Is.EqualTo(3u));
    Assert.That(Vector.Narrow(_Vector(0.1), _Vector(1E300))[Vector<float>.Count - 1], Is.EqualTo(float.PositiveInfinity));
  }

  [Test]
  public void Widen_SplitsAndKeepsTheSign() {
    var values = new sbyte[Vector<sbyte>.Count];
    for (var i = 0; i < values.Length; ++i)
      values[i] = (sbyte)(-i);

    Vector.Widen(new Vector<sbyte>(values), out var low, out var high);
    for (var i = 0; i < Vector<short>.Count; ++i) {
      Assert.That(low[i], Is.EqualTo(-i));
      Assert.That(high[i], Is.EqualTo(-i - Vector<short>.Count));
    }

    Vector.Widen(_Vector<byte>(200), out Vector<ushort> lowUInt16, out _);
    Vector.Widen(_Vector<short>(-2), out Vector<int> lowInt32, out _);
    Vector.Widen(_Vector<ushort>(50000), out _, out Vector<uint> highUInt32);
    Vector.Widen(_Vector(-2), out Vector<long> lowInt64, out _);
    Vector.Widen(_Vector(3000000000u), out _, out Vector<ulong> highUInt64);
    Vector.Widen(_Vector(0.5f), out Vector<double> lowDouble, out _);
    _AreElements(lowUInt16, (ushort)200);
    _AreElements(lowInt32, -2);
    _AreElements(highUInt32, 50000u);
    _AreElements(lowInt64, -2L);
    _AreElements(highUInt64, 3000000000ul);
    _AreElements(lowDouble, 0.5);
  }

  #endregion

}
