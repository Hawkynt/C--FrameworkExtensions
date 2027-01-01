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

using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;

namespace System.Collections.ObjectModel;

/// <summary>
/// Represents a read-only view of an <see cref="ObservableCollection{T}"/> that passes its notifications on.
/// </summary>
/// <typeparam name="T">The type of elements in the collection.</typeparam>
[Serializable]
[DebuggerDisplay("Count = {Count}")]
public class ReadOnlyObservableCollection<T> : ReadOnlyCollection<T>, INotifyCollectionChanged, INotifyPropertyChanged {

  /// <summary>
  /// Initializes a new instance of the <see cref="ReadOnlyObservableCollection{T}"/> class around a collection.
  /// </summary>
  /// <param name="list">The collection to wrap; its later changes show through.</param>
  /// <exception cref="ArgumentNullException"><paramref name="list"/> is <see langword="null"/>.</exception>
  public ReadOnlyObservableCollection(ObservableCollection<T> list) : base(list) {
    ((INotifyCollectionChanged)list).CollectionChanged += this._HandleCollectionChanged;
    ((INotifyPropertyChanged)list).PropertyChanged += this._HandlePropertyChanged;
  }

  /// <summary>Occurs when an item of the wrapped collection is added, removed, replaced or moved, or the entire list is refreshed.</summary>
  [field: NonSerialized]
  protected virtual event NotifyCollectionChangedEventHandler? CollectionChanged;

  /// <summary>Occurs when a property value changes.</summary>
  [field: NonSerialized]
  protected virtual event PropertyChangedEventHandler? PropertyChanged;

  /// <inheritdoc />
  event NotifyCollectionChangedEventHandler? INotifyCollectionChanged.CollectionChanged {
    add => this.CollectionChanged += value;
    remove => this.CollectionChanged -= value;
  }

  /// <inheritdoc />
  event PropertyChangedEventHandler? INotifyPropertyChanged.PropertyChanged {
    add => this.PropertyChanged += value;
    remove => this.PropertyChanged -= value;
  }

  /// <summary>Raises the <see cref="CollectionChanged"/> event.</summary>
  /// <param name="args">The arguments of the event.</param>
  protected virtual void OnCollectionChanged(NotifyCollectionChangedEventArgs args) => this.CollectionChanged?.Invoke(this, args);

  /// <summary>Raises the <see cref="PropertyChanged"/> event.</summary>
  /// <param name="args">The arguments of the event.</param>
  protected virtual void OnPropertyChanged(PropertyChangedEventArgs args) => this.PropertyChanged?.Invoke(this, args);

  private void _HandleCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) => this.OnCollectionChanged(e);

  private void _HandlePropertyChanged(object? sender, PropertyChangedEventArgs e) => this.OnPropertyChanged(e);

}

#endif
