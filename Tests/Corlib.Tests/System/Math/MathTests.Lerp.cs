using System.Collections.Generic;
using System.Diagnostics;
using NUnit.Framework;

namespace System.MathExtensionsTests;

/// <summary>
///   Tests for linear interpolation (Lerp) methods
/// </summary>
[TestFixture]
[Category("Unit")]
public partial class MathTests {
  #region Lerp Tests - Integer types with integer parameter

  [Test]
  [TestCase((byte)100, (byte)200, (byte)0, (byte)100)]     // t=0 should return start
  [TestCase((byte)100, (byte)200, (byte)255, (byte)200)]   // t=max should return end
  [TestCase((byte)100, (byte)200, (byte)128, (byte)150)]   // t=half should return middle
  [TestCase((byte)0, (byte)255, (byte)64, (byte)64)]       // Quarter point
  [TestCase((byte)255, (byte)0, (byte)128, (byte)127)]     // Reverse direction
  [Category("HappyPath")]
  [Description("Validates byte Lerp with byte parameter")]
  public void Lerp_Byte_WithByteParameter_ReturnsCorrectValue(byte start, byte end, byte t, byte expected) {
    var result = start.Lerp(end, t);
    Assert.That(result, Is.EqualTo(expected).Within(1), $"Lerp({start}, {end}, {t}) should be approximately {expected}");
  }

  [Test]
  [TestCase((ushort)1000, (ushort)9000, (ushort)0, (ushort)1000)]
  [TestCase((ushort)1000, (ushort)9000, (ushort)65535, (ushort)9000)]
  [TestCase((ushort)1000, (ushort)9000, (ushort)32768, (ushort)5000)]
  [Category("HappyPath")]
  [Description("Validates ushort Lerp with ushort parameter")]
  public void Lerp_UShort_WithUShortParameter_ReturnsCorrectValue(ushort start, ushort end, ushort t, ushort expected) {
    var result = start.Lerp(end, t);
    Assert.That(result, Is.EqualTo(expected).Within(10), $"Lerp({start}, {end}, {t}) should be approximately {expected}");
  }

  [Test]
  [TestCase(1000000U, 9000000U, 0U, 1000000U)]
  [TestCase(1000000U, 9000000U, 4294967295U, 9000000U)]
  [TestCase(1000000U, 9000000U, 2147483648U, 5000000U)]
  [Category("HappyPath")]
  [Description("Validates uint Lerp with uint parameter")]
  public void Lerp_UInt_WithUIntParameter_ReturnsCorrectValue(uint start, uint end, uint t, uint expected) {
    var result = start.Lerp(end, t);
    Assert.That(result, Is.EqualTo(expected).Within(1000), $"Lerp({start}, {end}, {t}) should be approximately {expected}");
  }

  [Test]
  [TestCase(100UL, 200UL, 0UL, 100UL)]
  [TestCase(100UL, 200UL, ulong.MaxValue, 200UL)]  
  [TestCase(100UL, 200UL, ulong.MaxValue/2, 150UL)]
  [Category("HappyPath")]
  [Description("Validates ulong Lerp with ulong parameter")]
  public void Lerp_ULong_WithULongParameter_ReturnsCorrectValue(ulong start, ulong end, ulong t, ulong expected) {
    var result = start.Lerp(end, t);
    Assert.That(result, Is.EqualTo(expected).Within(5UL), $"Lerp({start}, {end}, {t}) should be approximately {expected}");
  }

  #endregion

  #region Lerp Tests - With floating-point parameter

  [Test]
  [TestCase((byte)100, (byte)200, 0.0f, (byte)100)]
  [TestCase((byte)100, (byte)200, 1.0f, (byte)200)]
  [TestCase((byte)100, (byte)200, 0.5f, (byte)150)]
  [TestCase((byte)100, (byte)200, 0.25f, (byte)125)]
  [TestCase((byte)100, (byte)200, 0.75f, (byte)175)]
  [TestCase((byte)100, (byte)200, 1.5f, (byte)200)] // Clamped to 1.0
  [TestCase((byte)100, (byte)200, -0.5f, (byte)100)] // Clamped to 0.0
  [Category("HappyPath")]
  [Category("EdgeCase")]
  [Description("Validates byte Lerp with float parameter")]
  public void Lerp_Byte_WithFloatParameter_ReturnsCorrectValue(byte start, byte end, float t, byte expected) {
    var result = start.Lerp(end, t);
    Assert.That(result, Is.EqualTo(expected), $"Lerp({start}, {end}, {t}) should equal {expected}");
  }

