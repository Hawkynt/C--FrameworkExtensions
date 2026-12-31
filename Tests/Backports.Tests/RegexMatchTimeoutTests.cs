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
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using NUnit.Framework;

namespace Backports.Tests;

[TestFixture]
[Category("Unit")]
[Category("Backports")]
[Category("Regex")]
public class RegexMatchTimeoutTests {

  // Every further letter doubles the work of finding out that this does not match.
  private const string _ENDLESS_PATTERN = @"^(\w+\s?)*$";
  private const string _ENDLESS_INPUT = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa!";

  // Three quick matches, then an endless search for the fourth.
  private const string _LATE_PATTERN = @"\d |(?<=3 )(\w+\s?)*$";
  private const string _LATE_INPUT = "1 2 3 " + _ENDLESS_INPUT;

  private static readonly TimeSpan _SHORT = TimeSpan.FromMilliseconds(100);
  private static readonly TimeSpan _AMPLE = TimeSpan.FromMinutes(1);

  private static string _Describe(Match match) {
    StringBuilder result = new();
    for (; match.Success; match = match.NextMatch()) {
      for (var i = 0; i < match.Groups.Count; ++i) {
        result.Append(i).Append(':');
        foreach (Capture capture in match.Groups[i].Captures)
          result.Append(capture.Index).Append('+').Append(capture.Length).Append(' ');
      }

      result.Append(match.Result("<$0|$`|$'>")).Append(';');
    }

    return result.ToString();
  }

  #region Time-out

  [Test]
  [Category("Exception")]
  [TestCase(RegexOptions.None)]
  [TestCase(RegexOptions.Compiled)]
  public void StaticMethods_EndlessSearch_TimeOut(RegexOptions options) {
    Assert.Throws<RegexMatchTimeoutException>(() => Regex.IsMatch(_ENDLESS_INPUT, _ENDLESS_PATTERN, options, _SHORT));
    Assert.Throws<RegexMatchTimeoutException>(() => Regex.Match(_ENDLESS_INPUT, _ENDLESS_PATTERN, options, _SHORT));
    Assert.Throws<RegexMatchTimeoutException>(() => Regex.Replace(_ENDLESS_INPUT, _ENDLESS_PATTERN, "x", options, _SHORT));
    Assert.Throws<RegexMatchTimeoutException>(() => Regex.Replace(_ENDLESS_INPUT, _ENDLESS_PATTERN, _ => "x", options, _SHORT));
    Assert.Throws<RegexMatchTimeoutException>(() => Regex.Split(_ENDLESS_INPUT, _ENDLESS_PATTERN, options, _SHORT));
  }

  [Test]
  [Category("Exception")]
  public void Count_EndlessSearch_TimesOut()
    => Assert.Throws<RegexMatchTimeoutException>(() => Regex.Count(_ENDLESS_INPUT.AsSpan(), _ENDLESS_PATTERN, RegexOptions.None, _SHORT));

  [Test]
  [Category("Exception")]
  public void IsMatch_TimedOut_ExceptionTellsWhatWasSearched() {
    var exception = Assert.Throws<RegexMatchTimeoutException>(() => Regex.IsMatch(_ENDLESS_INPUT, _ENDLESS_PATTERN, RegexOptions.None, _SHORT));

    Assert.That(exception.Input, Is.EqualTo(_ENDLESS_INPUT));
    Assert.That(exception.Pattern, Is.EqualTo(_ENDLESS_PATTERN));
    Assert.That(exception.MatchTimeout, Is.EqualTo(_SHORT));
    Assert.That(exception, Is.InstanceOf<TimeoutException>());
  }

  [Test]
  [Category("EdgeCase")]
  public void Matches_LaterMatchTimesOut_GivesTheEarlierOnesFirst() {
    var matches = Regex.Matches(_LATE_INPUT, _LATE_PATTERN, RegexOptions.None, _SHORT);

    List<string> found = [];
    Assert.Throws<RegexMatchTimeoutException>(() => {
      foreach (Match match in matches)
        found.Add(match.Value);
    });
    Assert.That(found, Is.EqualTo(new[] { "1 ", "2 ", "3 " }));
  }

