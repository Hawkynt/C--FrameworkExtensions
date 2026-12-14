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

using System.Reflection;
using System.Runtime.InteropServices;
using NUnit.Framework;

namespace Backports.Tests;

[TestFixture]
[Category("Unit")]
[Category("Backports")]
[Category("ParameterInfo")]
public class ParameterInfoPolyfillTests {

  private static void Sample(int required, [Optional] int optional, int number = 5, string text = null, decimal money = 1.5m, object boxed = null) { }

  private static ParameterInfo _Parameter(string name) {
    foreach (var parameter in typeof(ParameterInfoPolyfillTests).GetMethod(nameof(Sample), BindingFlags.NonPublic | BindingFlags.Static)!.GetParameters())
      if (parameter.Name == name)
        return parameter;

    Assert.Fail($"No parameter {name}");
    return null;
  }

  [Test]
  public void HasDefaultValue_RequiredParameter_IsFalse() => Assert.That(_Parameter("required").HasDefaultValue, Is.False);

  [Test]
  public void HasDefaultValue_ConstantDefault_IsTrue() => Assert.That(_Parameter("number").HasDefaultValue, Is.True);

  [Test]
  public void HasDefaultValue_NullDefault_IsTrue() {
    Assert.That(_Parameter("text").HasDefaultValue, Is.True);
    Assert.That(_Parameter("boxed").HasDefaultValue, Is.True);
  }

  [Test]
  public void HasDefaultValue_OptionalWithoutDefault_IsFalse() => Assert.That(_Parameter("optional").HasDefaultValue, Is.False);

  [Test]
  public void HasDefaultValue_DecimalDefault_IsTrue() => Assert.That(_Parameter("money").HasDefaultValue, Is.True);
}
