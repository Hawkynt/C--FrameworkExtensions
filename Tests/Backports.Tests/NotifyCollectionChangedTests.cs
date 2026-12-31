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
using System.Collections.Specialized;
using NUnit.Framework;

namespace Backports.Tests;

[TestFixture]
[Category("Unit")]
[Category("Backports")]
[Category("NotifyCollectionChanged")]
public class NotifyCollectionChangedTests {

  #region Event

  private sealed class Shelf : INotifyCollectionChanged {
    private readonly List<string> _items = [];

    public event NotifyCollectionChangedEventHandler CollectionChanged;

    public void Add(string item) {
      this._items.Add(item);
      this.CollectionChanged?.Invoke(this, new(NotifyCollectionChangedAction.Add, item, this._items.Count - 1));
    }
  }

  [Test]
  [Category("HappyPath")]
  public void INotifyCollectionChanged_Raised_ReachesTheSubscriberUntilItLeaves() {
    var shelf = new Shelf();
    var received = new List<NotifyCollectionChangedEventArgs>();
    object sender = null;
    NotifyCollectionChangedEventHandler handler = (s, e) => {
      sender = s;
      received.Add(e);
    };

    INotifyCollectionChanged source = shelf;
    source.CollectionChanged += handler;
    shelf.Add("a");
    shelf.Add("b");
    source.CollectionChanged -= handler;
    shelf.Add("c");

    Assert.That(sender, Is.SameAs(shelf));
    Assert.That(received.Count, Is.EqualTo(2));
    _AssertArgs(received[1], NotifyCollectionChangedAction.Add, ["b"], 1, null, -1);
  }

  [Test]
  [Category("HappyPath")]
  [TestCase(NotifyCollectionChangedAction.Add, 0)]
  [TestCase(NotifyCollectionChangedAction.Remove, 1)]
  [TestCase(NotifyCollectionChangedAction.Replace, 2)]
  [TestCase(NotifyCollectionChangedAction.Move, 3)]
  [TestCase(NotifyCollectionChangedAction.Reset, 4)]
  public void NotifyCollectionChangedAction_HasTheFrameworksValue(NotifyCollectionChangedAction action, int expected)
    => Assert.That((int)action, Is.EqualTo(expected));

  #endregion

  #region Reset

  [Test]
  [Category("HappyPath")]
  public void Reset_CarriesNoItemsAndNoIndex() {
    _AssertArgs(new(NotifyCollectionChangedAction.Reset), NotifyCollectionChangedAction.Reset, null, -1, null, -1);
    _AssertArgs(new(NotifyCollectionChangedAction.Reset, (object)null), NotifyCollectionChangedAction.Reset, null, -1, null, -1);
    _AssertArgs(new(NotifyCollectionChangedAction.Reset, (object)null, -1), NotifyCollectionChangedAction.Reset, null, -1, null, -1);
    _AssertArgs(new(NotifyCollectionChangedAction.Reset, (IList)null), NotifyCollectionChangedAction.Reset, null, -1, null, -1);
    _AssertArgs(new(NotifyCollectionChangedAction.Reset, (IList)null, -1), NotifyCollectionChangedAction.Reset, null, -1, null, -1);
  }

  [Test]
  [Category("Exception")]
  public void Reset_WithItemOrIndex_ThrowsArgumentException() {
    _AssertThrows("action", () => new(NotifyCollectionChangedAction.Reset, "a"));
    _AssertThrows("action", () => new(NotifyCollectionChangedAction.Reset, (object)null, 0));
    _AssertThrows("action", () => new(NotifyCollectionChangedAction.Reset, new[] { "a" }));
    _AssertThrows("action", () => new(NotifyCollectionChangedAction.Reset, (IList)null, 0));
  }

  #endregion

  #region Add And Remove

  [Test]
  [Category("HappyPath")]
  [TestCase("a")]
  [TestCase(null)]
  public void AddAndRemove_SingleItem_FillTheirOwnSide(string item) {
    _AssertArgs(new(NotifyCollectionChangedAction.Add, (object)item), NotifyCollectionChangedAction.Add, [item], -1, null, -1);
    _AssertArgs(new(NotifyCollectionChangedAction.Add, (object)item, 3), NotifyCollectionChangedAction.Add, [item], 3, null, -1);
    _AssertArgs(new(NotifyCollectionChangedAction.Remove, (object)item), NotifyCollectionChangedAction.Remove, null, -1, [item], -1);
    _AssertArgs(new(NotifyCollectionChangedAction.Remove, (object)item, 3), NotifyCollectionChangedAction.Remove, null, -1, [item], 3);
  }

