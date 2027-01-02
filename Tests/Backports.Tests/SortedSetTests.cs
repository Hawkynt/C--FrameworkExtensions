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
[Category("SortedSet")]
public class SortedSetTests {

  private sealed class Descending : IComparer<int> {
    public int Compare(int x, int y) => y.CompareTo(x);
  }

  private static IEnumerable<int> _Lazy(params int[] items) {
    foreach (var item in items)
      yield return item;
  }

  /// <summary>Adds one by one in ascending order, which gives a tree that is deeper on its right side.</summary>
  private static SortedSet<int> _Ascending(int count) {
    SortedSet<int> result = new();
    for (var i = 1; i <= count; ++i)
      result.Add(i);

    return result;
  }

  #region elements

  [Test]
  [Category("HappyPath")]
  public void SortedSet_FromCollection_SortsAndDropsRepeats() {
    var set = new SortedSet<int>(new[] { 5, 1, 3, 1, 5 });

    Assert.That(set.ToArray(), Is.EqualTo(new[] { 1, 3, 5 }));
    Assert.That(set.Count, Is.EqualTo(3));
    Assert.That(set.Min, Is.EqualTo(1));
    Assert.That(set.Max, Is.EqualTo(5));
    Assert.That(set.Reverse().ToArray(), Is.EqualTo(new[] { 5, 3, 1 }));
  }

  [Test]
  [Category("EdgeCase")]
  public void SortedSet_Empty_HasDefaultMinAndMax() {
    var set = new SortedSet<string>();

    Assert.That(set.Min, Is.Null);
    Assert.That(set.Max, Is.Null);
    Assert.That(set.Remove("a"), Is.False);
    Assert.That(set.Reverse().Any(), Is.False);
  }

  [Test]
  [Category("EdgeCase")]
  public void SortedSet_Null_IsAnElement() {
    var set = new SortedSet<string> { "b", null!, "a" };

    Assert.That(set.Add(null!), Is.False);
    Assert.That(set.Contains(null!), Is.True);
    Assert.That(set.ToArray(), Is.EqualTo(new[] { null, "a", "b" }));
    Assert.That(set.Remove(null!), Is.True);
    Assert.That(set.Count, Is.EqualTo(2));
  }

  [Test]
  [Category("HappyPath")]
  public void SortedSet_ManyAddsAndRemoves_StaysSorted() {
    var set = new SortedSet<int>();
    var expected = new bool[500];
    var random = new Random(4711);
    for (var i = 0; i < 20000; ++i) {
      var item = random.Next(expected.Length);
      if (random.Next(2) == 0) {
        Assert.That(set.Add(item), Is.EqualTo(!expected[item]));
        expected[item] = true;
      } else {
        Assert.That(set.Remove(item), Is.EqualTo(expected[item]));
        expected[item] = false;
      }
    }

    Assert.That(set.ToArray(), Is.EqualTo(Enumerable.Range(0, expected.Length).Where(i => expected[i]).ToArray()));
  }

  [Test]
  [Category("EdgeCase")]
  public void SortedSet_ChangedWhileEnumerating_Throws() {
    var set = new SortedSet<int> { 1, 2, 3 };

    Assert.Throws<InvalidOperationException>(() => {
      foreach (var item in set)
        set.Add(item + 10);
    });
  }

  [Test]
  [Category("EdgeCase")]
  public void SortedSet_CopyTo_ChecksItsArguments() {
    var set = new SortedSet<int> { 3, 1, 2 };
    var target = new int[4];
    set.CopyTo(target, 1, 2);

    Assert.That(target, Is.EqualTo(new[] { 0, 1, 2, 0 }));
    Assert.Throws<ArgumentNullException>(() => set.CopyTo(null!));
    Assert.Throws<ArgumentOutOfRangeException>(() => set.CopyTo(target, -1));
    Assert.Throws<ArgumentOutOfRangeException>(() => set.CopyTo(target, 0, -1));
    Assert.Throws<ArgumentException>(() => set.CopyTo(target, 2));
  }

  [Test]
  [Category("HappyPath")]
  public void SortedSet_RemoveWhere_ReturnsTheNumber() {
    var set = _Ascending(10);

    Assert.That(set.RemoveWhere(i => i % 2 == 0), Is.EqualTo(5));
    Assert.That(set.ToArray(), Is.EqualTo(new[] { 1, 3, 5, 7, 9 }));
    Assert.Throws<ArgumentNullException>(() => set.RemoveWhere(null!));
  }

  [Test]
  [Category("HappyPath")]
  public void SortedSet_IsASetAndACollection() {
    ISet<int> set = new SortedSet<int> { 2, 1 };
    var target = new object[3];
    ((ICollection)set).CopyTo(target, 1);

    Assert.That(set.Add(2), Is.False);
    Assert.That(set.IsSupersetOf(new[] { 1 }), Is.True);
    Assert.That(target, Is.EqualTo(new object?[] { null, 1, 2 }));
    Assert.Throws<ArgumentException>(() => ((ICollection)set).CopyTo(new string[2], 0));
  }

