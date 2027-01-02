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
using NUnit.Framework;

namespace Backports.Tests;

[TestFixture]
[Category("Unit")]
[Category("Backports")]
[Category("Math")]
public class MathTests {

  #region Math.Clamp (Int32)

  [Test]
  [Category("HappyPath")]
  public void Clamp_Int_ValueWithinRange_ReturnsValue() {
    var result = Math.Clamp(5, 0, 10);
    Assert.That(result, Is.EqualTo(5));
  }

  [Test]
  [Category("HappyPath")]
  public void Clamp_Int_ValueBelowMin_ReturnsMin() {
    var result = Math.Clamp(-5, 0, 10);
    Assert.That(result, Is.EqualTo(0));
  }

  [Test]
  [Category("HappyPath")]
  public void Clamp_Int_ValueAboveMax_ReturnsMax() {
    var result = Math.Clamp(15, 0, 10);
    Assert.That(result, Is.EqualTo(10));
  }

  [Test]
  [Category("EdgeCase")]
  public void Clamp_Int_ValueEqualsMin_ReturnsMin() {
    var result = Math.Clamp(0, 0, 10);
    Assert.That(result, Is.EqualTo(0));
  }

  [Test]
  [Category("EdgeCase")]
  public void Clamp_Int_ValueEqualsMax_ReturnsMax() {
    var result = Math.Clamp(10, 0, 10);
    Assert.That(result, Is.EqualTo(10));
  }

  [Test]
  [Category("EdgeCase")]
  public void Clamp_Int_MinEqualsMax_ReturnsMinMax() {
    var result = Math.Clamp(5, 3, 3);
    Assert.That(result, Is.EqualTo(3));
  }

  #endregion

  #region Math.Clamp (Double)

  [Test]
  [Category("HappyPath")]
  public void Clamp_Double_ValueWithinRange_ReturnsValue() {
    var result = Math.Clamp(5.5, 0.0, 10.0);
    Assert.That(result, Is.EqualTo(5.5));
  }

  [Test]
  [Category("HappyPath")]
  public void Clamp_Double_ValueBelowMin_ReturnsMin() {
    var result = Math.Clamp(-5.5, 0.0, 10.0);
    Assert.That(result, Is.EqualTo(0.0));
  }

  [Test]
  [Category("HappyPath")]
  public void Clamp_Double_ValueAboveMax_ReturnsMax() {
    var result = Math.Clamp(15.5, 0.0, 10.0);
    Assert.That(result, Is.EqualTo(10.0));
  }

  #endregion

  #region Math.Clamp (Single)

  [Test]
  [Category("HappyPath")]
  public void Clamp_Single_ValueWithinRange_ReturnsValue() {
    var result = Math.Clamp(5.5f, 0.0f, 10.0f);
    Assert.That(result, Is.EqualTo(5.5f));
  }

  [Test]
  [Category("HappyPath")]
  public void Clamp_Single_ValueBelowMin_ReturnsMin() {
    var result = Math.Clamp(-5.5f, 0.0f, 10.0f);
    Assert.That(result, Is.EqualTo(0.0f));
  }

  [Test]
  [Category("HappyPath")]
  public void Clamp_Single_ValueAboveMax_ReturnsMax() {
    var result = Math.Clamp(15.5f, 0.0f, 10.0f);
    Assert.That(result, Is.EqualTo(10.0f));
  }

  #endregion

  #region Math.Clamp (Long)

  [Test]
  [Category("HappyPath")]
  public void Clamp_Long_ValueWithinRange_ReturnsValue() {
    var result = Math.Clamp(5L, 0L, 10L);
    Assert.That(result, Is.EqualTo(5L));
  }

  [Test]
  [Category("HappyPath")]
  public void Clamp_Long_ValueBelowMin_ReturnsMin() {
    var result = Math.Clamp(-5L, 0L, 10L);
    Assert.That(result, Is.EqualTo(0L));
  }

  [Test]
  [Category("HappyPath")]
  public void Clamp_Long_ValueAboveMax_ReturnsMax() {
    var result = Math.Clamp(15L, 0L, 10L);
    Assert.That(result, Is.EqualTo(10L));
  }

  #endregion

  #region Math.Clamp (Byte)

  [Test]
  [Category("HappyPath")]
  public void Clamp_Byte_ValueWithinRange_ReturnsValue() {
    var result = Math.Clamp((byte)50, (byte)0, (byte)100);
    Assert.That(result, Is.EqualTo((byte)50));
  }

