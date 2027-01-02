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

using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics;
using NUnit.Framework;

namespace Backports.Tests;

/// <summary>
///   The members .NET 10 added to Vector64, Vector128, Vector256 and Vector512; on .NET 10 and later these tests run against the framework's own.
/// </summary>
[TestFixture]
[Category("Unit")]
public class VectorNet10MembersTests {

  /// <summary>A vector whose elements are the given ones, repeated as often as needed.</summary>
  private static TVector _Vector<TVector, T>(params T[] elements) where TVector : struct where T : struct {
    TVector result = default;
    var count = Unsafe.SizeOf<TVector>() / Unsafe.SizeOf<T>();
    for (var i = 0; i < count; ++i)
      Unsafe.Add(ref Unsafe.As<TVector, T>(ref result), i) = elements[i % elements.Length];

    return result;
  }

  private static T[] _Elements<TVector, T>(TVector vector) where TVector : struct where T : struct {
    var result = new T[Unsafe.SizeOf<TVector>() / Unsafe.SizeOf<T>()];
    for (var i = 0; i < result.Length; ++i)
      result[i] = Unsafe.Add(ref Unsafe.As<TVector, T>(ref vector), i);

    return result;
  }

  /// <summary>Repeats the expected elements like <see cref="_Vector{TVector,T}"/> does and compares.</summary>
  private static void _AreElements<TVector, T>(TVector actual, params T[] expected) where TVector : struct where T : struct
    => Assert.That(_Elements<TVector, T>(actual), Is.EqualTo(_Elements<TVector, T>(_Vector<TVector, T>(expected))));

  /// <summary>Each element must have all bits set where <paramref name="expected"/> is true, and none elsewhere.</summary>
  private static void _IsMask<TVector, T>(TVector actual, params bool[] expected) where TVector : struct where T : struct {
    var size = Unsafe.SizeOf<T>();
    var bytes = _Elements<TVector, byte>(actual);
    for (var i = 0; i < bytes.Length; ++i)
      Assert.That(bytes[i], Is.EqualTo(expected[i / size % expected.Length] ? byte.MaxValue : byte.MinValue), $"element {i / size}");
  }

  #region Vector64

  [Test]
  public void Vector64_AddSaturate_StaysInRange() {
    _AreElements(Vector64.AddSaturate(_Vector<Vector64<byte>, byte>(250, 1), _Vector<Vector64<byte>, byte>(10, 2)), (byte)255, (byte)3);
    _AreElements(Vector64.AddSaturate(_Vector<Vector64<sbyte>, sbyte>(-128, 127), _Vector<Vector64<sbyte>, sbyte>(-1, 1)), (sbyte)-128, (sbyte)127);
    _AreElements(Vector64.AddSaturate(_Vector<Vector64<uint>, uint>(uint.MaxValue, 1), _Vector<Vector64<uint>, uint>(1, 2)), uint.MaxValue, 3u);
    _AreElements(Vector64.AddSaturate(_Vector<Vector64<int>, int>(int.MinValue, int.MaxValue), _Vector<Vector64<int>, int>(int.MinValue, 1)), int.MinValue, int.MaxValue);
    _AreElements(Vector64.AddSaturate(_Vector<Vector64<ulong>, ulong>(ulong.MaxValue), _Vector<Vector64<ulong>, ulong>(1)), ulong.MaxValue);
    _AreElements(Vector64.AddSaturate(_Vector<Vector64<long>, long>(long.MinValue), _Vector<Vector64<long>, long>(long.MinValue)), long.MinValue);
    _AreElements(Vector64.AddSaturate(_Vector<Vector64<long>, long>(long.MaxValue), _Vector<Vector64<long>, long>(1)), long.MaxValue);
    _AreElements(Vector64.AddSaturate(_Vector<Vector64<float>, float>(float.MaxValue, 1f), _Vector<Vector64<float>, float>(float.MaxValue, 2f)), float.PositiveInfinity, 3f);
  }

  [Test]
  public void Vector64_SubtractSaturate_StaysInRange() {
    _AreElements(Vector64.SubtractSaturate(_Vector<Vector64<byte>, byte>(1, 5), _Vector<Vector64<byte>, byte>(2, 3)), (byte)0, (byte)2);
    _AreElements(Vector64.SubtractSaturate(_Vector<Vector64<short>, short>(short.MinValue, 0), _Vector<Vector64<short>, short>(1, short.MinValue)), short.MinValue, short.MaxValue);
    _AreElements(Vector64.SubtractSaturate(_Vector<Vector64<ulong>, ulong>(1), _Vector<Vector64<ulong>, ulong>(2)), 0ul);
    _AreElements(Vector64.SubtractSaturate(_Vector<Vector64<long>, long>(0), _Vector<Vector64<long>, long>(long.MinValue)), long.MaxValue);
    _AreElements(Vector64.SubtractSaturate(_Vector<Vector64<long>, long>(long.MinValue), _Vector<Vector64<long>, long>(1)), long.MinValue);
  }

  [Test]
  public void Vector64_SearchForValue_FindsIt() {
    var count = Vector64<short>.Count;
    var vector = _Vector<Vector64<short>, short>(7, 3, 7, 5);
    Assert.That(Vector64.All(vector, (short)7), Is.False);
    Assert.That(Vector64.All(Vector64.Create((short)7), (short)7), Is.True);
    Assert.That(Vector64.Any(vector, (short)5), Is.True);
    Assert.That(Vector64.Any(vector, (short)4), Is.False);
    Assert.That(Vector64.None(vector, (short)4), Is.True);
    Assert.That(Vector64.None(vector, (short)3), Is.False);
    Assert.That(Vector64.Count(vector, (short)7), Is.EqualTo(count / 2));
    Assert.That(Vector64.IndexOf(vector, (short)3), Is.EqualTo(1));
    Assert.That(Vector64.LastIndexOf(vector, (short)7), Is.EqualTo(count - 2));
    Assert.That(Vector64.IndexOf(vector, (short)4), Is.EqualTo(-1));
    Assert.That(Vector64.LastIndexOf(vector, (short)4), Is.EqualTo(-1));
  }

  [Test]
  public void Vector64_SearchForValue_ComparesNumbers() {
    var nan = Vector64.Create(float.NaN);
    Assert.That(Vector64.All(nan, float.NaN), Is.False);
    Assert.That(Vector64.Any(nan, float.NaN), Is.False);
    Assert.That(Vector64.None(nan, float.NaN), Is.True);
    Assert.That(Vector64.Count(nan, float.NaN), Is.EqualTo(0));
    Assert.That(Vector64.IndexOf(nan, float.NaN), Is.EqualTo(-1));
    Assert.That(Vector64.LastIndexOf(nan, float.NaN), Is.EqualTo(-1));
    Assert.That(Vector64.All(Vector64.Create(-0d), 0d), Is.True);
  }

  [Test]
  public void Vector64_SearchInBytes_CoversTheWholeVector() {
    var count = Vector64<byte>.Count;
    var vector = Vector64.Create((byte)1);
    Assert.That(Vector64.All(vector, (byte)1), Is.True);
    Assert.That(Vector64.Count(vector, (byte)1), Is.EqualTo(count));
    Assert.That(Vector64.IndexOf(vector, (byte)1), Is.EqualTo(0));
    Assert.That(Vector64.LastIndexOf(vector, (byte)1), Is.EqualTo(count - 1));
    vector = Vector64.WithElement(vector, count - 1, (byte)2);
    Assert.That(Vector64.All(vector, (byte)1), Is.False);
    Assert.That(Vector64.IndexOf(vector, (byte)2), Is.EqualTo(count - 1));
  }