  #endregion

  #region views

  [Test]
  [Category("HappyPath")]
  public void SortedSet_View_ShowsLaterChangesOfTheSet() {
    var set = new SortedSet<int> { 1, 3, 5, 7 };
    var view = set.GetViewBetween(2, 6);
    Assert.That(view.ToArray(), Is.EqualTo(new[] { 3, 5 }));

    set.Add(4);
    set.Add(9);
    set.Remove(3);

    Assert.That(view.ToArray(), Is.EqualTo(new[] { 4, 5 }));
    Assert.That(view.Reverse().ToArray(), Is.EqualTo(new[] { 5, 4 }));
    Assert.That(view.Count, Is.EqualTo(2));
    Assert.That(view.Min, Is.EqualTo(4));
    Assert.That(view.Max, Is.EqualTo(5));
  }

  [Test]
  [Category("HappyPath")]
  public void SortedSet_View_ChangesTheSet() {
    var set = new SortedSet<int> { 1, 3, 5, 7 };
    var view = set.GetViewBetween(2, 6);

    Assert.That(view.Add(4), Is.True);
    Assert.That(view.Remove(7), Is.False);
    Assert.That(view.Contains(7), Is.False);
    Assert.That(set.ToArray(), Is.EqualTo(new[] { 1, 3, 4, 5, 7 }));

    view.Clear();
    Assert.That(view.Count, Is.EqualTo(0));
    Assert.That(set.ToArray(), Is.EqualTo(new[] { 1, 7 }));
  }

  [Test]
  [Category("Exception")]
  public void SortedSet_View_RejectsWhatLiesOutside() {
    var view = new SortedSet<int> { 1, 3, 5, 7 }.GetViewBetween(2, 6);

    Assert.Throws<ArgumentOutOfRangeException>(() => view.Add(7));
    Assert.Throws<ArgumentOutOfRangeException>(() => view.GetViewBetween(1, 5));
    Assert.Throws<ArgumentOutOfRangeException>(() => view.GetViewBetween(3, 7));
    Assert.Throws<ArgumentException>(() => view.GetViewBetween(5, 3));
  }

  [TestCase(1, 100, 100)]
  [TestCase(0, 0, 0)]
  [TestCase(37, 37, 1)]
  [TestCase(13, 88, 76)]
  [TestCase(90, 200, 11)]
  [Category("EdgeCase")]
  public void SortedSet_View_CountsItsRange(int lower, int upper, int expected) {
    var view = _Ascending(100).GetViewBetween(lower, upper);

    Assert.That(view.Count, Is.EqualTo(expected));
    Assert.That(view.ToArray().Length, Is.EqualTo(expected));
  }

  #endregion

  #region set operations

  [Test]
  [Category("HappyPath")]
  public void SortedSet_OperationsWithASortedSet_MergeBoth() {
    SortedSet<int> Create() => new() { 1, 2, 3, 4 };
    var other = new SortedSet<int> { 3, 4, 5, 6 };

    var set = Create();
    set.UnionWith(other);
    Assert.That(set.ToArray(), Is.EqualTo(new[] { 1, 2, 3, 4, 5, 6 }));

    set = Create();
    set.IntersectWith(other);
    Assert.That(set.ToArray(), Is.EqualTo(new[] { 3, 4 }));

    set = Create();
    set.ExceptWith(other);
    Assert.That(set.ToArray(), Is.EqualTo(new[] { 1, 2 }));

    set = Create();
    set.SymmetricExceptWith(other);
    Assert.That(set.ToArray(), Is.EqualTo(new[] { 1, 2, 5, 6 }));
  }

  [Test]
  [Category("EdgeCase")]
  public void SortedSet_SymmetricExceptWith_CountsRepeatsOnce() {
    var set = new SortedSet<int> { 1, 2 };
    set.SymmetricExceptWith(new[] { 2, 3, 2, 3 });

    Assert.That(set.ToArray(), Is.EqualTo(new[] { 1, 3 }));
  }

  [Test]
  [Category("EdgeCase")]
  public void SortedSet_ComparedWithASetOfAnotherComparer_UsesItsOwn() {
    var set = new SortedSet<string>(StringComparer.OrdinalIgnoreCase) { "a" };
    var other = new SortedSet<string>(StringComparer.Ordinal) { "a", "A" };

    Assert.That(set.SetEquals(other), Is.True);
    Assert.That(set.IsProperSubsetOf(other), Is.False);
    Assert.That(set.IsSupersetOf(other), Is.True);
    Assert.That(new SortedSet<string>(StringComparer.OrdinalIgnoreCase) { "A" }.IsSubsetOf(new SortedSet<string>(StringComparer.Ordinal) { "a" }), Is.True);
  }

