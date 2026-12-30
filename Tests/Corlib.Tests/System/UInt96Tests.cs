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

namespace Corlib.Tests.System;

[TestFixture]
public class UInt96Tests {

  [Test]
  public void UInt96_UnsignedRightShift_Works() {
    UInt96 a = 16;
    Assert.That(a >>> 2, Is.EqualTo((UInt96)4));
  }

  [Test]
  public void UInt96_UnsignedRightShift_SameAsRightShift_ForUnsignedType() {
    var a = UInt96.MaxValue;
    Assert.That(a >>> 4, Is.EqualTo(a >> 4));
  }

  [Test]
  public void UInt96_UnsignedRightShift_ByZero_ReturnsOriginal() {
    UInt96 a = 0x123456;
    Assert.That(a >>> 0, Is.EqualTo(a));
  }

  [Test]
  public void UInt96_UnsignedRightShift_LargeShift_Works() {
    UInt96 a = UInt96.MaxValue;
    var result = a >>> 48;
    Assert.That(result, Is.Not.EqualTo(UInt96.Zero));
  }

  [Test]
  public void UInt96_RotateLeft_Works() {
    UInt96 a = 1;
    var result = UInt96.RotateLeft(a, 4);
    Assert.That(result, Is.EqualTo((UInt96)16));
  }

  [Test]
  public void UInt96_RotateRight_Works() {
    UInt96 a = 16;
    var result = UInt96.RotateRight(a, 4);
    Assert.That(result, Is.EqualTo((UInt96)1));
  }

  [Test]
  public void UInt96_RotateLeft_AndRight_AreInverse() {
    UInt96 a = 0x123456789ABC;
    var rotated = UInt96.RotateLeft(a, 24);
    var restored = UInt96.RotateRight(rotated, 24);
    Assert.That(restored, Is.EqualTo(a));
  }

  [Test]
  public void UInt96_RotateRight_AndLeft_AreInverse() {
    UInt96 a = 0x123456789ABC;
    var rotated = UInt96.RotateRight(a, 32);
    var restored = UInt96.RotateLeft(rotated, 32);
    Assert.That(restored, Is.EqualTo(a));
  }

  [Test]
  public void UInt96_RotateLeftExtension_Works() {
    UInt96 a = 1;
    var result = a.RotateLeft(4);
    Assert.That(result, Is.EqualTo((UInt96)16));
  }

  [Test]
  public void UInt96_RotateRightExtension_Works() {
    UInt96 a = 16;
    var result = a.RotateRight(4);
    Assert.That(result, Is.EqualTo((UInt96)1));
  }

  [Test]
  public void UInt96_Multiplication_CarriesBetweenTheMiddleProducts() {
    UInt96[] values = [0, 1, 2, uint.MaxValue, ulong.MaxValue, new UInt96(0x01234567, 0xFEDCBA9876543210), UInt96.MaxValue];

    foreach (var a in values)
    foreach (var b in values)
      Assert.That(a * b, Is.EqualTo(ByShifting(a, b)), $"{a} * {b}");

    static UInt96 ByShifting(UInt96 a, UInt96 b) {
      UInt96 sum = 0;
      for (var bit = 0; bit < 96; ++bit)
        if (((b >> bit) & 1) != 0)
          sum += a << bit;

      return sum;
    }
  }

  [Test]
  public void UInt96_Shifts_AgreeWithSingleSteps() {
    UInt96[] values = [1, 5, ulong.MaxValue, new UInt96(0x81234567, 0xFEDCBA9876543210), UInt96.MaxValue, UInt96.MinValue];
    foreach (var value in values) {
      var (left, right, unsigned) = (value, value, value);
      for (var amount = 0; amount < 96; ++amount) {
        Assert.That(value << amount, Is.EqualTo(left), $"{value} << {amount}");
        Assert.That(value >> amount, Is.EqualTo(right), $"{value} >> {amount}");
        Assert.That(value >>> amount, Is.EqualTo(unsigned), $"{value} >>> {amount}");
        left += left;
        right >>= 1;
        unsigned >>>= 1;
      }

      Assert.That(value << 96, Is.EqualTo(value));
      Assert.That(value >> -1, Is.EqualTo(value >> 95));
    }
  }

  [Test]
  public void UInt96_Rotations_AgreeWithSingleSteps() {
    var value = new UInt96(0x81234567, 0xFEDCBA9876543210);
    var (left, right) = (value, value);
    for (var amount = 0; amount <= 96; ++amount) {
      Assert.That(UInt96.RotateLeft(value, amount), Is.EqualTo(left), $"left by {amount}");
      Assert.That(UInt96.RotateRight(value, amount), Is.EqualTo(right), $"right by {amount}");
      left = UInt96.RotateLeft(left, 1);
      right = UInt96.RotateRight(right, 1);
    }

    Assert.That(left, Is.EqualTo(UInt96.RotateLeft(value, 1)), "a full turn");
  }

}
