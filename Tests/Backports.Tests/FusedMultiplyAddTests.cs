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
using System.Linq;
using System.Numerics.Tensors;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;
using NUnit.Framework;

namespace Backports.Tests;

[TestFixture]
[Category("Unit")]
public class FusedMultiplyAddTests {

  private const double _EPSILON30 = 1d / (1L << 30);
  private const double _SMALLEST_NORMAL = 2.2250738585072014e-308;
  private const float _ONE_AND_STEP = 1f + 1f / (1 << 12);

  /// <summary>673 * 2^-24; times 24929 that is 1 + 2^-24, exactly half way between two numbers.</summary>
  private const float _HALF_WAY_FACTOR = 673f / (1 << 24);

  private const float _TINY = 1f / (1L << 60);

  private static long _Bits(double value) => BitConverter.DoubleToInt64Bits(value);
  private static int _Bits(float value) => BitConverter.ToInt32(BitConverter.GetBytes(value), 0);

  #region double

  [Test]
  [Category("HappyPath")]
  [TestCase(2d, 3d, 4d, 10d)]
  [TestCase(-2d, 3d, 10d, 4d)]
  [TestCase(0.1, 10d, -1d, 5.551115123125783e-17)]
  [TestCase(1d / 3, 3d, -1d, -5.551115123125783e-17)]
  [TestCase(94906267d, 94906267d, -9007199515875288d, 1d)]
  [TestCase(1 + _EPSILON30, 1 + _EPSILON30, -(1 + 2 * _EPSILON30), _EPSILON30 * _EPSILON30)]
  [TestCase(1e16, 1d, 1e-300, 1e16)]
  [TestCase(-1e-300, 1e-300, 1d, 1d)]
  public void Double_RoundsOnce(double x, double y, double z, double expected)
    => Assert.That(_Bits(Math.FusedMultiplyAdd(x, y, z)), Is.EqualTo(_Bits(expected)));

  [Test]
  [Category("EdgeCase")]
  [TestCase(double.MaxValue, 2d, -double.MaxValue, double.MaxValue)]
  [TestCase(double.MaxValue, 2d, 0d, double.PositiveInfinity)]
  [TestCase(double.MaxValue, -2d, 0d, double.NegativeInfinity)]
  [TestCase(double.MaxValue, 1d, double.MaxValue, double.PositiveInfinity)]
  [TestCase(double.MaxValue, 2d, double.NegativeInfinity, double.NegativeInfinity)]
  [TestCase(double.PositiveInfinity, -2d, 1d, double.NegativeInfinity)]
  [TestCase(double.PositiveInfinity, 0d, 1d, double.NaN)]
  [TestCase(double.PositiveInfinity, 1d, double.NegativeInfinity, double.NaN)]
  [TestCase(double.NaN, 1d, 1d, double.NaN)]
  [TestCase(1d, double.NaN, 1d, double.NaN)]
  [TestCase(1d, 1d, double.NaN, double.NaN)]
  public void Double_LimitsAndNotFinite(double x, double y, double z, double expected)
    => Assert.That(Math.FusedMultiplyAdd(x, y, z), Is.EqualTo(expected));

  [Test]
  [Category("EdgeCase")]
  [TestCase(0d, 100d, 5d, 5d)]
  [TestCase(0d, 1d, 0d, 0d)]
  [TestCase(-0d, 1d, -0d, -0d)]
  [TestCase(-0d, 1d, 0d, 0d)]
  [TestCase(1.5, -1.5, 2.25, 0d)]
#if !SUPPORTS_FMADD // the framework may ask the C library of the platform, and some of them lose the sign here
  [TestCase(1e-200, -1e-200, 0d, -0d)]
#endif
  [TestCase(1e-200, 1e-200, -0d, 0d)]
  public void Double_Zeros_KeepTheirSign(double x, double y, double z, double expected)
    => Assert.That(_Bits(Math.FusedMultiplyAdd(x, y, z)), Is.EqualTo(_Bits(expected)));

