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

// Port of System.Private.CoreLib of .NET 10. .NET Framework 3.5 brought the class in System.Core.dll; it has neither the capacity
// constructors, EnsureCapacity nor TryGetValue, and does not implement ISet<T> before 4.0.
#if !SUPPORTS_HASHSET

using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using Guard;
using MethodImplOptions = Utilities.MethodImplOptions;

namespace System.Collections.Generic;

/// <summary>
/// Represents a set of values.
/// </summary>
/// <typeparam name="T">The type of elements in the set.</typeparam>
/// <example>
/// <code>
/// var names = new HashSet&lt;string&gt;(StringComparer.OrdinalIgnoreCase) { "Ada" };
/// names.Add("ADA");      // false
/// names.Contains("ada"); // true
/// </code>
/// </example>
[Serializable]
[DebuggerDisplay("Count = {Count}")]
public class HashSet<T> : ICollection<T>, ISerializable, IDeserializationCallback {

  #region nested types

  private struct Entry {
    public int hashCode;

    /// <summary>
    /// 0-based index of the next entry in the chain, -1 at its end. Entries of the free list have the sign changed and 3 subtracted:
    /// -2 is the end of the free list, -3 means index 0, -4 means index 1 and so on.
    /// </summary>
    public int next;

    public T value;
  }

  /// <summary>Enumerates the elements of a <see cref="HashSet{T}"/>.</summary>
  [Serializable]
  public struct Enumerator : IEnumerator<T> {
    private readonly HashSet<T> _hashSet;
    private readonly int _version;
    private int _index;
    private T _current;

    internal Enumerator(HashSet<T> hashSet) {
      this._hashSet = hashSet;
      this._version = hashSet._version;
      this._index = 0;
      this._current = default!;
    }

    /// <summary>Gets the element at the current position of the enumerator.</summary>
    public T Current => this._current;

    object? IEnumerator.Current {
      get {
        if (this._index == 0 || this._index == this._hashSet._count + 1)
          AlwaysThrow.InvalidOperationException("Enumeration has either not started or has already finished.");

        return this._current;
      }
    }

    /// <summary>Advances the enumerator to the next element of the set.</summary>
    /// <returns><see langword="true"/> if there is a next element; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="InvalidOperationException">An element was added since the enumerator was created.</exception>
    public bool MoveNext() {
      this._CheckVersion();

      while ((uint)this._index < (uint)this._hashSet._count) {
        ref var entry = ref this._hashSet._entries![this._index++];
        if (entry.next < -1)
          continue;

        this._current = entry.value;
        return true;
      }

      this._index = this._hashSet._count + 1;
      this._current = default!;
      return false;
    }

    void IEnumerator.Reset() {
      this._CheckVersion();
      this._index = 0;
      this._current = default!;
    }

    /// <summary>Releases all resources used by the enumerator.</summary>
    public void Dispose() { }

    private void _CheckVersion() {
      if (this._version != this._hashSet._version)
        AlwaysThrow.InvalidOperationException("Collection was modified; enumeration operation may not execute.");
    }
  }

  /// <summary>Compares whole sets by their elements.</summary>
  [Serializable]
  private sealed class SetComparer : IEqualityComparer<HashSet<T>> {

    public bool Equals(HashSet<T>? x, HashSet<T>? y) {
      if (ReferenceEquals(x, y))
        return true;

      if (x == null || y == null)
        return false;

      if (_HaveEqualComparers(x, y))
        return x.Count == y.Count && y._IsSubsetOfSetWithSameComparer(x);

      // Like .NET: with different comparers each element of y is searched in x with the default comparer
      var comparer = EqualityComparer<T>.Default;
      foreach (var wanted in y) {
        var isFound = false;
        foreach (var item in x) {
          if (!comparer.Equals(wanted, item))
            continue;

          isFound = true;
          break;
        }

        if (!isFound)
          return false;
      }

      return true;
    }

    public int GetHashCode(HashSet<T>? obj) {
      var result = 0;
      if (obj == null)
        return result;

      foreach (var item in obj)
        if (item != null)
          result ^= item.GetHashCode();

      return result;
    }

    public override bool Equals(object? obj) => obj is SetComparer;

    public override int GetHashCode() => EqualityComparer<T>.Default.GetHashCode();
  }

  #endregion

