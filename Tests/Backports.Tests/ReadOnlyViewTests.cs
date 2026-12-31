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
using System.Collections.ObjectModel;
using NUnit.Framework;

namespace Backports.Tests;

/// <summary>
/// The framework's own classes implement the read-only interfaces from .NET 4.5 on; before, a wrapper has to stand in.
/// <see cref="PlainList{T}"/> and <see cref="PlainCollection{T}"/> implement them nowhere, so the wrapper is tested on every target.
/// </summary>
[TestFixture]
[Category("Unit")]
[Category("Backports")]
[Category("ReadOnlyCollections")]
public class ReadOnlyViewTests {

  #region helpers

  private class PlainCollection<T>(ICollection<T> items) : ICollection<T> {
    public int Count => items.Count;
    public bool IsReadOnly => false;
    public void Add(T item) => items.Add(item);
    public void Clear() => items.Clear();
    public bool Contains(T item) => items.Contains(item);
    public void CopyTo(T[] array, int arrayIndex) => items.CopyTo(array, arrayIndex);
    public bool Remove(T item) => items.Remove(item);
    public IEnumerator<T> GetEnumerator() => items.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => this.GetEnumerator();
  }

  private sealed class PlainList<T>(IList<T> items) : PlainCollection<T>(items), IList<T> {
    public T this[int index] {
      get => items[index];
      set => items[index] = value;
    }

    public int IndexOf(T item) => items.IndexOf(item);
    public void Insert(int index, T item) => items.Insert(index, item);
    public void RemoveAt(int index) => items.RemoveAt(index);
  }

  private static T[] _Drain<T>(IEnumerable<T> items) {
    var result = new List<T>();
    foreach (var item in items)
      result.Add(item);

    return result.ToArray();
  }

  private static void _AssertList<T>(IReadOnlyList<T> view, params T[] expected) {
    _AssertCollection(view, expected);
    for (var i = 0; i < expected.Length; ++i)
      Assert.That(view[i], Is.EqualTo(expected[i]));
  }

  private static void _AssertCollection<T>(IReadOnlyCollection<T> view, params T[] expected) {
    Assert.That(view.Count, Is.EqualTo(expected.Length));
    Assert.That(_Drain(view), Is.EqualTo(expected));

    var untyped = new List<object>();
    foreach (var item in (IEnumerable)view)
      untyped.Add(item);

    Assert.That(untyped.Count, Is.EqualTo(expected.Length));
  }

  private static void _AssertSameWhereNative(object view, object source) {
#if SUPPORTS_READ_ONLY_COLLECTIONS
    Assert.That(ReferenceEquals(view, source), Is.True, "the framework's class implements the interface, nothing is to be allocated");
#else
    Assert.That(ReferenceEquals(view, source), Is.False);
#endif
  }

  #endregion

  #region AsReadOnlyList

  [Test]
  [Category("HappyPath")]
  public void AsReadOnlyList_Array_ShowsTheItems() {
    int[] source = [1, 2, 3];
    var view = source.AsReadOnlyList();
    _AssertList(view, 1, 2, 3);
    _AssertSameWhereNative(view, source);
  }

  [Test]
  [Category("HappyPath")]
  public void AsReadOnlyList_List_ShowsTheItems() {
    List<string> source = ["a", null, "c"];
    var view = source.AsReadOnlyList();
    _AssertList(view, "a", null, "c");
    _AssertSameWhereNative(view, source);
  }

  [Test]
  [Category("HappyPath")]
  public void AsReadOnlyList_CollectionAndReadOnlyCollection_ShowTheItems() {
    var collection = new Collection<int> { 4, 5 };
    var view = collection.AsReadOnlyList();
    _AssertList(view, 4, 5);
    _AssertSameWhereNative(view, collection);

    var readOnly = new ReadOnlyCollection<int>(collection);
    view = readOnly.AsReadOnlyList();
    _AssertList(view, 4, 5);
    _AssertSameWhereNative(view, readOnly);
  }

  [Test]
  [Category("EdgeCase")]
  public void AsReadOnlyList_Empty_HasNoItems() {
    _AssertList(new int[0].AsReadOnlyList());
    _AssertList(new List<string>().AsReadOnlyList());
    _AssertList(new PlainList<int>(new List<int>()).AsReadOnlyList());
  }

  [Test]
  [Category("HappyPath")]
  public void AsReadOnlyList_FollowsLaterChanges() {
    List<int> inner = [1, 2];
    var views = new[] { inner.AsReadOnlyList(), new PlainList<int>(inner).AsReadOnlyList() };
    inner.Add(3);
    inner[0] = 9;
    foreach (var view in views)
      _AssertList(view, 9, 2, 3);
  }

  [Test]
  [Category("EdgeCase")]
  public void AsReadOnlyList_OfAView_IsTheView() {
    var view = new PlainList<int>(new List<int> { 1 }).AsReadOnlyList();
    Assert.That(ReferenceEquals(((IList<int>)view).AsReadOnlyList(), view), Is.True);
    Assert.That(ReferenceEquals(((IList<int>)view).AsReadOnlyCollection(), view), Is.True);
  }

