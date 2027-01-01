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
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace Backports.Tests;

[TestFixture]
[Category("Unit")]
[Category("Backports")]
[Category("Linq")]
public class LinqTests {

  #region ToArray

  [Test]
  [Category("HappyPath")]
  public void ToArray_ConvertsEnumerableToArray() {
    IEnumerable<int> source = new List<int> { 1, 2, 3 };
    var result = source.ToArray();
    Assert.That(result, Is.EqualTo(new[] { 1, 2, 3 }));
  }

  [Test]
  [Category("HappyPath")]
  public void ToArray_WithEmptyEnumerable_ReturnsEmptyArray() {
    IEnumerable<int> source = new List<int>();
    var result = source.ToArray();
    Assert.That(result, Is.Empty);
  }

  [Test]
  [Category("Exception")]
  public void ToArray_WithNull_ThrowsArgumentNullException() {
    IEnumerable<int> source = null;
    Assert.Throws<ArgumentNullException>(() => source.ToArray());
  }

  #endregion

  #region Where

  [Test]
  [Category("HappyPath")]
  public void Where_FiltersElements() {
    var source = new[] { 1, 2, 3, 4, 5 };
    var result = source.Where(x => x > 3).ToArray();
    Assert.That(result, Is.EqualTo(new[] { 4, 5 }));
  }

  [Test]
  [Category("HappyPath")]
  public void Where_WithIndex_FiltersElementsWithIndex() {
    var source = new[] { "a", "b", "c", "d" };
    var result = source.Where((x, i) => i % 2 == 0).ToArray();
    Assert.That(result, Is.EqualTo(new[] { "a", "c" }));
  }

  [Test]
  [Category("HappyPath")]
  public void Where_NoMatch_ReturnsEmpty() {
    var source = new[] { 1, 2, 3 };
    var result = source.Where(x => x > 10).ToArray();
    Assert.That(result, Is.Empty);
  }

  #endregion

  #region Select

  [Test]
  [Category("HappyPath")]
  public void Select_TransformsElements() {
    var source = new[] { 1, 2, 3 };
    var result = source.Select(x => x * 2).ToArray();
    Assert.That(result, Is.EqualTo(new[] { 2, 4, 6 }));
  }

  [Test]
  [Category("HappyPath")]
  public void Select_WithIndex_TransformsWithIndex() {
    var source = new[] { "a", "b", "c" };
    var result = source.Select((x, i) => $"{i}:{x}").ToArray();
    Assert.That(result, Is.EqualTo(new[] { "0:a", "1:b", "2:c" }));
  }

  #endregion

  #region First/FirstOrDefault

  [Test]
  [Category("HappyPath")]
  public void First_ReturnsFirstElement() {
    var source = new[] { 1, 2, 3 };
    var result = source.First();
    Assert.That(result, Is.EqualTo(1));
  }

  [Test]
  [Category("HappyPath")]
  public void First_WithPredicate_ReturnsFirstMatch() {
    var source = new[] { 1, 2, 3, 4, 5 };
    var result = source.First(x => x > 3);
    Assert.That(result, Is.EqualTo(4));
  }

  [Test]
  [Category("Exception")]
  public void First_EmptySequence_ThrowsInvalidOperationException() {
    var source = new int[0];
    Assert.Throws<InvalidOperationException>(() => source.First());
  }

  [Test]
  [Category("HappyPath")]
  public void FirstOrDefault_EmptySequence_ReturnsDefault() {
    var source = new int[0];
    var result = source.FirstOrDefault();
    Assert.That(result, Is.EqualTo(0));
  }

  #endregion

  #region Last/LastOrDefault

  [Test]
  [Category("HappyPath")]
  public void Last_ReturnsLastElement() {
    var source = new[] { 1, 2, 3 };
    var result = source.Last();
    Assert.That(result, Is.EqualTo(3));
  }

  [Test]
  [Category("HappyPath")]
  public void Last_WithPredicate_ReturnsLastMatch() {
    var source = new[] { 1, 2, 3, 4, 5 };
    var result = source.Last(x => x < 4);
    Assert.That(result, Is.EqualTo(3));
  }

  [Test]
  [Category("Exception")]
  public void Last_EmptySequence_ThrowsInvalidOperationException() {
    var source = new int[0];
    Assert.Throws<InvalidOperationException>(() => source.Last());
  }

  [Test]
  [Category("HappyPath")]
  public void LastOrDefault_EmptySequence_ReturnsDefault() {
    var source = new int[0];
    var result = source.LastOrDefault();
    Assert.That(result, Is.EqualTo(0));
  }

  #endregion

  #region Single/SingleOrDefault

  [Test]
  [Category("HappyPath")]
  public void Single_WithSingleElement_ReturnsElement() {
    var source = new[] { 42 };
    var result = source.Single();
    Assert.That(result, Is.EqualTo(42));
  }

  [Test]
  [Category("Exception")]
  public void Single_WithMultipleElements_ThrowsInvalidOperationException() {
    var source = new[] { 1, 2 };
    Assert.Throws<InvalidOperationException>(() => source.Single());
  }

  [Test]
  [Category("Exception")]
  public void Single_EmptySequence_ThrowsInvalidOperationException() {
    var source = new int[0];
    Assert.Throws<InvalidOperationException>(() => source.Single());
  }

  [Test]
  [Category("HappyPath")]
  public void SingleOrDefault_EmptySequence_ReturnsDefault() {
    var source = new int[0];
    var result = source.SingleOrDefault();
    Assert.That(result, Is.EqualTo(0));
  }

  #endregion

  #region Min/Max

  [Test]
  [Category("HappyPath")]
  public void Min_ReturnsMinimumValue() {
    var source = new[] { 3, 1, 4, 1, 5, 9 };
    var result = source.Min();
    Assert.That(result, Is.EqualTo(1));
  }

  [Test]
  [Category("HappyPath")]
  public void Max_ReturnsMaximumValue() {
    var source = new[] { 3, 1, 4, 1, 5, 9 };
    var result = source.Max();
    Assert.That(result, Is.EqualTo(9));
  }

  [Test]
  [Category("Exception")]
  public void Min_EmptySequence_ThrowsInvalidOperationException() {
    var source = new int[0];
    Assert.Throws<InvalidOperationException>(() => source.Min());
  }

  [Test]
  [Category("Exception")]
  public void Max_EmptySequence_ThrowsInvalidOperationException() {
    var source = new int[0];
    Assert.Throws<InvalidOperationException>(() => source.Max());
  }

  [Test]
  [Category("Regression")]
  public void MinAndMax_LeaveNullsOut_AndAreNullForNothing() {
    Assert.That(new int?[] { null, 3, null, 2 }.Min(), Is.EqualTo(2));
    Assert.That(new int?[] { null, 2, null, 3 }.Max(), Is.EqualTo(3));
    Assert.That(new[] { "b", null, "a" }.Min(), Is.EqualTo("a"));
    Assert.That(new[] { null, "b", "a" }.Max(), Is.EqualTo("b"));
    Assert.That(new int?[] { null }.Min(), Is.Null);
    Assert.That(new int?[0].Max(), Is.Null);
    Assert.That(new string[0].Min(), Is.Null);
    Assert.That(new string[0].Max(), Is.Null);
  }

