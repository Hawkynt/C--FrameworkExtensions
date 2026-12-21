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
using System.Runtime.Intrinsics;
using NUnit.Framework;

namespace Backports.Tests;

/// <summary>
/// The generic vector operators, indexers and copy methods, which .NET Core 3.1 to 7 lack on their own vector types.
/// </summary>
[TestFixture]
[Category("Unit")]
[Category("Backports")]
[Category("Vector")]
public class VectorOperatorFillTests {

  #region Vector256<T>

  [Test]
  [Category("HappyPath")]
  public void Vector256_ArithmeticOperators_WorkElementWise() {
    var left = Vector256.Create(12);
    var right = Vector256.Create(4);

    Assert.That((left + right).GetElement(7), Is.EqualTo(16));
    Assert.That((left - right).GetElement(7), Is.EqualTo(8));
    Assert.That((left * right).GetElement(7), Is.EqualTo(48));
    Assert.That((left / right).GetElement(7), Is.EqualTo(3));
    Assert.That((-left).GetElement(7), Is.EqualTo(-12));
    Assert.That((+left).GetElement(7), Is.EqualTo(12));
    Assert.That((left * 2).GetElement(7), Is.EqualTo(24));
    Assert.That((3 * left).GetElement(7), Is.EqualTo(36));
  }

  [Test]
  [Category("HappyPath")]
  public void Vector256_BitwiseOperators_WorkElementWise() {
    var left = Vector256.Create(0b1100);
    var right = Vector256.Create(0b1010);

    Assert.That((left & right).GetElement(0), Is.EqualTo(0b1000));
    Assert.That((left | right).GetElement(0), Is.EqualTo(0b1110));
    Assert.That((left ^ right).GetElement(0), Is.EqualTo(0b0110));
    Assert.That((~left).GetElement(0), Is.EqualTo(~0b1100));
  }

  [Test]
  [Category("HappyPath")]
  public void Vector256_EqualityOperators_CompareAllElements() {
    var vector = Vector256.Create(1, 2, 3, 4, 5, 6, 7, 8);
    var same = Vector256.Create(1, 2, 3, 4, 5, 6, 7, 8);
    var other = Vector256.Create(1, 2, 3, 4, 5, 6, 7, 9);

    Assert.That(vector == same, Is.True);
    Assert.That(vector != same, Is.False);
    Assert.That(vector == other, Is.False);
    Assert.That(vector != other, Is.True);
  }

  [Test]
  [Category("HappyPath")]
  public void Vector256_ShiftOperators_ShiftEachElement() {
    var vector = Vector256.Create(-8);

    Assert.That((vector << 1).GetElement(3), Is.EqualTo(-16));
    Assert.That((vector >> 1).GetElement(3), Is.EqualTo(-4));
    Assert.That((vector >>> 1).GetElement(3), Is.EqualTo(int.MaxValue - 3));
    Assert.That((Vector256.Create(0x80000000u) >> 4).GetElement(0), Is.EqualTo(0x08000000u));
  }

  [Test]
  [Category("HappyPath")]
  public void Vector256_Indexer_ReturnsElement() {
    var vector = Vector256.Create(10L, 20L, 30L, 40L);

    Assert.That(vector[0], Is.EqualTo(10L));
    Assert.That(vector[3], Is.EqualTo(40L));
  }

  [Test]
  [Category("Exception")]
  public void Vector256_Indexer_OutOfRange_Throws() {
    var vector = Vector256.Create(1L);

    Assert.Throws<ArgumentOutOfRangeException>(() => _ = vector[4]);
    Assert.Throws<ArgumentOutOfRangeException>(() => _ = vector[-1]);
  }

  [Test]
  [Category("HappyPath")]
  public void Vector256_IsSupported_ReflectsElementType() {
    Assert.That(Vector256<int>.IsSupported, Is.True);
    Assert.That(Vector256<double>.IsSupported, Is.True);
    Assert.That(Vector256<char>.IsSupported, Is.False);
  }

