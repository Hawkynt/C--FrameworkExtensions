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

// .NET Framework 3.0 brought these types in WPF's WindowsBase.dll, .NET Framework 4.0 moved them into System.dll.
#if !SUPPORTS_NOTIFY_COLLECTION_CHANGED

namespace System.Collections.Specialized;

/// <summary>
/// Notifies listeners of dynamic changes, such as when an item is added and removed or the whole list is cleared.
/// </summary>
public interface INotifyCollectionChanged {
  /// <summary>Occurs when the collection changes.</summary>
  event NotifyCollectionChangedEventHandler? CollectionChanged;
}

/// <summary>Represents the method that handles the <see cref="INotifyCollectionChanged.CollectionChanged"/> event.</summary>
/// <param name="sender">The object that raised the event.</param>
/// <param name="e">Information about the event.</param>
public delegate void NotifyCollectionChangedEventHandler(object? sender, NotifyCollectionChangedEventArgs e);

/// <summary>Describes the action that caused a <see cref="INotifyCollectionChanged.CollectionChanged"/> event.</summary>
public enum NotifyCollectionChangedAction {
  /// <summary>Items were added to the collection.</summary>
  Add,

  /// <summary>Items were removed from the collection.</summary>
  Remove,

  /// <summary>Items were replaced in the collection.</summary>
  Replace,

  /// <summary>Items were moved within the collection.</summary>
  Move,

  /// <summary>The contents of the collection changed dramatically.</summary>
  Reset
}

#endif
