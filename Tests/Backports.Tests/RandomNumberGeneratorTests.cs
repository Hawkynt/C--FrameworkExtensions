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
using System.Security.Cryptography;
using NUnit.Framework;

namespace Backports.Tests;

[TestFixture]
[Category("Unit")]
[Category("Backports")]
public class RandomNumberGeneratorTests {

  [TestCase(0)]
  [TestCase(1)]
  [TestCase(64)]
  [Category("HappyPath")]
  public void GetBytes_Count_ReturnsThatMany(int count)
    => Assert.That(RandomNumberGenerator.GetBytes(count), Has.Length.EqualTo(count));

  [Test]
  [Category("HappyPath")]
  public void GetBytes_TwoCalls_Differ()
    => Assert.That(RandomNumberGenerator.GetBytes(32), Is.Not.EqualTo(RandomNumberGenerator.GetBytes(32)));

  [Test]
  [Category("Exception")]
  public void GetBytes_Negative_Throws()
    => Assert.Throws<ArgumentOutOfRangeException>(() => RandomNumberGenerator.GetBytes(-1));

}