  [Test]
  [Category("EdgeCase")]
  [TestCase(double.Epsilon, 0.5, double.Epsilon, 2 * double.Epsilon)]
  [TestCase(double.Epsilon, 0.5, 0d, 0d)]
  [TestCase(double.Epsilon, 0.5, -double.Epsilon, -0d)]
  [TestCase(double.Epsilon, 0.75, 0d, double.Epsilon)]
  [TestCase(_SMALLEST_NORMAL, 1 - 1d / (1L << 53), 0d, _SMALLEST_NORMAL)]
  public void Double_SubnormalResults_RoundOnce(double x, double y, double z, double expected)
    => Assert.That(_Bits(Math.FusedMultiplyAdd(x, y, z)), Is.EqualTo(_Bits(expected)));

  #endregion

  #region float

  [Test]
  [Category("HappyPath")]
  [TestCase(2f, 3f, 4f, 10f)]
  [TestCase(_ONE_AND_STEP, _ONE_AND_STEP, -(1f + 1f / (1 << 11)), 1f / (1 << 24))]
  [TestCase(24929f, _HALF_WAY_FACTOR, 0f, 1f)]
  [TestCase(24929f, _HALF_WAY_FACTOR, _TINY, 1f + 1f / (1 << 23))]
  [TestCase(24929f, _HALF_WAY_FACTOR, -_TINY, 1f)]
  [TestCase(-24929f, _HALF_WAY_FACTOR, -_TINY, -1f - 1f / (1 << 23))]
  public void Float_RoundsOnce(float x, float y, float z, float expected)
    => Assert.That(_Bits(MathF.FusedMultiplyAdd(x, y, z)), Is.EqualTo(_Bits(expected)));

#if !SUPPORTS_FMADD // the framework may ask the C library of the platform, and some of them round twice here
  [Test]
  [Category("EdgeCase")]
  public void Float_SubnormalResult_RoundsOnce() {
    // 1397419 * 6147 = 2^33 + 1, so the product is a little more than half of the smallest number
    var x = (float)(1397419 * Math.Pow(2, -90));
    var y = (float)(6147 * Math.Pow(2, -93));
    var z = (float)Math.Pow(2, -127);
    Assert.That(_Bits(MathF.FusedMultiplyAdd(x, y, z)), Is.EqualTo(_Bits(z) + 1));
  }
#endif

  [Test]
  [Category("EdgeCase")]
  [TestCase(float.MaxValue, 2f, -float.MaxValue, float.MaxValue)]
  [TestCase(float.MaxValue, 2f, 0f, float.PositiveInfinity)]
  [TestCase(float.MaxValue, 2f, float.NegativeInfinity, float.NegativeInfinity)]
  [TestCase(float.PositiveInfinity, 0f, 1f, float.NaN)]
  [TestCase(1f, 1f, float.NaN, float.NaN)]
  public void Float_LimitsAndNotFinite(float x, float y, float z, float expected)
    => Assert.That(MathF.FusedMultiplyAdd(x, y, z), Is.EqualTo(expected));

  #endregion

  #region vectors

  [Test]
  [Category("HappyPath")]
  public void Vectors_OfDouble_RoundOnce() {
    const double EXPECTED = 5.551115123125783e-17;
    Assert.That(Vector64.ToScalar(Vector64.FusedMultiplyAdd(Vector64.Create(0.1), Vector64.Create(10d), Vector64.Create(-1d))), Is.EqualTo(EXPECTED));
    Assert.That(Vector128.FusedMultiplyAdd(Vector128.Create(0.1), Vector128.Create(10d), Vector128.Create(-1d)), Is.EqualTo(Vector128.Create(EXPECTED)));
    Assert.That(Vector256.FusedMultiplyAdd(Vector256.Create(0.1), Vector256.Create(10d), Vector256.Create(-1d)), Is.EqualTo(Vector256.Create(EXPECTED)));
    Assert.That(Vector512.FusedMultiplyAdd(Vector512.Create(0.1), Vector512.Create(10d), Vector512.Create(-1d)), Is.EqualTo(Vector512.Create(EXPECTED)));
  }