  [Test]
  [Category("HappyPath")]
  public void Vector256_CopyTo_CopiesAllElements() {
    var vector = Vector256.Create(1, 2, 3, 4, 5, 6, 7, 8);
    var array = new int[10];

    vector.CopyTo(array);
    Assert.That(array, Is.EqualTo(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 0, 0 }));

    array = new int[10];
    vector.CopyTo(array, 2);
    Assert.That(array, Is.EqualTo(new[] { 0, 0, 1, 2, 3, 4, 5, 6, 7, 8 }));

    array = new int[8];
    vector.CopyTo(array.AsSpan());
    Assert.That(array, Is.EqualTo(new[] { 1, 2, 3, 4, 5, 6, 7, 8 }));
  }

  [Test]
  [Category("Exception")]
  public void Vector256_CopyTo_DestinationTooShort_Throws() {
    var vector = Vector256.Create(1);

    Assert.Throws<ArgumentException>(() => vector.CopyTo(new int[7]));
    Assert.Throws<ArgumentException>(() => vector.CopyTo(new int[10], 3));
    Assert.Throws<ArgumentOutOfRangeException>(() => vector.CopyTo(new int[10], -1));
#if SUPPORTS_VECTOR256_WAVE1
    Assert.That(vector.TryCopyTo(new int[7].AsSpan()), Is.False);
#endif
  }

  #endregion

  #region Vector128<T>

  [Test]
  [Category("HappyPath")]
  public void Vector128_EqualityOperators_CompareAllElements() {
    var vector = Vector128.Create(1, 2, 3, 4);

    Assert.That(vector == Vector128.Create(1, 2, 3, 4), Is.True);
    Assert.That(vector != Vector128.Create(1, 2, 3, 4), Is.False);
    Assert.That(vector == Vector128.Create(0, 2, 3, 4), Is.False);
    Assert.That(vector != Vector128.Create(0, 2, 3, 4), Is.True);
  }

  [Test]
  [Category("HappyPath")]
  public void Vector128_ScalarAndUnaryOperators_WorkElementWise() {
    var vector = Vector128.Create(1.5f);

    Assert.That((vector * 2f).GetElement(3), Is.EqualTo(3f));
    Assert.That((2f * vector).GetElement(3), Is.EqualTo(3f));
    Assert.That((+vector).GetElement(3), Is.EqualTo(1.5f));
  }

  [Test]
  [Category("HappyPath")]
  public void Vector128_ShiftOperators_ShiftEachElement() {
    var vector = Vector128.Create((short)-256);

    Assert.That((vector << 2).GetElement(0), Is.EqualTo((short)-1024));
    Assert.That((vector >> 4).GetElement(0), Is.EqualTo((short)-16));
    Assert.That((vector >>> 4).GetElement(0), Is.EqualTo((short)0x0FF0));
  }

  [Test]
  [Category("HappyPath")]
  public void Vector128_Indexer_ReturnsElement() {
    var vector = Vector128.Create(1, 2, 3, 4);

    Assert.That(vector[2], Is.EqualTo(3));
    Assert.Throws<ArgumentOutOfRangeException>(() => _ = vector[4]);
  }

  [Test]
  [Category("HappyPath")]
  public void Vector128_IsSupported_ReflectsElementType() {
    Assert.That(Vector128<ulong>.IsSupported, Is.True);
    Assert.That(Vector128<decimal>.IsSupported, Is.False);
  }

  [Test]
  [Category("HappyPath")]
  public void Vector128_CopyTo_CopiesAllElements() {
    var vector = Vector128.Create(1, 2, 3, 4);
    var array = new int[5];

    vector.CopyTo(array, 1);
    Assert.That(array, Is.EqualTo(new[] { 0, 1, 2, 3, 4 }));
#if SUPPORTS_VECTOR128_WAVE1
    Assert.That(vector.TryCopyTo(new int[4].AsSpan()), Is.True);
#endif
    Assert.Throws<ArgumentException>(() => vector.CopyTo(new int[3]));
  }

  #endregion

  #region Vector64<T>

  [Test]
  [Category("HappyPath")]
  public void Vector64_Operators_WorkElementWise() {
    var vector = Vector64.Create(3, 4);

    Assert.That(vector == Vector64.Create(3, 4), Is.True);
    Assert.That(vector != Vector64.Create(3, 4), Is.False);
    Assert.That(vector != Vector64.Create(3, 5), Is.True);
    Assert.That((vector * 2).GetElement(1), Is.EqualTo(8));
    Assert.That((2 * vector).GetElement(0), Is.EqualTo(6));
    Assert.That((+vector).GetElement(0), Is.EqualTo(3));
    Assert.That((vector << 1).GetElement(1), Is.EqualTo(8));
    Assert.That((Vector64.Create(-4) >> 1).GetElement(1), Is.EqualTo(-2));
    Assert.That((Vector64.Create(-4) >>> 28).GetElement(1), Is.EqualTo(15));
  }

  [Test]
  [Category("HappyPath")]
  public void Vector64_IndexerAndIsSupported_Work() {
    var vector = Vector64.Create((byte)1, 2, 3, 4, 5, 6, 7, 8);

    Assert.That(vector[7], Is.EqualTo((byte)8));
    Assert.Throws<ArgumentOutOfRangeException>(() => _ = vector[8]);
    Assert.That(Vector64<byte>.IsSupported, Is.True);
    Assert.That(Vector64<bool>.IsSupported, Is.False);
  }

  [Test]
  [Category("HappyPath")]
  public void Vector64_CopyTo_CopiesAllElements() {
    var vector = Vector64.Create(7, 9);
    var array = new int[3];

    vector.CopyTo(array, 1);
    Assert.That(array, Is.EqualTo(new[] { 0, 7, 9 }));
    Assert.That(vector.TryCopyTo(new int[1].AsSpan()), Is.False);
  }

  [Test]
  [Category("HappyPath")]
  public void Vector64_Indices_AreElementIndices() {
    Assert.That(Vector64<short>.Indices == Vector64.Create((short)0, 1, 2, 3), Is.True);
    Assert.That(Vector64<float>.Indices == Vector64.Create(0f, 1f), Is.True);
  }

  [Test]
  [Category("HappyPath")]
  public void Vector64_RoundingAndConversion_WorkElementWise() {
    var vector = Vector64.Create(1.5f, -1.5f);

    Assert.That(Vector64.Ceiling(vector) == Vector64.Create(2f, -1f), Is.True);
    Assert.That(Vector64.Floor(vector) == Vector64.Create(1f, -2f), Is.True);
    Assert.That(Vector64.ConvertToInt32(vector) == Vector64.Create(1, -1), Is.True);
    Assert.That(Vector64.ConvertToSingle(Vector64.Create(3, -4)) == Vector64.Create(3f, -4f), Is.True);
    Assert.That(Vector64.ConvertToInt64(Vector64.Create(-2.75)).GetElement(0), Is.EqualTo(-2L));
  }

  [Test]
  [Category("HappyPath")]
  public void Vector64_AllAndAnyComparisons_Work() {
    var left = Vector64.Create(1, 5);
    var right = Vector64.Create(1, 3);

    Assert.That(Vector64.EqualsAll(left, right), Is.False);
    Assert.That(Vector64.EqualsAny(left, right), Is.True);
    Assert.That(Vector64.GreaterThanAll(left, right), Is.False);
    Assert.That(Vector64.GreaterThanAny(left, right), Is.True);
    Assert.That(Vector64.GreaterThanOrEqualAll(left, right), Is.True);
    Assert.That(Vector64.LessThanAny(left, right), Is.False);
    Assert.That(Vector64.LessThanOrEqualAny(left, right), Is.True);
    Assert.That(Vector64.GreaterThanOrEqual(left, right) == Vector64.Create(-1, -1), Is.True);
    Assert.That(Vector64.LessThanOrEqual(left, right) == Vector64.Create(-1, 0), Is.True);
  }

  [Test]
  [Category("HappyPath")]
  public void Vector64_NarrowAndWiden_RoundTrip() {
    var lower = Vector64.Create((short)1, -2, 3, -4);
    var upper = Vector64.Create((short)5, -6, 7, 300);

    var narrowed = Vector64.Narrow(lower, upper);
    Assert.That(narrowed == Vector64.Create((sbyte)1, -2, 3, -4, 5, -6, 7, 44), Is.True);

    var (wideLower, wideUpper) = Vector64.Widen(narrowed);
    Assert.That(wideLower == Vector64.Create((short)1, -2, 3, -4), Is.True);
    Assert.That(wideUpper == Vector64.Create((short)5, -6, 7, 44), Is.True);
    Assert.That(Vector64.WidenUpper(Vector64.Create(1u, 2u)) == Vector64.Create(2ul), Is.True);
  }

  [Test]
  [Category("HappyPath")]
  public void Vector64_NamedShifts_ShiftEachElement() {
    Assert.That(Vector64.ShiftLeft(Vector64.Create((ushort)3), 2) == Vector64.Create((ushort)12), Is.True);
    Assert.That(Vector64.ShiftRightArithmetic(Vector64.Create(-64L), 3) == Vector64.Create(-8L), Is.True);
    Assert.That(Vector64.ShiftRightLogical(Vector64.Create((sbyte)-128), 7) == Vector64.Create((sbyte)1), Is.True);
  }

  [Test]
  [Category("HappyPath")]
  public void Vector64_CreateAndLoadStore_UseElementOffsets() {
    var values = new[] { 1, 2, 3, 4 };

    Assert.That(Vector64.Create(values, 2) == Vector64.Create(3, 4), Is.True);
    Assert.That(Vector64.Create(values) == Vector64.Create(1, 2), Is.True);
    Assert.That(Vector64.LoadUnsafe(ref values[0], 1) == Vector64.Create(2, 3), Is.True);
    Assert.That(Vector64.CreateScalar(5L).GetElement(0), Is.EqualTo(5L));

    Vector64.StoreUnsafe(Vector64.Create(8, 9), ref values[0], 2);
    Assert.That(values, Is.EqualTo(new[] { 1, 2, 8, 9 }));
  }

  #endregion