  [Test]
  [TestCase((byte)100, (byte)200, 0.0, (byte)100)]
  [TestCase((byte)100, (byte)200, 1.0, (byte)200)]
  [TestCase((byte)100, (byte)200, 0.333, (byte)133)]
  [TestCase((byte)100, (byte)200, 0.666, (byte)166)]
  [Category("HappyPath")]
  [Description("Validates byte Lerp with double parameter")]
  public void Lerp_Byte_WithDoubleParameter_ReturnsCorrectValue(byte start, byte end, double t, byte expected) {
    var result = start.Lerp(end, t);
    Assert.That(result, Is.EqualTo(expected).Within(1), $"Lerp({start}, {end}, {t}) should be approximately {expected}");
  }

  #endregion

  #region LerpUnclamped Tests

  [Test]
  [TestCase((byte)100, (byte)200, 0.0f, (byte)100)]
  [TestCase((byte)100, (byte)200, 1.0f, (byte)200)]
  [TestCase((byte)100, (byte)200, 0.5f, (byte)150)]
  [TestCase((byte)100, (byte)200, 1.5f, (byte)250)] // Extrapolation beyond end
  [TestCase((byte)100, (byte)200, -0.5f, (byte)50)] // Extrapolation before start
  [TestCase((byte)100, (byte)200, 2.0f, (byte)44)]  // Overflows and wraps around due to casting
  [Category("HappyPath")]
  [Category("EdgeCase")]
  [Description("Validates byte LerpUnclamped allows extrapolation")]
  public void LerpUnclamped_Byte_WithFloatParameter_AllowsExtrapolation(byte start, byte end, float t, byte expected) {
    var result = start.LerpUnclamped(end, t);
    Assert.That(result, Is.EqualTo(expected).Within(1), $"LerpUnclamped({start}, {end}, {t}) should be approximately {expected}");
  }

  [Test]
  [TestCase((byte)100, (byte)200, 0.0, (byte)100)]
  [TestCase((byte)100, (byte)200, 1.25, (byte)225)]
  [TestCase((byte)100, (byte)200, -0.25, (byte)75)]
  [Category("HappyPath")]
  [Description("Validates byte LerpUnclamped with double parameter")]
  public void LerpUnclamped_Byte_WithDoubleParameter_AllowsExtrapolation(byte start, byte end, double t, byte expected) {
    var result = start.LerpUnclamped(end, t);
    Assert.That(result, Is.EqualTo(expected).Within(1), $"LerpUnclamped({start}, {end}, {t}) should be approximately {expected}");
  }

  #endregion

  #region Lerp Tests - wide ranges, descending ranges and results outside the type

  [Test]
  [TestCase(200U, 100U, 0.5, 150U)]                         // descending
  [TestCase(200U, 100U, 1.0, 100U)]
  [TestCase(uint.MaxValue, 0U, 0.5, 2147483647U)]
  [TestCase(0U, uint.MaxValue, 1.0, uint.MaxValue)]
  [TestCase(uint.MaxValue, uint.MaxValue, 0.0, uint.MaxValue)]
  [Category("EdgeCase")]
  [Description("Validates uint Lerp for descending and wide ranges")]
  public void Lerp_UInt_DescendingAndWide_ReturnsCorrectValue(uint start, uint end, double t, uint expected) {
    Assert.That(start.Lerp(end, t), Is.EqualTo(expected));
    Assert.That(start.Lerp(end, (float)t), Is.EqualTo(expected));
    Assert.That(start.LerpUnclamped(end, t), Is.EqualTo(expected));
    Assert.That(start.LerpUnclamped(end, (float)t), Is.EqualTo(expected));
  }