  [Test]
  [Category("EdgeCase")]
  public void SortedSet_ComparedWithASequence_IgnoresRepeats() {
    var set = new SortedSet<int> { 1, 2 };

    Assert.That(set.SetEquals(_Lazy(2, 1, 2, 1)), Is.True);
    Assert.That(set.IsProperSubsetOf(_Lazy(1, 2, 1, 2)), Is.False);
    Assert.That(set.IsProperSubsetOf(_Lazy(1, 2, 3)), Is.True);
    Assert.That(set.IsProperSupersetOf(_Lazy(1, 1, 1)), Is.True);
    Assert.That(set.IsProperSupersetOf(_Lazy()), Is.True);
    Assert.That(set.Overlaps(_Lazy(3, 2)), Is.True);
  }

#if NET20 || NET35

  // .NET up to 11 answers these three wrongly itself

  [Test]
  [Category("EdgeCase")]
  public void SortedSet_ComparedWithARepeatedLastElement_FindsTheMissingOne() {
    var others = Enumerable.Range(2, 13).Concat(new[] { 14 }).ToArray();

    Assert.That(_Ascending(14).SetEquals(others), Is.False);
    Assert.That(_Ascending(14).IsSubsetOf(others), Is.False);
  }

  [Test]
  [Category("EdgeCase")]
  public void SortedSet_ExceptWithOnANewView_RemovesItems() {
    var set = _Ascending(6);
    set.GetViewBetween(2, 5).ExceptWith(new[] { 1, 3 });

    Assert.That(set.ToArray(), Is.EqualTo(new[] { 1, 2, 4, 5, 6 }));
  }

  [Test]
  [Category("EdgeCase")]
  public void SortedSet_ViewComparedWithALargerRange_Answers() {
    var set = _Ascending(6);

    Assert.That(set.GetViewBetween(2, 5).IsSupersetOf(new SortedSet<int> { 1, 2 }), Is.False);
    Assert.That(set.GetViewBetween(2, 3).IsSubsetOf(set.GetViewBetween(1, 2)), Is.False);
  }

#endif

  [Test]
  [Category("HappyPath")]
  public void SortedSet_SetComparer_ComparesTheItems() {
    var comparer = SortedSet<int>.CreateSetComparer();
    var set = new SortedSet<int> { 1, 2, 3 };
    var same = new SortedSet<int>(new Descending()) { 3, 2, 1 };

    Assert.That(comparer.Equals(set, same), Is.True);
    Assert.That(comparer.GetHashCode(set), Is.EqualTo(comparer.GetHashCode(same)));
    Assert.That(comparer.Equals(set, new SortedSet<int> { 1, 2 }), Is.False);
    Assert.That(comparer.Equals(set, null!), Is.False);
    Assert.That(comparer.Equals(null!, null!), Is.True);
    Assert.That(comparer.Equals(SortedSet<int>.CreateSetComparer(EqualityComparer<int>.Default)), Is.True);
  }

  #endregion

  #region TryGetValue

  [Test]
  [Category("HappyPath")]
  public void SortedSet_TryGetValue_ReturnsTheStoredElement() {
    var set = new SortedSet<string>(StringComparer.OrdinalIgnoreCase) { "Ada", "Bob", "Eve" };

    Assert.That(set.TryGetValue("BOB", out var actual), Is.True);
    Assert.That(actual, Is.EqualTo("Bob"));
  }

  [Test]
  [Category("EdgeCase")]
  public void SortedSet_TryGetValue_OnAView_KnowsOnlyItsRange() {
    var view = _Ascending(9).GetViewBetween(3, 6);

    Assert.That(view.TryGetValue(3, out var actual), Is.True);
    Assert.That(actual, Is.EqualTo(3));
    Assert.That(view.TryGetValue(7, out actual), Is.False);
    Assert.That(actual, Is.EqualTo(0));
  }

  #endregion

#if NETFRAMEWORK

  [Test]
  [Category("EdgeCase")]
  public void SortedSet_Serialization_KeepsItemsAndComparer() {
    var formatter = new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter();
    using var stream = new System.IO.MemoryStream();
    formatter.Serialize(stream, new SortedSet<string>(StringComparer.OrdinalIgnoreCase) { "b", null!, "a" });
    stream.Position = 0;
    var copy = (SortedSet<string>)formatter.Deserialize(stream);

    Assert.That(copy.ToArray(), Is.EqualTo(new[] { null, "a", "b" }));
    Assert.That(copy.Add("B"), Is.False);
    Assert.That(copy.Add("C"), Is.True);
  }

#endif

}