  [Test]
  [Category("EdgeCase")]
  public void NextMatch_LaterMatchTimesOut_KeepsTheTimeout() {
    var third = Regex.Match(_LATE_INPUT, _LATE_PATTERN, RegexOptions.None, _SHORT).NextMatch().NextMatch();

    Assert.That(third.Value, Is.EqualTo("3 "));
    Assert.Throws<RegexMatchTimeoutException>(() => third.NextMatch());
  }

  [Test]
  [Category("EdgeCase")]
  public void IsMatch_AfterATimeout_TheSameExpressionStillWorks() {
    Assert.Throws<RegexMatchTimeoutException>(() => Regex.IsMatch(_ENDLESS_INPUT, _ENDLESS_PATTERN, RegexOptions.None, _SHORT));

    Assert.That(Regex.IsMatch("a b c", _ENDLESS_PATTERN, RegexOptions.None, _SHORT), Is.True);
    Assert.That(Regex.IsMatch("a b !", _ENDLESS_PATTERN, RegexOptions.None, _SHORT), Is.False);
  }

  #endregion

  #region Same result as without a time-out

  [Test]
  [Category("HappyPath")]
  [TestCase(@"\w+", "one two  three", RegexOptions.None)]
  [TestCase(@"\w+", "one two  three", RegexOptions.RightToLeft)]
  [TestCase(@"\w+", "one two  three", RegexOptions.Compiled)]
  [TestCase("nothing", "one two  three", RegexOptions.None)]
  [TestCase("", "abc", RegexOptions.None)]
  [TestCase("", "abc", RegexOptions.RightToLeft)]
  [TestCase("", "", RegexOptions.None)]
  [TestCase("a*", "baac", RegexOptions.None)]
  [TestCase("a*", "baac", RegexOptions.RightToLeft)]
  [TestCase(@"\Ga?", "aab", RegexOptions.None)]
  [TestCase(@"\G\w", "ab cd", RegexOptions.None)]
  [TestCase("^.", "ab\ncd", RegexOptions.Multiline)]
  [TestCase("(?<=b)c|(?<!b)c", "bcac", RegexOptions.None)]
  [TestCase("((a)|(b))+", "abba ab", RegexOptions.None)]
  [TestCase("(?<7>a)(?<name>b)?", "abaab", RegexOptions.None)]
  [TestCase(@"(?<open>\()+[^()]*(?<inner-open>\))+", "((a)) (b)", RegexOptions.None)]
  [TestCase(@"(A)\1", "aA AA", RegexOptions.IgnoreCase)]
  public void StaticMethods_WithinTheTimeout_SameAsWithout(string pattern, string input, RegexOptions options) {
    Assert.That(Regex.IsMatch(input, pattern, options, _AMPLE), Is.EqualTo(Regex.IsMatch(input, pattern, options)));
    Assert.That(_Describe(Regex.Match(input, pattern, options, _AMPLE)), Is.EqualTo(_Describe(Regex.Match(input, pattern, options))));
    Assert.That(Regex.Matches(input, pattern, options, _AMPLE).Count, Is.EqualTo(Regex.Matches(input, pattern, options).Count));
    Assert.That(Regex.Count(input.AsSpan(), pattern, options, _AMPLE), Is.EqualTo(Regex.Matches(input, pattern, options).Count));
    Assert.That(Regex.Replace(input, pattern, "<$0>", options, _AMPLE), Is.EqualTo(Regex.Replace(input, pattern, "<$0>", options)));
    Assert.That(Regex.Replace(input, pattern, m => "" + m.Index, options, _AMPLE), Is.EqualTo(Regex.Replace(input, pattern, m => "" + m.Index, options)));
    Assert.That(Regex.Split(input, pattern, options, _AMPLE), Is.EqualTo(Regex.Split(input, pattern, options)));
  }