  [Test]
  [Category("HappyPath")]
  public void Clamp_Byte_ValueBelowMin_ReturnsMin() {
    var result = Math.Clamp((byte)0, (byte)10, (byte)100);
    Assert.That(result, Is.EqualTo((byte)10));
  }

  [Test]
  [Category("HappyPath")]
  public void Clamp_Byte_ValueAboveMax_ReturnsMax() {
    var result = Math.Clamp((byte)150, (byte)0, (byte)100);
    Assert.That(result, Is.EqualTo((byte)100));
  }

  #endregion

  #region Math.CopySign (Double)

  [Test]
  [Category("HappyPath")]
  public void CopySign_Double_PositiveToPositive_ReturnsPositive() {
    var result = Math.CopySign(5.0, 1.0);
    Assert.That(result, Is.EqualTo(5.0));
  }

  [Test]
  [Category("HappyPath")]
  public void CopySign_Double_PositiveToNegative_ReturnsNegative() {
    var result = Math.CopySign(5.0, -1.0);
    Assert.That(result, Is.EqualTo(-5.0));
  }

  [Test]
  [Category("HappyPath")]
  public void CopySign_Double_NegativeToPositive_ReturnsPositive() {
    var result = Math.CopySign(-5.0, 1.0);
    Assert.That(result, Is.EqualTo(5.0));
  }

  [Test]
  [Category("HappyPath")]
  public void CopySign_Double_NegativeToNegative_ReturnsNegative() {
    var result = Math.CopySign(-5.0, -1.0);
    Assert.That(result, Is.EqualTo(-5.0));
  }

  [Test]
  [Category("EdgeCase")]
  public void CopySign_Double_Zero_PreservesSign() {
    var result = Math.CopySign(0.0, -1.0);
    // Check for negative zero by examining the sign bit
    var bits = BitConverter.DoubleToInt64Bits(result);
    Assert.That(bits < 0, Is.True);
  }

  #endregion

  #region Math.CopySign (Single)

  [Test]
  [Category("HappyPath")]
  public void CopySign_Single_PositiveToNegative_ReturnsNegative() {
    var result = Math.CopySign(5.0f, -1.0f);
    Assert.That(result, Is.EqualTo(-5.0f));
  }

  [Test]
  [Category("HappyPath")]
  public void CopySign_Single_NegativeToPositive_ReturnsPositive() {
    var result = Math.CopySign(-5.0f, 1.0f);
    Assert.That(result, Is.EqualTo(5.0f));
  }

  #endregion

  #region Math.ScaleB

  [Test]
  [Category("HappyPath")]
  public void ScaleB_MultiplyByPowerOfTwo_ReturnsCorrectResult() {
    var result = Math.ScaleB(1.0, 3);
    Assert.That(result, Is.EqualTo(8.0));
  }

  [Test]
  [Category("HappyPath")]
  public void ScaleB_DivideByPowerOfTwo_ReturnsCorrectResult() {
    var result = Math.ScaleB(8.0, -3);
    Assert.That(result, Is.EqualTo(1.0));
  }

  [Test]
  [Category("EdgeCase")]
  public void ScaleB_ZeroExponent_ReturnsOriginal() {
    var result = Math.ScaleB(3.14, 0);
    Assert.That(result, Is.EqualTo(3.14));
  }

  [Test]
  [Category("EdgeCase")]
  public void ScaleB_ZeroValue_ReturnsZero() {
    var result = Math.ScaleB(0.0, 10);
    Assert.That(result, Is.EqualTo(0.0));
  }

  #endregion

  #region Math.ILogB

  [Test]
  [Category("HappyPath")]
  public void ILogB_PowerOfTwo_ReturnsExponent() {
    var result = Math.ILogB(8.0);
    Assert.That(result, Is.EqualTo(3));
  }

  [Test]
  [Category("HappyPath")]
  public void ILogB_One_ReturnsZero() {
    var result = Math.ILogB(1.0);
    Assert.That(result, Is.EqualTo(0));
  }

  [Test]
  [Category("HappyPath")]
  public void ILogB_FractionalValue_ReturnsNegative() {
    var result = Math.ILogB(0.5);
    Assert.That(result, Is.EqualTo(-1));
  }

  [Test]
  [Category("EdgeCase")]
  public void ILogB_Zero_ReturnsMinValue() {
    var result = Math.ILogB(0.0);
    Assert.That(result, Is.EqualTo(int.MinValue));
  }