  [Test]
  public void Vector64_WhereAllBitsSet_LooksAtTheBits() {
    var mixed = _Vector<Vector64<int>, int>(0, -1);
    var count = Vector64<int>.Count;
    Assert.That(Vector64.AllWhereAllBitsSet(mixed), Is.False);
    Assert.That(Vector64.AllWhereAllBitsSet(Vector64.Create(-1)), Is.True);
    Assert.That(Vector64.AnyWhereAllBitsSet(mixed), Is.True);
    Assert.That(Vector64.NoneWhereAllBitsSet(mixed), Is.False);
    Assert.That(Vector64.NoneWhereAllBitsSet(Vector64.Create(1)), Is.True);
    Assert.That(Vector64.CountWhereAllBitsSet(mixed), Is.EqualTo(count / 2));
    Assert.That(Vector64.IndexOfWhereAllBitsSet(mixed), Is.EqualTo(1));
    Assert.That(Vector64.LastIndexOfWhereAllBitsSet(mixed), Is.EqualTo(count - 1));
    Assert.That(Vector64.IndexOfWhereAllBitsSet(Vector64.Create(1)), Is.EqualTo(-1));
    Assert.That(Vector64.LastIndexOfWhereAllBitsSet(Vector64.Create(1)), Is.EqualTo(-1));

    // a NaN is not all bits set, unless all its bits are
    var nan = Vector64.Create(float.NaN);
    var mask = _Vector<Vector64<float>, int>(-1);
    Assert.That(Vector64.AllWhereAllBitsSet(nan), Is.False);
    Assert.That(Vector64.AnyWhereAllBitsSet(nan), Is.False);
    Assert.That(Vector64.CountWhereAllBitsSet(nan), Is.EqualTo(0));
    Assert.That(Vector64.AllWhereAllBitsSet(mask), Is.True);
    Assert.That(Vector64.CountWhereAllBitsSet(mask), Is.EqualTo(Vector64<float>.Count));
    Assert.That(Vector64.LastIndexOfWhereAllBitsSet(_Vector<Vector64<double>, long>(-1)), Is.EqualTo(Vector64<double>.Count - 1));
  }

  [Test]
  public void Vector64_ClassifyFloat_GivesMasks() {
    // at most two elements at once, because that is all a Vector64 holds
    _IsMask<Vector64<float>, float>(Vector64.IsFinite(_Vector<Vector64<float>, float>(1f, float.NaN)), true, false);
    _IsMask<Vector64<float>, float>(Vector64.IsFinite(_Vector<Vector64<float>, float>(float.NegativeInfinity, float.MaxValue)), false, true);
    _IsMask<Vector64<float>, float>(Vector64.IsInfinity(_Vector<Vector64<float>, float>(float.NegativeInfinity, float.NaN)), true, false);
    _IsMask<Vector64<float>, float>(Vector64.IsInfinity(_Vector<Vector64<float>, float>(float.PositiveInfinity, float.MaxValue)), true, false);
    _IsMask<Vector64<float>, float>(Vector64.IsNegativeInfinity(_Vector<Vector64<float>, float>(float.NegativeInfinity, float.PositiveInfinity)), true, false);
    _IsMask<Vector64<float>, float>(Vector64.IsNormal(_Vector<Vector64<float>, float>(1.17549435E-38f, float.Epsilon)), true, false);
    _IsMask<Vector64<float>, float>(Vector64.IsNormal(_Vector<Vector64<float>, float>(0f, float.PositiveInfinity)), false, false);
    _IsMask<Vector64<float>, float>(Vector64.IsSubnormal(_Vector<Vector64<float>, float>(-float.Epsilon, 1.17549435E-38f)), true, false);
    _IsMask<Vector64<float>, float>(Vector64.IsSubnormal(_Vector<Vector64<float>, float>(0f, float.NaN)), false, false);
  }

  [TestCase(0d, true, true, false)]
  [TestCase(-0d, true, true, false)]
  [TestCase(1d, true, false, true)]
  [TestCase(-3d, true, false, true)]
  [TestCase(2d, true, true, false)]
  [TestCase(0.5d, false, false, false)]
  [TestCase(1.5d, false, false, false)]
  [TestCase(4503599627370497d, true, false, true)]
  [TestCase(9007199254740992d, true, true, false)]
  [TestCase(1E+300, true, true, false)]
  [TestCase(double.Epsilon, false, false, false)]
  [TestCase(double.NaN, false, false, false)]
  [TestCase(double.PositiveInfinity, false, false, false)]
  public void Vector64_ClassifyInteger_Double(double value, bool isInteger, bool isEven, bool isOdd) {
    var vector = Vector64.Create(value);
    _IsMask<Vector64<double>, double>(Vector64.IsInteger(vector), isInteger);
    _IsMask<Vector64<double>, double>(Vector64.IsEvenInteger(vector), isEven);
    _IsMask<Vector64<double>, double>(Vector64.IsOddInteger(vector), isOdd);
  }

  [Test]
  public void Vector64_ClassifyWholeNumberTypes_GivesMasks() {
    var vector = _Vector<Vector64<int>, int>(0, -3);
    _IsMask<Vector64<int>, int>(Vector64.IsFinite(vector), true);
    _IsMask<Vector64<int>, int>(Vector64.IsInteger(vector), true);
    _IsMask<Vector64<int>, int>(Vector64.IsInfinity(vector), false);
    _IsMask<Vector64<int>, int>(Vector64.IsNegativeInfinity(vector), false);
    _IsMask<Vector64<int>, int>(Vector64.IsNormal(vector), false, true);
    _IsMask<Vector64<int>, int>(Vector64.IsSubnormal(vector), false);
    _IsMask<Vector64<int>, int>(Vector64.IsEvenInteger(vector), true, false);
    _IsMask<Vector64<int>, int>(Vector64.IsOddInteger(vector), false, true);
    _IsMask<Vector64<ulong>, ulong>(Vector64.IsOddInteger(Vector64.Create(ulong.MaxValue)), true);
  }

  [Test]
  public void Vector64_NarrowWithSaturation_StaysInRange() {
    static void Check<TFrom, TTo>(Vector64<TTo> actual, TTo first, TTo second) where TFrom : struct where TTo : struct {
      var half = Vector64<TTo>.Count / 2;
      for (var i = 0; i < half; ++i) {
        Assert.That(Vector64.GetElement(actual, i), Is.EqualTo(first));
        Assert.That(Vector64.GetElement(actual, half + i), Is.EqualTo(second));
      }
    }

    Check<short, sbyte>(Vector64.NarrowWithSaturation(Vector64.Create((short)-300), Vector64.Create((short)128)), sbyte.MinValue, sbyte.MaxValue);
    Check<ushort, byte>(Vector64.NarrowWithSaturation(Vector64.Create((ushort)256), Vector64.Create((ushort)255)), byte.MaxValue, byte.MaxValue);
    Check<int, short>(Vector64.NarrowWithSaturation(Vector64.Create(int.MinValue), Vector64.Create(-5)), short.MinValue, (short)-5);
    Check<uint, ushort>(Vector64.NarrowWithSaturation(Vector64.Create(65536u), Vector64.Create(7u)), ushort.MaxValue, (ushort)7);
    Check<long, int>(Vector64.NarrowWithSaturation(Vector64.Create(long.MaxValue), Vector64.Create(long.MinValue)), int.MaxValue, int.MinValue);
    Check<ulong, uint>(Vector64.NarrowWithSaturation(Vector64.Create(ulong.MaxValue), Vector64.Create(1ul)), uint.MaxValue, 1u);
    Check<double, float>(Vector64.NarrowWithSaturation(Vector64.Create(1E+300), Vector64.Create(1.5d)), float.PositiveInfinity, 1.5f);
  }

