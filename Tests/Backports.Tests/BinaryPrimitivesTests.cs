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
using System.Buffers.Binary;
using NUnit.Framework;

namespace Backports.Tests;

[TestFixture]
[Category("Unit")]
[Category("Backports")]
public class BinaryPrimitivesTests {

  [Test]
  [Category("HappyPath")]
  public void ReadInt32_BothEndiannesses_ReadTheSameBytesMirrored() {
    var bytes = new byte[] { 0x01, 0x02, 0x03, 0x04 };
    Assert.That(BinaryPrimitives.ReadInt32BigEndian(bytes), Is.EqualTo(0x01020304));
    Assert.That(BinaryPrimitives.ReadInt32LittleEndian(bytes), Is.EqualTo(0x04030201));
  }

  [Test]
  [Category("HappyPath")]
  public void WriteUInt64_ThenRead_RoundTrips() {
    var buffer = new byte[8];
    BinaryPrimitives.WriteUInt64BigEndian(buffer, 0x0102030405060708UL);
    Assert.That(buffer, Is.EqualTo(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 }));
    Assert.That(BinaryPrimitives.ReadUInt64BigEndian(buffer), Is.EqualTo(0x0102030405060708UL));
    BinaryPrimitives.WriteUInt64LittleEndian(buffer, 0x0102030405060708UL);
    Assert.That(buffer, Is.EqualTo(new byte[] { 8, 7, 6, 5, 4, 3, 2, 1 }));
  }

  [Test]
  [Category("EdgeCase")]
  public void ReadInt16_NegativeValue_KeepsTheSign() {
    var bytes = new byte[] { 0xFF, 0xFE };
    Assert.That(BinaryPrimitives.ReadInt16BigEndian(bytes), Is.EqualTo((short)-2));
  }

  [Test]
  [Category("Exception")]
  public void TryWriteInt32_TooShort_ReturnsFalse() {
    var buffer = new byte[3];
    Assert.That(BinaryPrimitives.TryWriteInt32LittleEndian(buffer, 1), Is.False);
    Assert.That(BinaryPrimitives.TryReadInt32LittleEndian(buffer, out _), Is.False);
  }

  [Test]
  [Category("HappyPath")]
  public void ReverseEndianness_SwapsBytes() {
    Assert.That(BinaryPrimitives.ReverseEndianness((ushort)0x1234), Is.EqualTo((ushort)0x3412));
    Assert.That(BinaryPrimitives.ReverseEndianness(0x12345678u), Is.EqualTo(0x78563412u));
  }

}