  [Test]
  [Category("HappyPath")]
  public void AddAndRemove_SeveralItems_FillTheirOwnSide() {
    var items = new[] { "a", null, "c" };

    _AssertArgs(new(NotifyCollectionChangedAction.Add, items), NotifyCollectionChangedAction.Add, items, -1, null, -1);
    _AssertArgs(new(NotifyCollectionChangedAction.Add, items, 0), NotifyCollectionChangedAction.Add, items, 0, null, -1);
    _AssertArgs(new(NotifyCollectionChangedAction.Remove, items), NotifyCollectionChangedAction.Remove, null, -1, items, -1);
    _AssertArgs(new(NotifyCollectionChangedAction.Remove, items, 7), NotifyCollectionChangedAction.Remove, null, -1, items, 7);
  }

  [Test]
  [Category("EdgeCase")]
  public void Add_NoItems_IsAnEmptyList()
    => _AssertArgs(new(NotifyCollectionChangedAction.Add, new string[0], 0), NotifyCollectionChangedAction.Add, [], 0, null, -1);

  [Test]
  [Category("Exception")]
  [TestCase(NotifyCollectionChangedAction.Add)]
  [TestCase(NotifyCollectionChangedAction.Remove)]
  public void AddAndRemove_WrongList_Throw(NotifyCollectionChangedAction action) {
    var exception = Assert.Throws<ArgumentNullException>(() => _ = new NotifyCollectionChangedEventArgs(action, (IList)null));
    Assert.That(exception.ParamName, Is.EqualTo("changedItems"));

    // An ArgumentOutOfRangeException on current .NET, a plain ArgumentException on .NET Framework.
    _AssertThrows("startingIndex", () => new(action, new[] { "a" }, -2));
  }

  #endregion

  #region Replace

  [Test]
  [Category("HappyPath")]
  public void Replace_FillsBothSidesWithOneIndex() {
    string[] now = ["b", "c"];
    string[] before = ["a"];

    _AssertArgs(new(NotifyCollectionChangedAction.Replace, "b", "a"), NotifyCollectionChangedAction.Replace, ["b"], -1, ["a"], -1);
    _AssertArgs(new(NotifyCollectionChangedAction.Replace, "b", "a", 2), NotifyCollectionChangedAction.Replace, ["b"], 2, ["a"], 2);
    _AssertArgs(new(NotifyCollectionChangedAction.Replace, now, before), NotifyCollectionChangedAction.Replace, now, -1, before, -1);
    _AssertArgs(new(NotifyCollectionChangedAction.Replace, now, before, 2), NotifyCollectionChangedAction.Replace, now, 2, before, 2);
  }

  [Test]
  [Category("Exception")]
  public void Replace_NullList_ThrowsArgumentNullException() {
    string[] items = ["a"];

    var newItems = Assert.Throws<ArgumentNullException>(() => _ = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, null, items));
    Assert.That(newItems.ParamName, Is.EqualTo("newItems"));