  [Test]
  [Category("HappyPath")]
  public void Match_NamedAndNumberedGroups_AreFoundByNameAndNumber() {
    var match = Regex.Match("key=value", @"(?<name>\w+)(?<9>=)(?<value>\w+)", RegexOptions.None, _AMPLE);

    Assert.That(match.Groups["name"].Value, Is.EqualTo("key"));
    Assert.That(match.Groups[9].Value, Is.EqualTo("="));
    Assert.That(match.Groups["value"].Value, Is.EqualTo("value"));
    Assert.That(match.Groups["missing"].Success, Is.False);
  }

  [Test]
  [Category("LargeData")]
  public void Matches_ManyMatches_AllInOrder() {
    const int COUNT = 5000;
    StringBuilder input = new();
    for (var i = 0; i < COUNT; ++i)
      input.Append(i).Append(' ');

    var expected = 0;
    foreach (Match match in Regex.Matches(input.ToString(), @"\d+", RegexOptions.None, _AMPLE))
      Assert.That(match.Value, Is.EqualTo("" + expected++));

    Assert.That(expected, Is.EqualTo(COUNT));
  }

  [Test]
  [Category("HappyPath")]
  public void Replace_EvaluatorSearchesWithTheSameExpression_BothSearchesAreRight() {
    const string PATTERN = "[a-z]+";
    var result = Regex.Replace(
      "ab-cd-ef",
      PATTERN,
      m => m.Value + Regex.Matches("x y z", PATTERN, RegexOptions.None, _AMPLE).Count,
      RegexOptions.None,
      _AMPLE
    );

    Assert.That(result, Is.EqualTo("ab3-cd3-ef3"));
  }

  [Test]
  [Category("ThreadSafety")]
  public void Matches_SameExpressionOnManyThreads_EachGetsItsOwnMatches() {
    var failures = 0;
    var threads = new Thread[8];
    for (var i = 0; i < threads.Length; ++i) {
      var letter = (char)('a' + i);
      var words = i + 2;
      threads[i] = new(() => {
        var input = "";
        for (var j = 0; j < words; ++j)
          input += new string(letter, j + 1) + " ";

        for (var round = 0; round < 200; ++round) {
          var length = 0;
          foreach (Match match in Regex.Matches(input, "[a-z]+", RegexOptions.None, _AMPLE))
            if (match.Value != new string(letter, ++length))
              Interlocked.Increment(ref failures);

          if (length != words)
            Interlocked.Increment(ref failures);
        }
      });
    }

    foreach (var thread in threads)
      thread.Start();

    foreach (var thread in threads)
      thread.Join();

    Assert.That(failures, Is.Zero);
  }

  #endregion

  #region Arguments

  private static IEnumerable<TestCaseData> _WrongTimeouts() {
    yield return new(TimeSpan.Zero);
    yield return new(TimeSpan.FromTicks(-1));
    yield return new(TimeSpan.FromMilliseconds(-2));
    yield return new(TimeSpan.MinValue);
    yield return new(TimeSpan.MaxValue);
    yield return new(TimeSpan.FromTicks((int.MaxValue - 1) * TimeSpan.TicksPerMillisecond + 1));
  }

  [Test]
  [Category("Exception")]
  [TestCaseSource(nameof(_WrongTimeouts))]
  public void IsMatch_TimeoutOutOfRange_Throws(TimeSpan timeout) {
    var exception = Assert.Throws<ArgumentOutOfRangeException>(() => Regex.IsMatch("a", "a", RegexOptions.None, timeout));
    Assert.That(exception.ParamName, Is.EqualTo("matchTimeout"));
  }