  [Test]
  [Category("HappyPath")]
  public void MinAndMax_WithSelector_CompareTheSelectedValues() {
    var source = new[] { "bb", "a", "ccc" };
    Assert.That(source.Min(x => x.Length), Is.EqualTo(1));
    Assert.That(source.Max(x => x.Length), Is.EqualTo(3));
    Assert.That(source.Min(x => (long)x.Length), Is.EqualTo(1L));
    Assert.That(source.Max(x => x.Length / 2f), Is.EqualTo(1.5f));
    Assert.That(source.Min(x => x.Length / 2d), Is.EqualTo(0.5d));
    Assert.That(source.Max(x => (decimal)x.Length), Is.EqualTo(3m));
    Assert.That(source.Min(x => x.Length == 1 ? null : (int?)x.Length), Is.EqualTo(2));
    Assert.That(source.Max(x => (string)null), Is.Null);
    Assert.That(source.Max(x => x.Substring(1)), Is.EqualTo("cc"));
    Assert.That(source.Max<string>(x => x.Length), Is.EqualTo(3));
  }

  [Test]
  [Category("EdgeCase")]
  public void MinAndMax_NotANumber_IsLessThanEverything() {
    Assert.That(new[] { 1d, double.NaN, 0d }.Min(), Is.NaN);
    Assert.That(new[] { double.NaN, 1d, double.NaN }.Max(), Is.EqualTo(1d));
    Assert.That(new[] { float.NaN }.Max(), Is.NaN);
  }

  [Test]
  [Category("Exception")]
  public void MinAndMax_WithSelector_EmptyOrNull_Throws() {
    Assert.Throws<InvalidOperationException>(() => new string[0].Min(x => x.Length));
    Assert.Throws<InvalidOperationException>(() => new string[0].Max(x => x.Length));
    Assert.Throws<ArgumentNullException>(() => ((string[])null).Max(x => x.Length));
    Assert.Throws<ArgumentNullException>(() => new[] { 1 }.Min((Func<int, int>)null));
  }

  #endregion

  #region OrderBy

  [Test]
  [Category("HappyPath")]
  public void OrderBy_SortsAscending() {
    var source = new[] { 3, 1, 4, 1, 5 };
    var result = source.OrderBy(x => x).ToArray();
    Assert.That(result, Is.EqualTo(new[] { 1, 1, 3, 4, 5 }));
  }

  [Test]
  [Category("HappyPath")]
  public void OrderBy_WithKeySelector_SortsByKey() {
    var source = new[] { "ccc", "a", "bb" };
    var result = source.OrderBy(x => x.Length).ToArray();
    Assert.That(result, Is.EqualTo(new[] { "a", "bb", "ccc" }));
  }

  [Test]
  [Category("Regression")]
  public void ThenBy_KeepsTheOrderOfThePrimaryKey() {
    var source = new[] { "bb", "c", "aa", "a", "ccc", "b" };
    Assert.That(source.OrderBy(x => x.Length).ThenBy(x => x).ToArray(), Is.EqualTo(new[] { "a", "b", "c", "aa", "bb", "ccc" }));
    Assert.That(source.OrderByDescending(x => x.Length).ThenBy(x => x).ToArray(), Is.EqualTo(new[] { "ccc", "aa", "bb", "a", "b", "c" }));
  }

  [Test]
  [Category("Regression")]
  public void OrderBy_SortsWhenEnumerated_NotWhenCalled() {
    var source = new List<int> { 3, 1 };
    var keysRead = 0;
    var ascending = source.OrderBy(x => { ++keysRead; return x; });
    var descending = source.OrderByDescending(x => x);
    var order = source.Order();
    var orderDescending = source.OrderDescending();
    Assert.That(keysRead, Is.Zero);

    source.Add(2);
    Assert.That(ascending.ToArray(), Is.EqualTo(new[] { 1, 2, 3 }));
    Assert.That(descending.ToArray(), Is.EqualTo(new[] { 3, 2, 1 }));
    Assert.That(order.ToArray(), Is.EqualTo(new[] { 1, 2, 3 }));
    Assert.That(orderDescending.ToArray(), Is.EqualTo(new[] { 3, 2, 1 }));
    Assert.That(keysRead, Is.EqualTo(3));

    source.Add(0);
    Assert.That(ascending.ToArray(), Is.EqualTo(new[] { 0, 1, 2, 3 }));
  }

  [Test]
  [Category("Regression")]
  public void OrderBy_NullComparer_UsesTheDefaultOne() {
    var source = new[] { 2, 3, 1 };
    Assert.That(source.OrderBy(x => x, null).ToArray(), Is.EqualTo(new[] { 1, 2, 3 }));
    Assert.That(source.OrderByDescending(x => x, null).ToArray(), Is.EqualTo(new[] { 3, 2, 1 }));
  }

  [Test]
  [Category("Regression")]
  public void Order_EqualElements_KeepTheirOrder() {
    var source = Enumerable.Range(0, 200).Select(i => (i % 2 == 0 ? "k" : "K") + (i % 5) + new string(' ', i)).ToArray();
    var comparer = new FirstTwoLettersComparer();
    var expected = Enumerable.Range(0, 5).SelectMany(k => source.Where(s => s[1] == '0' + k)).ToArray();
    var expectedDescending = Enumerable.Range(0, 5).SelectMany(k => source.Where(s => s[1] == '4' - k)).ToArray();
    Assert.That(source.Order(comparer).ToArray(), Is.EqualTo(expected));
    Assert.That(source.OrderDescending(comparer).ToArray(), Is.EqualTo(expectedDescending));
    Assert.That(source.OrderBy(x => x, comparer).ToArray(), Is.EqualTo(expected));
#if !(NETFRAMEWORK && NET35_OR_GREATER)
    // the framework's own method there negates the result of the comparer, int.MinValue stays negative
    Assert.That(source.OrderByDescending(x => x, comparer).ToArray(), Is.EqualTo(expectedDescending));
#endif
  }

  [Test]
  [Category("Regression")]
  public void OrderDescending_ElementsThatCompareWithExtremeValues_AreSorted() {
    var source = Enumerable.Range(0, 100).Select(i => new ExtremeComparable(i * 37 % 100)).ToArray();
    var expected = Enumerable.Range(0, 100).Select(i => 99 - i).ToArray();
    Assert.That(source.OrderDescending().Select(x => x.Value).ToArray(), Is.EqualTo(expected));
    Assert.That(source.OrderDescending(null).Select(x => x.Value).ToArray(), Is.EqualTo(expected));
    Assert.That(source.OrderDescending(null).ThenBy(x => x.Value).First().Value, Is.EqualTo(99));
  }

  private sealed class ExtremeComparable(int value) : IComparable<ExtremeComparable> {
    public int Value => value;
    public int CompareTo(ExtremeComparable other) => value == other.Value ? 0 : value < other.Value ? int.MinValue : int.MaxValue;
  }