  [Test]
  [Category("EdgeCase")]
  public void ILogB_PositiveInfinity_ReturnsMaxValue() {
    var result = Math.ILogB(double.PositiveInfinity);
    Assert.That(result, Is.EqualTo(int.MaxValue));
  }

  [Test]
  [Category("EdgeCase")]
  [TestCase(double.NaN)]
  [TestCase(double.NegativeInfinity)]
  public void ILogB_NotFinite_ReturnsMaxValue(double value)
    => Assert.That(Math.ILogB(value), Is.EqualTo(int.MaxValue))
    ;

  [Test]
  [Category("EdgeCase")]
  [TestCase(double.Epsilon, -1074)]
  [TestCase(-double.Epsilon, -1074)]
  [TestCase(2.2250738585072009e-308, -1023)]
  [TestCase(double.MaxValue, 1023)]
  public void ILogB_Extremes_ReturnTheirExponent(double value, int expected)
    => Assert.That(Math.ILogB(value), Is.EqualTo(expected))
    ;

  #endregion

  #region Math.ReciprocalEstimate

  [Test]
  [Category("HappyPath")]
  public void ReciprocalEstimate_PositiveNumber_ReturnsReciprocal() {
    var result = Math.ReciprocalEstimate(4.0);
    Assert.That(result, Is.EqualTo(0.25));
  }

  [Test]
  [Category("HappyPath")]
  public void ReciprocalEstimate_One_ReturnsOne() {
    var result = Math.ReciprocalEstimate(1.0);
    Assert.That(result, Is.EqualTo(1.0));
  }

  [Test]
  [Category("EdgeCase")]
  public void ReciprocalEstimate_Zero_ReturnsInfinity() {
    var result = Math.ReciprocalEstimate(0.0);
    Assert.That(double.IsInfinity(result), Is.True);
  }

  #endregion

  #region Math.ReciprocalSqrtEstimate

  [Test]
  [Category("HappyPath")]
  public void ReciprocalSqrtEstimate_Four_ReturnsHalf() {
    var result = Math.ReciprocalSqrtEstimate(4.0);
    Assert.That(result, Is.EqualTo(0.5));
  }

  [Test]
  [Category("HappyPath")]
  public void ReciprocalSqrtEstimate_One_ReturnsOne() {
    var result = Math.ReciprocalSqrtEstimate(1.0);
    Assert.That(result, Is.EqualTo(1.0));
  }

  [Test]
  [Category("EdgeCase")]
  public void ReciprocalSqrtEstimate_Zero_ReturnsInfinity() {
    var result = Math.ReciprocalSqrtEstimate(0.0);
    Assert.That(double.IsInfinity(result), Is.True);
  }

  #endregion

  #region Math.BigMul (Int128)

  [Test]
  [Category("HappyPath")]
  public void BigMul_Long_PositiveNumbers_ReturnsCorrectResult() {
    var result = Math.BigMul(1000000L, 1000000L);
    Assert.That((long)result, Is.EqualTo(1000000000000L));
  }

  [Test]
  [Category("HappyPath")]
  public void BigMul_Long_WithNegative_ReturnsCorrectResult() {
    var result = Math.BigMul(-100L, 100L);
    Assert.That((long)result, Is.EqualTo(-10000L));
  }

  [Test]
  [Category("EdgeCase")]
  public void BigMul_Long_MaxValues_DoesNotOverflow() {
    var result = Math.BigMul(long.MaxValue, 2L);
    // The result should be larger than what fits in long
    Assert.That(result > long.MaxValue, Is.True);
  }

  [Test]
  [Category("EdgeCase")]
  public void BigMul_Long_Zero_ReturnsZero() {
    var result = Math.BigMul(12345L, 0L);
    Assert.That((long)result, Is.EqualTo(0L));
  }

  [Test]
  [Category("HappyPath")]
  public void BigMul_ULong_PositiveNumbers_ReturnsCorrectResult() {
    var result = Math.BigMul(1000000UL, 1000000UL);
    Assert.That((ulong)result, Is.EqualTo(1000000000000UL));
  }

  [Test]
  [Category("EdgeCase")]
  public void BigMul_ULong_MaxValues_DoesNotOverflow() {
    var result = Math.BigMul(ulong.MaxValue, 2UL);
    // The result should be larger than what fits in ulong
    Assert.That(result > ulong.MaxValue, Is.True);
  }