  [Test]
  [Category("HappyPath")]
  public void Vectors_OfFloat_RoundOnce() {
    const float EXPECTED = 1f + 1f / (1 << 23);
    Assert.That(Vector64.FusedMultiplyAdd(Vector64.Create(24929f), Vector64.Create(_HALF_WAY_FACTOR), Vector64.Create(_TINY)), Is.EqualTo(Vector64.Create(EXPECTED)));
    Assert.That(Vector128.FusedMultiplyAdd(Vector128.Create(24929f), Vector128.Create(_HALF_WAY_FACTOR), Vector128.Create(_TINY)), Is.EqualTo(Vector128.Create(EXPECTED)));
    Assert.That(Vector256.FusedMultiplyAdd(Vector256.Create(24929f), Vector256.Create(_HALF_WAY_FACTOR), Vector256.Create(_TINY)), Is.EqualTo(Vector256.Create(EXPECTED)));
    Assert.That(Vector512.FusedMultiplyAdd(Vector512.Create(24929f), Vector512.Create(_HALF_WAY_FACTOR), Vector512.Create(_TINY)), Is.EqualTo(Vector512.Create(EXPECTED)));
  }

  #endregion

  #region processor instructions

  /// <summary>The polyfills calculate everywhere, the framework's own members only where the processor can.</summary>
  private static void _IgnoreWithoutProcessorSupport(Action action) {
    try {
      action();
    } catch (PlatformNotSupportedException) {
      Assert.Ignore("The processor lacks these instructions");
    }
  }

  private static double[] _Elements(Vector128<double> v) => [Vector128.GetElement(v, 0), Vector128.GetElement(v, 1)];
  private static double[] _Elements(Vector256<double> v) => [Vector256.GetElement(v, 0), Vector256.GetElement(v, 1), Vector256.GetElement(v, 2), Vector256.GetElement(v, 3)];
  private static float[] _Elements(Vector128<float> v) => [Vector128.GetElement(v, 0), Vector128.GetElement(v, 1), Vector128.GetElement(v, 2), Vector128.GetElement(v, 3)];
  private static float[] _Elements(Vector256<float> v) => Enumerable.Range(0, 8).Select(i => Vector256.GetElement(v, i)).ToArray();

  [Test]
  [Category("HappyPath")]
  public void Fma_RoundsOnce() => _IgnoreWithoutProcessorSupport(() => {
    const double REST = 5.551115123125783e-17;
    var x = Vector128.Create(0.1);
    var y = Vector128.Create(10d);
    var one = Vector128.Create(1d);
    Assert.That(_Elements(Fma.MultiplySubtract(x, y, one)), Is.EqualTo(new[] { REST, REST }));
    Assert.That(_Elements(Fma.MultiplyAddNegated(x, y, one)), Is.EqualTo(new[] { -REST, -REST }));
    Assert.That(_Elements(Fma.MultiplySubtractNegated(x, y, Vector128.Create(-1d))), Is.EqualTo(new[] { -REST, -REST }));
    Assert.That(_Elements(Fma.MultiplyAdd(x, y, Vector128.Create(-1d))), Is.EqualTo(new[] { REST, REST }));
    Assert.That(_Elements(Fma.MultiplySubtractScalar(x, y, one)), Is.EqualTo(new[] { REST, 0.1 }));
  });