  [Test]
  [Category("Exception")]
  public void AsReadOnlyList_Null_ThrowsArgumentNullException() {
    Assert.Throws<ArgumentNullException>(() => ((IList<int>)null).AsReadOnlyList());
    Assert.Throws<ArgumentNullException>(() => ((List<int>)null).AsReadOnlyList());
    Assert.Throws<ArgumentNullException>(() => ((int[])null).AsReadOnlyList());
  }

  [Test]
  [Category("Exception")]
  [TestCase(-1)]
  [TestCase(2)]
  [TestCase(int.MinValue)]
  [TestCase(int.MaxValue)]
  public void AsReadOnlyList_IndexOutside_ThrowsArgumentOutOfRangeException(int index) {
    List<int> source = [1, 2];
    Assert.Throws<ArgumentOutOfRangeException>(() => _ = source.AsReadOnlyList()[index]);
    Assert.Throws<ArgumentOutOfRangeException>(() => _ = new PlainList<int>(source).AsReadOnlyList()[index]);
  }

  [Test]
  [Category("Exception")]
  public void AsReadOnlyList_ChangedWhileEnumerating_ThrowsInvalidOperationException() {
    List<int> source = [1, 2];
    foreach (var view in new[] { source.AsReadOnlyList(), new PlainList<int>(source).AsReadOnlyList() }) {
      using var enumerator = view.GetEnumerator();
      Assert.That(enumerator.MoveNext(), Is.True);
      source.Add(3);
      Assert.Throws<InvalidOperationException>(() => enumerator.MoveNext());
    }
  }

  #endregion

  #region AsReadOnlyCollection

  [Test]
  [Category("HappyPath")]
  public void AsReadOnlyCollection_ArrayAndList_ShowTheItems() {
    int[] array = [1, 2];
    var view = array.AsReadOnlyCollection();
    _AssertCollection(view, 1, 2);
    _AssertSameWhereNative(view, array);

    List<int> list = [3];
    view = list.AsReadOnlyCollection();
    _AssertCollection(view, 3);
    _AssertSameWhereNative(view, list);
  }

  [Test]
  [Category("HappyPath")]
  public void AsReadOnlyCollection_SetAndDictionary_ShowTheItems() {
    _AssertCollection(new HashSet<int> { 7 }.AsReadOnlyCollection(), 7);

    var dictionary = new Dictionary<string, int> { { "one", 1 } };
    _AssertCollection(dictionary.AsReadOnlyCollection(), new KeyValuePair<string, int>("one", 1));
    _AssertCollection(dictionary.Keys.AsReadOnlyCollection(), "one");
    _AssertCollection(dictionary.Values.AsReadOnlyCollection(), 1);

    var linked = new LinkedList<int>();
    linked.AddLast(1);
    linked.AddLast(2);
    _AssertCollection(linked.AsReadOnlyCollection(), 1, 2);
  }

  [Test]
  [Category("EdgeCase")]
  public void AsReadOnlyCollection_FollowsLaterChanges() {
    var inner = new LinkedList<int>();
    var view = new PlainCollection<int>(inner).AsReadOnlyCollection();
    _AssertCollection(view);
    inner.AddLast(5);
    _AssertCollection(view, 5);
  }

  [Test]
  [Category("EdgeCase")]
  public void AsReadOnlyCollection_OfAList_KeepsTheIndexer() {
    var view = new PlainList<int>(new List<int> { 1, 2 }).AsReadOnlyCollection();
    Assert.That(view, Is.InstanceOf<IReadOnlyList<int>>());
    _AssertList((IReadOnlyList<int>)view, 1, 2);
  }

  [Test]
  [Category("EdgeCase")]
  public void AsReadOnlyCollection_OfAView_IsTheView() {
    var view = new PlainCollection<int>(new LinkedList<int>()).AsReadOnlyCollection();
    Assert.That(ReferenceEquals(((ICollection<int>)view).AsReadOnlyCollection(), view), Is.True);
  }

  [Test]
  [Category("Exception")]
  public void AsReadOnlyCollection_Null_ThrowsArgumentNullException() {
    Assert.Throws<ArgumentNullException>(() => ((ICollection<int>)null).AsReadOnlyCollection());
    Assert.Throws<ArgumentNullException>(() => ((HashSet<int>)null).AsReadOnlyCollection());
  }

  #endregion

  #region the wrapper as ICollection<T>

  [Test]
  [Category("Exception")]
  public void Wrapper_AsCollection_ReadsButRefusesChanges() {
    List<int> inner = [1, 2];
    foreach (var view in new[] { (ICollection<int>)new PlainList<int>(inner).AsReadOnlyList(), (ICollection<int>)new PlainCollection<int>(inner).AsReadOnlyCollection() }) {
      Assert.That(view.IsReadOnly, Is.True);
      Assert.That(view.Contains(2), Is.True);
      Assert.That(view.Contains(3), Is.False);

      var copy = new int[3];
      view.CopyTo(copy, 1);
      Assert.That(copy, Is.EqualTo(new[] { 0, 1, 2 }));

      Assert.Throws<NotSupportedException>(() => view.Add(3));
      Assert.Throws<NotSupportedException>(() => view.Remove(1));
      Assert.Throws<NotSupportedException>(() => view.Clear());
    }

    Assert.That(inner, Is.EqualTo(new[] { 1, 2 }));
  }

  #endregion

}
