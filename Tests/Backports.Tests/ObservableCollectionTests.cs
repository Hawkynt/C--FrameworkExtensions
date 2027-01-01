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
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using NUnit.Framework;
using CategoryAttribute = NUnit.Framework.CategoryAttribute;

namespace Backports.Tests;

[TestFixture]
[Category("Unit")]
[Category("Backports")]
[Category("ObservableCollection")]
public class ObservableCollectionTests {

  #region Helpers

  /// <summary>Opens the protected members.</summary>
  private sealed class Shelf : ObservableCollection<string> {
    public Shelf(params string[] items) : base(new List<string>(items)) { }

    public IDisposable Block() => this.BlockReentrancy();
  }

  /// <summary>Writes the notifications of a collection down in their order.</summary>
  private static List<string> _Record(object collection) {
    var result = new List<string>();
    ((INotifyPropertyChanged)collection).PropertyChanged += (s, e) => {
      Assert.That(s, Is.SameAs(collection));
      result.Add(e.PropertyName);
    };
    ((INotifyCollectionChanged)collection).CollectionChanged += (s, e) => {
      Assert.That(s, Is.SameAs(collection));
      result.Add($"{e.Action} {_Text(e.OldItems)}@{e.OldStartingIndex} {_Text(e.NewItems)}@{e.NewStartingIndex}");
    };
    return result;
  }

  private static string _Text(System.Collections.IList items) {
    if (items == null)
      return "-";

    var texts = new List<string>();
    foreach (var item in items)
      texts.Add(item?.ToString() ?? "null");

    return string.Join(",", texts.ToArray());
  }

  #endregion

  #region Construction

  [Test]
  [Category("HappyPath")]
  public void Constructor_CopiesTheItems() {
    var list = new List<string> { "a", null };
    var fromList = new ObservableCollection<string>(list);
    var fromSequence = new ObservableCollection<string>((IEnumerable<string>)list);
    list.Add("c");

    Assert.That(new ObservableCollection<string>(), Is.Empty);
    Assert.That(fromList, Is.EqualTo(new[] { "a", null }));
    Assert.That(fromSequence, Is.EqualTo(new[] { "a", null }));
  }

  [Test]
  [Category("Exception")]
  public void Constructor_Null_Throws() {
    Assert.That(Assert.Throws<ArgumentNullException>(() => _ = new ObservableCollection<int>((List<int>)null)).ParamName, Is.EqualTo("list"));
    Assert.That(Assert.Throws<ArgumentNullException>(() => _ = new ObservableCollection<int>((IEnumerable<int>)null)).ParamName, Is.EqualTo("collection"));
    Assert.That(Assert.Throws<ArgumentNullException>(() => _ = new ReadOnlyObservableCollection<int>(null)).ParamName, Is.EqualTo("list"));
  }

  #endregion

  #region Notifications

  [Test]
  [Category("HappyPath")]
  public void Changes_NotifyPropertiesFirstThenTheCollection() {
    var shelf = new Shelf("a", "b");
    var log = _Record(shelf);

    shelf.Add(null);
    shelf.Insert(0, "x");
    shelf[1] = "y";
    shelf.Move(0, 3);
    shelf.Remove("b");
    shelf.Remove("missing");
    shelf.RemoveAt(0);
    shelf.Clear();

    Assert.That(log, Is.EqualTo(new[] {
      "Count", "Item[]", "Add -@-1 null@2",
      "Count", "Item[]", "Add -@-1 x@0",
      "Item[]", "Replace a@1 y@1",
      "Item[]", "Move x@0 x@3",
      "Count", "Item[]", "Remove b@1 -@-1",
      "Count", "Item[]", "Remove y@0 -@-1",
      "Count", "Item[]", "Reset -@-1 -@-1"
    }));
  }

  [Test]
  [Category("HappyPath")]
  public void Move_PutsTheItemAtItsNewIndex() {
    var shelf = new Shelf("a", "b", "c");
    shelf.Move(0, 2);
    Assert.That(shelf, Is.EqualTo(new[] { "b", "c", "a" }));

    shelf.Move(2, 0);
    shelf.Move(1, 1);
    Assert.That(shelf, Is.EqualTo(new[] { "a", "b", "c" }));
  }