  [Test]
  public void Vector64_ShuffleNative_SelectsElements() {
    _AreElements(Vector64.ShuffleNative(_Vector<Vector64<byte>, byte>(1, 2), _Vector<Vector64<byte>, byte>(1, 0)), (byte)2, (byte)1);
    _AreElements(Vector64.ShuffleNative(_Vector<Vector64<sbyte>, sbyte>(1, 2), _Vector<Vector64<sbyte>, sbyte>(1, 0)), (sbyte)2, (sbyte)1);
    _AreElements(Vector64.ShuffleNative(_Vector<Vector64<short>, short>(1, 2), _Vector<Vector64<short>, short>(1, 0)), (short)2, (short)1);
    _AreElements(Vector64.ShuffleNative(_Vector<Vector64<ushort>, ushort>(1, 2), _Vector<Vector64<ushort>, ushort>(1, 0)), (ushort)2, (ushort)1);
    _AreElements(Vector64.ShuffleNative(_Vector<Vector64<int>, int>(1, 2), _Vector<Vector64<int>, int>(1, 0)), 2, 1);
    _AreElements(Vector64.ShuffleNative(_Vector<Vector64<uint>, uint>(1, 2), _Vector<Vector64<uint>, uint>(1, 0)), 2u, 1u);
    _AreElements(Vector64.ShuffleNative(_Vector<Vector64<float>, float>(1f, 2f), _Vector<Vector64<int>, int>(1, 0)), 2f, 1f);
  }

  #endregion

  #region Vector128

  [Test]
  public void Vector128_AddSaturate_StaysInRange() {
    _AreElements(Vector128.AddSaturate(_Vector<Vector128<byte>, byte>(250, 1), _Vector<Vector128<byte>, byte>(10, 2)), (byte)255, (byte)3);
    _AreElements(Vector128.AddSaturate(_Vector<Vector128<sbyte>, sbyte>(-128, 127), _Vector<Vector128<sbyte>, sbyte>(-1, 1)), (sbyte)-128, (sbyte)127);
    _AreElements(Vector128.AddSaturate(_Vector<Vector128<uint>, uint>(uint.MaxValue, 1), _Vector<Vector128<uint>, uint>(1, 2)), uint.MaxValue, 3u);
    _AreElements(Vector128.AddSaturate(_Vector<Vector128<int>, int>(int.MinValue, int.MaxValue), _Vector<Vector128<int>, int>(int.MinValue, 1)), int.MinValue, int.MaxValue);
    _AreElements(Vector128.AddSaturate(_Vector<Vector128<ulong>, ulong>(ulong.MaxValue), _Vector<Vector128<ulong>, ulong>(1)), ulong.MaxValue);
    _AreElements(Vector128.AddSaturate(_Vector<Vector128<long>, long>(long.MinValue), _Vector<Vector128<long>, long>(long.MinValue)), long.MinValue);
    _AreElements(Vector128.AddSaturate(_Vector<Vector128<long>, long>(long.MaxValue), _Vector<Vector128<long>, long>(1)), long.MaxValue);
    _AreElements(Vector128.AddSaturate(_Vector<Vector128<float>, float>(float.MaxValue, 1f), _Vector<Vector128<float>, float>(float.MaxValue, 2f)), float.PositiveInfinity, 3f);
  }

  [Test]
  public void Vector128_SubtractSaturate_StaysInRange() {
    _AreElements(Vector128.SubtractSaturate(_Vector<Vector128<byte>, byte>(1, 5), _Vector<Vector128<byte>, byte>(2, 3)), (byte)0, (byte)2);
    _AreElements(Vector128.SubtractSaturate(_Vector<Vector128<short>, short>(short.MinValue, 0), _Vector<Vector128<short>, short>(1, short.MinValue)), short.MinValue, short.MaxValue);
    _AreElements(Vector128.SubtractSaturate(_Vector<Vector128<ulong>, ulong>(1), _Vector<Vector128<ulong>, ulong>(2)), 0ul);
    _AreElements(Vector128.SubtractSaturate(_Vector<Vector128<long>, long>(0), _Vector<Vector128<long>, long>(long.MinValue)), long.MaxValue);
    _AreElements(Vector128.SubtractSaturate(_Vector<Vector128<long>, long>(long.MinValue), _Vector<Vector128<long>, long>(1)), long.MinValue);
  }

  [Test]
  public void Vector128_SearchForValue_FindsIt() {
    var count = Vector128<short>.Count;
    var vector = _Vector<Vector128<short>, short>(7, 3, 7, 5);
    Assert.That(Vector128.All(vector, (short)7), Is.False);
    Assert.That(Vector128.All(Vector128.Create((short)7), (short)7), Is.True);
    Assert.That(Vector128.Any(vector, (short)5), Is.True);
    Assert.That(Vector128.Any(vector, (short)4), Is.False);
    Assert.That(Vector128.None(vector, (short)4), Is.True);
    Assert.That(Vector128.None(vector, (short)3), Is.False);
    Assert.That(Vector128.Count(vector, (short)7), Is.EqualTo(count / 2));
    Assert.That(Vector128.IndexOf(vector, (short)3), Is.EqualTo(1));
    Assert.That(Vector128.LastIndexOf(vector, (short)7), Is.EqualTo(count - 2));
    Assert.That(Vector128.IndexOf(vector, (short)4), Is.EqualTo(-1));
    Assert.That(Vector128.LastIndexOf(vector, (short)4), Is.EqualTo(-1));
  }

  [Test]
  public void Vector128_SearchForValue_ComparesNumbers() {
    var nan = Vector128.Create(float.NaN);
    Assert.That(Vector128.All(nan, float.NaN), Is.False);
    Assert.That(Vector128.Any(nan, float.NaN), Is.False);
    Assert.That(Vector128.None(nan, float.NaN), Is.True);
    Assert.That(Vector128.Count(nan, float.NaN), Is.EqualTo(0));
    Assert.That(Vector128.IndexOf(nan, float.NaN), Is.EqualTo(-1));
    Assert.That(Vector128.LastIndexOf(nan, float.NaN), Is.EqualTo(-1));
    Assert.That(Vector128.All(Vector128.Create(-0d), 0d), Is.True);
  }

  [Test]
  public void Vector128_SearchInBytes_CoversTheWholeVector() {
    var count = Vector128<byte>.Count;
    var vector = Vector128.Create((byte)1);
    Assert.That(Vector128.All(vector, (byte)1), Is.True);
    Assert.That(Vector128.Count(vector, (byte)1), Is.EqualTo(count));
    Assert.That(Vector128.IndexOf(vector, (byte)1), Is.EqualTo(0));
    Assert.That(Vector128.LastIndexOf(vector, (byte)1), Is.EqualTo(count - 1));
    vector = Vector128.WithElement(vector, count - 1, (byte)2);
    Assert.That(Vector128.All(vector, (byte)1), Is.False);
    Assert.That(Vector128.IndexOf(vector, (byte)2), Is.EqualTo(count - 1));
  }

  [Test]
  public void Vector128_WhereAllBitsSet_LooksAtTheBits() {
    var mixed = _Vector<Vector128<int>, int>(0, -1);
    var count = Vector128<int>.Count;
    Assert.That(Vector128.AllWhereAllBitsSet(mixed), Is.False);
    Assert.That(Vector128.AllWhereAllBitsSet(Vector128.Create(-1)), Is.True);
    Assert.That(Vector128.AnyWhereAllBitsSet(mixed), Is.True);
    Assert.That(Vector128.NoneWhereAllBitsSet(mixed), Is.False);
    Assert.That(Vector128.NoneWhereAllBitsSet(Vector128.Create(1)), Is.True);
    Assert.That(Vector128.CountWhereAllBitsSet(mixed), Is.EqualTo(count / 2));
    Assert.That(Vector128.IndexOfWhereAllBitsSet(mixed), Is.EqualTo(1));
    Assert.That(Vector128.LastIndexOfWhereAllBitsSet(mixed), Is.EqualTo(count - 1));
    Assert.That(Vector128.IndexOfWhereAllBitsSet(Vector128.Create(1)), Is.EqualTo(-1));
    Assert.That(Vector128.LastIndexOfWhereAllBitsSet(Vector128.Create(1)), Is.EqualTo(-1));

    // a NaN is not all bits set, unless all its bits are
    var nan = Vector128.Create(float.NaN);
    var mask = _Vector<Vector128<float>, int>(-1);
    Assert.That(Vector128.AllWhereAllBitsSet(nan), Is.False);
    Assert.That(Vector128.AnyWhereAllBitsSet(nan), Is.False);
    Assert.That(Vector128.CountWhereAllBitsSet(nan), Is.EqualTo(0));
    Assert.That(Vector128.AllWhereAllBitsSet(mask), Is.True);
    Assert.That(Vector128.CountWhereAllBitsSet(mask), Is.EqualTo(Vector128<float>.Count));
    Assert.That(Vector128.LastIndexOfWhereAllBitsSet(_Vector<Vector128<double>, long>(-1)), Is.EqualTo(Vector128<double>.Count - 1));
  }