  [Test]
  [Category("HappyPath")]
  public void BigMul_Long_WithOutLow_ReturnsHighAndLow() {
    var high = Math.BigMul(0x100000000L, 0x100000000L, out var low);
    // 2^32 * 2^32 = 2^64, so high = 1, low = 0
    Assert.That(high, Is.EqualTo(1L));
    Assert.That(low, Is.EqualTo(0L));
  }

  [Test]
  [Category("HappyPath")]
  public void BigMul_ULong_WithOutLow_ReturnsHighAndLow() {
    var high = Math.BigMul(0x100000000UL, 0x100000000UL, out var low);
    // 2^32 * 2^32 = 2^64, so high = 1, low = 0
    Assert.That(high, Is.EqualTo(1UL));
    Assert.That(low, Is.EqualTo(0UL));
  }

  #endregion

  #region Math.FusedMultiplyAdd

  [Test]
  [Category("HappyPath")]
  public void FusedMultiplyAdd_Double_BasicOperation_ReturnsCorrectResult() {
    var result = Math.FusedMultiplyAdd(2.0, 3.0, 4.0);
    Assert.That(result, Is.EqualTo(10.0));
  }

  [Test]
  [Category("HappyPath")]
  public void FusedMultiplyAdd_Double_WithNegatives_ReturnsCorrectResult() {
    var result = Math.FusedMultiplyAdd(-2.0, 3.0, 10.0);
    Assert.That(result, Is.EqualTo(4.0));
  }

  [Test]
  [Category("EdgeCase")]
  public void FusedMultiplyAdd_Double_ZeroMultiplier_ReturnsAddend() {
    var result = Math.FusedMultiplyAdd(0.0, 100.0, 5.0);
    Assert.That(result, Is.EqualTo(5.0));
  }

  [Test]
  [Category("HappyPath")]
  public void FusedMultiplyAdd_Float_BasicOperation_ReturnsCorrectResult() {
    var result = MathF.FusedMultiplyAdd(2.0f, 3.0f, 4.0f);
    Assert.That(result, Is.EqualTo(10.0f));
  }

  [Test]
  [Category("HappyPath")]
  public void FusedMultiplyAdd_Float_WithNegatives_ReturnsCorrectResult() {
    var result = MathF.FusedMultiplyAdd(-2.0f, 3.0f, 10.0f);
    Assert.That(result, Is.EqualTo(4.0f));
  }

  #endregion

  #region Math.Asinh (Inverse Hyperbolic Sine)

  [Test]
  [Category("HappyPath")]
  public void Asinh_Double_PositiveNumber_ReturnsCorrectResult() {
    var result = Math.Asinh(1.0);
    Assert.That(result, Is.EqualTo(0.881373587).Within(0.0001));
  }

  [Test]
  [Category("HappyPath")]
  public void Asinh_Double_NegativeNumber_ReturnsCorrectResult() {
    var result = Math.Asinh(-1.0);
    Assert.That(result, Is.EqualTo(-0.881373587).Within(0.0001));
  }

  [Test]
  [Category("EdgeCase")]
  public void Asinh_Double_Zero_ReturnsZero() {
    var result = Math.Asinh(0.0);
    Assert.That(result, Is.EqualTo(0.0));
  }

  [Test]
  [Category("EdgeCase")]
  public void Asinh_Double_PositiveInfinity_ReturnsPositiveInfinity() {
    var result = Math.Asinh(double.PositiveInfinity);
    Assert.That(double.IsPositiveInfinity(result), Is.True);
  }

  [Test]
  [Category("EdgeCase")]
  public void Asinh_Double_NegativeInfinity_ReturnsNegativeInfinity() {
    var result = Math.Asinh(double.NegativeInfinity);
    Assert.That(double.IsNegativeInfinity(result), Is.True);
  }

  [Test]
  [Category("EdgeCase")]
  public void Asinh_Double_NaN_ReturnsNaN() {
    var result = Math.Asinh(double.NaN);
    Assert.That(double.IsNaN(result), Is.True);
  }

  #endregion

  #region Math.Acosh (Inverse Hyperbolic Cosine)

  [Test]
  [Category("HappyPath")]
  public void Acosh_Double_GreaterThanOne_ReturnsCorrectResult() {
    var result = Math.Acosh(2.0);
    Assert.That(result, Is.EqualTo(1.31695789).Within(0.0001));
  }

  [Test]
  [Category("EdgeCase")]
  public void Acosh_Double_One_ReturnsZero() {
    var result = Math.Acosh(1.0);
    Assert.That(result, Is.EqualTo(0.0));
  }