  /// <summary>Compares the first two letters without case and answers with the extreme values an <see cref="IComparer{T}"/> may return.</summary>
  private sealed class FirstTwoLettersComparer : IComparer<string> {
    public int Compare(string x, string y) {
      var result = string.Compare(x, 0, y, 0, 2, StringComparison.OrdinalIgnoreCase);
      return result == 0 ? 0 : result < 0 ? int.MinValue : int.MaxValue;
    }
  }

  [Test]
  [Category("HappyPath")]
  public void ThenByDescending_SortsOnlyWithinEqualKeys() {
    var source = new[] { "bb", "c", "aa", "a", "ccc", "b" };
    Assert.That(source.OrderBy(x => x.Length).ThenByDescending(x => x).ToArray(), Is.EqualTo(new[] { "c", "b", "a", "bb", "aa", "ccc" }));
    Assert.That(source.Order(new FirstTwoLettersComparer()).ThenByDescending(x => x, null).First(), Is.EqualTo("a"));
  }

  [Test]
  [Category("HappyPath")]
  public void OrderByClause_WithSeveralKeys_SortsByAllOfThem() {
    var result = (
      from i in Enumerable.Range(0, 60)
      orderby i % 3 descending, i % 4, i % 5 descending
      select i
    ).ToArray();

    var expected = new List<int>();
    for (var a = 2; a >= 0; --a)
    for (var b = 0; b < 4; ++b)
    for (var c = 4; c >= 0; --c)
      expected.Add(Enumerable.Range(0, 60).Single(i => i % 3 == a && i % 4 == b && i % 5 == c));

    Assert.That(result, Is.EqualTo(expected.ToArray()));
  }

  [Test]
  [Category("HappyPath")]
  public void ThenBy_TwiceOnTheSameSequence_LeavesItUnchanged() {
    var byLength = new[] { "bb", "b", "aa", "a" }.OrderBy(x => x.Length);
    Assert.That(byLength.ThenBy(x => x).ToArray(), Is.EqualTo(new[] { "a", "b", "aa", "bb" }));
    Assert.That(byLength.ThenByDescending(x => x).ToArray(), Is.EqualTo(new[] { "b", "a", "bb", "aa" }));
    Assert.That(byLength.ToArray(), Is.EqualTo(new[] { "b", "a", "bb", "aa" }));
  }

  [Test]
  [Category("EdgeCase")]
  public void OrderBy_NullKeys_ComeFirst() {
    var source = new[] { "b", null, "a", null };
    Assert.That(source.OrderBy(x => x).ToArray(), Is.EqualTo(new[] { null, null, "a", "b" }));
    Assert.That(source.OrderByDescending(x => x).ToArray(), Is.EqualTo(new[] { "b", "a", null, null }));
  }

  [Test]
  [Category("EdgeCase")]
  public void ThenBy_EmptyOrSingleElement_ReturnsIt() {
    Assert.That(new int[0].OrderBy(x => x).ThenBy(x => -x).ToArray(), Is.Empty);
    Assert.That(new[] { 42 }.OrderBy(x => x).ThenBy(x => -x).ToArray(), Is.EqualTo(new[] { 42 }));
  }

  [Test]
  [Category("HappyPath")]
  public void CreateOrderedEnumerable_AddsAKey() {
    IOrderedEnumerable<string> byLength = Enumerable.OrderBy(new[] { "bb", "b", "aa", "a" }, x => x.Length);
    Assert.That(byLength.CreateOrderedEnumerable(x => x, null, false).ToArray(), Is.EqualTo(new[] { "a", "b", "aa", "bb" }));
    Assert.That(byLength.CreateOrderedEnumerable(x => x, Comparer<string>.Default, true).ToArray(), Is.EqualTo(new[] { "b", "a", "bb", "aa" }));
  }

  [Test]
  [Category("Exception")]
  public void OrderByAndThenBy_NullArguments_ThrowAtTheCall() {
    IEnumerable<int> source = null;
    IOrderedEnumerable<int> ordered = null;
    Func<int, int> noKey = null;
    var sorted = new[] { 1 }.OrderBy(x => x);
    Assert.Throws<ArgumentNullException>(() => source.OrderBy(x => x));
    Assert.Throws<ArgumentNullException>(() => source.OrderByDescending(x => x));
    Assert.Throws<ArgumentNullException>(() => ordered.ThenBy(x => x));
    Assert.Throws<ArgumentNullException>(() => ordered.ThenByDescending(x => x));
    Assert.Throws<ArgumentNullException>(() => new[] { 1 }.OrderBy(noKey));
    Assert.Throws<ArgumentNullException>(() => new[] { 1 }.OrderByDescending(noKey));
    Assert.Throws<ArgumentNullException>(() => sorted.ThenBy(noKey));
    Assert.Throws<ArgumentNullException>(() => sorted.ThenByDescending(noKey));
    Assert.Throws<ArgumentNullException>(() => sorted.CreateOrderedEnumerable(noKey, null, false));
  }

  #endregion

  #region Cast

  [Test]
  [Category("HappyPath")]
  public void Cast_CastsElements() {
    var source = new object[] { 1, 2, 3 };
    var result = source.Cast<int>().ToArray();
    Assert.That(result, Is.EqualTo(new[] { 1, 2, 3 }));
  }

  [Test]
  [Category("Exception")]
  public void Cast_InvalidCast_ThrowsInvalidCastException() {
    var source = new object[] { 1, "two", 3 };
    Assert.Throws<InvalidCastException>(() => source.Cast<int>().ToArray());
  }

  #endregion

  #region OfType

  [Test]
  [Category("HappyPath")]
  public void OfType_MixedItems_ReturnsOnlyTheMatchingOnesInOrder() {
    IEnumerable source = new object[] { 1, "two", null, 3L, "four", 5 };
    Assert.That(source.OfType<string>().ToArray(), Is.EqualTo(new[] { "two", "four" }));
    Assert.That(source.OfType<int>().ToArray(), Is.EqualTo(new[] { 1, 5 }));
    Assert.That(source.OfType<object>().Count(), Is.EqualTo(5));
  }

  [Test]
  [Category("EdgeCase")]
  public void OfType_EmptyOrNoMatch_ReturnsNothing() {
    Assert.That(new object[0].OfType<string>().ToArray(), Is.Empty);
    Assert.That(new object[] { 1, null }.OfType<string>().ToArray(), Is.Empty);
  }

  [Test]
  [Category("Exception")]
  public void OfType_NullSource_ThrowsBeforeEnumerating() {
    IEnumerable source = null;
    Assert.That(Assert.Throws<ArgumentNullException>(() => source.OfType<string>()).ParamName, Is.EqualTo("source"));
  }

  #endregion

  #region GroupBy

  [Test]
  [Category("HappyPath")]
  public void GroupBy_GroupsElements() {
    var source = new[] { 1, 2, 3, 4, 5, 6 };
    var result = source.GroupBy(x => x % 2).ToArray();
    Assert.That(result.Length, Is.EqualTo(2));
  }