  [Test]
  public void Vector128_ClassifyFloat_GivesMasks() {
    // at most two elements at once, because that is all a Vector64 holds
    _IsMask<Vector128<float>, float>(Vector128.IsFinite(_Vector<Vector128<float>, float>(1f, float.NaN)), true, false);
    _IsMask<Vector128<float>, float>(Vector128.IsFinite(_Vector<Vector128<float>, float>(float.NegativeInfinity, float.MaxValue)), false, true);
    _IsMask<Vector128<float>, float>(Vector128.IsInfinity(_Vector<Vector128<float>, float>(float.NegativeInfinity, float.NaN)), true, false);
    _IsMask<Vector128<float>, float>(Vector128.IsInfinity(_Vector<Vector128<float>, float>(float.PositiveInfinity, float.MaxValue)), true, false);
    _IsMask<Vector128<float>, float>(Vector128.IsNegativeInfinity(_Vector<Vector128<float>, float>(float.NegativeInfinity, float.PositiveInfinity)), true, false);
    _IsMask<Vector128<float>, float>(Vector128.IsNormal(_Vector<Vector128<float>, float>(1.17549435E-38f, float.Epsilon)), true, false);
    _IsMask<Vector128<float>, float>(Vector128.IsNormal(_Vector<Vector128<float>, float>(0f, float.PositiveInfinity)), false, false);
    _IsMask<Vector128<float>, float>(Vector128.IsSubnormal(_Vector<Vector128<float>, float>(-float.Epsilon, 1.17549435E-38f)), true, false);
    _IsMask<Vector128<float>, float>(Vector128.IsSubnormal(_Vector<Vector128<float>, float>(0f, float.NaN)), false, false);
  }

  [TestCase(0d, true, true, false)]
  [TestCase(-0d, true, true, false)]
  [TestCase(1d, true, false, true)]
  [TestCase(-3d, true, false, true)]
  [TestCase(2d, true, true, false)]
  [TestCase(0.5d, false, false, false)]
  [TestCase(1.5d, false, false, false)]
  [TestCase(4503599627370497d, true, false, true)]
  [TestCase(9007199254740992d, true, true, false)]
  [TestCase(1E+300, true, true, false)]
  [TestCase(double.Epsilon, false, false, false)]
  [TestCase(double.NaN, false, false, false)]
  [TestCase(double.PositiveInfinity, false, false, false)]
  public void Vector128_ClassifyInteger_Double(double value, bool isInteger, bool isEven, bool isOdd) {
    var vector = Vector128.Create(value);
    _IsMask<Vector128<double>, double>(Vector128.IsInteger(vector), isInteger);
    _IsMask<Vector128<double>, double>(Vector128.IsEvenInteger(vector), isEven);
    _IsMask<Vector128<double>, double>(Vector128.IsOddInteger(vector), isOdd);
  }

  [Test]
  public void Vector128_ClassifyWholeNumberTypes_GivesMasks() {
    var vector = _Vector<Vector128<int>, int>(0, -3);
    _IsMask<Vector128<int>, int>(Vector128.IsFinite(vector), true);
    _IsMask<Vector128<int>, int>(Vector128.IsInteger(vector), true);
    _IsMask<Vector128<int>, int>(Vector128.IsInfinity(vector), false);
    _IsMask<Vector128<int>, int>(Vector128.IsNegativeInfinity(vector), false);
    _IsMask<Vector128<int>, int>(Vector128.IsNormal(vector), false, true);
    _IsMask<Vector128<int>, int>(Vector128.IsSubnormal(vector), false);
    _IsMask<Vector128<int>, int>(Vector128.IsEvenInteger(vector), true, false);
    _IsMask<Vector128<int>, int>(Vector128.IsOddInteger(vector), false, true);
    _IsMask<Vector128<ulong>, ulong>(Vector128.IsOddInteger(Vector128.Create(ulong.MaxValue)), true);
  }

  [Test]
  public void Vector128_NarrowWithSaturation_StaysInRange() {
    static void Check<TFrom, TTo>(Vector128<TTo> actual, TTo first, TTo second) where TFrom : struct where TTo : struct {
      var half = Vector128<TTo>.Count / 2;
      for (var i = 0; i < half; ++i) {
        Assert.That(Vector128.GetElement(actual, i), Is.EqualTo(first));
        Assert.That(Vector128.GetElement(actual, half + i), Is.EqualTo(second));
      }
    }

    Check<short, sbyte>(Vector128.NarrowWithSaturation(Vector128.Create((short)-300), Vector128.Create((short)128)), sbyte.MinValue, sbyte.MaxValue);
    Check<ushort, byte>(Vector128.NarrowWithSaturation(Vector128.Create((ushort)256), Vector128.Create((ushort)255)), byte.MaxValue, byte.MaxValue);
    Check<int, short>(Vector128.NarrowWithSaturation(Vector128.Create(int.MinValue), Vector128.Create(-5)), short.MinValue, (short)-5);
    Check<uint, ushort>(Vector128.NarrowWithSaturation(Vector128.Create(65536u), Vector128.Create(7u)), ushort.MaxValue, (ushort)7);
    Check<long, int>(Vector128.NarrowWithSaturation(Vector128.Create(long.MaxValue), Vector128.Create(long.MinValue)), int.MaxValue, int.MinValue);
    Check<ulong, uint>(Vector128.NarrowWithSaturation(Vector128.Create(ulong.MaxValue), Vector128.Create(1ul)), uint.MaxValue, 1u);
    Check<double, float>(Vector128.NarrowWithSaturation(Vector128.Create(1E+300), Vector128.Create(1.5d)), float.PositiveInfinity, 1.5f);
  }

  [Test]
  public void Vector128_ShuffleNative_SelectsElements() {
    _AreElements(Vector128.ShuffleNative(_Vector<Vector128<byte>, byte>(1, 2), _Vector<Vector128<byte>, byte>(1, 0)), (byte)2, (byte)1);
    _AreElements(Vector128.ShuffleNative(_Vector<Vector128<sbyte>, sbyte>(1, 2), _Vector<Vector128<sbyte>, sbyte>(1, 0)), (sbyte)2, (sbyte)1);
    _AreElements(Vector128.ShuffleNative(_Vector<Vector128<short>, short>(1, 2), _Vector<Vector128<short>, short>(1, 0)), (short)2, (short)1);
    _AreElements(Vector128.ShuffleNative(_Vector<Vector128<ushort>, ushort>(1, 2), _Vector<Vector128<ushort>, ushort>(1, 0)), (ushort)2, (ushort)1);
    _AreElements(Vector128.ShuffleNative(_Vector<Vector128<int>, int>(1, 2), _Vector<Vector128<int>, int>(1, 0)), 2, 1);
    _AreElements(Vector128.ShuffleNative(_Vector<Vector128<uint>, uint>(1, 2), _Vector<Vector128<uint>, uint>(1, 0)), 2u, 1u);
    _AreElements(Vector128.ShuffleNative(_Vector<Vector128<float>, float>(1f, 2f), _Vector<Vector128<int>, int>(1, 0)), 2f, 1f);
    _AreElements(Vector128.ShuffleNative(_Vector<Vector128<long>, long>(1, 2), _Vector<Vector128<long>, long>(1, 0)), 2L, 1L);
    _AreElements(Vector128.ShuffleNative(_Vector<Vector128<ulong>, ulong>(1, 2), _Vector<Vector128<ulong>, ulong>(1, 0)), 2UL, 1UL);
    _AreElements(Vector128.ShuffleNative(_Vector<Vector128<double>, double>(1d, 2d), _Vector<Vector128<long>, long>(1, 0)), 2d, 1d);
  }

