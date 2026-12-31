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

  #endregion

}
