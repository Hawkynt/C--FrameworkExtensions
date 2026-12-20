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

// ReSharper disable UnusedMember.Global
// ReSharper disable MemberCanBePrivate.Global

#if !SUPPORTS_FROZEN_COLLECTIONS && !OFFICIAL_FROZEN_COLLECTIONS

using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using MethodImplOptions = Utilities.MethodImplOptions;

namespace System.Collections.Frozen;

/// <summary>
/// Provides an immutable, read-only dictionary optimized for fast lookup and enumeration.
/// </summary>
/// <typeparam name="TKey">The type of keys in the dictionary.</typeparam>
/// <typeparam name="TValue">The type of values in the dictionary.</typeparam>
public class FrozenDictionary<TKey, TValue> :
  IReadOnlyDictionary<TKey, TValue>,
  IDictionary<TKey, TValue>,
  IDictionary,
  ICollection
  where TKey : notnull {
  // Keys and values sit in arrays, as in the framework's type, so the indexer can hand out a reference
  // to the stored value and Keys/Values are the arrays themselves: the members keep the framework's
  // signatures, and a library built against this polyfill still binds once the type is forwarded.
  private readonly Dictionary<TKey, int> _index;
  private readonly TKey[] _keys;
  private readonly TValue[] _values;

  /// <summary>
  /// Gets an empty <see cref="FrozenDictionary{TKey, TValue}"/>.
  /// </summary>
  public static FrozenDictionary<TKey, TValue> Empty { get; } = new(new(), EqualityComparer<TKey>.Default);

  internal FrozenDictionary(Dictionary<TKey, TValue> dictionary, IEqualityComparer<TKey> comparer) {
    var count = dictionary.Count;
    this._index = new(count, comparer);
    this._keys = new TKey[count];
    this._values = new TValue[count];
    var i = 0;
    foreach (var kvp in dictionary) {
      this._index[kvp.Key] = i;
      this._keys[i] = kvp.Key;
      this._values[i] = kvp.Value;
      ++i;
    }

    this.Comparer = comparer;
    this.Keys = ImmutableArray.Create(this._keys);
    this.Values = ImmutableArray.Create(this._values);
  }

  /// <summary>
  /// Gets the equality comparer used to determine equality of keys.
  /// </summary>
  public IEqualityComparer<TKey> Comparer {
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    get;
  }

  /// <summary>
  /// Gets the number of key/value pairs in the dictionary.
  /// </summary>
  public int Count {
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    get => this._keys.Length;
  }

  /// <summary>
  /// Gets a reference to the value associated with the specified key.
  /// </summary>
  /// <exception cref="KeyNotFoundException">The key is not in the dictionary.</exception>
  public ref readonly TValue this[TKey key] {
    get {
      if (this._index.TryGetValue(key, out var i))
        return ref this._values[i];

      throw new KeyNotFoundException($"The given key '{key}' was not present in the dictionary.");
    }
  }

  /// <summary>
  /// Gets the keys in the dictionary, in the order the values are enumerated.
  /// </summary>
  public ImmutableArray<TKey> Keys { get; }

  /// <summary>
  /// Gets the values in the dictionary, in the order the keys are enumerated.
  /// </summary>
  public ImmutableArray<TValue> Values { get; }

  IEnumerable<TKey> IReadOnlyDictionary<TKey, TValue>.Keys => this.Keys;
  IEnumerable<TValue> IReadOnlyDictionary<TKey, TValue>.Values => this.Values;
  ICollection<TKey> IDictionary<TKey, TValue>.Keys => Array.AsReadOnly(this._keys);
  ICollection<TValue> IDictionary<TKey, TValue>.Values => Array.AsReadOnly(this._values);
  ICollection IDictionary.Keys => Array.AsReadOnly(this._keys);
  ICollection IDictionary.Values => Array.AsReadOnly(this._values);

  /// <summary>
  /// Determines whether the dictionary contains the specified key.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public bool ContainsKey(TKey key) => this._index.ContainsKey(key);

  /// <summary>
  /// Gets the value associated with the specified key.
  /// </summary>
#pragma warning disable CS8767 // Nullability mismatch with interface (older framework interfaces lack proper nullable annotations)
  public bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value) {
#pragma warning restore CS8767
    if (this._index.TryGetValue(key, out var i)) {
      value = this._values[i];
      return true;
    }

    value = default!;
    return false;
  }

  /// <summary>
  /// Copies the elements of the dictionary to an array.
  /// </summary>
  public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) {
    ArgumentNullException.ThrowIfNull(array);
    if (arrayIndex < 0 || arrayIndex > array.Length - this._keys.Length)
      throw new ArgumentOutOfRangeException(nameof(arrayIndex));

    for (var i = 0; i < this._keys.Length; ++i)
      array[arrayIndex + i] = new(this._keys[i], this._values[i]);
  }

  /// <summary>
  /// Copies the elements of the dictionary to a span.
  /// </summary>
  public void CopyTo(Span<KeyValuePair<TKey, TValue>> destination) {
    if (destination.Length < this._keys.Length)
      throw new ArgumentException("Destination span is too short.");

    for (var i = 0; i < this._keys.Length; ++i)
      destination[i] = new(this._keys[i], this._values[i]);
  }

  /// <summary>
  /// Returns an enumerator that iterates through the dictionary.
  /// </summary>
  public Enumerator GetEnumerator() => new(this._keys, this._values);

  IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator() => this.GetEnumerator();
  IEnumerator IEnumerable.GetEnumerator() => this.GetEnumerator();
  IDictionaryEnumerator IDictionary.GetEnumerator() => new DictionaryEnumerator(this.GetEnumerator());

  #region Explicit interface implementations (read-only throws)

  TValue IReadOnlyDictionary<TKey, TValue>.this[TKey key] => this[key];

  TValue IDictionary<TKey, TValue>.this[TKey key] {
    get => this[key];
    set => throw new NotSupportedException("Collection is read-only.");
  }

  object? IDictionary.this[object key] {
    get => key is TKey typedKey && this.TryGetValue(typedKey, out var value) ? value : null;
    set => throw new NotSupportedException("Collection is read-only.");
  }

  bool ICollection<KeyValuePair<TKey, TValue>>.IsReadOnly => true;
  bool IDictionary.IsFixedSize => true;
  bool IDictionary.IsReadOnly => true;
  bool ICollection.IsSynchronized => false;
  object ICollection.SyncRoot => this;

  void IDictionary<TKey, TValue>.Add(TKey key, TValue value) => throw new NotSupportedException("Collection is read-only.");
  void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> item) => throw new NotSupportedException("Collection is read-only.");
  void IDictionary.Add(object key, object? value) => throw new NotSupportedException("Collection is read-only.");
  bool IDictionary<TKey, TValue>.Remove(TKey key) => throw new NotSupportedException("Collection is read-only.");
  bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> item) => throw new NotSupportedException("Collection is read-only.");
  void IDictionary.Remove(object key) => throw new NotSupportedException("Collection is read-only.");
  void ICollection<KeyValuePair<TKey, TValue>>.Clear() => throw new NotSupportedException("Collection is read-only.");
  void IDictionary.Clear() => throw new NotSupportedException("Collection is read-only.");

  bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> item)
    => this.TryGetValue(item.Key, out var value) && EqualityComparer<TValue>.Default.Equals(value, item.Value);

  bool IDictionary.Contains(object key) => key is TKey typedKey && this.ContainsKey(typedKey);

  void ICollection.CopyTo(Array array, int index) {
    ArgumentNullException.ThrowIfNull(array);
    for (var i = 0; i < this._keys.Length; ++i)
      array.SetValue(new KeyValuePair<TKey, TValue>(this._keys[i], this._values[i]), index + i);
  }

  #endregion

  #region Nested Types

  /// <summary>
  /// Enumerates the elements of a <see cref="FrozenDictionary{TKey, TValue}"/>.
  /// </summary>
  public struct Enumerator : IEnumerator<KeyValuePair<TKey, TValue>> {
    private readonly TKey[] _keys;
    private readonly TValue[] _values;
    private int _index;

    internal Enumerator(TKey[] keys, TValue[] values) {
      this._keys = keys;
      this._values = values;
      this._index = -1;
    }

    /// <inheritdoc/>
    public readonly KeyValuePair<TKey, TValue> Current => new(this._keys[this._index], this._values[this._index]);
    readonly object IEnumerator.Current => this.Current;

    /// <inheritdoc/>
    public bool MoveNext() => ++this._index < this._keys.Length;

    /// <inheritdoc/>
    public void Reset() => this._index = -1;

    /// <inheritdoc/>
    public readonly void Dispose() { }
  }

  private sealed class DictionaryEnumerator(Enumerator enumerator) : IDictionaryEnumerator {
    private Enumerator _enumerator = enumerator;
    public DictionaryEntry Entry => new(this._enumerator.Current.Key, this._enumerator.Current.Value);
    public object Key => this._enumerator.Current.Key;
    public object? Value => this._enumerator.Current.Value;
    public object Current => this.Entry;
    public bool MoveNext() => this._enumerator.MoveNext();
    public void Reset() => this._enumerator.Reset();
  }

  #endregion
}