  [Test]
  [Category("HappyPath")]
  public void GroupBy_WithElementAndResultSelectors_AppliesThem() {
    var source = new[] { "a", "bb", "c", "dd", "B" };
    var ignoreCase = StringComparer.OrdinalIgnoreCase;
    Assert.That(source.GroupBy(x => x.Length, x => x + "!").Select(g => g.Key + string.Join("", g.ToArray())).ToArray(), Is.EqualTo(new[] { "1a!c!B!", "2bb!dd!" }));
    Assert.That(source.GroupBy(x => x.Length, (k, g) => k * 10 + g.Count()).ToArray(), Is.EqualTo(new[] { 13, 22 }));
    Assert.That(source.GroupBy(x => x.Length, x => x[0], (k, g) => k + new string(g.ToArray())).ToArray(), Is.EqualTo(new[] { "1acB", "2bd" }));
    Assert.That(source.GroupBy(x => x.Substring(0, 1), x => x.Length, ignoreCase).Select(g => g.Key + g.Sum()).ToArray(), Is.EqualTo(new[] { "a1", "b3", "c1", "d2" }));
    Assert.That(source.GroupBy(x => x.Substring(0, 1), (k, g) => k + g.Count(), ignoreCase).ToArray(), Is.EqualTo(new[] { "a1", "b2", "c1", "d1" }));
    Assert.That(source.GroupBy(x => x.Substring(0, 1), x => x.Length, (k, g) => k + g.Max(), ignoreCase).ToArray(), Is.EqualTo(new[] { "a1", "b2", "c1", "d2" }));
  }

  [Test]
  [Category("HappyPath")]
  public void GroupClause_WithElement_Groups() {
    var result = from x in new[] { 1, 2, 3, 4 } group x * 10 by x % 2 into g select g.Key + g.Sum();
    Assert.That(result.ToArray(), Is.EqualTo(new[] { 41, 60 }));
  }

  [Test]
  [Category("Regression")]
  public void GroupBy_NullArguments_ThrowAtTheCall() {
    IEnumerable<int> source = null;
    Func<int, int> noKey = null;
    Assert.Throws<ArgumentNullException>(() => source.GroupBy(x => x));
    Assert.Throws<ArgumentNullException>(() => new[] { 1 }.GroupBy(noKey));
    Assert.Throws<ArgumentNullException>(() => new[] { 1 }.GroupBy(noKey, x => x));
    Assert.Throws<ArgumentNullException>(() => new[] { 1 }.GroupBy(x => x, noKey));
    Assert.Throws<ArgumentNullException>(() => new[] { 1 }.GroupBy(x => x, (Func<int, IEnumerable<int>, int>)null));
  }

  #endregion

  #region Except

  [Test]
  [Category("Regression")]
  public void Except_RepeatedElements_AreReturnedOnce() {
    Assert.That(new[] { 1, 1, 2, 3, 3 }.Except(new[] { 2 }).ToArray(), Is.EqualTo(new[] { 1, 3 }));
    Assert.That(new[] { "a", null, "A", "b", null }.Except(new[] { "B" }, StringComparer.OrdinalIgnoreCase).ToArray(), Is.EqualTo(new[] { "a", null }));
  }

  #endregion

  #region Sum/Average

  [Test]
  [Category("Regression")]
  public void Sum_BeyondTheRangeOfTheType_ThrowsOverflowException() {
    Assert.Throws<OverflowException>(() => new[] { int.MaxValue, 1 }.Sum());
    Assert.Throws<OverflowException>(() => new int?[] { int.MinValue, null, -1 }.Sum());
    Assert.Throws<OverflowException>(() => new[] { long.MaxValue, 1 }.Sum());
    Assert.Throws<OverflowException>(() => new long?[] { long.MinValue, null, -1 }.Sum());
    Assert.Throws<OverflowException>(() => new[] { int.MaxValue, 1 }.Sum(x => x));
    Assert.Throws<OverflowException>(() => new[] { int.MaxValue, 1 }.Sum(x => (int?)x));
    Assert.Throws<OverflowException>(() => new[] { long.MaxValue, 1 }.Sum(x => x));
    Assert.Throws<OverflowException>(() => new[] { long.MaxValue, 1 }.Sum(x => (long?)x));
    Assert.That(new[] { int.MaxValue, 1, -1 }.Sum(x => (long)x), Is.EqualTo((long)int.MaxValue));
  }

  [Test]
  [Category("Regression")]
  public void Sum_OfSingle_AddsWithDoublePrecision() {
    var source = new[] { 16777216f, 1f, 1f };
    Assert.That(source.Sum(), Is.EqualTo(16777218f));
    Assert.That(source.Sum(x => x), Is.EqualTo(16777218f));
    Assert.That(source.Select(x => (float?)x).Sum(), Is.EqualTo(16777218f));
    Assert.That(source.Sum(x => (float?)x), Is.EqualTo(16777218f));
    Assert.That(new[] { float.MaxValue, float.MaxValue, -float.MaxValue }.Sum(), Is.EqualTo(float.MaxValue));
  }

  [Test]
  [Category("HappyPath")]
  public void Average_OfEveryType_IsTheMean() {
    var source = new[] { 1, 2, 4, 3 };
    Assert.That(source.Average(), Is.EqualTo(2.5d));
    Assert.That(source.Select(x => (long)x).Average(), Is.EqualTo(2.5d));
    Assert.That(source.Select(x => (float)x).Average(), Is.EqualTo(2.5f));
    Assert.That(source.Select(x => (double)x).Average(), Is.EqualTo(2.5d));
    Assert.That(source.Select(x => (decimal)x).Average(), Is.EqualTo(2.5m));
    Assert.That(source.Average(x => x * 2), Is.EqualTo(5d));
    Assert.That(source.Average(x => (long)x), Is.EqualTo(2.5d));
    Assert.That(source.Average(x => (float)x), Is.EqualTo(2.5f));
    Assert.That(source.Average(x => (double)x), Is.EqualTo(2.5d));
    Assert.That(source.Average(x => (decimal)x), Is.EqualTo(2.5m));
    Assert.That(new[] { int.MaxValue, int.MaxValue }.Average(), Is.EqualTo((double)int.MaxValue));
  }

  [Test]
  [Category("EdgeCase")]
  public void Average_OfNullables_LeavesNullsOut() {
    var source = new[] { 1, 0, 2 };
    Assert.That(source.Average(x => x == 0 ? null : (int?)x), Is.EqualTo(1.5d));
    Assert.That(source.Average(x => x == 0 ? null : (long?)x), Is.EqualTo(1.5d));
    Assert.That(source.Average(x => x == 0 ? null : (float?)x), Is.EqualTo(1.5f));
    Assert.That(source.Average(x => x == 0 ? null : (double?)x), Is.EqualTo(1.5d));
    Assert.That(source.Average(x => x == 0 ? null : (decimal?)x), Is.EqualTo(1.5m));
    Assert.That(new int?[] { null, null }.Average(), Is.Null);
    Assert.That(new long?[0].Average(), Is.Null);
    Assert.That(new float?[0].Average(), Is.Null);
    Assert.That(new double?[] { null }.Average(), Is.Null);
    Assert.That(new decimal?[0].Average(), Is.Null);
  }