  [Test]
  [Category("HappyPath")]
  public void Fma_MultiplyAddSubtract_SubtractsAtEvenIndices() => _IgnoreWithoutProcessorSupport(() => {
    Assert.That(_Elements(Fma.MultiplyAddSubtract(Vector128.Create(2d), Vector128.Create(10d), Vector128.Create(1d))), Is.EqualTo(new[] { 19d, 21d }));
    Assert.That(_Elements(Fma.MultiplyAddSubtract(Vector256.Create(2d), Vector256.Create(10d), Vector256.Create(1d))), Is.EqualTo(new[] { 19d, 21d, 19d, 21d }));
    Assert.That(_Elements(Fma.MultiplyAddSubtract(Vector128.Create(2f), Vector128.Create(10f), Vector128.Create(1f))), Is.EqualTo(new[] { 19f, 21f, 19f, 21f }));
    Assert.That(_Elements(Fma.MultiplyAddSubtract(Vector256.Create(2f), Vector256.Create(10f), Vector256.Create(1f))), Is.EqualTo(new[] { 19f, 21f, 19f, 21f, 19f, 21f, 19f, 21f }));
  });

  [Test]
  [Category("HappyPath")]
  public void Fma_MultiplySubtractAdd_AddsAtEvenIndices() => _IgnoreWithoutProcessorSupport(() => {
    Assert.That(_Elements(Fma.MultiplySubtractAdd(Vector128.Create(2d), Vector128.Create(10d), Vector128.Create(1d))), Is.EqualTo(new[] { 21d, 19d }));
    Assert.That(_Elements(Fma.MultiplySubtractAdd(Vector256.Create(2d), Vector256.Create(10d), Vector256.Create(1d))), Is.EqualTo(new[] { 21d, 19d, 21d, 19d }));
    Assert.That(_Elements(Fma.MultiplySubtractAdd(Vector128.Create(2f), Vector128.Create(10f), Vector128.Create(1f))), Is.EqualTo(new[] { 21f, 19f, 21f, 19f }));
    Assert.That(_Elements(Fma.MultiplySubtractAdd(Vector256.Create(2f), Vector256.Create(10f), Vector256.Create(1f))), Is.EqualTo(new[] { 21f, 19f, 21f, 19f, 21f, 19f, 21f, 19f }));
  });

  [Test]
  [Category("HappyPath")]
  public void Avx512F_RoundsOnce() => _IgnoreWithoutProcessorSupport(() => {
    const double REST = 5.551115123125783e-17;
    var x = Vector512.Create(0.1);
    var y = Vector512.Create(10d);
    var one = Vector512.Create(1d);
    var minusOne = Vector512.Create(-1d);
    Assert.That(Avx512F.FusedMultiplyAdd(x, y, minusOne), Is.EqualTo(Vector512.Create(REST)));
    Assert.That(Avx512F.FusedMultiplySubtract(x, y, one), Is.EqualTo(Vector512.Create(REST)));
    Assert.That(Avx512F.FusedMultiplyAddNegated(x, y, one), Is.EqualTo(Vector512.Create(-REST)));
    Assert.That(Avx512F.FusedMultiplySubtractNegated(x, y, minusOne), Is.EqualTo(Vector512.Create(-REST)));

    var addSubtract = Avx512F.FusedMultiplyAddSubtract(x, y, one);
    Assert.That(Vector512.GetElement(addSubtract, 0), Is.EqualTo(REST));
    Assert.That(Vector512.GetElement(addSubtract, 1), Is.EqualTo(2d));

    var subtractAdd = Avx512F.FusedMultiplySubtractAdd(x, y, one);
    Assert.That(Vector512.GetElement(subtractAdd, 0), Is.EqualTo(2d));
    Assert.That(Vector512.GetElement(subtractAdd, 1), Is.EqualTo(REST));
  });

  #endregion

  [Test]
  [Category("HappyPath")]
  public void TensorPrimitives_OfHalf_RoundsOnce() {
    var step = (Half)(1f + 1f / (1 << 10));
    var destination = new Half[1];
    TensorPrimitives.FusedMultiplyAdd<Half>(new[] { step }, new[] { step }, new[] { (Half)(-(1f + 1f / (1 << 9))) }, destination);
    Assert.That((float)destination[0], Is.EqualTo(1f / (1 << 20)));
  }

}