  // names of the binary serialization, the same in every framework
  private const string _CAPACITY_NAME = "Capacity";
  private const string _ELEMENTS_NAME = "Elements";
  private const string _COMPARER_NAME = "Comparer";
  private const string _VERSION_NAME = "Version";

  /// <summary>A set made from a collection with repeats is trimmed when its capacity is more than this many times its count.</summary>
  private const int _SHRINK_THRESHOLD = 3;

  private const int _START_OF_FREE_LIST = -3;

  /// <summary>The largest prime .NET Framework allows as the length of an array.</summary>
  private const int _MAX_PRIME_ARRAY_LENGTH = 0x7FEFFFFD;

  private const int _HASH_PRIME = 101;

  private static readonly int[] _PRIMES = [
    3, 7, 11, 17, 23, 29, 37, 47, 59, 71, 89, 107, 131, 163, 197, 239, 293, 353, 431, 521, 631, 761, 919,
    1103, 1327, 1597, 1931, 2333, 2801, 3371, 4049, 4861, 5839, 7013, 8419, 10103, 12143, 14591,
    17519, 21023, 25229, 30293, 36353, 43627, 52361, 62851, 75431, 90523, 108631, 130363, 156437,
    187751, 225307, 270371, 324449, 389357, 467237, 560689, 672827, 807403, 968897, 1162687, 1395263,
    1674319, 2009191, 2411033, 2893249, 3471899, 4166287, 4999559, 5999471, 7199369
  ];

  /// <summary>1-based indices into <see cref="_entries"/>, 0 for an empty bucket.</summary>
  private int[]? _buckets;
  private Entry[]? _entries;

  /// <summary>The number of entries in use, those of the free list included.</summary>
  private int _count;
  private int _freeList;
  private int _freeCount;
  private int _version;
  private IEqualityComparer<T> _comparer;

  /// <summary>Only set between the constructor of a deserialization and <see cref="OnDeserialization"/>.</summary>
  private SerializationInfo? _serializationInfo;

  #region Constructors

  /// <summary>Initializes a new, empty set that uses the default comparer of the element type.</summary>
  public HashSet() : this((IEqualityComparer<T>?)null) { }

  /// <summary>Initializes a new, empty set.</summary>
  /// <param name="comparer">Compares the elements; <see langword="null"/> for the default comparer of the element type.</param>
  public HashSet(IEqualityComparer<T>? comparer) => this._comparer = comparer ?? EqualityComparer<T>.Default;

  /// <summary>Initializes a new, empty set with room for a number of elements.</summary>
  /// <param name="capacity">The number of elements the set can take without growing.</param>
  public HashSet(int capacity) : this(capacity, null) { }

  /// <summary>Initializes a new set with the elements of a collection.</summary>
  /// <param name="collection">The collection whose elements are copied.</param>
  public HashSet(IEnumerable<T> collection) : this(collection, null) { }

  /// <summary>Initializes a new set with the elements of a collection.</summary>
  /// <param name="collection">The collection whose elements are copied.</param>
  /// <param name="comparer">Compares the elements; <see langword="null"/> for the default comparer of the element type.</param>
  /// <exception cref="ArgumentNullException"><paramref name="collection"/> is <see langword="null"/>.</exception>
  public HashSet(IEnumerable<T> collection, IEqualityComparer<T>? comparer) : this(comparer) {
    if (collection == null)
      AlwaysThrow.ArgumentNullException(nameof(collection));

    if (collection is HashSet<T> otherSet && _HaveEqualComparers(this, otherSet)) {
      this._CopyFrom(otherSet);
      return;
    }

    if (collection is ICollection<T> { Count: > 0 and var count })
      this._Initialize(count);

    this.UnionWith(collection);
    if (this._count > 0 && this._entries!.Length / this._count > _SHRINK_THRESHOLD)
      this.TrimExcess();
  }

  /// <summary>Initializes a new, empty set with room for a number of elements.</summary>
  /// <param name="capacity">The number of elements the set can take without growing.</param>
  /// <param name="comparer">Compares the elements; <see langword="null"/> for the default comparer of the element type.</param>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="capacity"/> is negative.</exception>
  public HashSet(int capacity, IEqualityComparer<T>? comparer) : this(comparer) {
    if (capacity < 0)
      AlwaysThrow.ArgumentOutOfRangeException(nameof(capacity));

    if (capacity > 0)
      this._Initialize(capacity);
  }