  [Test]
  [Category("EdgeCase")]
  public void IsMatch_LargestTimeoutAndNone_AreAccepted() {
    Assert.That(Regex.IsMatch("a", "a", RegexOptions.None, TimeSpan.FromTicks((int.MaxValue - 1) * TimeSpan.TicksPerMillisecond)), Is.True);
    Assert.That(Regex.IsMatch("a", "a", RegexOptions.None, Regex.InfiniteMatchTimeout), Is.True);
  }

  [Test]
  [Category("Exception")]
  public void StaticMethods_NullArguments_Throw() {
    Assert.That(Assert.Throws<ArgumentNullException>(() => Regex.IsMatch(null, "a", RegexOptions.None, _AMPLE)).ParamName, Is.EqualTo("input"));
    Assert.That(Assert.Throws<ArgumentNullException>(() => Regex.Match("a", null, RegexOptions.None, _AMPLE)).ParamName, Is.EqualTo("pattern"));
    Assert.That(Assert.Throws<ArgumentNullException>(() => Regex.Matches(null, null, RegexOptions.None, _AMPLE)).ParamName, Is.EqualTo("pattern"));
    Assert.That(Assert.Throws<ArgumentNullException>(() => Regex.Replace("a", "a", (string)null, RegexOptions.None, _AMPLE)).ParamName, Is.EqualTo("replacement"));
    Assert.That(Assert.Throws<ArgumentNullException>(() => Regex.Replace("a", "a", (MatchEvaluator)null, RegexOptions.None, _AMPLE)).ParamName, Is.EqualTo("evaluator"));
    Assert.That(Assert.Throws<ArgumentNullException>(() => Regex.Split(null, "a", RegexOptions.None, _AMPLE)).ParamName, Is.EqualTo("input"));
  }

  [Test]
  [Category("Exception")]
  public void IsMatch_SeveralWrongArguments_ReportsOptionsThenTimeoutThenPattern() {
    const RegexOptions WRONG = (RegexOptions)(-1);
    Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => Regex.IsMatch("a", "(", WRONG, TimeSpan.Zero)).ParamName, Is.EqualTo("options"));
    Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => Regex.IsMatch("a", "(", RegexOptions.None, TimeSpan.Zero)).ParamName, Is.EqualTo("matchTimeout"));
    Assert.That(() => Regex.IsMatch(null, "(", RegexOptions.None, _AMPLE), Throws.InstanceOf<ArgumentException>().And.Not.InstanceOf<ArgumentNullException>());
  }

  #endregion

  #region Properties and exception

  [Test]
  [Category("HappyPath")]
  public void InfiniteMatchTimeout_IsMinusOneMillisecondAndTheDefault() {
    Assert.That(Regex.InfiniteMatchTimeout, Is.EqualTo(TimeSpan.FromMilliseconds(-1)));
    Assert.That(new Regex("a").MatchTimeout, Is.EqualTo(Regex.InfiniteMatchTimeout));
  }

  [Test]
  [Category("HappyPath")]
  public void RegexMatchTimeoutException_Constructors_FillTheProperties() {
    var full = new RegexMatchTimeoutException("input", "pattern", _SHORT);
    Assert.That(full.Input, Is.EqualTo("input"));
    Assert.That(full.Pattern, Is.EqualTo("pattern"));
    Assert.That(full.MatchTimeout, Is.EqualTo(_SHORT));

    var inner = new InvalidOperationException();
    var wrapped = new RegexMatchTimeoutException("message", inner);
    Assert.That(wrapped.Message, Is.EqualTo("message"));
    Assert.That(wrapped.InnerException, Is.SameAs(inner));

    var empty = new RegexMatchTimeoutException();
    Assert.That(empty.Message, Is.Not.Empty);
    Assert.That(empty.Input, Is.Empty);
    Assert.That(empty.Pattern, Is.Empty);
    Assert.That(empty.MatchTimeout, Is.EqualTo(TimeSpan.FromTicks(-1)));
  }

  #endregion

}