  [Test]
  public void Vector128_PlaneAndQuaternion_KeepTheirElements() {
    var vector = Vector128.Create(1f, 2f, 3f, 4f);
    Assert.That(vector.AsPlane(), Is.EqualTo(new Plane(1f, 2f, 3f, 4f)));
    Assert.That(Vector128.AsPlane(vector), Is.EqualTo(new Plane(1f, 2f, 3f, 4f)));
    Assert.That(vector.AsQuaternion(), Is.EqualTo(new Quaternion(1f, 2f, 3f, 4f)));
    Assert.That(Vector128.AsQuaternion(vector), Is.EqualTo(new Quaternion(1f, 2f, 3f, 4f)));
    _AreElements(new Plane(1f, 2f, 3f, 4f).AsVector128(), 1f, 2f, 3f, 4f);
    _AreElements(Vector128.AsVector128(new Plane(1f, 2f, 3f, 4f)), 1f, 2f, 3f, 4f);
    _AreElements(new Quaternion(1f, 2f, 3f, 4f).AsVector128(), 1f, 2f, 3f, 4f);
    _AreElements(Vector128.AsVector128(new Quaternion(1f, 2f, 3f, 4f)), 1f, 2f, 3f, 4f);
  }

  #endregion

  #region Vector256

  [Test]
  public void Vector256_AddSaturate_StaysInRange() {
    _AreElements(Vector256.AddSaturate(_Vector<Vector256<byte>, byte>(250, 1), _Vector<Vector256<byte>, byte>(10, 2)), (byte)255, (byte)3);
    _AreElements(Vector256.AddSaturate(_Vector<Vector256<sbyte>, sbyte>(-128, 127), _Vector<Vector256<sbyte>, sbyte>(-1, 1)), (sbyte)-128, (sbyte)127);
    _AreElements(Vector256.AddSaturate(_Vector<Vector256<uint>, uint>(uint.MaxValue, 1), _Vector<Vector256<uint>, uint>(1, 2)), uint.MaxValue, 3u);
    _AreElements(Vector256.AddSaturate(_Vector<Vector256<int>, int>(int.MinValue, int.MaxValue), _Vector<Vector256<int>, int>(int.MinValue, 1)), int.MinValue, int.MaxValue);
    _AreElements(Vector256.AddSaturate(_Vector<Vector256<ulong>, ulong>(ulong.MaxValue), _Vector<Vector256<ulong>, ulong>(1)), ulong.MaxValue);
    _AreElements(Vector256.AddSaturate(_Vector<Vector256<long>, long>(long.MinValue), _Vector<Vector256<long>, long>(long.MinValue)), long.MinValue);
    _AreElements(Vector256.AddSaturate(_Vector<Vector256<long>, long>(long.MaxValue), _Vector<Vector256<long>, long>(1)), long.MaxValue);
    _AreElements(Vector256.AddSaturate(_Vector<Vector256<float>, float>(float.MaxValue, 1f), _Vector<Vector256<float>, float>(float.MaxValue, 2f)), float.PositiveInfinity, 3f);
  }

  [Test]
  public void Vector256_SubtractSaturate_StaysInRange() {
    _AreElements(Vector256.SubtractSaturate(_Vector<Vector256<byte>, byte>(1, 5), _Vector<Vector256<byte>, byte>(2, 3)), (byte)0, (byte)2);
    _AreElements(Vector256.SubtractSaturate(_Vector<Vector256<short>, short>(short.MinValue, 0), _Vector<Vector256<short>, short>(1, short.MinValue)), short.MinValue, short.MaxValue);
    _AreElements(Vector256.SubtractSaturate(_Vector<Vector256<ulong>, ulong>(1), _Vector<Vector256<ulong>, ulong>(2)), 0ul);
    _AreElements(Vector256.SubtractSaturate(_Vector<Vector256<long>, long>(0), _Vector<Vector256<long>, long>(long.MinValue)), long.MaxValue);
    _AreElements(Vector256.SubtractSaturate(_Vector<Vector256<long>, long>(long.MinValue), _Vector<Vector256<long>, long>(1)), long.MinValue);
  }

  [Test]
  public void Vector256_SearchForValue_FindsIt() {
    var count = Vector256<short>.Count;
    var vector = _Vector<Vector256<short>, short>(7, 3, 7, 5);
    Assert.That(Vector256.All(vector, (short)7), Is.False);
    Assert.That(Vector256.All(Vector256.Create((short)7), (short)7), Is.True);
    Assert.That(Vector256.Any(vector, (short)5), Is.True);
    Assert.That(Vector256.Any(vector, (short)4), Is.False);
    Assert.That(Vector256.None(vector, (short)4), Is.True);
    Assert.That(Vector256.None(vector, (short)3), Is.False);
    Assert.That(Vector256.Count(vector, (short)7), Is.EqualTo(count / 2));
    Assert.That(Vector256.IndexOf(vector, (short)3), Is.EqualTo(1));
    Assert.That(Vector256.LastIndexOf(vector, (short)7), Is.EqualTo(count - 2));
    Assert.That(Vector256.IndexOf(vector, (short)4), Is.EqualTo(-1));
    Assert.That(Vector256.LastIndexOf(vector, (short)4), Is.EqualTo(-1));
  }

  [Test]
  public void Vector256_SearchForValue_ComparesNumbers() {
    var nan = Vector256.Create(float.NaN);
    Assert.That(Vector256.All(nan, float.NaN), Is.False);
    Assert.That(Vector256.Any(nan, float.NaN), Is.False);
    Assert.That(Vector256.None(nan, float.NaN), Is.True);
    Assert.That(Vector256.Count(nan, float.NaN), Is.EqualTo(0));
    Assert.That(Vector256.IndexOf(nan, float.NaN), Is.EqualTo(-1));
    Assert.That(Vector256.LastIndexOf(nan, float.NaN), Is.EqualTo(-1));
    Assert.That(Vector256.All(Vector256.Create(-0d), 0d), Is.True);
  }

  [Test]
  public void Vector256_SearchInBytes_CoversTheWholeVector() {
    var count = Vector256<byte>.Count;
    var vector = Vector256.Create((byte)1);
    Assert.That(Vector256.All(vector, (byte)1), Is.True);
    Assert.That(Vector256.Count(vector, (byte)1), Is.EqualTo(count));
    Assert.That(Vector256.IndexOf(vector, (byte)1), Is.EqualTo(0));
    Assert.That(Vector256.LastIndexOf(vector, (byte)1), Is.EqualTo(count - 1));
    vector = Vector256.WithElement(vector, count - 1, (byte)2);
    Assert.That(Vector256.All(vector, (byte)1), Is.False);
    Assert.That(Vector256.IndexOf(vector, (byte)2), Is.EqualTo(count - 1));
  }

  [Test]
  public void Vector256_WhereAllBitsSet_LooksAtTheBits() {
    var mixed = _Vector<Vector256<int>, int>(0, -1);
    var count = Vector256<int>.Count;
    Assert.That(Vector256.AllWhereAllBitsSet(mixed), Is.False);
    Assert.That(Vector256.AllWhereAllBitsSet(Vector256.Create(-1)), Is.True);
    Assert.That(Vector256.AnyWhereAllBitsSet(mixed), Is.True);
    Assert.That(Vector256.NoneWhereAllBitsSet(mixed), Is.False);
    Assert.That(Vector256.NoneWhereAllBitsSet(Vector256.Create(1)), Is.True);
    Assert.That(Vector256.CountWhereAllBitsSet(mixed), Is.EqualTo(count / 2));
    Assert.That(Vector256.IndexOfWhereAllBitsSet(mixed), Is.EqualTo(1));
    Assert.That(Vector256.LastIndexOfWhereAllBitsSet(mixed), Is.EqualTo(count - 1));
    Assert.That(Vector256.IndexOfWhereAllBitsSet(Vector256.Create(1)), Is.EqualTo(-1));
    Assert.That(Vector256.LastIndexOfWhereAllBitsSet(Vector256.Create(1)), Is.EqualTo(-1));

    // a NaN is not all bits set, unless all its bits are
    var nan = Vector256.Create(float.NaN);
    var mask = _Vector<Vector256<float>, int>(-1);
    Assert.That(Vector256.AllWhereAllBitsSet(nan), Is.False);
    Assert.That(Vector256.AnyWhereAllBitsSet(nan), Is.False);
    Assert.That(Vector256.CountWhereAllBitsSet(nan), Is.EqualTo(0));
    Assert.That(Vector256.AllWhereAllBitsSet(mask), Is.True);
    Assert.That(Vector256.CountWhereAllBitsSet(mask), Is.EqualTo(Vector256<float>.Count));
    Assert.That(Vector256.LastIndexOfWhereAllBitsSet(_Vector<Vector256<double>, long>(-1)), Is.EqualTo(Vector256<double>.Count - 1));
  }