  [Test]
  [Category("Exception")]
  public void Average_EmptyNullOrTooLarge_Throws() {
    IEnumerable<int> source = null;
    Assert.Throws<ArgumentNullException>(() => source.Average());
    Assert.Throws<ArgumentNullException>(() => source.Average(x => x));
    Assert.Throws<ArgumentNullException>(() => new[] { 1 }.Average((Func<int, int>)null));
    Assert.Throws<InvalidOperationException>(() => new int[0].Average());
    Assert.Throws<InvalidOperationException>(() => new decimal[0].Average());
    Assert.Throws<InvalidOperationException>(() => new int[0].Average(x => (double)x));
    Assert.Throws<OverflowException>(() => new[] { long.MaxValue, 1 }.Average());
  }

  #endregion

  #region LongCount/SequenceEqual/AsEnumerable

  [Test]
  [Category("HappyPath")]
  public void LongCount_CountsAllOrTheMatchingElements() {
    Assert.That(new[] { 1, 2, 3 }.LongCount(), Is.EqualTo(3L));
    Assert.That(new[] { 1, 2, 3 }.LongCount(x => x > 1), Is.EqualTo(2L));
    Assert.That(new int[0].LongCount(), Is.Zero);
    Assert.Throws<ArgumentNullException>(() => new[] { 1 }.LongCount(null));
  }

  [Test]
  [Category("HappyPath")]
  public void SequenceEqual_ComparesElementsAndLength() {
    // not as arrays: those bind to the method for spans
    IEnumerable<string> source = new List<string> { "a", null, "b" };
    Assert.That(source.SequenceEqual(new List<string> { "a", null, "b" }), Is.True);
    Assert.That(source.SequenceEqual(source.Take(2)), Is.False);
    Assert.That(source.Take(2).SequenceEqual(source), Is.False);
    Assert.That(source.SequenceEqual(new[] { "a", "b", null }), Is.False);
    Assert.That(source.SequenceEqual(new[] { "A", null, "B" }), Is.False);
    Assert.That(source.SequenceEqual(new[] { "A", null, "B" }, StringComparer.OrdinalIgnoreCase), Is.True);
    Assert.That(source.SequenceEqual(source, null), Is.True);
    Assert.That(Enumerable.Empty<int>().SequenceEqual(new int[0]), Is.True);
    Assert.Throws<ArgumentNullException>(() => source.SequenceEqual(null));
  }

  [Test]
  [Category("HappyPath")]
  public void AsEnumerable_ReturnsTheSameObject() {
    var source = new List<int> { 1 };
    Assert.That(source.AsEnumerable(), Is.SameAs(source));
  }

  #endregion

  #region Join/GroupJoin

  [Test]
  [Category("HappyPath")]
  public void Join_ReturnsEveryPairInTheOrderOfBothSequences() {
    var outer = new[] { "b1", "a1", "x", "a2" };
    var inner = new[] { "a-", "b-", "a+", "y" };
    Assert.That(outer.Join(inner, o => o[0], i => i[0], (o, i) => o + i).ToArray(), Is.EqualTo(new[] { "b1b-", "a1a-", "a1a+", "a2a-", "a2a+" }));
    Assert.That((from o in outer join i in inner on o[0] equals i[0] where o != "a1" select i + o).ToArray(), Is.EqualTo(new[] { "b-b1", "a-a2", "a+a2" }));
    Assert.That(outer.Join(new[] { "A" }, o => o.Substring(0, 1), i => i, (o, i) => o + i, StringComparer.OrdinalIgnoreCase).ToArray(), Is.EqualTo(new[] { "a1A", "a2A" }));
  }

  [Test]
  [Category("HappyPath")]
  public void GroupJoin_ReturnsEveryOuterElementOnce() {
    var outer = new[] { "b", "x", "a" };
    var inner = new[] { "a1", "b1", "a2" };
    Assert.That(outer.GroupJoin(inner, o => o[0], i => i[0], (o, g) => o + g.Count()).ToArray(), Is.EqualTo(new[] { "b1", "x0", "a2" }));
    Assert.That((from o in outer join i in inner on o[0] equals i[0] into g from i in g.DefaultIfEmpty("-") select o + i).ToArray(), Is.EqualTo(new[] { "bb1", "x-", "aa1", "aa2" }));
    Assert.That(new[] { "A" }.GroupJoin(inner, o => o, i => i.Substring(0, 1), (o, g) => o + g.Last(), StringComparer.OrdinalIgnoreCase).ToArray(), Is.EqualTo(new[] { "Aa2" }));
  }

  [Test]
  [Category("EdgeCase")]
  public void JoinAndGroupJoin_NullKeys_MatchNothing() {
    var source = new[] { "a", null };
    Assert.That(source.Join(source, o => o, i => i, (o, i) => o + "/" + i).ToArray(), Is.EqualTo(new[] { "a/a" }));
    Assert.That(source.GroupJoin(source, o => o, i => i, (o, g) => g.Count()).ToArray(), Is.EqualTo(new[] { 1, 0 }));
  }

  [Test]
  [Category("Exception")]
  public void JoinAndGroupJoin_NullArguments_ThrowAtTheCall() {
    var source = new[] { 1 };
    IEnumerable<int> none = null;
    Func<int, int> noKey = null;
    Assert.Throws<ArgumentNullException>(() => none.Join(source, x => x, x => x, (x, y) => x));
    Assert.Throws<ArgumentNullException>(() => source.Join(none, x => x, x => x, (x, y) => x));
    Assert.Throws<ArgumentNullException>(() => source.Join(source, noKey, x => x, (x, y) => x));
    Assert.Throws<ArgumentNullException>(() => source.Join(source, x => x, noKey, (x, y) => x));
    Assert.Throws<ArgumentNullException>(() => source.Join(source, x => x, x => x, (Func<int, int, int>)null));
    Assert.Throws<ArgumentNullException>(() => none.GroupJoin(source, x => x, x => x, (x, y) => x));
    Assert.Throws<ArgumentNullException>(() => source.GroupJoin(source, x => x, noKey, (x, y) => x));
    Assert.Throws<ArgumentNullException>(() => source.GroupJoin(source, x => x, x => x, (Func<int, IEnumerable<int>, int>)null));
  }

  #endregion

  #region SelectMany/SkipWhile/TakeWhile with an index

  [Test]
  [Category("HappyPath")]
  public void SelectMany_WithIndex_PassesThePosition() {
    var source = new[] { "ab", "", "c" };
    Assert.That(source.SelectMany((x, i) => x.Select(c => c + i.ToString())).ToArray(), Is.EqualTo(new[] { "a0", "b0", "c2" }));
    Assert.That(source.SelectMany((x, i) => Enumerable.Repeat(i, x.Length), (x, i) => x + i).ToArray(), Is.EqualTo(new[] { "ab0", "ab0", "c2" }));
  }

  [Test]
  [Category("HappyPath")]
  public void SkipWhileAndTakeWhile_WithIndex_StopAtTheFirstMismatch() {
    var source = new[] { 0, 1, 5, 3, 4 };
    Assert.That(source.SkipWhile((x, i) => x == i).ToArray(), Is.EqualTo(new[] { 5, 3, 4 }));
    Assert.That(source.TakeWhile((x, i) => x == i).ToArray(), Is.EqualTo(new[] { 0, 1 }));
    Assert.Throws<ArgumentNullException>(() => source.SkipWhile((Func<int, int, bool>)null));
    Assert.Throws<ArgumentNullException>(() => source.TakeWhile((Func<int, int, bool>)null));
  }