  [Test]
  [Category("EdgeCase")]
  public void Acosh_Double_LessThanOne_ReturnsNaN() {
    var result = Math.Acosh(0.5);
    Assert.That(double.IsNaN(result), Is.True);
  }

  [Test]
  [Category("EdgeCase")]
  public void Acosh_Double_PositiveInfinity_ReturnsPositiveInfinity() {
    var result = Math.Acosh(double.PositiveInfinity);
    Assert.That(double.IsPositiveInfinity(result), Is.True);
  }

  [Test]
  [Category("EdgeCase")]
  public void Acosh_Double_NaN_ReturnsNaN() {
    var result = Math.Acosh(double.NaN);
    Assert.That(double.IsNaN(result), Is.True);
  }

  #endregion

  #region Math.Atanh (Inverse Hyperbolic Tangent)

  [Test]
  [Category("HappyPath")]
  public void Atanh_Double_ValueInRange_ReturnsCorrectResult() {
    var result = Math.Atanh(0.5);
    Assert.That(result, Is.EqualTo(0.549306144).Within(0.0001));
  }

  [Test]
  [Category("EdgeCase")]
  public void Atanh_Double_Zero_ReturnsZero() {
    var result = Math.Atanh(0.0);
    Assert.That(result, Is.EqualTo(0.0));
  }

  [Test]
  [Category("EdgeCase")]
  public void Atanh_Double_One_ReturnsPositiveInfinity() {
    var result = Math.Atanh(1.0);
    Assert.That(double.IsPositiveInfinity(result), Is.True);
  }

  [Test]
  [Category("EdgeCase")]
  public void Atanh_Double_MinusOne_ReturnsNegativeInfinity() {
    var result = Math.Atanh(-1.0);
    Assert.That(double.IsNegativeInfinity(result), Is.True);
  }

  [Test]
  [Category("EdgeCase")]
  public void Atanh_Double_OutOfRange_ReturnsNaN() {
    var result = Math.Atanh(2.0);
    Assert.That(double.IsNaN(result), Is.True);
  }

  [Test]
  [Category("EdgeCase")]
  public void Atanh_Double_NaN_ReturnsNaN() {
    var result = Math.Atanh(double.NaN);
    Assert.That(double.IsNaN(result), Is.True);
  }

  #endregion

  #region Math.Asinh, Acosh and Atanh over their whole range

  /// <summary>.NET asks the C library, whose result may be some steps beside ours; expected is the nearest number.</summary>
  private const int _INVERSE_HYPERBOLIC_TOLERANCE = 4;

  [Test]
  [Category("HappyPath")]
  [TestCase(1e-08, 1e-08)]
  [TestCase(1e-05, 9.999999999833334e-06)]
  [TestCase(-1e-05, -9.999999999833334e-06)]
  [TestCase(0.1, 0.09983407889920756)]
  [TestCase(0.41421356237309503, 0.4031997191615115)]
  [TestCase(1d, 0.881373587019543)]
  [TestCase(-1d, -0.881373587019543)]
  [TestCase(2d, 1.4436354751788103)]
  [TestCase(3d, 1.8184464592320668)]
  [TestCase(-1000000.0, -14.50865773852447)]
  [TestCase(1000000000.0, 21.416413017506358)]
  [TestCase(-1000000000.0, -21.416413017506358)]
  [TestCase(1e+200, 461.2101657793691)]
  [TestCase(-1e+200, -461.2101657793691)]
  [TestCase(1.7976931348623157e+308, 710.475860073944)]
  public void Asinh_KeepsItsDigits(double value, double expected)
    => Assert.That(Math.Asinh(value), Is.EqualTo(expected).Within(_INVERSE_HYPERBOLIC_TOLERANCE).Ulps)
    ;

  [Test]
  [Category("HappyPath")]
  [TestCase(1e-05f, 1e-05f)]
  [TestCase(-1e-05f, -1e-05f)]
  [TestCase(0.1f, 0.09983408f)]
  [TestCase(1f, 0.8813736f)]
  [TestCase(-1e+03f, -7.6009026f)]
  [TestCase(-5e+03f, -9.2103405f)]
  [TestCase(1e+30f, 69.7707f)]
  [TestCase(-3.40282347e+38f, -89.415985f)]
  public void Asinh_Single_KeepsItsDigits(float value, float expected)
    => Assert.That(MathF.Asinh(value), Is.EqualTo(expected).Within(_INVERSE_HYPERBOLIC_TOLERANCE).Ulps)
    ;