#if SUPPORTS_VECTOR128_WAVE1

  #region Framework semantics

  [Test]
  [Category("EdgeCase")]
  public void EqualityOperators_NaN_IsNotEqualToItself() {
    Assert.That(Vector128.Create(double.NaN) == Vector128.Create(double.NaN), Is.False);
    Assert.That(Vector256.Create(float.NaN) != Vector256.Create(float.NaN), Is.True);
    Assert.That(Vector64.Create(0.0) == Vector64.Create(-0.0), Is.True);
  }

  [Test]
  [Category("EdgeCase")]
  public void ShiftOperators_MaskTheCountToTheElementWidth() {
    Assert.That((Vector128.Create((byte)1) << 9).GetElement(0), Is.EqualTo((byte)2));
    Assert.That((Vector256.Create((sbyte)-128) >> 9).GetElement(0), Is.EqualTo((sbyte)-64));
    Assert.That((Vector64.Create((short)1) << 17).GetElement(0), Is.EqualTo((short)2));
    Assert.That((Vector128.Create(1L) << 65).GetElement(0), Is.EqualTo(2L));
  }

  [Test]
  [Category("EdgeCase")]
  public void ShiftOperators_ShiftTheBitsOfFloatingPointElements() {
    Assert.That((Vector128.Create(1f) << 1).AsInt32().GetElement(0), Is.EqualTo(0x7F000000));
    Assert.That((Vector128.Create(-2f) >> 1).AsInt32().GetElement(0), Is.EqualTo(-536870912));
    Assert.That((Vector128.Create(-2f) >>> 1).AsInt32().GetElement(0), Is.EqualTo(1610612736));
  }

  [Test]
  [Category("EdgeCase")]
  public void IsSupported_NativeIntegers_AreSupported() {
    Assert.That(Vector128<nint>.IsSupported, Is.True);
    Assert.That(Vector256<nuint>.IsSupported, Is.True);
    Assert.That(Vector64<char>.IsSupported, Is.False);
  }

  [Test]
  [Category("EdgeCase")]
  public void Indexer_UnsupportedElementType_ThrowsNotSupported() {
    var vector = default(Vector128<char>);

    Assert.Throws<NotSupportedException>(() => _ = vector[0]);
  }

  #endregion

#endif

}