  #endregion

  #region Take/ElementAt/Contains/Cast

  [Test]
  [Category("Regression")]
  public void TakeAndElementAt_ReadNoMoreThanTheyNeed() {
    var read = 0;
    var source = new[] { 1, 2, 3 }.Select(x => { ++read; return x; });
    Assert.That(source.Take(2).ToArray(), Is.EqualTo(new[] { 1, 2 }));
    Assert.That(read, Is.EqualTo(2));
    Assert.That(source.Take(0).ToArray(), Is.Empty);
    Assert.Throws<ArgumentOutOfRangeException>(() => source.ElementAt(-1));
    Assert.That(source.ElementAtOrDefault(-1), Is.Zero);
    Assert.That(read, Is.EqualTo(2));
  }

  [Test]
  [Category("Regression")]
  public void Contains_AsksTheCollectionItself() {
    IEnumerable<string> source = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase) { { "A", 1 } }.Keys;
    Assert.That(source.Contains("a"), Is.True);
    Assert.That(source.Contains("a", null), Is.False);
  }

  [Test]
  [Category("Regression")]
  public void Cast_ToTheTypeItHas_ReturnsTheSameObject() {
    IEnumerable source = new List<int> { 1 };
    Assert.That(source.Cast<int>(), Is.SameAs(source));
  }

  [TestCase(0)]
  [TestCase(1)]
  [TestCase(63)]
  [TestCase(64)]
  [TestCase(65)]
  [TestCase(1000)]
  [Category("EdgeCase")]
  public void ToArray_LazySequenceOfAnyLength_ReturnsAllElements(int count) {
    var result = Enumerable.Range(0, count).Where(x => true).ToArray();
    Assert.That(result.Length, Is.EqualTo(count));
    for (var i = 0; i < count; ++i)
      Assert.That(result[i], Is.EqualTo(i));
  }

  #endregion

  #region Element access of lists

  // counts what is asked of a list; walking through it is not allowed
  private sealed class IndexedOnlyList(params int[] items) : IList<int> {
    public int Reads { get; private set; }

    public int this[int index] {
      get {
        ++this.Reads;
        return items[index];
      }
      set => throw new NotSupportedException();
    }

    public int Count => items.Length;
    public bool IsReadOnly => true;
    public int IndexOf(int item) => Array.IndexOf(items, item);
    public bool Contains(int item) => this.IndexOf(item) >= 0;
    public void CopyTo(int[] array, int arrayIndex) => items.CopyTo(array, arrayIndex);
    public void Add(int item) => throw new NotSupportedException();
    public void Insert(int index, int item) => throw new NotSupportedException();
    public bool Remove(int item) => throw new NotSupportedException();
    public void RemoveAt(int index) => throw new NotSupportedException();
    public void Clear() => throw new NotSupportedException();
    public IEnumerator<int> GetEnumerator() => throw new InvalidOperationException("The list was walked through.");
    IEnumerator IEnumerable.GetEnumerator() => this.GetEnumerator();
  }

  [Test]
  [Category("Regression")]
  public void LastAndElementAt_OfAList_ReadOnlyThatElement() {
    var list = new IndexedOnlyList(1, 2, 3);
    Assert.That(list.Last(), Is.EqualTo(3));
    Assert.That(list.LastOrDefault(), Is.EqualTo(3));
    Assert.That(list.ElementAt(1), Is.EqualTo(2));
    Assert.That(list.ElementAtOrDefault(0), Is.EqualTo(1));
    Assert.That(list.Reads, Is.EqualTo(4));
    Assert.That(list.ElementAtOrDefault(-1), Is.Zero);
    Assert.That(list.ElementAtOrDefault(3), Is.Zero);
    Assert.That(list.Reads, Is.EqualTo(4));
  }

  [Test]
  [Category("EdgeCase")]
  public void LastAndElementAt_OfAnEmptyList_HaveNothingToReturn() {
    var list = new IndexedOnlyList();
    Assert.Throws<InvalidOperationException>(() => list.Last());
    Assert.That(list.LastOrDefault(), Is.Zero);
    Assert.That(list.ElementAtOrDefault(0), Is.Zero);
    Assert.Throws<ArgumentOutOfRangeException>(() => new List<int>().ElementAt(0));
    Assert.Throws<ArgumentOutOfRangeException>(() => new List<int> { 1 }.ElementAt(-1));
  }

  // .NET Framework's own members start at the front
#if !(NETFRAMEWORK && NET35_OR_GREATER)
  [Test]
  [Category("Regression")]
  public void Last_WithPredicateOnAList_SearchesFromTheEnd() {
    var list = new IndexedOnlyList(1, 2, 3, 4);
    Assert.That(list.Last(x => x < 4), Is.EqualTo(3));
    Assert.That(list.LastOrDefault(x => x < 4), Is.EqualTo(3));
    Assert.That(list.Reads, Is.EqualTo(4));
    Assert.That(list.LastOrDefault(x => x > 4), Is.Zero);
    Assert.Throws<InvalidOperationException>(() => list.Last(x => x > 4));
  }