  [Test]
  [Category("Exception")]
  [TestCase(-1)]
  [TestCase(2)]
  public void Changes_AtAWrongIndex_ThrowAndNotifyNobody(int index) {
    var shelf = new Shelf("a", "b");
    var log = _Record(shelf);

    Assert.Throws<ArgumentOutOfRangeException>(() => shelf.RemoveAt(index));
    Assert.Throws<ArgumentOutOfRangeException>(() => shelf[index] = "x");
    Assert.Throws<ArgumentOutOfRangeException>(() => shelf.Move(index, 0));
    Assert.Throws<ArgumentOutOfRangeException>(() => shelf.Insert(index < 0 ? index : index + 1, "x"));

    Assert.That(log, Is.Empty);
    Assert.That(shelf, Is.EqualTo(new[] { "a", "b" }));
  }

  #endregion

  #region Reentrancy

  [Test]
  [Category("EdgeCase")]
  public void Change_FromTheOnlyListener_IsAllowed() {
    var shelf = new Shelf();
    shelf.CollectionChanged += (_, _) => {
      if (shelf.Count < 3)
        shelf.Add("again");
    };

    shelf.Add("first");

    Assert.That(shelf, Is.EqualTo(new[] { "first", "again", "again" }));
  }

  [Test]
  [Category("Exception")]
  public void Change_FromOneOfSeveralListeners_ThrowsAndLeavesTheCollectionUsable() {
    var shelf = new Shelf();
    NotifyCollectionChangedEventHandler intruder = (_, _) => shelf.Add("again");
    shelf.CollectionChanged += intruder;
    shelf.CollectionChanged += (_, _) => { };

    Assert.Throws<InvalidOperationException>(() => shelf.Add("first"));
    Assert.That(shelf, Is.EqualTo(new[] { "first" }));

    shelf.CollectionChanged -= intruder;
    shelf.Add("second");
    Assert.That(shelf, Is.EqualTo(new[] { "first", "second" }));
  }

  [Test]
  [Category("EdgeCase")]
  public void BlockReentrancy_Nested_HoldsUntilTheLastIsDisposed() {
    var shelf = new Shelf();
    shelf.CollectionChanged += (_, _) => { };
    shelf.CollectionChanged += (_, _) => { };

    var outer = shelf.Block();
    var inner = shelf.Block();
    Assert.Throws<InvalidOperationException>(() => shelf.Add("x"));
    inner.Dispose();
    Assert.Throws<InvalidOperationException>(() => shelf.Clear());
    outer.Dispose();

    shelf.Add("x");
    Assert.That(shelf.Count, Is.EqualTo(1));
  }

  #endregion

  #region ReadOnlyObservableCollection

  [Test]
  [Category("HappyPath")]
  public void ReadOnly_ShowsAndNotifiesTheChangesOfItsCollection() {
    var shelf = new Shelf("a");
    var view = new ReadOnlyObservableCollection<string>(shelf);
    var log = _Record(view);

    shelf.Add("b");
    shelf[0] = "c";

    Assert.That(view, Is.EqualTo(new[] { "c", "b" }));
    Assert.That(log, Is.EqualTo(new[] { "Count", "Item[]", "Add -@-1 b@1", "Item[]", "Replace a@0 c@0" }));
    Assert.Throws<NotSupportedException>(() => ((IList<string>)view).Add("d"));
  }

#if !NET20 && !NET35

  [Test]
  [Category("HappyPath")]
  public void ReadOnly_Empty_IsOneEmptyInstance() {
    ReadOnlyObservableCollection<string> empty = ReadOnlyObservableCollection<string>.Empty;

    Assert.That(empty, Is.Empty);
    Assert.That(ReadOnlyObservableCollection<string>.Empty, Is.SameAs(empty));
    Assert.That(ReadOnlyCollection<string>.Empty, Is.Empty);
  }

#endif

  #endregion

#if NETFRAMEWORK

  [Serializable]
  private sealed class Label {
    public string Text;
  }

  [Test]
  [Category("EdgeCase")]
  public void Serialization_KeepsTheItemsButNotTheListeners() {
    var source = new ObservableCollection<Label> { new() { Text = "a" } };
    source.CollectionChanged += (_, _) => Assert.Fail("The listener belongs to the original.");

    var formatter = new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter();
    using var stream = new System.IO.MemoryStream();
    formatter.Serialize(stream, source);
    stream.Position = 0;
    var copy = (ObservableCollection<Label>)formatter.Deserialize(stream);
    copy.Add(new() { Text = "b" });

    Assert.That(copy.Count, Is.EqualTo(2));
    Assert.That(copy[0].Text, Is.EqualTo("a"));
  }

#endif

}