  [Test]
  public void Vector256_ClassifyFloat_GivesMasks() {
    // at most two elements at once, because that is all a Vector64 holds
    _IsMask<Vector256<float>, float>(Vector256.IsFinite(_Vector<Vector256<float>, float>(1f, float.NaN)), true, false);
    _IsMask<Vector256<float>, float>(Vector256.IsFinite(_Vector<Vector256<float>, float>(float.NegativeInfinity, float.MaxValue)), false, true);
    _IsMask<Vector256<float>, float>(Vector256.IsInfinity(_Vector<Vector256<float>, float>(float.NegativeInfinity, float.NaN)), true, false);
    _IsMask<Vector256<float>, float>(Vector256.IsInfinity(_Vector<Vector256<float>, float>(float.PositiveInfinity, float.MaxValue)), true, false);
    _IsMask<Vector256<float>, float>(Vector256.IsNegativeInfinity(_Vector<Vector256<float>, float>(float.NegativeInfinity, float.PositiveInfinity)), true, false);
    _IsMask<Vector256<float>, float>(Vector256.IsNormal(_Vector<Vector256<float>, float>(1.17549435E-38f, float.Epsilon)), true, false);
    _IsMask<Vector256<float>, float>(Vector256.IsNormal(_Vector<Vector256<float>, float>(0f, float.PositiveInfinity)), false, false);
    _IsMask<Vector256<float>, float>(Vector256.IsSubnormal(_Vector<Vector256<float>, float>(-float.Epsilon, 1.17549435E-38f)), true, false);
    _IsMask<Vector256<float>, float>(Vector256.IsSubnormal(_Vector<Vector256<float>, float>(0f, float.NaN)), false, false);
  }

  [TestCase(0d, true, true, false)]
  [TestCase(-0d, true, true, false)]
  [TestCase(1d, true, false, true)]
  [TestCase(-3d, true, false, true)]
  [TestCase(2d, true, true, false)]
  [TestCase(0.5d, false, false, false)]
  [TestCase(1.5d, false, false, false)]
  [TestCase(4503599627370497d, true, false, true)]
  [TestCase(9007199254740992d, true, true, false)]
  [TestCase(1E+300, true, true, false)]
  [TestCase(double.Epsilon, false, false, false)]
  [TestCase(double.NaN, false, false, false)]
  [TestCase(double.PositiveInfinity, false, false, false)]
  public void Vector256_ClassifyInteger_Double(double value, bool isInteger, bool isEven, bool isOdd) {
    var vector = Vector256.Create(value);
    _IsMask<Vector256<double>, double>(Vector256.IsInteger(vector), isInteger);
    _IsMask<Vector256<double>, double>(Vector256.IsEvenInteger(vector), isEven);
    _IsMask<Vector256<double>, double>(Vector256.IsOddInteger(vector), isOdd);
  }

  [Test]
  public void Vector256_ClassifyWholeNumberTypes_GivesMasks() {
    var vector = _Vector<Vector256<int>, int>(0, -3);
    _IsMask<Vector256<int>, int>(Vector256.IsFinite(vector), true);
    _IsMask<Vector256<int>, int>(Vector256.IsInteger(vector), true);
    _IsMask<Vector256<int>, int>(Vector256.IsInfinity(vector), false);
    _IsMask<Vector256<int>, int>(Vector256.IsNegativeInfinity(vector), false);
    _IsMask<Vector256<int>, int>(Vector256.IsNormal(vector), false, true);
    _IsMask<Vector256<int>, int>(Vector256.IsSubnormal(vector), false);
    _IsMask<Vector256<int>, int>(Vector256.IsEvenInteger(vector), true, false);
    _IsMask<Vector256<int>, int>(Vector256.IsOddInteger(vector), false, true);
    _IsMask<Vector256<ulong>, ulong>(Vector256.IsOddInteger(Vector256.Create(ulong.MaxValue)), true);
  }

  [Test]
  public void Vector256_NarrowWithSaturation_StaysInRange() {
    static void Check<TFrom, TTo>(Vector256<TTo> actual, TTo first, TTo second) where TFrom : struct where TTo : struct {
      var half = Vector256<TTo>.Count / 2;
      for (var i = 0; i < half; ++i) {
        Assert.That(Vector256.GetElement(actual, i), Is.EqualTo(first));
        Assert.That(Vector256.GetElement(actual, half + i), Is.EqualTo(second));
      }
    }

    Check<short, sbyte>(Vector256.NarrowWithSaturation(Vector256.Create((short)-300), Vector256.Create((short)128)), sbyte.MinValue, sbyte.MaxValue);
    Check<ushort, byte>(Vector256.NarrowWithSaturation(Vector256.Create((ushort)256), Vector256.Create((ushort)255)), byte.MaxValue, byte.MaxValue);
    Check<int, short>(Vector256.NarrowWithSaturation(Vector256.Create(int.MinValue), Vector256.Create(-5)), short.MinValue, (short)-5);
    Check<uint, ushort>(Vector256.NarrowWithSaturation(Vector256.Create(65536u), Vector256.Create(7u)), ushort.MaxValue, (ushort)7);
    Check<long, int>(Vector256.NarrowWithSaturation(Vector256.Create(long.MaxValue), Vector256.Create(long.MinValue)), int.MaxValue, int.MinValue);
    Check<ulong, uint>(Vector256.NarrowWithSaturation(Vector256.Create(ulong.MaxValue), Vector256.Create(1ul)), uint.MaxValue, 1u);
    Check<double, float>(Vector256.NarrowWithSaturation(Vector256.Create(1E+300), Vector256.Create(1.5d)), float.PositiveInfinity, 1.5f);
  }

  [Test]
  public void Vector256_ShuffleNative_SelectsElements() {
    _AreElements(Vector256.ShuffleNative(_Vector<Vector256<byte>, byte>(1, 2), _Vector<Vector256<byte>, byte>(1, 0)), (byte)2, (byte)1);
    _AreElements(Vector256.ShuffleNative(_Vector<Vector256<sbyte>, sbyte>(1, 2), _Vector<Vector256<sbyte>, sbyte>(1, 0)), (sbyte)2, (sbyte)1);
    _AreElements(Vector256.ShuffleNative(_Vector<Vector256<short>, short>(1, 2), _Vector<Vector256<short>, short>(1, 0)), (short)2, (short)1);
    _AreElements(Vector256.ShuffleNative(_Vector<Vector256<ushort>, ushort>(1, 2), _Vector<Vector256<ushort>, ushort>(1, 0)), (ushort)2, (ushort)1);
    _AreElements(Vector256.ShuffleNative(_Vector<Vector256<int>, int>(1, 2), _Vector<Vector256<int>, int>(1, 0)), 2, 1);
    _AreElements(Vector256.ShuffleNative(_Vector<Vector256<uint>, uint>(1, 2), _Vector<Vector256<uint>, uint>(1, 0)), 2u, 1u);
    _AreElements(Vector256.ShuffleNative(_Vector<Vector256<float>, float>(1f, 2f), _Vector<Vector256<int>, int>(1, 0)), 2f, 1f);
    _AreElements(Vector256.ShuffleNative(_Vector<Vector256<long>, long>(1, 2), _Vector<Vector256<long>, long>(1, 0)), 2L, 1L);
    _AreElements(Vector256.ShuffleNative(_Vector<Vector256<ulong>, ulong>(1, 2), _Vector<Vector256<ulong>, ulong>(1, 0)), 2UL, 1UL);
    _AreElements(Vector256.ShuffleNative(_Vector<Vector256<double>, double>(1d, 2d), _Vector<Vector256<long>, long>(1, 0)), 2d, 1d);
  }