    var oldItems = Assert.Throws<ArgumentNullException>(() => _ = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, items, null));
    Assert.That(oldItems.ParamName, Is.EqualTo("oldItems"));
  }

  #endregion

  #region Move

  [Test]
  [Category("HappyPath")]
  public void Move_HasTheItemsOnBothSidesWithTheirIndexes() {
    string[] items = ["a", "b"];

    _AssertArgs(new(NotifyCollectionChangedAction.Move, "a", 4, 1), NotifyCollectionChangedAction.Move, ["a"], 4, ["a"], 1);
    _AssertArgs(new(NotifyCollectionChangedAction.Move, items, 0, 5), NotifyCollectionChangedAction.Move, items, 0, items, 5);
    _AssertArgs(new(NotifyCollectionChangedAction.Move, (IList)null, 0, 5), NotifyCollectionChangedAction.Move, null, 0, null, 5);
  }

  [Test]
  [Category("Exception")]
  public void Move_NegativeIndex_ThrowsArgumentException() {
    _AssertThrows("index", () => new(NotifyCollectionChangedAction.Move, "a", -1, 0));
    _AssertThrows("index", () => new(NotifyCollectionChangedAction.Move, new[] { "a" }, -1, 0));
  }

  #endregion

  #region Wrong Action

  [Test]
  [Category("Exception")]
  public void Constructor_ActionOfAnotherConstructor_ThrowsArgumentException() {
    string[] items = ["a"];

    _AssertThrows("action", () => new(NotifyCollectionChangedAction.Add));
    _AssertThrows("action", () => new(NotifyCollectionChangedAction.Replace, "a"));
    _AssertThrows("action", () => new(NotifyCollectionChangedAction.Move, "a", 0));
    _AssertThrows("action", () => new(NotifyCollectionChangedAction.Replace, items));
    _AssertThrows("action", () => new(NotifyCollectionChangedAction.Move, items, 0));
    _AssertThrows("action", () => new(NotifyCollectionChangedAction.Add, "b", "a"));
    _AssertThrows("action", () => new(NotifyCollectionChangedAction.Reset, items, items));
    _AssertThrows("action", () => new(NotifyCollectionChangedAction.Replace, "a", 1, 0));
    _AssertThrows("action", () => new(NotifyCollectionChangedAction.Replace, items, 1, 0));
    _AssertThrows("action", () => new((NotifyCollectionChangedAction)5));
    _AssertThrows("action", () => new((NotifyCollectionChangedAction)(-1), "a"));
  }

  #endregion

  #region Item Lists

  [Test]
  [Category("EdgeCase")]
  public void ItemLists_AreReadOnly() {
    IList[] lists = [
      new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, "a").NewItems,
      new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, new ArrayList { "a" }).NewItems
    ];

    foreach (var list in lists) {
      Assert.That(list.IsReadOnly, Is.True);
      Assert.That(list.IsFixedSize, Is.True);
      Assert.Throws<NotSupportedException>(() => list[0] = "x");
      Assert.Throws<NotSupportedException>(() => list.Add("x"));
      Assert.Throws<NotSupportedException>(() => list.Insert(0, "x"));
      Assert.Throws<NotSupportedException>(() => list.Remove("a"));
      Assert.Throws<NotSupportedException>(() => list.RemoveAt(0));
      Assert.Throws<NotSupportedException>(list.Clear);
      Assert.That(list[0], Is.EqualTo("a"));
    }
  }

  [Test]
  [Category("EdgeCase")]
  public void ItemLists_FindAndCopyTheirItems() {
    IList[] lists = [
      new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, "a").NewItems,
      new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, new ArrayList { "a" }).NewItems
    ];

    foreach (var list in lists) {
      Assert.That(list.Contains("a"), Is.True);
      Assert.That(list.Contains(null), Is.False);
      Assert.That(list.IndexOf("a"), Is.EqualTo(0));
      Assert.That(list.IndexOf("b"), Is.EqualTo(-1));

      var target = new object[3];
      list.CopyTo(target, 1);
      Assert.That(target, Is.EqualTo(new object[] { null, "a", null }));
      Assert.Throws<ArgumentNullException>(() => list.CopyTo(null, 0));
      Assert.That(() => list.CopyTo(target, 3), Throws.InstanceOf<ArgumentException>());
      Assert.That(() => list.CopyTo(target, -1), Throws.InstanceOf<ArgumentOutOfRangeException>());
    }
  }

  [Test]
  [Category("EdgeCase")]
  public void ItemLists_ShowLaterChangesOfTheListTheyWereMadeFrom() {
    var items = new ArrayList { "a" };
    var args = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, items);

    items.Add("b");

    Assert.That(args.NewItems.Count, Is.EqualTo(2));
    Assert.That(args.NewItems[1], Is.EqualTo("b"));
  }

  #endregion

  private static void _AssertArgs(NotifyCollectionChangedEventArgs actual, NotifyCollectionChangedAction action, string[] newItems, int newIndex, string[] oldItems, int oldIndex) {
    Assert.That(actual.Action, Is.EqualTo(action));
    Assert.That(actual.NewStartingIndex, Is.EqualTo(newIndex));
    Assert.That(actual.OldStartingIndex, Is.EqualTo(oldIndex));
    _AssertItems(actual.NewItems, newItems);
    _AssertItems(actual.OldItems, oldItems);
  }

  private static void _AssertItems(IList actual, string[] expected) {
    if (expected == null) {
      Assert.That(actual, Is.Null);
      return;
    }

    Assert.That(actual, Is.Not.Null);
    Assert.That(actual.Count, Is.EqualTo(expected.Length));

    var index = 0;
    foreach (var item in actual) {
      Assert.That(item, Is.EqualTo(expected[index]));
      Assert.That(actual[index], Is.EqualTo(expected[index]));
      ++index;
    }

    Assert.That(index, Is.EqualTo(expected.Length));
  }

  private static void _AssertThrows(string parameterName, Func<NotifyCollectionChangedEventArgs> create) {
    var exception = Assert.Catch<ArgumentException>(() => create());
    Assert.That(exception.ParamName, Is.EqualTo(parameterName));
  }

}
