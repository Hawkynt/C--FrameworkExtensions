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

#if !SUPPORTS_CONCURRENT_COLLECTIONS

using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using MethodImplOptions = Utilities.MethodImplOptions;

namespace System.Collections.Concurrent;

public class ConcurrentBag<T> : IProducerConsumerCollection<T>, IReadOnlyCollection<T> {
  private readonly List<T> _items = [];

  /// <summary>
  /// Initializes a new, empty <see cref="ConcurrentBag{T}"/>.
  /// </summary>
  public ConcurrentBag() { }

  /// <summary>
  /// Initializes a new <see cref="ConcurrentBag{T}"/> that contains the elements of <paramref name="collection"/>.
  /// </summary>
  /// <param name="collection">The elements to copy into the bag.</param>
  public ConcurrentBag(IEnumerable<T> collection) {
    if (collection == null)
      throw new ArgumentNullException(nameof(collection));

    this._items.AddRange(collection);
  }

  public bool IsEmpty => !this.Any();

  public int Count {
    get {
      lock (this._items)
        return this._items.Count;
    }
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public bool Any() {
    lock (this._items)
      return this._items.Count > 0;
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public bool Contains(T item) {
    lock (this._items)
      return this._items.Contains(item);
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public void Clear() {
    lock (this._items)
      this._items.Clear();
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public void Add(T item) {
    lock (this._items)
      this._items.Add(item);
  }

  public bool TryTake([MaybeNullWhen(false)] out T item) {
    lock (this._items) {
      if (this._items.Count > 0) {
        item = this._items[0];
        this._items.RemoveAt(0);
        return true;
      }

      item = default;
      return false;
    }
  }

  /// <summary>
  /// Tries to return an object from the bag without removing it.
  /// </summary>
  /// <param name="result">The object, when one was there.</param>
  /// <returns><see langword="true"/> when the bag held an object; otherwise, <see langword="false"/>.</returns>
  public bool TryPeek([MaybeNullWhen(false)] out T result) {
    lock (this._items) {
      if (this._items.Count > 0) {
        result = this._items[0];
        return true;
      }

      result = default;
      return false;
    }
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public T[] ToArray() {
    lock (this._items)
      return this._items.ToArray();
  }

  /// <summary>
  /// Copies the elements of the bag to <paramref name="array"/>, starting at <paramref name="index"/>.
  /// </summary>
  /// <param name="array">The destination array.</param>
  /// <param name="index">The position in <paramref name="array"/> at which copying begins.</param>
  public void CopyTo(T[] array, int index) {
    if (array == null)
      throw new ArgumentNullException(nameof(array));
    if (index < 0)
      throw new ArgumentOutOfRangeException(nameof(index));

    lock (this._items) {
      if (array.Length - index < this._items.Count)
        throw new ArgumentException("The destination array is too small.", nameof(array));

      this._items.CopyTo(array, index);
    }
  }

  /// <summary>
  /// Returns an enumerator over a snapshot of the bag.
  /// </summary>
  /// <returns>An enumerator that does not reflect later changes to the bag.</returns>
  public IEnumerator<T> GetEnumerator() => ((IEnumerable<T>)this.ToArray()).GetEnumerator();

  IEnumerator IEnumerable.GetEnumerator() => this.GetEnumerator();

  bool IProducerConsumerCollection<T>.TryAdd(T item) {
    this.Add(item);
    return true;
  }

  void ICollection.CopyTo(Array array, int index) {
    if (array == null)
      throw new ArgumentNullException(nameof(array));

    ((ICollection)this.ToArray()).CopyTo(array, index);
  }

  bool ICollection.IsSynchronized => false;

  object ICollection.SyncRoot => throw new NotSupportedException("ConcurrentBag<T> does not support synchronized access via SyncRoot.");
}

#endif