  #endregion

  #region Vector512

  [Test]
  public void Vector512_AddSaturate_StaysInRange() {
    _AreElements(Vector512.AddSaturate(_Vector<Vector512<byte>, byte>(250, 1), _Vector<Vector512<byte>, byte>(10, 2)), (byte)255, (byte)3);
    _AreElements(Vector512.AddSaturate(_Vector<Vector512<sbyte>, sbyte>(-128, 127), _Vector<Vector512<sbyte>, sbyte>(-1, 1)), (sbyte)-128, (sbyte)127);
    _AreElements(Vector512.AddSaturate(_Vector<Vector512<uint>, uint>(uint.MaxValue, 1), _Vector<Vector512<uint>, uint>(1, 2)), uint.MaxValue, 3u);
    _AreElements(Vector512.AddSaturate(_Vector<Vector512<int>, int>(int.MinValue, int.MaxValue), _Vector<Vector512<int>, int>(int.MinValue, 1)), int.MinValue, int.MaxValue);
    _AreElements(Vector512.AddSaturate(_Vector<Vector512<ulong>, ulong>(ulong.MaxValue), _Vector<Vector512<ulong>, ulong>(1)), ulong.MaxValue);
    _AreElements(Vector512.AddSaturate(_Vector<Vector512<long>, long>(long.MinValue), _Vector<Vector512<long>, long>(long.MinValue)), long.MinValue);
    _AreElements(Vector512.AddSaturate(_Vector<Vector512<long>, long>(long.MaxValue), _Vector<Vector512<long>, long>(1)), long.MaxValue);
    _AreElements(Vector512.AddSaturate(_Vector<Vector512<float>, float>(float.MaxValue, 1f), _Vector<Vector512<float>, float>(float.MaxValue, 2f)), float.PositiveInfinity, 3f);
  }

  [Test]
  public void Vector512_SubtractSaturate_StaysInRange() {
    _AreElements(Vector512.SubtractSaturate(_Vector<Vector512<byte>, byte>(1, 5), _Vector<Vector512<byte>, byte>(2, 3)), (byte)0, (byte)2);
    _AreElements(Vector512.SubtractSaturate(_Vector<Vector512<short>, short>(short.MinValue, 0), _Vector<Vector512<short>, short>(1, short.MinValue)), short.MinValue, short.MaxValue);
    _AreElements(Vector512.SubtractSaturate(_Vector<Vector512<ulong>, ulong>(1), _Vector<Vector512<ulong>, ulong>(2)), 0ul);
    _AreElements(Vector512.SubtractSaturate(_Vector<Vector512<long>, long>(0), _Vector<Vector512<long>, long>(long.MinValue)), long.MaxValue);
    _AreElements(Vector512.SubtractSaturate(_Vector<Vector512<long>, long>(long.MinValue), _Vector<Vector512<long>, long>(1)), long.MinValue);
  }

  [Test]
  public void Vector512_SearchForValue_FindsIt() {
    var count = Vector512<short>.Count;
    var vector = _Vector<Vector512<short>, short>(7, 3, 7, 5);
    Assert.That(Vector512.All(vector, (short)7), Is.False);
    Assert.That(Vector512.All(Vector512.Create((short)7), (short)7), Is.True);
    Assert.That(Vector512.Any(vector, (short)5), Is.True);
    Assert.That(Vector512.Any(vector, (short)4), Is.False);
    Assert.That(Vector512.None(vector, (short)4), Is.True);
    Assert.That(Vector512.None(vector, (short)3), Is.False);
    Assert.That(Vector512.Count(vector, (short)7), Is.EqualTo(count / 2));
    Assert.That(Vector512.IndexOf(vector, (short)3), Is.EqualTo(1));
    Assert.That(Vector512.LastIndexOf(vector, (short)7), Is.EqualTo(count - 2));
    Assert.That(Vector512.IndexOf(vector, (short)4), Is.EqualTo(-1));
    Assert.That(Vector512.LastIndexOf(vector, (short)4), Is.EqualTo(-1));
  }

  [Test]
  public void Vector512_SearchForValue_ComparesNumbers() {
    var nan = Vector512.Create(float.NaN);
    Assert.That(Vector512.All(nan, float.NaN), Is.False);
    Assert.That(Vector512.Any(nan, float.NaN), Is.False);
    Assert.That(Vector512.None(nan, float.NaN), Is.True);
    Assert.That(Vector512.Count(nan, float.NaN), Is.EqualTo(0));
    Assert.That(Vector512.IndexOf(nan, float.NaN), Is.EqualTo(-1));
    Assert.That(Vector512.LastIndexOf(nan, float.NaN), Is.EqualTo(-1));
    Assert.That(Vector512.All(Vector512.Create(-0d), 0d), Is.True);
  }

  [Test]
  public void Vector512_SearchInBytes_CoversTheWholeVector() {
    var count = Vector512<byte>.Count;
    var vector = Vector512.Create((byte)1);
    Assert.That(Vector512.All(vector, (byte)1), Is.True);
    Assert.That(Vector512.Count(vector, (byte)1), Is.EqualTo(count));
    Assert.That(Vector512.IndexOf(vector, (byte)1), Is.EqualTo(0));
    Assert.That(Vector512.LastIndexOf(vector, (byte)1), Is.EqualTo(count - 1));
    vector = Vector512.WithElement(vector, count - 1, (byte)2);
    Assert.That(Vector512.All(vector, (byte)1), Is.False);
    Assert.That(Vector512.IndexOf(vector, (byte)2), Is.EqualTo(count - 1));
  }

  [Test]
  public void Vector512_WhereAllBitsSet_LooksAtTheBits() {
    var mixed = _Vector<Vector512<int>, int>(0, -1);
    var count = Vector512<int>.Count;
    Assert.That(Vector512.AllWhereAllBitsSet(mixed), Is.False);
    Assert.That(Vector512.AllWhereAllBitsSet(Vector512.Create(-1)), Is.True);
    Assert.That(Vector512.AnyWhereAllBitsSet(mixed), Is.True);
    Assert.That(Vector512.NoneWhereAllBitsSet(mixed), Is.False);
    Assert.That(Vector512.NoneWhereAllBitsSet(Vector512.Create(1)), Is.True);
    Assert.That(Vector512.CountWhereAllBitsSet(mixed), Is.EqualTo(count / 2));
    Assert.That(Vector512.IndexOfWhereAllBitsSet(mixed), Is.EqualTo(1));
    Assert.That(Vector512.LastIndexOfWhereAllBitsSet(mixed), Is.EqualTo(count - 1));
    Assert.That(Vector512.IndexOfWhereAllBitsSet(Vector512.Create(1)), Is.EqualTo(-1));
    Assert.That(Vector512.LastIndexOfWhereAllBitsSet(Vector512.Create(1)), Is.EqualTo(-1));

    // a NaN is not all bits set, unless all its bits are
    var nan = Vector512.Create(float.NaN);
    var mask = _Vector<Vector512<float>, int>(-1);
    Assert.That(Vector512.AllWhereAllBitsSet(nan), Is.False);
    Assert.That(Vector512.AnyWhereAllBitsSet(nan), Is.False);
    Assert.That(Vector512.CountWhereAllBitsSet(nan), Is.EqualTo(0));
    Assert.That(Vector512.AllWhereAllBitsSet(mask), Is.True);
    Assert.That(Vector512.CountWhereAllBitsSet(mask), Is.EqualTo(Vector512<float>.Count));
    Assert.That(Vector512.LastIndexOfWhereAllBitsSet(_Vector<Vector512<double>, long>(-1)), Is.EqualTo(Vector512<double>.Count - 1));
  }