/// <summary>
/// Provides a set of initialization methods for instances of the <see cref="FrozenDictionary{TKey, TValue}"/> class.
/// </summary>
public static class FrozenDictionary {
  /// <summary>
  /// Creates a <see cref="FrozenDictionary{TKey, TValue}"/> from the specified collection.
  /// </summary>
  public static FrozenDictionary<TKey, TValue> ToFrozenDictionary<TKey, TValue>(
    this IEnumerable<KeyValuePair<TKey, TValue>> source,
    IEqualityComparer<TKey>? comparer = null
  ) where TKey : notnull {
    ArgumentNullException.ThrowIfNull(source);

    comparer ??= EqualityComparer<TKey>.Default;
    var dictionary = new Dictionary<TKey, TValue>(comparer);
    foreach (var kvp in source)
      dictionary[kvp.Key] = kvp.Value;

    return dictionary.Count == 0 && comparer == EqualityComparer<TKey>.Default
      ? FrozenDictionary<TKey, TValue>.Empty
      : new(dictionary, comparer);
  }

  extension<TSource>(IEnumerable<TSource> source)
  {
    /// <summary>
    /// Creates a <see cref="FrozenDictionary{TKey, TValue}"/> from the specified collection using the provided key selector.
    /// </summary>
    public FrozenDictionary<TKey, TSource> ToFrozenDictionary<TKey>(
      Func<TSource, TKey> keySelector,
      IEqualityComparer<TKey>? comparer = null
    ) where TKey : notnull {
      ArgumentNullException.ThrowIfNull(source);
      ArgumentNullException.ThrowIfNull(keySelector);

      comparer ??= EqualityComparer<TKey>.Default;
      var dictionary = new Dictionary<TKey, TSource>(comparer);
      foreach (var item in source)
        dictionary[keySelector(item)] = item;

      return dictionary.Count == 0 && comparer == EqualityComparer<TKey>.Default
        ? FrozenDictionary<TKey, TSource>.Empty
        : new(dictionary, comparer);
    }

    /// <summary>
    /// Creates a <see cref="FrozenDictionary{TKey, TValue}"/> from the specified collection using the provided key and element selectors.
    /// </summary>
    public FrozenDictionary<TKey, TElement> ToFrozenDictionary<TKey, TElement>(
      Func<TSource, TKey> keySelector,
      Func<TSource, TElement> elementSelector,
      IEqualityComparer<TKey>? comparer = null
    ) where TKey : notnull {
      ArgumentNullException.ThrowIfNull(source);
      ArgumentNullException.ThrowIfNull(keySelector);
      ArgumentNullException.ThrowIfNull(elementSelector);

      comparer ??= EqualityComparer<TKey>.Default;
      var dictionary = new Dictionary<TKey, TElement>(comparer);
      foreach (var item in source)
        dictionary[keySelector(item)] = elementSelector(item);

      return dictionary.Count == 0 && comparer == EqualityComparer<TKey>.Default
        ? FrozenDictionary<TKey, TElement>.Empty
        : new(dictionary, comparer);
    }
  }
}

#endif