  [Test]
  [Category("HappyPath")]
  [TestCase(1.0000000000000002, 2.1073424255447014e-08)]
  [TestCase(1.0000000001, 1.4142136208675862e-05)]
  [TestCase(1.1, 0.4435682543851154)]
  [TestCase(1.5, 0.9624236501192069)]
  [TestCase(2d, 1.3169578969248168)]
  [TestCase(3d, 1.762747174039086)]
  [TestCase(1000000.0, 14.508657738523969)]
  [TestCase(1000000000.0, 21.416413017506358)]
  [TestCase(1e+200, 461.2101657793691)]
  [TestCase(1.7976931348623157e+308, 710.475860073944)]
  public void Acosh_KeepsItsDigits(double value, double expected)
    => Assert.That(Math.Acosh(value), Is.EqualTo(expected).Within(_INVERSE_HYPERBOLIC_TOLERANCE).Ulps)
    ;

  [Test]
  [Category("HappyPath")]
  [TestCase(1.0000001f, 0.00048828125f)]
  [TestCase(1.5f, 0.9624236f)]
  [TestCase(1e+03f, 7.600902f)]
  [TestCase(1e+30f, 69.7707f)]
  [TestCase(3.40282347e+38f, 89.415985f)]
  public void Acosh_Single_KeepsItsDigits(float value, float expected)
    => Assert.That(MathF.Acosh(value), Is.EqualTo(expected).Within(_INVERSE_HYPERBOLIC_TOLERANCE).Ulps)
    ;

  [Test]
  [Category("HappyPath")]
  [TestCase(1e-08, 1e-08)]
  [TestCase(1e-05, 1.0000000000333334e-05)]
  [TestCase(-1e-05, -1.0000000000333334e-05)]
  [TestCase(0.1, 0.10033534773107558)]
  [TestCase(0.25, 0.25541281188299536)]
  [TestCase(0.5, 0.5493061443340549)]
  [TestCase(-0.5, -0.5493061443340549)]
  [TestCase(0.9, 1.4722194895832204)]
  [TestCase(0.9999999999999999, 18.714973875118524)]
  [TestCase(-0.9999999999999999, -18.714973875118524)]
  public void Atanh_KeepsItsDigits(double value, double expected)
    => Assert.That(Math.Atanh(value), Is.EqualTo(expected).Within(_INVERSE_HYPERBOLIC_TOLERANCE).Ulps)
    ;

  [Test]
  [Category("HappyPath")]
  [TestCase(1e-05f, 1e-05f)]
  [TestCase(-1e-05f, -1e-05f)]
  [TestCase(0.1f, 0.10033535f)]
  [TestCase(-0.5f, -0.54930615f)]
  [TestCase(0.99999994f, 8.66434f)]
  public void Atanh_Single_KeepsItsDigits(float value, float expected)
    => Assert.That(MathF.Atanh(value), Is.EqualTo(expected).Within(_INVERSE_HYPERBOLIC_TOLERANCE).Ulps)
    ;

  [Test]
  [Category("EdgeCase")]
  [TestCase(double.NaN, double.NaN, double.NaN, double.NaN)]
  [TestCase(double.PositiveInfinity, double.PositiveInfinity, double.PositiveInfinity, double.NaN)]
  [TestCase(double.NegativeInfinity, double.NegativeInfinity, double.NaN, double.NaN)]
  [TestCase(1d, 0.881373587019543, 0d, double.PositiveInfinity)]
  [TestCase(-1d, -0.881373587019543, double.NaN, double.NegativeInfinity)]
  public void InverseHyperbolic_SpecialValues(double value, double asinh, double acosh, double atanh) {
    Assert.That(Math.Asinh(value), Is.EqualTo(asinh).Within(_INVERSE_HYPERBOLIC_TOLERANCE).Ulps);
    Assert.That(Math.Acosh(value), Is.EqualTo(acosh));
    Assert.That(Math.Atanh(value), Is.EqualTo(atanh));
    Assert.That(MathF.Asinh((float)value), Is.EqualTo((float)asinh).Within(_INVERSE_HYPERBOLIC_TOLERANCE).Ulps);
    Assert.That(MathF.Acosh((float)value), Is.EqualTo((float)acosh));
    Assert.That(MathF.Atanh((float)value), Is.EqualTo((float)atanh));
  }

