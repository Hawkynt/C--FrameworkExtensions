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

#if !SUPPORTS_NOTIFY_COLLECTION_CHANGED

using System.Diagnostics.CodeAnalysis;

namespace System.Collections.Specialized;

/// <summary>
/// Provides data for the <see cref="INotifyCollectionChanged.CollectionChanged"/> event.
/// </summary>
/// <example>
/// <code>
/// var args = new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, "item", 3);
/// Console.WriteLine($"{args.Action}: {args.NewItems[0]} at {args.NewStartingIndex}");
/// </code>
/// </example>
public class NotifyCollectionChangedEventArgs : EventArgs {

  /// <summary>
  /// Initializes a new instance of the <see cref="NotifyCollectionChangedEventArgs"/> class that describes a <see cref="NotifyCollectionChangedAction.Reset"/> change.
  /// </summary>
  /// <param name="action">The action that caused the event; must be <see cref="NotifyCollectionChangedAction.Reset"/>.</param>
  /// <exception cref="ArgumentException"><paramref name="action"/> is another action.</exception>
  public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action) {
    _RequireAction(action, NotifyCollectionChangedAction.Reset);

    this.Action = action;
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="NotifyCollectionChangedEventArgs"/> class that describes a one-item change.
  /// </summary>
  /// <param name="action">The action that caused the event: <see cref="NotifyCollectionChangedAction.Reset"/>, <see cref="NotifyCollectionChangedAction.Add"/> or <see cref="NotifyCollectionChangedAction.Remove"/>.</param>
  /// <param name="changedItem">The item that is affected by the change; <see langword="null"/> for a reset.</param>
  /// <exception cref="ArgumentException"><paramref name="action"/> is another action, or a reset has an item.</exception>
  public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, object? changedItem) : this(action, changedItem, -1) { }

  /// <summary>
  /// Initializes a new instance of the <see cref="NotifyCollectionChangedEventArgs"/> class that describes a one-item change at an index.
  /// </summary>
  /// <param name="action">The action that caused the event: <see cref="NotifyCollectionChangedAction.Reset"/>, <see cref="NotifyCollectionChangedAction.Add"/> or <see cref="NotifyCollectionChangedAction.Remove"/>.</param>
  /// <param name="changedItem">The item that is affected by the change; <see langword="null"/> for a reset.</param>
  /// <param name="index">The index where the change occurred; -1 for a reset.</param>
  /// <exception cref="ArgumentException"><paramref name="action"/> is another action, or a reset has an item or an index.</exception>
  public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, object? changedItem, int index) {
    switch (action) {
      case NotifyCollectionChangedAction.Reset:
        _RequireEmptyReset(changedItem, index);
        break;
      case NotifyCollectionChangedAction.Add:
        this.NewItems = new SingleItemReadOnlyList(changedItem);
        this.NewStartingIndex = index;
        break;
      case NotifyCollectionChangedAction.Remove:
        this.OldItems = new SingleItemReadOnlyList(changedItem);
        this.OldStartingIndex = index;
        break;
      default:
        _ThrowNoResetAddOrRemove();
        break;
    }

    this.Action = action;
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="NotifyCollectionChangedEventArgs"/> class that describes a multi-item change.
  /// </summary>
  /// <param name="action">The action that caused the event: <see cref="NotifyCollectionChangedAction.Reset"/>, <see cref="NotifyCollectionChangedAction.Add"/> or <see cref="NotifyCollectionChangedAction.Remove"/>.</param>
  /// <param name="changedItems">The items that are affected by the change; <see langword="null"/> for a reset.</param>
  /// <exception cref="ArgumentException"><paramref name="action"/> is another action, or a reset has items.</exception>
  /// <exception cref="ArgumentNullException"><paramref name="changedItems"/> is <see langword="null"/> for an addition or removal.</exception>
  public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, IList? changedItems) : this(action, changedItems, -1) { }

  /// <summary>
  /// Initializes a new instance of the <see cref="NotifyCollectionChangedEventArgs"/> class that describes a multi-item change at an index.
  /// </summary>
  /// <param name="action">The action that caused the event: <see cref="NotifyCollectionChangedAction.Reset"/>, <see cref="NotifyCollectionChangedAction.Add"/> or <see cref="NotifyCollectionChangedAction.Remove"/>.</param>
  /// <param name="changedItems">The items that are affected by the change; <see langword="null"/> for a reset.</param>
  /// <param name="startingIndex">The index where the change occurred; -1 for a reset.</param>
  /// <exception cref="ArgumentException"><paramref name="action"/> is another action, or a reset has items or an index.</exception>
  /// <exception cref="ArgumentNullException"><paramref name="changedItems"/> is <see langword="null"/> for an addition or removal.</exception>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="startingIndex"/> is less than -1 for an addition or removal.</exception>
  public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, IList? changedItems, int startingIndex) {
    switch (action) {
      case NotifyCollectionChangedAction.Reset:
        _RequireEmptyReset(changedItems, startingIndex);
        break;
      case NotifyCollectionChangedAction.Add:
      case NotifyCollectionChangedAction.Remove:
        ArgumentNullException.ThrowIfNull(changedItems);
        ArgumentOutOfRangeException.ThrowIfLessThan(startingIndex, -1);

        if (action == NotifyCollectionChangedAction.Add) {
          this.NewItems = new ReadOnlyList(changedItems);
          this.NewStartingIndex = startingIndex;
        } else {
          this.OldItems = new ReadOnlyList(changedItems);
          this.OldStartingIndex = startingIndex;
        }

        break;
      default:
        _ThrowNoResetAddOrRemove();
        break;
    }

    this.Action = action;
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="NotifyCollectionChangedEventArgs"/> class that describes a one-item <see cref="NotifyCollectionChangedAction.Replace"/> change.
  /// </summary>
  /// <param name="action">The action that caused the event; must be <see cref="NotifyCollectionChangedAction.Replace"/>.</param>
  /// <param name="newItem">The new item that is replacing the original item.</param>
  /// <param name="oldItem">The original item that is replaced.</param>
  /// <exception cref="ArgumentException"><paramref name="action"/> is another action.</exception>
  public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, object? newItem, object? oldItem) : this(action, newItem, oldItem, -1) { }

  /// <summary>
  /// Initializes a new instance of the <see cref="NotifyCollectionChangedEventArgs"/> class that describes a one-item <see cref="NotifyCollectionChangedAction.Replace"/> change at an index.
  /// </summary>
  /// <param name="action">The action that caused the event; must be <see cref="NotifyCollectionChangedAction.Replace"/>.</param>
  /// <param name="newItem">The new item that is replacing the original item.</param>
  /// <param name="oldItem">The original item that is replaced.</param>
  /// <param name="index">The index of the item being replaced.</param>
  /// <exception cref="ArgumentException"><paramref name="action"/> is another action.</exception>
  public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, object? newItem, object? oldItem, int index) {
    _RequireAction(action, NotifyCollectionChangedAction.Replace);

    this.Action = action;
    this.NewItems = new SingleItemReadOnlyList(newItem);
    this.OldItems = new SingleItemReadOnlyList(oldItem);
    this.NewStartingIndex = this.OldStartingIndex = index;
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="NotifyCollectionChangedEventArgs"/> class that describes a multi-item <see cref="NotifyCollectionChangedAction.Replace"/> change.
  /// </summary>
  /// <param name="action">The action that caused the event; must be <see cref="NotifyCollectionChangedAction.Replace"/>.</param>
  /// <param name="newItems">The new items that are replacing the original items.</param>
  /// <param name="oldItems">The original items that are replaced.</param>
  /// <exception cref="ArgumentException"><paramref name="action"/> is another action.</exception>
  /// <exception cref="ArgumentNullException"><paramref name="newItems"/> or <paramref name="oldItems"/> is <see langword="null"/>.</exception>
  public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, IList newItems, IList oldItems) : this(action, newItems, oldItems, -1) { }

  /// <summary>
  /// Initializes a new instance of the <see cref="NotifyCollectionChangedEventArgs"/> class that describes a multi-item <see cref="NotifyCollectionChangedAction.Replace"/> change at an index.
  /// </summary>
  /// <param name="action">The action that caused the event; must be <see cref="NotifyCollectionChangedAction.Replace"/>.</param>
  /// <param name="newItems">The new items that are replacing the original items.</param>
  /// <param name="oldItems">The original items that are replaced.</param>
  /// <param name="startingIndex">The index of the first item of the items that are being replaced.</param>
  /// <exception cref="ArgumentException"><paramref name="action"/> is another action.</exception>
  /// <exception cref="ArgumentNullException"><paramref name="newItems"/> or <paramref name="oldItems"/> is <see langword="null"/>.</exception>
  public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, IList newItems, IList oldItems, int startingIndex) {
    _RequireAction(action, NotifyCollectionChangedAction.Replace);
    ArgumentNullException.ThrowIfNull(newItems);
    ArgumentNullException.ThrowIfNull(oldItems);

    this.Action = action;
    this.NewItems = new ReadOnlyList(newItems);
    this.OldItems = new ReadOnlyList(oldItems);
    this.NewStartingIndex = this.OldStartingIndex = startingIndex;
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="NotifyCollectionChangedEventArgs"/> class that describes a one-item <see cref="NotifyCollectionChangedAction.Move"/> change.
  /// </summary>
  /// <param name="action">The action that caused the event; must be <see cref="NotifyCollectionChangedAction.Move"/>.</param>
  /// <param name="changedItem">The item affected by the change.</param>
  /// <param name="index">The new index for the changed item.</param>
  /// <param name="oldIndex">The old index for the changed item.</param>
  /// <exception cref="ArgumentException"><paramref name="action"/> is another action.</exception>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is negative.</exception>
  public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, object? changedItem, int index, int oldIndex) {
    _RequireAction(action, NotifyCollectionChangedAction.Move);
    ArgumentOutOfRangeException.ThrowIfNegative(index);

    this.Action = action;
    this.NewItems = this.OldItems = new SingleItemReadOnlyList(changedItem);
    this.NewStartingIndex = index;
    this.OldStartingIndex = oldIndex;
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="NotifyCollectionChangedEventArgs"/> class that describes a multi-item <see cref="NotifyCollectionChangedAction.Move"/> change.
  /// </summary>
  /// <param name="action">The action that caused the event; must be <see cref="NotifyCollectionChangedAction.Move"/>.</param>
  /// <param name="changedItems">The items affected by the change.</param>
  /// <param name="index">The new index for the changed items.</param>
  /// <param name="oldIndex">The old index for the changed items.</param>
  /// <exception cref="ArgumentException"><paramref name="action"/> is another action.</exception>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is negative.</exception>
  public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, IList? changedItems, int index, int oldIndex) {
    _RequireAction(action, NotifyCollectionChangedAction.Move);
    ArgumentOutOfRangeException.ThrowIfNegative(index);

    this.Action = action;
    this.NewItems = this.OldItems = changedItems == null ? null : new ReadOnlyList(changedItems);
    this.NewStartingIndex = index;
    this.OldStartingIndex = oldIndex;
  }

  /// <summary>Gets the action that caused the event.</summary>
  public NotifyCollectionChangedAction Action { get; }

  /// <summary>Gets the list of new items involved in the change, or <see langword="null"/>.</summary>
  public IList? NewItems { get; }

  /// <summary>Gets the list of items affected by a replacement, removal or move, or <see langword="null"/>.</summary>
  public IList? OldItems { get; }

  /// <summary>Gets the index at which the change occurred, or -1.</summary>
  public int NewStartingIndex { get; } = -1;

  /// <summary>Gets the index at which a move, removal or replacement occurred, or -1.</summary>
  public int OldStartingIndex { get; } = -1;

  private static void _RequireAction(NotifyCollectionChangedAction action, NotifyCollectionChangedAction expected) {
    if (action != expected)
      throw new ArgumentException($"Constructor supports only the '{expected}' action.", nameof(action));
  }

  private static void _RequireEmptyReset(object? changed, int index) {
    if (changed != null)
      throw new ArgumentException("Reset action must be initialized with no changed items.", "action");
    if (index != -1)
      throw new ArgumentException("Reset action must be initialized with index -1.", "action");
  }

  [DoesNotReturn]
  private static void _ThrowNoResetAddOrRemove()
    => throw new ArgumentException("Constructor only supports either a Reset, Add, or Remove action.", "action");

  /// <summary>A read-only view of a list; later changes of that list show through.</summary>
  private sealed class ReadOnlyList(IList list) : IList {
    public int Count => list.Count;
    public bool IsReadOnly => true;
    public bool IsFixedSize => true;
    public bool IsSynchronized => list.IsSynchronized;
    public object SyncRoot => list.SyncRoot;

    public object? this[int index] {
      get => list[index];
      set => throw _ReadOnly();
    }

    public bool Contains(object? value) => list.Contains(value);
    public int IndexOf(object? value) => list.IndexOf(value);
    public void CopyTo(Array array, int index) => list.CopyTo(array, index);
    public IEnumerator GetEnumerator() => list.GetEnumerator();
    public int Add(object? value) => throw _ReadOnly();
    public void Clear() => throw _ReadOnly();
    public void Insert(int index, object? value) => throw _ReadOnly();
    public void Remove(object? value) => throw _ReadOnly();
    public void RemoveAt(int index) => throw _ReadOnly();
  }

  /// <summary>A read-only list of one item, without an array behind it.</summary>
  private sealed class SingleItemReadOnlyList(object? item) : IList {
    public int Count => 1;
    public bool IsReadOnly => true;
    public bool IsFixedSize => true;
    public bool IsSynchronized => false;
    public object SyncRoot => this;

    public object? this[int index] {
      get {
        ArgumentOutOfRangeException.ThrowIfNotEqual(index, 0);
        return item;
      }
      set => throw _ReadOnly();
    }

    public bool Contains(object? value) => item?.Equals(value) ?? value == null;
    public int IndexOf(object? value) => this.Contains(value) ? 0 : -1;

    public void CopyTo(Array array, int index) {
      ArgumentNullException.ThrowIfNull(array);
      if (array.Rank != 1)
        throw new ArgumentException("Only single dimensional arrays are supported for the requested action.", nameof(array));
      if (array.GetLowerBound(0) != 0)
        throw new ArgumentException("The lower bound of target array must be zero.", nameof(array));

      ArgumentOutOfRangeException.ThrowIfNegative(index);
      ArgumentOutOfRangeException.ThrowIfGreaterThan(index, array.Length);
      if (array.Length - index < 1)
        throw new ArgumentException("Destination array is not long enough to copy all the items in the collection. Check array index and length.");

      array.SetValue(item, index);
    }

    public IEnumerator GetEnumerator() {
      yield return item;
    }

    public int Add(object? value) => throw _ReadOnly();
    public void Clear() => throw _ReadOnly();
    public void Insert(int index, object? value) => throw _ReadOnly();
    public void Remove(object? value) => throw _ReadOnly();
    public void RemoveAt(int index) => throw _ReadOnly();
  }

  private static NotSupportedException _ReadOnly() => new("Collection is read-only.");

}

#endif
