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
public class EnumTests {

  private enum TestEnum { One = 1, Two = 2, Three = 3 }

  #region GetValues

  [Test]
  [Category("HappyPath")]
  public void GetValues_ReturnsAllValues() {
    var values = Enum.GetValues<TestEnum>();
    Assert.That(values, Is.EquivalentTo(new[] { TestEnum.One, TestEnum.Two, TestEnum.Three }));
  }

  #endregion

  #region GetNames

  [Test]
  [Category("HappyPath")]
  public void GetNames_ReturnsAllNames() {
    var names = Enum.GetNames<TestEnum>();
    Assert.That(names, Is.EquivalentTo(new[] { "One", "Two", "Three" }));
  }

  #endregion

  #region GetName

  [Test]
  [Category("HappyPath")]
  public void GetName_ReturnsCorrectName() {
    Assert.That(Enum.GetName(TestEnum.Two), Is.EqualTo("Two"));
  }

  #endregion

  #region IsDefined

  [Test]
  [Category("HappyPath")]
  public void IsDefined_DefinedValue_ReturnsTrue() {
    Assert.That(Enum.IsDefined(TestEnum.One), Is.True);
  }

  #endregion

  #region Enum.TryParse<T>

  private enum Level : byte { None = 0, Low = 1, High = 2, low = 4 }

  [Test]
  [Category("HappyPath")]
  [TestCase("High", false, 2)]
  [TestCase(" Low , High ", false, 3)]
  [TestCase("high", true, 2)]
  [TestCase("LOW", true, 1)]
  [TestCase("low", false, 4)]
  [TestCase("255", false, 255)]
  [TestCase("+2", false, 2)]
  public void TryParse_KnownNameOrNumber_ReturnsValue(string text, bool ignoreCase, int expected) {
    Assert.That(Enum.TryParse<Level>(text, ignoreCase, out var value), Is.True);
    Assert.That((int)value, Is.EqualTo(expected));
  }

  [Test]
  [Category("EdgeCase")]
  [TestCase(null)]
  [TestCase("")]
  [TestCase("  ")]
  [TestCase("high")]
  [TestCase("Low,")]
  [TestCase("1,2")]
  [TestCase("256")]
  [TestCase("-1")]
  public void TryParse_Unknown_ReturnsFalseAndDefault(string text) {
    Assert.That(Enum.TryParse<Level>(text, out var value), Is.False);
    Assert.That(value, Is.EqualTo(Level.None));
  }

  #endregion

}