  [Test]
  public void Vector512_ClassifyFloat_GivesMasks() {
    // at most two elements at once, because that is all a Vector64 holds
    _IsMask<Vector512<float>, float>(Vector512.IsFinite(_Vector<Vector512<float>, float>(1f, float.NaN)), true, false);
    _IsMask<Vector512<float>, float>(Vector512.IsFinite(_Vector<Vector512<float>, float>(float.NegativeInfinity, float.MaxValue)), false, true);
    _IsMask<Vector512<float>, float>(Vector512.IsInfinity(_Vector<Vector512<float>, float>(float.NegativeInfinity, float.NaN)), true, false);
    _IsMask<Vector512<float>, float>(Vector512.IsInfinity(_Vector<Vector512<float>, float>(float.PositiveInfinity, float.MaxValue)), true, false);
    _IsMask<Vector512<float>, float>(Vector512.IsNegativeInfinity(_Vector<Vector512<float>, float>(float.NegativeInfinity, float.PositiveInfinity)), true, false);
    _IsMask<Vector512<float>, float>(Vector512.IsNormal(_Vector<Vector512<float>, float>(1.17549435E-38f, float.Epsilon)), true, false);
    _IsMask<Vector512<float>, float>(Vector512.IsNormal(_Vector<Vector512<float>, float>(0f, float.PositiveInfinity)), false, false);
    _IsMask<Vector512<float>, float>(Vector512.IsSubnormal(_Vector<Vector512<float>, float>(-float.Epsilon, 1.17549435E-38f)), true, false);
    _IsMask<Vector512<float>, float>(Vector512.IsSubnormal(_Vector<Vector512<float>, float>(0f, float.NaN)), false, false);
  }

  [TestCase(0d, true, true, false)]
  [TestCase(-0d, true, true, false)]
  [TestCase(1d, true, false, true)]
  [TestCase(-3d, true, false, true)]
  [TestCase(2d, true, true, false)]
  [TestCase(0.5d, false, false, false)]
  [TestCase(1.5d, false, false, false)]
  [TestCase(4503599627370497d, true, false, true)]
  [TestCase(9007199254740992d, true, true, false)]
  [TestCase(1E+300, true, true, false)]
  [TestCase(double.Epsilon, false, false, false)]
  [TestCase(double.NaN, false, false, false)]
  [TestCase(double.PositiveInfinity, false, false, false)]
  public void Vector512_ClassifyInteger_Double(double value, bool isInteger, bool isEven, bool isOdd) {
    var vector = Vector512.Create(value);
    _IsMask<Vector512<double>, double>(Vector512.IsInteger(vector), isInteger);
    _IsMask<Vector512<double>, double>(Vector512.IsEvenInteger(vector), isEven);
    _IsMask<Vector512<double>, double>(Vector512.IsOddInteger(vector), isOdd);
  }

  [Test]
  public void Vector512_ClassifyWholeNumberTypes_GivesMasks() {
    var vector = _Vector<Vector512<int>, int>(0, -3);
    _IsMask<Vector512<int>, int>(Vector512.IsFinite(vector), true);
    _IsMask<Vector512<int>, int>(Vector512.IsInteger(vector), true);
    _IsMask<Vector512<int>, int>(Vector512.IsInfinity(vector), false);
    _IsMask<Vector512<int>, int>(Vector512.IsNegativeInfinity(vector), false);
    _IsMask<Vector512<int>, int>(Vector512.IsNormal(vector), false, true);
    _IsMask<Vector512<int>, int>(Vector512.IsSubnormal(vector), false);
    _IsMask<Vector512<int>, int>(Vector512.IsEvenInteger(vector), true, false);
    _IsMask<Vector512<int>, int>(Vector512.IsOddInteger(vector), false, true);
    _IsMask<Vector512<ulong>, ulong>(Vector512.IsOddInteger(Vector512.Create(ulong.MaxValue)), true);
  }

  [Test]
  public void Vector512_NarrowWithSaturation_StaysInRange() {
    static void Check<TFrom, TTo>(Vector512<TTo> actual, TTo first, TTo second) where TFrom : struct where TTo : struct {
      var half = Vector512<TTo>.Count / 2;
      for (var i = 0; i < half; ++i) {
        Assert.That(Vector512.GetElement(actual, i), Is.EqualTo(first));
        Assert.That(Vector512.GetElement(actual, half + i), Is.EqualTo(second));
      }
    }

    Check<short, sbyte>(Vector512.NarrowWithSaturation(Vector512.Create((short)-300), Vector512.Create((short)128)), sbyte.MinValue, sbyte.MaxValue);
    Check<ushort, byte>(Vector512.NarrowWithSaturation(Vector512.Create((ushort)256), Vector512.Create((ushort)255)), byte.MaxValue, byte.MaxValue);
    Check<int, short>(Vector512.NarrowWithSaturation(Vector512.Create(int.MinValue), Vector512.Create(-5)), short.MinValue, (short)-5);
    Check<uint, ushort>(Vector512.NarrowWithSaturation(Vector512.Create(65536u), Vector512.Create(7u)), ushort.MaxValue, (ushort)7);
    Check<long, int>(Vector512.NarrowWithSaturation(Vector512.Create(long.MaxValue), Vector512.Create(long.MinValue)), int.MaxValue, int.MinValue);
    Check<ulong, uint>(Vector512.NarrowWithSaturation(Vector512.Create(ulong.MaxValue), Vector512.Create(1ul)), uint.MaxValue, 1u);
    Check<double, float>(Vector512.NarrowWithSaturation(Vector512.Create(1E+300), Vector512.Create(1.5d)), float.PositiveInfinity, 1.5f);
  }

  [Test]
  public void Vector512_ShuffleNative_SelectsElements() {
    _AreElements(Vector512.ShuffleNative(_Vector<Vector512<byte>, byte>(1, 2), _Vector<Vector512<byte>, byte>(1, 0)), (byte)2, (byte)1);
    _AreElements(Vector512.ShuffleNative(_Vector<Vector512<sbyte>, sbyte>(1, 2), _Vector<Vector512<sbyte>, sbyte>(1, 0)), (sbyte)2, (sbyte)1);
    _AreElements(Vector512.ShuffleNative(_Vector<Vector512<short>, short>(1, 2), _Vector<Vector512<short>, short>(1, 0)), (short)2, (short)1);
    _AreElements(Vector512.ShuffleNative(_Vector<Vector512<ushort>, ushort>(1, 2), _Vector<Vector512<ushort>, ushort>(1, 0)), (ushort)2, (ushort)1);
    _AreElements(Vector512.ShuffleNative(_Vector<Vector512<int>, int>(1, 2), _Vector<Vector512<int>, int>(1, 0)), 2, 1);
    _AreElements(Vector512.ShuffleNative(_Vector<Vector512<uint>, uint>(1, 2), _Vector<Vector512<uint>, uint>(1, 0)), 2u, 1u);
    _AreElements(Vector512.ShuffleNative(_Vector<Vector512<float>, float>(1f, 2f), _Vector<Vector512<int>, int>(1, 0)), 2f, 1f);
    _AreElements(Vector512.ShuffleNative(_Vector<Vector512<long>, long>(1, 2), _Vector<Vector512<long>, long>(1, 0)), 2L, 1L);
    _AreElements(Vector512.ShuffleNative(_Vector<Vector512<ulong>, ulong>(1, 2), _Vector<Vector512<ulong>, ulong>(1, 0)), 2UL, 1UL);
    _AreElements(Vector512.ShuffleNative(_Vector<Vector512<double>, double>(1d, 2d), _Vector<Vector512<long>, long>(1, 0)), 2d, 1d);
  }

  #endregion

}