  [Test]
  [TestCase(int.MinValue, int.MaxValue, 0.0, int.MinValue)] // the distance does not fit into an int
  [TestCase(int.MinValue, int.MaxValue, 0.5, 0)]
  [TestCase(int.MinValue, int.MaxValue, 1.0, int.MaxValue)]
  [TestCase(int.MaxValue, int.MinValue, 1.0, int.MinValue)]
  [TestCase(16777217, 33554435, 0.0, 16777217)]             // no float has these values
  [TestCase(16777217, 33554435, 1.0, 33554435)]
  [TestCase(-16777215, 16777216, 1.0, 16777216)]            // the distance is no float
  [TestCase(-8388607, 8388608, 1.0, 8388608)]
  [TestCase(1000, 1100, 0.5, 1050)]
  [Category("EdgeCase")]
  [Description("Validates int Lerp for ranges wider than int and values no float has")]
  public void Lerp_Int_Wide_ReturnsCorrectValue(int start, int end, double t, int expected) {
    Assert.That(start.Lerp(end, t), Is.EqualTo(expected));
    Assert.That(start.Lerp(end, (float)t), Is.EqualTo(expected));
    Assert.That(start.LerpUnclamped(end, t), Is.EqualTo(expected));
    Assert.That(start.LerpUnclamped(end, (float)t), Is.EqualTo(expected));
  }

  [Test]
  [TestCase(0UL, ulong.MaxValue, 1.0, ulong.MaxValue)]
  [TestCase(ulong.MaxValue, 0UL, 1.0, 0UL)]
  [TestCase(0UL, ulong.MaxValue, 0.75, 13835058055282163712UL)]
  [TestCase(5UL, 9007199254740998UL, 1.0, 9007199254740998UL)] // the distance is no double
  [TestCase(200UL, 100UL, 0.5, 150UL)]
  [Category("EdgeCase")]
  [Description("Validates ulong Lerp for wide ranges")]
  public void Lerp_ULong_Wide_ReturnsCorrectValue(ulong start, ulong end, double t, ulong expected) {
    Assert.That(start.Lerp(end, t), Is.EqualTo(expected));
    Assert.That(start.Lerp(end, (float)t), Is.EqualTo(expected));
    Assert.That(start.LerpUnclamped(end, t), Is.EqualTo(expected));
    Assert.That(start.LerpUnclamped(end, (float)t), Is.EqualTo(expected));
  }

  [Test]
  [TestCase(long.MinValue, long.MaxValue, 1.0, long.MaxValue)]
  [TestCase(long.MaxValue, long.MinValue, 1.0, long.MinValue)]
  [TestCase(long.MinValue, long.MaxValue, 0.5, 0L)]
  [TestCase(long.MinValue, long.MaxValue, 0.75, 4611686018427387904L)]
  [TestCase(-5L, 9007199254740988L, 1.0, 9007199254740988L)] // the distance is no double
  [Category("EdgeCase")]
  [Description("Validates long Lerp for ranges wider than long")]
  public void Lerp_Long_Wide_ReturnsCorrectValue(long start, long end, double t, long expected) {
    Assert.That(start.Lerp(end, t), Is.EqualTo(expected));
    Assert.That(start.Lerp(end, (float)t), Is.EqualTo(expected));
    Assert.That(start.LerpUnclamped(end, t), Is.EqualTo(expected));
    Assert.That(start.LerpUnclamped(end, (float)t), Is.EqualTo(expected));
  }

  [Test]
  [TestCase(1000000000L, 2000000000L, -0.5, 500000000L)]
  [TestCase(2000000000L, 1000000000L, -0.5, 2500000000L)]
  [TestCase(2000000000L, 1000000000L, 1.5, 500000000L)]
  [Category("EdgeCase")]
  [Description("Validates extrapolation before the start")]
  public void LerpUnclamped_LongAndULong_NegativeParameter_ExtrapolatesBeforeStart(long start, long end, double t, long expected) {
    Assert.That(start.LerpUnclamped(end, t), Is.EqualTo(expected));
    Assert.That(start.LerpUnclamped(end, (float)t), Is.EqualTo(expected));
    Assert.That(((ulong)start).LerpUnclamped((ulong)end, t), Is.EqualTo((ulong)expected));
    Assert.That(((ulong)start).LerpUnclamped((ulong)end, (float)t), Is.EqualTo((ulong)expected));
  }