  /// <summary>Initializes a new set from a serialization.</summary>
  /// <param name="info">The serialized data.</param>
  /// <param name="context">The source of the data.</param>
  protected HashSet(SerializationInfo info, StreamingContext context) {
    // The elements cannot be hashed before the whole graph is there, see OnDeserialization
    this._comparer = EqualityComparer<T>.Default;
    this._serializationInfo = info;
  }

  #endregion

  /// <summary>Gets the comparer that determines equality for the values in the set.</summary>
  public IEqualityComparer<T> Comparer => this._comparer;

  /// <summary>Gets the number of elements in the set.</summary>
  public int Count => this._count - this._freeCount;

  bool ICollection<T>.IsReadOnly => false;

  /// <summary>Returns a comparer that takes two sets for equal when they have the same elements.</summary>
  /// <returns>The comparer.</returns>
  public static IEqualityComparer<HashSet<T>> CreateSetComparer() => new SetComparer();

  #region elements

  /// <summary>Adds an element to the set.</summary>
  /// <param name="item">The element to add.</param>
  /// <returns><see langword="true"/> if the element was added; <see langword="false"/> if it was already present.</returns>
  public bool Add(T item) => this._AddIfNotPresent(item, out _);

  void ICollection<T>.Add(T item) => this._AddIfNotPresent(item, out _);

  /// <summary>Removes all elements.</summary>
  public void Clear() {
    var count = this._count;
    if (count <= 0)
      return;

    Array.Clear(this._buckets!, 0, this._buckets!.Length);
    this._count = 0;
    this._freeList = -1;
    this._freeCount = 0;
    Array.Clear(this._entries!, 0, count);
  }

  /// <summary>Determines whether the set contains an element.</summary>
  /// <param name="item">The element to search.</param>
  /// <returns><see langword="true"/> if the set contains the element; otherwise, <see langword="false"/>.</returns>
  public bool Contains(T item) => this._IndexOf(item) >= 0;

  /// <summary>Removes an element.</summary>
  /// <param name="item">The element to remove.</param>
  /// <returns><see langword="true"/> if the element was found and removed; otherwise, <see langword="false"/>.</returns>
  public bool Remove(T item) {
    if (this._buckets == null)
      return false;

    var entries = this._entries!;
    var comparer = this._comparer;
    var hashCode = this._GetHashCode(item);
    ref var bucket = ref this._GetBucket(hashCode);

    uint collisionCount = 0;
    var last = -1;
    for (var i = bucket - 1; i >= 0;) {
      ref var entry = ref entries[i];
      if (entry.hashCode == hashCode && comparer.Equals(entry.value, item)) {
        if (last < 0)
          bucket = entry.next + 1;
        else
          entries[last].next = entry.next;

        entry.next = _START_OF_FREE_LIST - this._freeList;
        entry.value = default!;
        this._freeList = i;
        ++this._freeCount;
        return true;
      }

      last = i;
      i = entry.next;
      if (++collisionCount > (uint)entries.Length)
        _ThrowConcurrentUse();
    }

    return false;
  }

  /// <summary>Searches the set for a value and returns the equal value it contains.</summary>
  /// <param name="equalValue">The value to search for.</param>
  /// <param name="actualValue">The value of the set, or the default value of <typeparamref name="T"/> when there is none.</param>
  /// <returns><see langword="true"/> if the set contains an equal value; otherwise, <see langword="false"/>.</returns>
  /// <remarks>
  /// Useful to share a reference stored before instead of a newly made one, or to get a value that has more data than the one at hand
  /// although the comparer takes them for equal.
  /// </remarks>
  public bool TryGetValue(T equalValue, [MaybeNullWhen(false)] out T actualValue) {
    var index = this._IndexOf(equalValue);
    if (index < 0) {
      actualValue = default;
      return false;
    }

    actualValue = this._entries![index].value;
    return true;
  }

  /// <summary>Removes all elements that match a condition.</summary>
  /// <param name="match">The condition.</param>
  /// <returns>The number of elements removed.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="match"/> is <see langword="null"/>.</exception>
  public int RemoveWhere(Predicate<T> match) {
    if (match == null)
      AlwaysThrow.ArgumentNullException(nameof(match));

    var entries = this._entries;
    var result = 0;
    for (var i = 0; i < this._count; ++i) {
      ref var entry = ref entries![i];
      if (entry.next < -1)
        continue;

      // the condition may itself remove the element
      var value = entry.value;
      if (match(value) && this.Remove(value))
        ++result;
    }

    return result;
  }