  [Test]
  [Category("EdgeCase")]
  [TestCase(0d)]
  [TestCase(-0d)]
  [TestCase(double.Epsilon)]
  [TestCase(-double.Epsilon)]
  public void AsinhAndAtanh_TinyNumbers_AreReturnedWithTheirSign(double value) {
    var bits = BitConverter.DoubleToInt64Bits(value);
    Assert.That(BitConverter.DoubleToInt64Bits(Math.Asinh(value)), Is.EqualTo(bits));
    Assert.That(BitConverter.DoubleToInt64Bits(Math.Atanh(value)), Is.EqualTo(bits));

    bits = BitConverter.DoubleToInt64Bits((float)value);
    Assert.That(BitConverter.DoubleToInt64Bits(MathF.Asinh((float)value)), Is.EqualTo(bits));
    Assert.That(BitConverter.DoubleToInt64Bits(MathF.Atanh((float)value)), Is.EqualTo(bits));
  }

  #endregion

  #region Math.Cbrt

  /// <summary>The steps between neighbouring numbers a result may be off; only the C library behind .NET needs any.</summary>
#if NETFRAMEWORK || NETSTANDARD2_0
  private const int _CBRT_TOLERANCE = 0;
#else
  private const int _CBRT_TOLERANCE = 4;
#endif

  [Test]
  [Category("HappyPath")]
  public void Cbrt_Double_Cubes_ReturnTheirRoot() {
    for (var i = 1; i <= 208063; i += i < 2000 ? 1 : 97) {
      var root = (double)i;
      var result = Math.Cbrt(root * root * root);
      if (Math.Abs(BitConverter.DoubleToInt64Bits(result) - BitConverter.DoubleToInt64Bits(root)) > _CBRT_TOLERANCE || Math.Cbrt(-root * root * root) != -result)
        Assert.Fail($"The cube root of {i}^3 is {result:R}");
    }
  }

  // the nearest double to the cube root, calculated with exact integers
  [Test]
  [Category("EdgeCase")]
  [TestCase(0x4050000000000000L, 0x4010000000000000L)] // 64
  [TestCase(0x0000000000000001L, 0x2990000000000000L)] // the smallest number
  [TestCase(0x000FFFFFFFFFFFFFL, 0x2AA428A2F98D728AL)] // the largest subnormal
  [TestCase(0x0010000000000000L, 0x2AA428A2F98D728BL)] // the smallest normal
  [TestCase(0x7FEFFFFFFFFFFFFFL, 0x554428A2F98D728BL)] // the largest number
  [TestCase(0x4000000000000000L, 0x3FF428A2F98D728BL)] // 2
  [TestCase(0x3FB999999999999AL, 0x3FDDB4C7760BCFF3L)] // 0.1
  [TestCase(0x401FFFFFFFFFFFFFL, 0x4000000000000000L)] // 8, one step down
  [TestCase(0x401FFFFFFFFFFFFEL, 0x3FFFFFFFFFFFFFFFL)] // 8, two steps down
  [TestCase(0x3FEFFFFFFFFFFFFFL, 0x3FF0000000000000L)] // 1, one step down
  [TestCase(0x3FEFFFFFFFFFFFFEL, 0x3FEFFFFFFFFFFFFFL)] // 1, two steps down
  [TestCase(0x3FF0000000000001L, 0x3FF0000000000000L)] // 1, one step up
  [TestCase(0x7E37E43C8800759CL, 0x54B249AD2594C37DL)] // 1e300
  [TestCase(0x01A56E1FC2F8F359L, 0x2B2BFF2EE48E0530L)] // 1e-300
  public void Cbrt_Double_IsRoundedToNearest(long bits, long expected) {
    var x = BitConverter.Int64BitsToDouble(bits);
    Assert.That(Math.Abs(BitConverter.DoubleToInt64Bits(Math.Cbrt(x)) - expected), Is.LessThanOrEqualTo(_CBRT_TOLERANCE), $"{x:R}");
    Assert.That(Math.Cbrt(-x), Is.EqualTo(-Math.Cbrt(x)));
  }

  [Test]
  [Category("EdgeCase")]
  [TestCase(0.0)]
  [TestCase(-0.0)]
  [TestCase(double.PositiveInfinity)]
  [TestCase(double.NegativeInfinity)]
  public void Cbrt_SpecialValues_AreReturned(double x) {
    Assert.That(BitConverter.DoubleToInt64Bits(Math.Cbrt(x)), Is.EqualTo(BitConverter.DoubleToInt64Bits(x)));
    Assert.That(BitConverter.DoubleToInt64Bits(MathF.Cbrt((float)x)), Is.EqualTo(BitConverter.DoubleToInt64Bits((float)x)));
  }

