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
public class Int96Tests {

  [Test]
  public void Int96_UnsignedRightShift_Works() {
    Int96 a = 16;
    Assert.That(a >>> 2, Is.EqualTo((Int96)4));
  }

  [Test]
  public void Int96_UnsignedRightShift_Negative_ZeroFills() {
    Int96 a = Int96.MinValue;
    var result = a >>> 1;
    Assert.That(Int96.IsNegative(result), Is.False);
    Assert.That(Int96.IsPositive(result), Is.True);
  }

  [Test]
  public void Int96_UnsignedRightShift_DiffersFromRightShift_ForNegative() {
    Int96 a = -1;
    Assert.That(a >> 1, Is.EqualTo((Int96)(-1)));
    Assert.That(a >>> 1, Is.Not.EqualTo(a >> 1));
    Assert.That(Int96.IsPositive(a >>> 1), Is.True);
  }

  [Test]
  public void Int96_RotateLeft_Works() {
    Int96 a = 1;
    var result = Int96.RotateLeft(a, 4);
    Assert.That(result, Is.EqualTo((Int96)16));
  }

  [Test]
  public void Int96_RotateRight_Works() {
    Int96 a = 16;
    var result = Int96.RotateRight(a, 4);
    Assert.That(result, Is.EqualTo((Int96)1));
  }

  [Test]
  public void Int96_RotateLeft_AndRight_AreInverse() {
    Int96 a = 0x123456789ABC;
    var rotated = Int96.RotateLeft(a, 24);
    var restored = Int96.RotateRight(rotated, 24);
    Assert.That(restored, Is.EqualTo(a));
  }

  [Test]
  public void Int96_RotateRight_AndLeft_AreInverse() {
    Int96 a = 0x123456789ABC;
    var rotated = Int96.RotateRight(a, 32);
    var restored = Int96.RotateLeft(rotated, 32);
    Assert.That(restored, Is.EqualTo(a));
  }

  [Test]
  public void Int96_Multiplication_CarriesBetweenTheMiddleProducts() {
    Int96[] values = [0, 1, -1, 2, -2, long.MaxValue, long.MinValue, ulong.MaxValue, new Int96(0x01234567, 0xFEDCBA9876543210), Int96.MaxValue, Int96.MinValue];

    foreach (var a in values)
    foreach (var b in values)
      Assert.That(a * b, Is.EqualTo(ByShifting(a, b)), $"{a} * {b}");

    static Int96 ByShifting(Int96 a, Int96 b) {
      Int96 sum = 0;
      for (var bit = 0; bit < 96; ++bit)
        if (((b >> bit) & 1) != 0)
          sum += a << bit;

      return sum;
    }
  }

  [Test]
  public void Int96_Shifts_AgreeWithSingleSteps() {
    Int96[] values = [1, 5, ulong.MaxValue, new Int96(0x81234567, 0xFEDCBA9876543210), Int96.MaxValue, Int96.MinValue];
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
  public void Int96_Rotations_AgreeWithSingleSteps() {
    var value = new Int96(0x81234567, 0xFEDCBA9876543210);
    var (left, right) = (value, value);
    for (var amount = 0; amount <= 96; ++amount) {
      Assert.That(Int96.RotateLeft(value, amount), Is.EqualTo(left), $"left by {amount}");
      Assert.That(Int96.RotateRight(value, amount), Is.EqualTo(right), $"right by {amount}");
      left = Int96.RotateLeft(left, 1);
      right = Int96.RotateRight(right, 1);
    }

    Assert.That(left, Is.EqualTo(Int96.RotateLeft(value, 1)), "a full turn");
  }

}
