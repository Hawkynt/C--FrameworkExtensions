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

// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Port of System.ObjectModel of .NET 10. .NET Framework 3.0 brought the class in WPF's WindowsBase.dll, 4.0 moved it into System.dll.
#if !SUPPORTS_NOTIFY_COLLECTION_CHANGED

using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace System.Collections.ObjectModel;

/// <summary>
/// Represents a dynamic data collection that provides notifications when items get added or removed, or when the whole list is refreshed.
/// </summary>
/// <typeparam name="T">The type of elements in the collection.</typeparam>
/// <example>
/// <code>
/// var names = new ObservableCollection&lt;string&gt;();
/// names.CollectionChanged += (_, e) => Console.WriteLine($"{e.Action} at {e.NewStartingIndex}");
/// names.Add("Ada"); // Add at 0
/// </code>
/// </example>
[Serializable]
[DebuggerDisplay("Count = {Count}")]
public class ObservableCollection<T> : Collection<T>, INotifyCollectionChanged, INotifyPropertyChanged {

  /// <summary>Ends one <see cref="BlockReentrancy"/> with each call of <see cref="Dispose"/>.</summary>
  [Serializable]
  private sealed class SimpleMonitor(ObservableCollection<T> collection) : IDisposable {

    /// <summary>Carries the count through a serialization, as in .NET.</summary>
    internal int _busyCount;

    [NonSerialized]
    internal ObservableCollection<T> _collection = collection;

    public void Dispose() => --this._collection._blockReentrancyCount;
  }

  /// <summary>Only created when a subclass blocks or for a serialization.</summary>
  private SimpleMonitor? _monitor;

  [NonSerialized]
  private int _blockReentrancyCount;

  /// <summary>
  /// Initializes a new, empty instance of the <see cref="ObservableCollection{T}"/> class.
  /// </summary>
  public ObservableCollection() { }

  /// <summary>
  /// Initializes a new instance of the <see cref="ObservableCollection{T}"/> class that contains copies of the elements of a collection.
  /// </summary>
  /// <param name="collection">The collection from which the elements are copied.</param>
  /// <exception cref="ArgumentNullException"><paramref name="collection"/> is <see langword="null"/>.</exception>
  public ObservableCollection(IEnumerable<T> collection) : base(new List<T>(collection ?? throw new ArgumentNullException(nameof(collection)))) { }

  /// <summary>
  /// Initializes a new instance of the <see cref="ObservableCollection{T}"/> class that contains copies of the elements of a list.
  /// </summary>
  /// <param name="list">The list from which the elements are copied.</param>
  /// <exception cref="ArgumentNullException"><paramref name="list"/> is <see langword="null"/>.</exception>
  public ObservableCollection(List<T> list) : base(new List<T>(list ?? throw new ArgumentNullException(nameof(list)))) { }

  /// <summary>Occurs when an item is added, removed, replaced or moved, or the entire list is refreshed.</summary>
  [field: NonSerialized]
  public virtual event NotifyCollectionChangedEventHandler? CollectionChanged;

  /// <summary>Occurs when a property value changes.</summary>
  [field: NonSerialized]
  protected virtual event PropertyChangedEventHandler? PropertyChanged;

  /// <inheritdoc />
  event PropertyChangedEventHandler? INotifyPropertyChanged.PropertyChanged {
    add => this.PropertyChanged += value;
    remove => this.PropertyChanged -= value;
  }

  /// <summary>Moves the item at one index to another index.</summary>
  /// <param name="oldIndex">The zero-based index of the item to move.</param>
  /// <param name="newIndex">The zero-based index of the item after the move.</param>
  public void Move(int oldIndex, int newIndex) => this.MoveItem(oldIndex, newIndex);

  /// <summary>Removes all items and notifies the listeners.</summary>
  protected override void ClearItems() {
    this.CheckReentrancy();
    base.ClearItems();

    this._OnCountPropertyChanged();
    this._OnIndexerPropertyChanged();
    this.OnCollectionChanged(ObservableCollectionEventArgs.Reset);
  }

  /// <summary>Removes an item and notifies the listeners.</summary>
  /// <param name="index">The zero-based index of the item to remove.</param>
  protected override void RemoveItem(int index) {
    this.CheckReentrancy();
    var removedItem = this[index];
    base.RemoveItem(index);

    this._OnCountPropertyChanged();
    this._OnIndexerPropertyChanged();
    this.OnCollectionChanged(new(NotifyCollectionChangedAction.Remove, (object?)removedItem, index));
  }