  /// <summary>Copies the elements to an array.</summary>
  /// <param name="array">The destination.</param>
  public void CopyTo(T[] array) => this.CopyTo(array, 0, this.Count);

  /// <summary>Copies the elements to an array.</summary>
  /// <param name="array">The destination.</param>
  /// <param name="arrayIndex">The index in <paramref name="array"/> at which copying begins.</param>
  public void CopyTo(T[] array, int arrayIndex) => this.CopyTo(array, arrayIndex, this.Count);

  /// <summary>Copies a number of elements to an array.</summary>
  /// <param name="array">The destination.</param>
  /// <param name="arrayIndex">The index in <paramref name="array"/> at which copying begins.</param>
  /// <param name="count">The number of elements to copy.</param>
  /// <exception cref="ArgumentNullException"><paramref name="array"/> is <see langword="null"/>.</exception>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="arrayIndex"/> or <paramref name="count"/> is negative.</exception>
  /// <exception cref="ArgumentException">The elements do not fit into <paramref name="array"/>.</exception>
  public void CopyTo(T[] array, int arrayIndex, int count) {
    if (array == null)
      AlwaysThrow.ArgumentNullException(nameof(array));
    if (arrayIndex < 0)
      AlwaysThrow.ArgumentOutOfRangeException(nameof(arrayIndex));
    if (count < 0)
      AlwaysThrow.ArgumentOutOfRangeException(nameof(count));
    if (arrayIndex > array.Length || count > array.Length - arrayIndex)
      _ThrowArrayTooSmall();

    var entries = this._entries;
    for (var i = 0; i < this._count && count != 0; ++i) {
      ref var entry = ref entries![i];
      if (entry.next < -1)
        continue;

      array[arrayIndex++] = entry.value;
      --count;
    }
  }

  /// <summary>Returns an enumerator over the elements.</summary>
  /// <returns>The enumerator.</returns>
  public Enumerator GetEnumerator() => new(this);

  // The enumerator of an empty set does not notice later additions, as in .NET
  IEnumerator<T> IEnumerable<T>.GetEnumerator() => this.Count == 0 ? ((IEnumerable<T>)new T[0]).GetEnumerator() : this.GetEnumerator();

  IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable<T>)this).GetEnumerator();

  #endregion

  #region set operations

  /// <summary>Adds all elements of a collection.</summary>
  /// <param name="other">The collection.</param>
  /// <exception cref="ArgumentNullException"><paramref name="other"/> is <see langword="null"/>.</exception>
  public void UnionWith(IEnumerable<T> other) {
    if (other == null)
      AlwaysThrow.ArgumentNullException(nameof(other));

    foreach (var item in other)
      this._AddIfNotPresent(item, out _);
  }

  /// <summary>Keeps only the elements that are also in a collection.</summary>
  /// <param name="other">The collection.</param>
  /// <exception cref="ArgumentNullException"><paramref name="other"/> is <see langword="null"/>.</exception>
  public void IntersectWith(IEnumerable<T> other) {
    if (other == null)
      AlwaysThrow.ArgumentNullException(nameof(other));

    if (this.Count == 0 || ReferenceEquals(other, this))
      return;

    if (other is ICollection<T> { Count: 0 }) {
      this.Clear();
      return;
    }

    if (other is HashSet<T> otherSet && _HaveEqualComparers(this, otherSet)) {
      for (var i = 0; i < this._count; ++i) {
        ref var entry = ref this._entries![i];
        if (entry.next < -1)
          continue;

        var item = entry.value;
        if (!otherSet.Contains(item))
          this.Remove(item);
      }

      return;
    }

    // mark what is in both, remove the rest
    var originalCount = this._count;
    var marks = new int[_MarksLength(originalCount)];
    foreach (var item in other) {
      var index = this._IndexOf(item);
      if (index >= 0)
        _Mark(marks, index);
    }

    for (var i = 0; i < originalCount; ++i) {
      ref var entry = ref this._entries![i];
      if (entry.next >= -1 && !_IsMarked(marks, i))
        this.Remove(entry.value);
    }
  }

  /// <summary>Removes all elements of a collection.</summary>
  /// <param name="other">The collection.</param>
  /// <exception cref="ArgumentNullException"><paramref name="other"/> is <see langword="null"/>.</exception>
  public void ExceptWith(IEnumerable<T> other) {
    if (other == null)
      AlwaysThrow.ArgumentNullException(nameof(other));

    if (this.Count == 0)
      return;

    if (ReferenceEquals(other, this)) {
      this.Clear();
      return;
    }

    foreach (var item in other)
      this.Remove(item);
  }

  /// <summary>Keeps only the elements that are either in this set or in a collection, but not in both.</summary>
  /// <param name="other">The collection.</param>
  /// <exception cref="ArgumentNullException"><paramref name="other"/> is <see langword="null"/>.</exception>
  public void SymmetricExceptWith(IEnumerable<T> other) {
    if (other == null)
      AlwaysThrow.ArgumentNullException(nameof(other));

    if (this.Count == 0) {
      this.UnionWith(other);
      return;
    }

    if (ReferenceEquals(other, this)) {
      this.Clear();
      return;
    }

    if (other is HashSet<T> otherSet && _HaveEqualComparers(this, otherSet)) {
      foreach (var item in otherSet)
        if (!this.Remove(item))
          this._AddIfNotPresent(item, out _);

      return;
    }

    // The collection may repeat elements, so nothing is removed before its end
    var originalCount = this._count;
    var toRemove = new int[_MarksLength(originalCount)];
    var addedFromOther = new int[toRemove.Length];
    foreach (var item in other) {
      var isNew = this._AddIfNotPresent(item, out var location);
      if (location >= originalCount)
        continue;

      if (isNew)
        _Mark(addedFromOther, location);
      else if (!_IsMarked(addedFromOther, location))
        _Mark(toRemove, location);
    }

    for (var i = 0; i < originalCount; ++i)
      if (_IsMarked(toRemove, i))
        this.Remove(this._entries![i].value);
  }

  /// <summary>Determines whether all elements of the set are in a collection.</summary>
  /// <param name="other">The collection.</param>
  /// <returns><see langword="true"/> if the set is a subset of <paramref name="other"/>; otherwise, <see langword="false"/>.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="other"/> is <see langword="null"/>.</exception>
  public bool IsSubsetOf(IEnumerable<T> other) {
    if (other == null)
      AlwaysThrow.ArgumentNullException(nameof(other));

    if (this.Count == 0 || ReferenceEquals(other, this))
      return true;

    if (other is ICollection<T> collection && this.Count > collection.Count)
      return false;

    if (other is HashSet<T> otherSet && _HaveEqualComparers(this, otherSet))
      return this._IsSubsetOfSetWithSameComparer(otherSet);

    this._CountFoundAndUnfound(other, false, out var uniqueFound, out _);
    return uniqueFound == this.Count;
  }

  /// <summary>Determines whether all elements of the set are in a collection that has further ones.</summary>
  /// <param name="other">The collection.</param>
  /// <returns><see langword="true"/> if the set is a proper subset of <paramref name="other"/>; otherwise, <see langword="false"/>.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="other"/> is <see langword="null"/>.</exception>
  public bool IsProperSubsetOf(IEnumerable<T> other) {
    if (other == null)
      AlwaysThrow.ArgumentNullException(nameof(other));

    if (ReferenceEquals(other, this))
      return false;

    if (other is ICollection<T> collection) {
      if (collection.Count <= this.Count)
        return false;

      if (this.Count == 0)
        return true;

      if (other is HashSet<T> otherSet && _HaveEqualComparers(this, otherSet))
        return this._IsSubsetOfSetWithSameComparer(otherSet);
    }

    this._CountFoundAndUnfound(other, false, out var uniqueFound, out var unfound);
    return uniqueFound == this.Count && unfound > 0;
  }

  /// <summary>Determines whether the set contains all elements of a collection.</summary>
  /// <param name="other">The collection.</param>
  /// <returns><see langword="true"/> if the set is a superset of <paramref name="other"/>; otherwise, <see langword="false"/>.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="other"/> is <see langword="null"/>.</exception>
  public bool IsSupersetOf(IEnumerable<T> other) {
    if (other == null)
      AlwaysThrow.ArgumentNullException(nameof(other));

    if (ReferenceEquals(other, this))
      return true;

    if (other is ICollection<T> { Count: 0 })
      return true;

    if (other is HashSet<T> otherSet && _HaveEqualComparers(this, otherSet) && otherSet.Count > this.Count)
      return false;

    foreach (var item in other)
      if (!this.Contains(item))
        return false;

    return true;
  }

  /// <summary>Determines whether the set contains all elements of a collection and further ones.</summary>
  /// <param name="other">The collection.</param>
  /// <returns><see langword="true"/> if the set is a proper superset of <paramref name="other"/>; otherwise, <see langword="false"/>.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="other"/> is <see langword="null"/>.</exception>
  public bool IsProperSupersetOf(IEnumerable<T> other) {
    if (other == null)
      AlwaysThrow.ArgumentNullException(nameof(other));

    if (this.Count == 0 || ReferenceEquals(other, this))
      return false;

    if (other is ICollection<T> { Count: 0 })
      return true;

    if (other is HashSet<T> otherSet && _HaveEqualComparers(this, otherSet))
      return otherSet.Count < this.Count && otherSet._IsSubsetOfSetWithSameComparer(this);

    this._CountFoundAndUnfound(other, true, out var uniqueFound, out var unfound);
    return uniqueFound < this.Count && unfound == 0;
  }

  /// <summary>Determines whether the set and a collection have an element in common.</summary>
  /// <param name="other">The collection.</param>
  /// <returns><see langword="true"/> if there is at least one common element; otherwise, <see langword="false"/>.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="other"/> is <see langword="null"/>.</exception>
  public bool Overlaps(IEnumerable<T> other) {
    if (other == null)
      AlwaysThrow.ArgumentNullException(nameof(other));

    if (this.Count == 0)
      return false;

    if (ReferenceEquals(other, this))
      return true;

    foreach (var item in other)
      if (this.Contains(item))
        return true;

    return false;
  }

  /// <summary>Determines whether the set and a collection have the same elements, no matter how often and in which order.</summary>
  /// <param name="other">The collection.</param>
  /// <returns><see langword="true"/> if the elements are the same; otherwise, <see langword="false"/>.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="other"/> is <see langword="null"/>.</exception>
  public bool SetEquals(IEnumerable<T> other) {
    if (other == null)
      AlwaysThrow.ArgumentNullException(nameof(other));

    if (ReferenceEquals(other, this))
      return true;

    if (other is ICollection<T> collection) {
      if (this.Count == 0)
        return collection.Count == 0;

      if (other is HashSet<T> otherSet && _HaveEqualComparers(this, otherSet))
        return this.Count == otherSet.Count && this._IsSubsetOfSetWithSameComparer(otherSet);

      if (this.Count > collection.Count)
        return false;
    }

    this._CountFoundAndUnfound(other, true, out var uniqueFound, out var unfound);
    return uniqueFound == this.Count && unfound == 0;
  }

  #endregion

  #region capacity

  /// <summary>Makes room for a number of elements.</summary>
  /// <param name="capacity">The number of elements the set can take without growing.</param>
  /// <returns>The new capacity.</returns>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="capacity"/> is negative.</exception>
  public int EnsureCapacity(int capacity) {
    if (capacity < 0)
      AlwaysThrow.ArgumentOutOfRangeException(nameof(capacity));

    var currentCapacity = this._entries?.Length ?? 0;
    if (currentCapacity >= capacity)
      return currentCapacity;

    if (this._buckets == null)
      return this._Initialize(capacity);

    var newSize = _GetPrime(capacity);
    this._Resize(newSize);
    return newSize;
  }

  /// <summary>Reduces the capacity to the number of elements, rounded up to a prime.</summary>
  public void TrimExcess() {
    var newSize = _GetPrime(this.Count);
    var oldEntries = this._entries;
    if (oldEntries == null || newSize >= oldEntries.Length)
      return;

    var oldCount = this._count;
    ++this._version;
    this._Initialize(newSize);
    var entries = this._entries!;
    var count = 0;
    for (var i = 0; i < oldCount; ++i) {
      if (oldEntries[i].next < -1)
        continue;

      ref var entry = ref entries[count];
      entry = oldEntries[i];
      ref var bucket = ref this._GetBucket(entry.hashCode);
      entry.next = bucket - 1;
      bucket = ++count;
    }

    this._count = count;
    this._freeCount = 0;
  }

  #endregion

  #region serialization

  /// <summary>Stores the data needed to serialize the set.</summary>
  /// <param name="info">Takes the data.</param>
  /// <param name="context">The destination of the serialization.</param>
  /// <exception cref="ArgumentNullException"><paramref name="info"/> is <see langword="null"/>.</exception>
  public virtual void GetObjectData(SerializationInfo info, StreamingContext context) {
    if (info == null)
      AlwaysThrow.ArgumentNullException(nameof(info));

    info.AddValue(_VERSION_NAME, this._version);
    info.AddValue(_COMPARER_NAME, this._comparer, typeof(IEqualityComparer<T>));
    info.AddValue(_CAPACITY_NAME, this._buckets?.Length ?? 0);
    if (this._buckets == null)
      return;

    var elements = new T[this.Count];
    this.CopyTo(elements);
    info.AddValue(_ELEMENTS_NAME, elements, typeof(T[]));
  }

  /// <summary>Fills the set when the whole object graph has been deserialized.</summary>
  /// <param name="sender">Not used.</param>
  /// <exception cref="SerializationException">The elements are missing.</exception>
  public virtual void OnDeserialization(object? sender) {
    // A container may call this a second time
    var info = this._serializationInfo;
    if (info == null)
      return;

    var capacity = info.GetInt32(_CAPACITY_NAME);
    this._comparer = (IEqualityComparer<T>)info.GetValue(_COMPARER_NAME, typeof(IEqualityComparer<T>))!;
    this._freeList = -1;
    this._freeCount = 0;
    if (capacity != 0) {
      var elements = (T[]?)info.GetValue(_ELEMENTS_NAME, typeof(T[]));
      if (elements == null)
        throw new SerializationException("The keys for this dictionary are missing.");

      this._buckets = new int[capacity];
      this._entries = new Entry[capacity];
      foreach (var item in elements)
        this._AddIfNotPresent(item, out _);
    } else
      this._buckets = null;

    this._version = info.GetInt32(_VERSION_NAME);
    this._serializationInfo = null;
  }

  #endregion

  #region helpers

  private static bool _HaveEqualComparers(HashSet<T> first, HashSet<T> second) => first._comparer.Equals(second._comparer);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private int _GetHashCode(T item) => item == null ? 0 : this._comparer.GetHashCode(item);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private ref int _GetBucket(int hashCode) {
    var buckets = this._buckets!;
    return ref buckets[(uint)hashCode % (uint)buckets.Length];
  }

  private int _IndexOf(T item) => this._buckets == null ? -1 : this._IndexOf(item, this._GetHashCode(item));

  private int _IndexOf(T item, int hashCode) {
    var entries = this._entries!;
    var comparer = this._comparer;
    uint collisionCount = 0;
    for (var i = this._GetBucket(hashCode) - 1; i >= 0;) {
      ref var entry = ref entries[i];
      if (entry.hashCode == hashCode && comparer.Equals(entry.value, item))
        return i;

      i = entry.next;
      if (++collisionCount > (uint)entries.Length)
        _ThrowConcurrentUse();
    }

    return -1;
  }

  /// <summary>Adds an element unless it is there already.</summary>
  /// <param name="item">The element.</param>
  /// <param name="location">The index of the element in <see cref="_entries"/>.</param>
  /// <returns><see langword="true"/> if the element was added; otherwise, <see langword="false"/>.</returns>
  private bool _AddIfNotPresent(T item, out int location) {
    if (this._buckets == null)
      this._Initialize(0);

    var hashCode = this._GetHashCode(item);
    location = this._IndexOf(item, hashCode);
    if (location >= 0)
      return false;

    if (this._freeCount > 0) {
      location = this._freeList;
      --this._freeCount;
      this._freeList = _START_OF_FREE_LIST - this._entries![location].next;
    } else {
      if (this._count == this._entries!.Length)
        this._Resize(_ExpandPrime(this._count));

      location = this._count++;
    }

    ref var bucket = ref this._GetBucket(hashCode);
    ref var entry = ref this._entries[location];
    entry.hashCode = hashCode;
    entry.next = bucket - 1;
    entry.value = item;
    bucket = location + 1;
    ++this._version;
    return true;
  }

  private void _CopyFrom(HashSet<T> source) {
    if (source.Count == 0)
      return;

    if (_ExpandPrime(source.Count + 1) >= source._buckets!.Length) {
      this._buckets = (int[])source._buckets.Clone();
      this._entries = (Entry[])source._entries!.Clone();
      this._freeList = source._freeList;
      this._freeCount = source._freeCount;
      this._count = source._count;
      return;
    }

    this._Initialize(source.Count);
    foreach (var item in source)
      this._AddIfNotPresent(item, out _);
  }

  private int _Initialize(int capacity) {
    var size = _GetPrime(capacity);

    // both arrays are there before one is assigned, in case the memory ends in between
    var buckets = new int[size];
    var entries = new Entry[size];
    this._freeList = -1;
    this._buckets = buckets;
    this._entries = entries;
    return size;
  }

  private void _Resize(int newSize) {
    var count = this._count;
    var entries = new Entry[newSize];
    Array.Copy(this._entries!, entries, count);

    this._buckets = new int[newSize];
    for (var i = 0; i < count; ++i) {
      ref var entry = ref entries[i];
      if (entry.next < -1)
        continue;

      ref var bucket = ref this._GetBucket(entry.hashCode);
      entry.next = bucket - 1;
      bucket = i + 1;
    }

    this._entries = entries;
  }

  private bool _IsSubsetOfSetWithSameComparer(HashSet<T> other) {
    foreach (var item in this)
      if (!other.Contains(item))
        return false;

    return true;
  }

  /// <summary>Counts what a collection that may repeat elements has in common with the set.</summary>
  /// <param name="other">The collection.</param>
  /// <param name="stopAtUnfound"><see langword="true"/> to stop at the first element that is not in the set.</param>
  /// <param name="uniqueFound">The number of different elements that are in the set.</param>
  /// <param name="unfound">The number of elements, repeats included, that are not in the set.</param>
  private void _CountFoundAndUnfound(IEnumerable<T> other, bool stopAtUnfound, out int uniqueFound, out int unfound) {
    uniqueFound = 0;
    unfound = 0;

    // without elements the caller only needs to know whether the collection has any
    if (this._count == 0) {
      using var enumerator = other.GetEnumerator();
      if (enumerator.MoveNext())
        unfound = 1;

      return;
    }

    var marks = new int[_MarksLength(this._count)];
    foreach (var item in other) {
      var index = this._IndexOf(item);
      if (index < 0) {
        ++unfound;
        if (stopAtUnfound)
          return;

        continue;
      }

      if (_IsMarked(marks, index))
        continue;

      _Mark(marks, index);
      ++uniqueFound;
    }
  }

  private static int _MarksLength(int count) => count > 0 ? ((count - 1) >> 5) + 1 : 0;

  // An index beyond the marks belongs to an element the collection itself added while it was enumerated; .NET ignores it, too
  private static void _Mark(int[] marks, int index) {
    var position = index >> 5;
    if (position < marks.Length)
      marks[position] |= 1 << index;
  }

  private static bool _IsMarked(int[] marks, int index) {
    var position = index >> 5;
    return position < marks.Length && (marks[position] & (1 << index)) != 0;
  }

  private static int _GetPrime(int minimum) {
    foreach (var prime in _PRIMES)
      if (prime >= minimum)
        return prime;

    for (var i = minimum | 1; i < int.MaxValue; i += 2)
      if (_IsPrime(i) && (i - 1) % _HASH_PRIME != 0)
        return i;

    return minimum;
  }

  private static bool _IsPrime(int oddCandidate) {
    var limit = (int)Math.Sqrt(oddCandidate);
    for (var divisor = 3; divisor <= limit; divisor += 2)
      if (oddCandidate % divisor == 0)
        return false;

    return true;
  }

  private static int _ExpandPrime(int oldSize) {
    var newSize = 2 * oldSize;
    return (uint)newSize > _MAX_PRIME_ARRAY_LENGTH && _MAX_PRIME_ARRAY_LENGTH > oldSize ? _MAX_PRIME_ARRAY_LENGTH : _GetPrime(newSize);
  }

  [DoesNotReturn]
  [MethodImpl(MethodImplOptions.NoInlining)]
  private static void _ThrowArrayTooSmall()
    => throw new ArgumentException("Destination array is not long enough to copy all the items in the collection. Check array index and length.")
    ;

  [DoesNotReturn]
  [MethodImpl(MethodImplOptions.NoInlining)]
  private static void _ThrowConcurrentUse()
    => throw new InvalidOperationException("Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state.")
    ;

  #endregion

}

#endif