  [Test]
  [Category("EdgeCase")]
  [Description("Validates that a result outside the type wraps around on every framework")]
  public void LerpUnclamped_ResultOutsideType_WrapsAround() {
    Assert.That(((byte)100).LerpUnclamped((byte)200, 2f), Is.EqualTo(44));
    Assert.That(((byte)100).LerpUnclamped((byte)200, 2d), Is.EqualTo(44));
    Assert.That(((byte)100).LerpUnclamped((byte)200, -2f), Is.EqualTo(156));
    Assert.That(((byte)100).LerpUnclamped((byte)200, -2d), Is.EqualTo(156));
    Assert.That(((sbyte)0).LerpUnclamped((sbyte)100, 2f), Is.EqualTo(-56));
    Assert.That(((sbyte)0).LerpUnclamped((sbyte)100, 2d), Is.EqualTo(-56));
    Assert.That(((ushort)0).LerpUnclamped((ushort)40000, 2f), Is.EqualTo(14464));
    Assert.That(((ushort)0).LerpUnclamped((ushort)40000, 2d), Is.EqualTo(14464));
    Assert.That(((short)0).LerpUnclamped((short)20000, 2f), Is.EqualTo(-25536));
    Assert.That(((short)0).LerpUnclamped((short)20000, 2d), Is.EqualTo(-25536));
    Assert.That(0U.LerpUnclamped(3000000000U, 2f), Is.EqualTo(1705032704U));
    Assert.That(0U.LerpUnclamped(3000000000U, 2d), Is.EqualTo(1705032704U));
    Assert.That(0.LerpUnclamped(2000000000, 2f), Is.EqualTo(-294967296));
    Assert.That(0.LerpUnclamped(2000000000, 2d), Is.EqualTo(-294967296));
  }

  #endregion

  #region Edge Cases

  [Test]
  [Category("EdgeCase")]
  [Description("Validates Lerp with identical start and end values")]
  public void Lerp_IdenticalValues_ReturnsSameValue() {
    const byte value = 123;
    Assert.That(value.Lerp(value, 0.0f), Is.EqualTo(value));
    Assert.That(value.Lerp(value, 0.5f), Is.EqualTo(value));
    Assert.That(value.Lerp(value, 1.0f), Is.EqualTo(value));
  }

  [Test]
  [Category("EdgeCase")]
  [Description("Validates Lerp with extreme values")]
  public void Lerp_ExtremeValues_HandlesCorrectly() {
    Assert.That(byte.MinValue.Lerp(byte.MaxValue, 0.5f), Is.EqualTo(127).Within(1));
    Assert.That(byte.MaxValue.Lerp(byte.MinValue, 0.5f), Is.EqualTo(127).Within(1));
    
    Assert.That(ushort.MinValue.Lerp(ushort.MaxValue, 0.5f), Is.EqualTo(32767).Within(10));
    Assert.That(uint.MinValue.Lerp(uint.MaxValue, 0.5f), Is.EqualTo(2147483647U).Within(1000));
  }

  #endregion

  #region Performance Tests

  [Test]
  [Category("Performance")]
  [Description("Validates Lerp performance with many operations")]
  public void Lerp_ManyOperations_CompletesQuickly() {
    const int iterations = 1_000_000;
    var sw = Stopwatch.StartNew();

    for (var i = 0; i < iterations; i++) {
      var result = ((byte)100).Lerp((byte)200, 0.5f);
      _ = result; // Prevent optimization
    }

    sw.Stop();
    Assert.That(sw.ElapsedMilliseconds, Is.LessThan(100), $"1M Lerp operations took {sw.ElapsedMilliseconds}ms");
  }

  [Test]
  [Category("Performance")]
  [Description("Validates LerpUnclamped performance with many operations")]
  public void LerpUnclamped_ManyOperations_CompletesQuickly() {
    const int iterations = 1_000_000;
    var sw = Stopwatch.StartNew();

    for (var i = 0; i < iterations; i++) {
      var result = ((byte)100).LerpUnclamped((byte)200, 0.5f);
      _ = result; // Prevent optimization
    }

    sw.Stop();
    Assert.That(sw.ElapsedMilliseconds, Is.LessThan(100), $"1M LerpUnclamped operations took {sw.ElapsedMilliseconds}ms");
  }

  #endregion
}