  /// <summary>Inserts an item and notifies the listeners.</summary>
  /// <param name="index">The zero-based index at which the item is inserted.</param>
  /// <param name="item">The item to insert.</param>
  protected override void InsertItem(int index, T item) {
    this.CheckReentrancy();
    base.InsertItem(index, item);

    this._OnCountPropertyChanged();
    this._OnIndexerPropertyChanged();
    this.OnCollectionChanged(new(NotifyCollectionChangedAction.Add, (object?)item, index));
  }

  /// <summary>Replaces an item and notifies the listeners.</summary>
  /// <param name="index">The zero-based index of the item to replace.</param>
  /// <param name="item">The new item.</param>
  protected override void SetItem(int index, T item) {
    this.CheckReentrancy();
    var originalItem = this[index];
    base.SetItem(index, item);

    this._OnIndexerPropertyChanged();
    this.OnCollectionChanged(new(NotifyCollectionChangedAction.Replace, (object?)item, (object?)originalItem, index));
  }

  /// <summary>Moves an item and notifies the listeners.</summary>
  /// <param name="oldIndex">The zero-based index of the item to move.</param>
  /// <param name="newIndex">The zero-based index of the item after the move.</param>
  protected virtual void MoveItem(int oldIndex, int newIndex) {
    this.CheckReentrancy();
    var movedItem = this[oldIndex];
    base.RemoveItem(oldIndex);
    base.InsertItem(newIndex, movedItem);

    this._OnIndexerPropertyChanged();
    this.OnCollectionChanged(new(NotifyCollectionChangedAction.Move, (object?)movedItem, newIndex, oldIndex));
  }

  /// <summary>Raises the <see cref="PropertyChanged"/> event.</summary>
  /// <param name="e">The arguments of the event.</param>
  protected virtual void OnPropertyChanged(PropertyChangedEventArgs e) => this.PropertyChanged?.Invoke(this, e);

  /// <summary>Raises the <see cref="CollectionChanged"/> event; until it returns, <see cref="CheckReentrancy"/> guards the collection.</summary>
  /// <param name="e">The arguments of the event.</param>
  protected virtual void OnCollectionChanged(NotifyCollectionChangedEventArgs e) {
    var handler = this.CollectionChanged;
    if (handler == null)
      return;

    // not BlockReentrancy(): that would allocate the monitor
    ++this._blockReentrancyCount;
    try {
      handler(this, e);
    } finally {
      --this._blockReentrancyCount;
    }
  }

  /// <summary>Disallows reentrant attempts to change this collection until the result is disposed.</summary>
  /// <returns>An object whose disposal ends the block.</returns>
  protected IDisposable BlockReentrancy() {
    ++this._blockReentrancyCount;
    return this._EnsureMonitor();
  }

  /// <summary>Checks for reentrant attempts to change this collection.</summary>
  /// <exception cref="InvalidOperationException">The collection is changed while a change is still being notified to more than one listener.</exception>
  protected void CheckReentrancy() {
    if (this._blockReentrancyCount <= 0)
      return;

    // a single listener may change the collection: there is no later one for which the arguments would be outdated
    if (this.CollectionChanged?.GetInvocationList().Length > 1)
      throw new InvalidOperationException("Cannot change ObservableCollection during a CollectionChanged event.");
  }

  private void _OnCountPropertyChanged() => this.OnPropertyChanged(ObservableCollectionEventArgs.Count);

  private void _OnIndexerPropertyChanged() => this.OnPropertyChanged(ObservableCollectionEventArgs.Indexer);

  private SimpleMonitor _EnsureMonitor() => this._monitor ??= new(this);

  [OnSerializing]
  private void _OnSerializing(StreamingContext context) => this._EnsureMonitor()._busyCount = this._blockReentrancyCount;

  [OnDeserialized]
  private void _OnDeserialized(StreamingContext context) {
    if (this._monitor == null)
      return;

    this._blockReentrancyCount = this._monitor._busyCount;
    this._monitor._collection = this;
  }

}

/// <summary>The event arguments that are the same for every collection and element type.</summary>
internal static class ObservableCollectionEventArgs {
  internal static readonly PropertyChangedEventArgs Count = new("Count");
  internal static readonly PropertyChangedEventArgs Indexer = new("Item[]");
  internal static readonly NotifyCollectionChangedEventArgs Reset = new(NotifyCollectionChangedAction.Reset);
}

#endif