#endif

  [Test]
  [Category("Regression")]
  public void ElementAt_IndexFromTheEndOfALazySequence_ReturnsTheElement() {
    var source = new[] { 1, 2, 3 }.Where(x => true);
    Assert.That(source.ElementAt(^1), Is.EqualTo(3));
    Assert.That(source.ElementAt(^3), Is.EqualTo(1));
    Assert.That(source.ElementAtOrDefault(^2), Is.EqualTo(2));
    Assert.That(source.ElementAtOrDefault(^4), Is.Zero);
    Assert.That(source.ElementAtOrDefault(^0), Is.Zero);
    Assert.That(source.ElementAtOrDefault(^int.MaxValue), Is.Zero);
    foreach (var index in new[] { ^0, ^4, ^int.MaxValue })
      Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => source.ElementAt(index)).ParamName, Is.EqualTo("index"));
  }

  [Test]
  [Category("EdgeCase")]
  public void ElementAt_IndexFromTheEndOfACollection_ReturnsTheElement() {
    var list = new IndexedOnlyList(1, 2, 3);
    Assert.That(list.ElementAt(^1), Is.EqualTo(3));
    Assert.That(list.ElementAtOrDefault(^3), Is.EqualTo(1));
    Assert.That(list.ElementAtOrDefault(^4), Is.Zero);
    Assert.Throws<ArgumentOutOfRangeException>(() => new List<int> { 1 }.ElementAt(^2));

    var queue = new Queue<int>(new[] { 1, 2, 3 });
    Assert.That(queue.ElementAt(^1), Is.EqualTo(3));
    Assert.That(queue.ElementAtOrDefault(^4), Is.Zero);
    Assert.Throws<ArgumentOutOfRangeException>(() => queue.ElementAt(^4));
  }

  #endregion

  #region Lookup

  [Test]
  [Category("HappyPath")]
  public void ToLookup_ReturnsALookup_WithTheGroupsInTheOrderOfTheirFirstElement() {
    var lookup = (Lookup<int, string>)new[] { "bb", "a", "cc", "ddd" }.ToLookup(x => x.Length);
    Assert.That(lookup.Count, Is.EqualTo(3));
    Assert.That(lookup.Select(x => x.Key).ToArray(), Is.EqualTo(new[] { 2, 1, 3 }));
    Assert.That(lookup[2], Is.EqualTo(new[] { "bb", "cc" }));
    Assert.That(lookup[4], Is.Empty);
    Assert.That(lookup.Contains(3), Is.True);
    Assert.That(lookup.Contains(4), Is.False);
  }

  [Test]
  [Category("HappyPath")]
  public void Lookup_ApplyResultSelector_GetsKeyAndElementsOfEachGroup() {
    var lookup = (Lookup<int, string>)new[] { "bb", "a", "cc", "dd" }.ToLookup(x => x.Length);
    Assert.That(lookup.ApplyResultSelector((key, items) => key + ":" + string.Join(",", items.ToArray())).ToArray(), Is.EqualTo(new[] { "2:bb,cc,dd", "1:a" }));
  }

  [Test]
  [Category("EdgeCase")]
  public void ToLookup_NullKey_IsAGroupOfItsOwn() {
    var lookup = new[] { null, "", "a", null }.ToLookup(x => x, x => x == null ? 1 : 0, StringComparer.Ordinal);
    Assert.That(lookup.Count, Is.EqualTo(3));
    Assert.That(lookup.Contains(null), Is.True);
    Assert.That(lookup[null], Is.EqualTo(new[] { 1, 1 }));
  }

  // more keys than one table holds, and keys that all share a hash code
  [TestCase(7, false)]
  [TestCase(8, false)]
  [TestCase(1000, false)]
  [TestCase(40, true)]
  [Category("EdgeCase")]
  public void ToLookup_ManyKeys_FindsEachOfThem(int count, bool isSameHash) {
    var lookup = Enumerable.Range(-count, count * 2).ToLookup(x => x % count, new ModuloComparer(isSameHash ? 1 : int.MaxValue));
    Assert.That(lookup.Count, Is.EqualTo(count * 2 - 1));
    for (var i = 1; i < count; ++i) {
      Assert.That(lookup[i], Is.EqualTo(new[] { i }));
      Assert.That(lookup[-i], Is.EqualTo(new[] { -i }));
    }

    Assert.That(lookup[0], Is.EqualTo(new[] { -count, 0 }));
  }

  private sealed class ModuloComparer(int modulo) : IEqualityComparer<int> {
    public bool Equals(int x, int y) => x == y;
    public int GetHashCode(int obj) => obj % modulo;
  }

  [Test]
  [Category("EdgeCase")]
  public void Group_IsAReadOnlyList() {
    var group = (IList<string>)new[] { "a", "b", "cc", "d" }.GroupBy(x => x.Length).First();
    Assert.That(group.Count, Is.EqualTo(3));
    Assert.That(group.IsReadOnly, Is.True);
    Assert.That(group[2], Is.EqualTo("d"));
    Assert.That(group.IndexOf("b"), Is.EqualTo(1));
    Assert.That(group.Contains(null), Is.False);
    Assert.Throws<ArgumentOutOfRangeException>(() => _ = group[3]);
    Assert.Throws<ArgumentOutOfRangeException>(() => _ = group[-1]);
    Assert.Throws<NotSupportedException>(() => group.Add("e"));
    Assert.Throws<NotSupportedException>(() => group[0] = "e");
    Assert.Throws<NotSupportedException>(() => group.Clear());

    var copy = new string[4];
    group.CopyTo(copy, 1);
    Assert.That(copy, Is.EqualTo(new[] { null, "a", "b", "d" }));
  }

  #endregion

  #region Called on Enumerable itself

  [Test]
  [Category("HappyPath")]
  public void Enumerable_FilterAndProjection_CalledStatically() {
    IEnumerable<int> source = new[] { 3, 1, 2, 3 };
    Assert.That(Enumerable.Where(source, x => x > 1), Is.EqualTo(new[] { 3, 2, 3 }));
    Assert.That(Enumerable.Where(source, (x, i) => i > 1), Is.EqualTo(new[] { 2, 3 }));
    Assert.That(Enumerable.Select(source, x => x * 2), Is.EqualTo(new[] { 6, 2, 4, 6 }));
    Assert.That(Enumerable.Select(source, (x, i) => x * i), Is.EqualTo(new[] { 0, 1, 4, 9 }));
    Assert.That(Enumerable.SelectMany(source, x => new string('a', x)), Is.EqualTo("aaaaaaaaa"));
    Assert.That(Enumerable.SelectMany(source, x => new string('a', x), (x, c) => x), Is.EqualTo(new[] { 3, 3, 3, 1, 2, 2, 3, 3, 3 }));
    Assert.That(Enumerable.Skip(source, 1), Is.EqualTo(new[] { 1, 2, 3 }));
    Assert.That(Enumerable.Take(source, 1), Is.EqualTo(new[] { 3 }));
    Assert.That(Enumerable.SkipWhile(source, x => x != 2), Is.EqualTo(new[] { 2, 3 }));
    Assert.That(Enumerable.TakeWhile(source, x => x != 2), Is.EqualTo(new[] { 3, 1 }));
    Assert.That(Enumerable.Reverse(source), Is.EqualTo(new[] { 3, 2, 1, 3 }));
    Assert.That(Enumerable.DefaultIfEmpty(Enumerable.Empty<int>()), Is.EqualTo(new[] { 0 }));
    Assert.That(Enumerable.DefaultIfEmpty(Enumerable.Empty<int>(), 7), Is.EqualTo(new[] { 7 }));
  }

  [Test]
  [Category("HappyPath")]
  public void Enumerable_SetOperators_CalledStatically() {
    IEnumerable<string> first = new[] { "a", "b", "A" };
    IEnumerable<string> second = new[] { "B", "c" };
    var comparer = StringComparer.OrdinalIgnoreCase;
    Assert.That(Enumerable.Concat(first, second), Is.EqualTo(new[] { "a", "b", "A", "B", "c" }));
    Assert.That(Enumerable.Distinct(first), Is.EqualTo(new[] { "a", "b", "A" }));
    Assert.That(Enumerable.Distinct(first, comparer), Is.EqualTo(new[] { "a", "b" }));
    Assert.That(Enumerable.Union(first, second), Is.EqualTo(new[] { "a", "b", "A", "B", "c" }));
    Assert.That(Enumerable.Union(first, second, comparer), Is.EqualTo(new[] { "a", "b", "c" }));
    Assert.That(Enumerable.Intersect(first, second), Is.Empty);
    Assert.That(Enumerable.Intersect(first, second, comparer), Is.EqualTo(new[] { "b" }));
    Assert.That(Enumerable.Except(first, second), Is.EqualTo(new[] { "a", "b", "A" }));
    Assert.That(Enumerable.Except(first, second, comparer), Is.EqualTo(new[] { "a" }));
    Assert.That(Enumerable.Contains(first, "B"), Is.False);
    Assert.That(Enumerable.Contains(first, "B", comparer), Is.True);
  }

  [Test]
  [Category("HappyPath")]
  public void Enumerable_ElementOperators_CalledStatically() {
    IEnumerable<int> source = new[] { 3, 1, 2 };
    var nothing = Enumerable.Empty<int>();
    Assert.That(Enumerable.First(source), Is.EqualTo(3));
    Assert.That(Enumerable.First(source, x => x < 3), Is.EqualTo(1));
    Assert.That(Enumerable.FirstOrDefault(nothing), Is.Zero);
    Assert.That(Enumerable.FirstOrDefault(source, x => x < 3), Is.EqualTo(1));
    Assert.That(Enumerable.Last(source), Is.EqualTo(2));
    Assert.That(Enumerable.Last(source, x => x != 2), Is.EqualTo(1));
    Assert.That(Enumerable.LastOrDefault(nothing), Is.Zero);
    Assert.That(Enumerable.LastOrDefault(source, x => x != 2), Is.EqualTo(1));
    Assert.That(Enumerable.Single(new[] { 5 }), Is.EqualTo(5));
    Assert.That(Enumerable.Single(source, x => x == 1), Is.EqualTo(1));
    Assert.That(Enumerable.SingleOrDefault(nothing), Is.Zero);
    Assert.That(Enumerable.SingleOrDefault(source, x => x > 3), Is.Zero);
    Assert.That(Enumerable.ElementAt(source, 1), Is.EqualTo(1));
    Assert.That(Enumerable.ElementAtOrDefault(source, 3), Is.Zero);
  }

  [Test]
  [Category("HappyPath")]
  public void Enumerable_Aggregates_CalledStatically() {
    IEnumerable<int> source = new[] { 3, 1, 2 };
    Assert.That(Enumerable.Sum(source), Is.EqualTo(6));
    Assert.That(Enumerable.Sum(new int?[] { 3, null }), Is.EqualTo(3));
    Assert.That(Enumerable.Sum(source, x => (long)x), Is.EqualTo(6L));
    Assert.That(Enumerable.Sum(source, x => x / 2m), Is.EqualTo(3m));
    Assert.That(Enumerable.Min(new[] { "b", "a" }), Is.EqualTo("a"));
    Assert.That(Enumerable.Max(new[] { "b", "a" }), Is.EqualTo("b"));
    Assert.That(Enumerable.Any(source), Is.True);
    Assert.That(Enumerable.Any(source, x => x > 3), Is.False);
    Assert.That(Enumerable.All(source, x => x > 0), Is.True);
    Assert.That(Enumerable.Count(source), Is.EqualTo(3));
    Assert.That(Enumerable.Count(source, x => x > 1), Is.EqualTo(2));
    Assert.That(Enumerable.Aggregate(source, (x, y) => x - y), Is.EqualTo(0));
    Assert.That(Enumerable.Aggregate(source, "", (x, y) => x + y), Is.EqualTo("312"));
    Assert.That(Enumerable.Aggregate(source, "", (x, y) => x + y, x => x.Length), Is.EqualTo(3));
  }

  [Test]
  [Category("HappyPath")]
  public void Enumerable_Conversions_CalledStatically() {
    IEnumerable<string> source = new[] { "a", "bb", "cc" };
    Assert.That(Enumerable.ToArray(source), Is.EqualTo(new[] { "a", "bb", "cc" }));
    Assert.That(Enumerable.ToList(source), Is.EqualTo(new List<string> { "a", "bb", "cc" }));
    Assert.That(Enumerable.ToDictionary(source, x => x)["bb"], Is.EqualTo("bb"));
    Assert.That(Enumerable.ToDictionary(source, x => x, StringComparer.OrdinalIgnoreCase)["BB"], Is.EqualTo("bb"));
    Assert.That(Enumerable.ToDictionary(source, x => x, x => x.Length)["bb"], Is.EqualTo(2));
    Assert.That(Enumerable.ToDictionary(source, x => x, x => x.Length, StringComparer.OrdinalIgnoreCase)["BB"], Is.EqualTo(2));
    Assert.That(Enumerable.ToLookup(source, x => x.Length)[2], Is.EqualTo(new[] { "bb", "cc" }));
    Assert.That(Enumerable.ToLookup(source, x => x, StringComparer.OrdinalIgnoreCase)["A"], Is.EqualTo(new[] { "a" }));
    Assert.That(Enumerable.ToLookup(source, x => x.Length, x => x[0])[2], Is.EqualTo(new[] { 'b', 'c' }));
    Assert.That(Enumerable.ToLookup(source, x => x, x => x[0], StringComparer.OrdinalIgnoreCase)["A"], Is.EqualTo(new[] { 'a' }));
    Assert.That(Enumerable.Count(Enumerable.GroupBy(source, x => x.Length)), Is.EqualTo(2));
    Assert.That(Enumerable.Count(Enumerable.GroupBy(source, x => x, StringComparer.OrdinalIgnoreCase)), Is.EqualTo(3));
  }

  [Test]
  [Category("HappyPath")]
  public void Enumerable_Operators_AreUsableAsMethodGroups() {
    Func<IEnumerable<int>, int[]> toArray = Enumerable.ToArray;
    Func<IEnumerable<int>, Func<int, bool>, IEnumerable<int>> where = Enumerable.Where;
    Assert.That(toArray(where(new[] { 1, 2, 3 }, x => x != 2)), Is.EqualTo(new[] { 1, 3 }));
  }

  [Test]
  [Category("Exception")]
  public void Enumerable_NullSource_IsNamedAsInTheFramework() {
    IEnumerable<int> nothing = null;
    var some = new[] { 1 };

    Assert.That(Assert.Throws<ArgumentNullException>(() => nothing.Where(x => true)).ParamName, Is.EqualTo("source"));
    Assert.That(Assert.Throws<ArgumentNullException>(() => nothing.Select(x => x)).ParamName, Is.EqualTo("source"));
    Assert.That(Assert.Throws<ArgumentNullException>(() => nothing.ToList()).ParamName, Is.EqualTo("source"));
    Assert.That(Assert.Throws<ArgumentNullException>(() => nothing.Distinct()).ParamName, Is.EqualTo("source"));
    Assert.That(Assert.Throws<ArgumentNullException>(() => nothing.FirstOrDefault(x => true)).ParamName, Is.EqualTo("source"));
    Assert.That(Assert.Throws<ArgumentNullException>(() => nothing.ToDictionary(x => x)).ParamName, Is.EqualTo("source"));
    Assert.That(Assert.Throws<ArgumentNullException>(() => nothing.Concat(some)).ParamName, Is.EqualTo("first"));
    Assert.That(Assert.Throws<ArgumentNullException>(() => nothing.Union(some)).ParamName, Is.EqualTo("first"));
    Assert.That(Assert.Throws<ArgumentNullException>(() => nothing.Intersect(some)).ParamName, Is.EqualTo("first"));
    Assert.That(Assert.Throws<ArgumentNullException>(() => nothing.Except(some)).ParamName, Is.EqualTo("first"));
    Assert.That(Assert.Throws<ArgumentNullException>(() => Enumerable.Except(some, null)).ParamName, Is.EqualTo("second"));
  }

  #endregion

}