  [Test]
  [Category("EdgeCase")]
  public void Cbrt_NaN_ReturnsNaN() {
    Assert.That(double.IsNaN(Math.Cbrt(double.NaN)), Is.True);
    Assert.That(float.IsNaN(MathF.Cbrt(float.NaN)), Is.True);
  }

  [Test]
  [Category("HappyPath")]
  public void Cbrt_Single_Cubes_ReturnTheirRoot() {
    for (var root = 1f; root <= 256f; ++root) {
      var result = MathF.Cbrt(root * root * root);
      if (Math.Abs(result - root) > _CBRT_TOLERANCE * root / (1 << 23) || MathF.Cbrt(-root * root * root) != -result)
        Assert.Fail($"The cube root of {root}^3 is {result:R}");
    }
  }

  #endregion

  #region Math.Log2

  /// <summary>.NET asks the C library, whose logarithm may be a step beside ours.</summary>
  private const int _LOG2_TOLERANCE = 1;

  [Test]
  [Category("HappyPath")]
  public void Log2_PowersOfTwo_AreExact() {
    var value = double.Epsilon;
    for (var exponent = -1074; exponent <= 1023; ++exponent, value *= 2)
      if (Math.Log2(value) != exponent)
        Assert.Fail($"2^{exponent}: {Math.Log2(value):R}");
  }

  [Test]
  [Category("HappyPath")]
  public void Log2_Single_PowersOfTwo_AreExact() {
    var value = float.Epsilon;
    for (var exponent = -149; exponent <= 127; ++exponent, value *= 2)
      if (MathF.Log2(value) != exponent)
        Assert.Fail($"2^{exponent}: {MathF.Log2(value):R}");
  }

  [Test]
  [Category("HappyPath")]
  [TestCase(3d, 1.584962500721156)]
  [TestCase(10d, 3.321928094887362)]
  [TestCase(0.1, -3.321928094887362)]
  [TestCase(1.4142135623730951, 0.5000000000000001)]
  [TestCase(1.414213562373095, 0.4999999999999999)]
  [TestCase(0.7071067811865476, -0.4999999999999999)]
  [TestCase(1.0000000000000002, 3.203426503814917e-16)]
  [TestCase(0.9999999999999999, -1.6017132519074588e-16)]
  [TestCase(1e300, 996.5784284662087)]
  [TestCase(1.7976931348623157E+308, 1024.0)]
  [TestCase(2.2250738585072009e-308, -1022.0)]
  [TestCase(536870913d, 29.00000000268723)]
  public void Log2_IsNearestOrBesideIt(double value, double expected)
    => Assert.That(Math.Log2(value), Is.EqualTo(expected).Within(_LOG2_TOLERANCE).Ulps)
    ;

  [Test]
  [Category("HappyPath")]
  [TestCase(3f, 1.5849625f)]
  [TestCase(10f, 3.32192809f)]
  [TestCase(0.1f, -3.32192807f)]
  [TestCase(1.0000001f, 1.71982641e-07f)]
  [TestCase(0.99999994f, -8.5991328e-08f)]
  [TestCase(3.4028235E+38f, 128f)]
  public void Log2_Single_IsNearestOrBesideIt(float value, float expected)
    => Assert.That(MathF.Log2(value), Is.EqualTo(expected).Within(_LOG2_TOLERANCE).Ulps)
    ;

  [Test]
  [Category("EdgeCase")]
  [TestCase(0d, double.NegativeInfinity)]
  [TestCase(-0d, double.NegativeInfinity)]
  [TestCase(double.PositiveInfinity, double.PositiveInfinity)]
  [TestCase(double.NegativeInfinity, double.NaN)]
  [TestCase(double.NaN, double.NaN)]
  [TestCase(-1d, double.NaN)]
  [TestCase(-double.Epsilon, double.NaN)]
  public void Log2_SpecialValues(double value, double expected) {
    Assert.That(Math.Log2(value), Is.EqualTo(expected));
    Assert.That(MathF.Log2((float)value), Is.EqualTo(value == -double.Epsilon ? float.NegativeInfinity : (float)expected));
  }

  [Test]
  [Category("EdgeCase")]
  public void Log2_One_ReturnsPositiveZero()
    => Assert.That(BitConverter.DoubleToInt64Bits(Math.Log2(1d)), Is.EqualTo(0L))
    ;

  #endregion

}
