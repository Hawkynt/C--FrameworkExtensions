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
// <https://github.com/Hawkynt/C--FrameworkExtensions/blob/main/LICENSE>.

#endregion
using System;
using System.IO.Enumeration;
using NUnit.Framework;

namespace Backports.Tests;

[TestFixture]
[Category("Unit")]
[Category("Backports")]
[Category("FileSystemName")]
public class FileSystemNameTests {

  [Test]
  [Category("HappyPath")]
  [TestCase("*", "a.txt", true)]
  [TestCase("*.txt", "a.txt", true)]
  [TestCase("*.txt", "a.txt2", false)]
  [TestCase("*.txt", "txt", false)]
  [TestCase("a*", "a", true)]
  [TestCase("?", "a", true)]
  [TestCase("?", "ab", false)]
  [TestCase("a?", "a", false)]
  [TestCase("*.*", "noDot", false)]
  [TestCase("*b*c", "abcbc", true)]
  [TestCase("*b*c", "abcb", false)]
  [TestCase("a**b", "ab", true)]
  [TestCase("a<b", "a<b", true)]
  [TestCase("a<b", "axb", false)]
  public void MatchesSimpleExpression_ReturnsWhetherTheNameMatches(string expression, string name, bool expected)
    => Assert.That(FileSystemName.MatchesSimpleExpression(expression.AsSpan(), name.AsSpan()), Is.EqualTo(expected))
    ;

  [Test]
  [Category("EdgeCase")]
  [TestCase("", "a")]
  [TestCase("*", "")]
  [TestCase("", "")]
  public void Matches_EmptyExpressionOrName_ReturnsFalse(string expression, string name) {
    Assert.That(FileSystemName.MatchesSimpleExpression(expression.AsSpan(), name.AsSpan()), Is.False);
    Assert.That(FileSystemName.MatchesWin32Expression(expression.AsSpan(), name.AsSpan()), Is.False);
  }

  [Test]
  [Category("EdgeCase")]
  [TestCase("\\*", "*", true)]
  [TestCase("\\*", "a", false)]
  [TestCase("a\\?c", "a?c", true)]
  [TestCase("a\\?c", "abc", true)] // .NET, too, lets an escaped question mark match anything
  [TestCase("\\\\", "\\", true)]
  public void Matches_Backslash_EscapesTheNextCharacter(string expression, string name, bool expected) {
    Assert.That(FileSystemName.MatchesSimpleExpression(expression.AsSpan(), name.AsSpan()), Is.EqualTo(expected));
    Assert.That(FileSystemName.MatchesWin32Expression(expression.AsSpan(), name.AsSpan()), Is.EqualTo(expected));
  }

  [Test]
  [Category("HappyPath")]
  [TestCase("*.TXT", "a.txt")]
  [TestCase("A?c", "aBC")]
  public void Matches_IgnoreCase_DecidesAboutCasing(string expression, string name) {
    Assert.That(FileSystemName.MatchesSimpleExpression(expression.AsSpan(), name.AsSpan()), Is.True);
    Assert.That(FileSystemName.MatchesSimpleExpression(expression.AsSpan(), name.AsSpan(), false), Is.False);
    Assert.That(FileSystemName.MatchesWin32Expression(expression.AsSpan(), name.AsSpan()), Is.True);
    Assert.That(FileSystemName.MatchesWin32Expression(expression.AsSpan(), name.AsSpan(), false), Is.False);
  }

  [Test]
  [Category("HappyPath")]
  [TestCase("a<", "a.b.c", false)] // DOS_STAR stops at the last period
  [TestCase("a<", "a.b", false)]
  [TestCase("a<", "ab", true)]
  [TestCase("<.c", "a.b.c", true)]
  [TestCase("<", "a.b", false)]
  [TestCase("a>>", "a", true)] // DOS_QM may match nothing at the end
  [TestCase("a>>", "abcd", false)]
  [TestCase("a\"", "a", true)] // DOS_DOT may match nothing at the end
  [TestCase("a\"b", "a.b", true)]
  [TestCase("a\"b", "ab", false)]
  public void MatchesWin32Expression_KnowsTheDosWildcards(string expression, string name, bool expected)
    => Assert.That(FileSystemName.MatchesWin32Expression(expression.AsSpan(), name.AsSpan()), Is.EqualTo(expected))
    ;

  [Test]
  [Category("EdgeCase")]
  public void Matches_MoreWildcardsThanTheFirstBufferHolds_StillMatches() {
    const string EXPRESSION = "*a*a*a*a*a*a*a*a*a*a*a*a*b";
    var name = new string('a', 200);
    Assert.That(FileSystemName.MatchesSimpleExpression(EXPRESSION.AsSpan(), (name + "b").AsSpan()), Is.True);
    Assert.That(FileSystemName.MatchesSimpleExpression(EXPRESSION.AsSpan(), name.AsSpan()), Is.False);
  }

  [Test]
  [Category("HappyPath")]
  [TestCase(null, "*")]
  [TestCase("", "*")]
  [TestCase("*", "*")]
  [TestCase("*.*", "*")]
  [TestCase("a.txt", "a.txt")]
  [TestCase("*.txt", "*.txt")]
  [TestCase("a?.t?t", "a>.t>t")]
  [TestCase("a.*", "a\"*")]
  [TestCase("a.?", "a\">")]
  [TestCase("a*.", "a<")]
  [TestCase("*.", "<")]
  [TestCase("a.", "a.")]
  public void TranslateWin32Expression_ReturnsTheDosWildcards(string expression, string expected)
    => Assert.That(FileSystemName.TranslateWin32Expression(expression), Is.EqualTo(expected))
    ;

}
