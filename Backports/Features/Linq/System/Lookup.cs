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

#if !SUPPORTS_LINQ
using System.Collections;
using System.Collections.Generic;

namespace System.Linq;

/// <summary>
/// Represents a collection of keys each mapped to one or more values.
/// </summary>
/// <remarks>Follows Lookup of https://github.com/dotnet/runtime (MIT, .NET Foundation and Contributors).</remarks>
/// <typeparam name="TKey">The type of the keys.</typeparam>
/// <typeparam name="TElement">The type of the values.</typeparam>
public class Lookup<TKey, TElement> : ILookup<TKey, TElement> {

  private readonly IEqualityComparer<TKey> _comparer;
  private Grouping<TKey, TElement>[] _buckets = new Grouping<TKey, TElement>[7];

  // the groups form a ring in the order they were created, so the one after the last is the first
  private Grouping<TKey, TElement> _last;

  private Lookup(IEqualityComparer<TKey> comparer) => this._comparer = comparer ?? EqualityComparer<TKey>.Default;

  internal static Lookup<TKey, TElement> Create<TSource>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer) {
    var result = new Lookup<TKey, TElement>(comparer);
    foreach (var item in source)
      result._GetOrCreate(keySelector(item)).Add(elementSelector(item));

    return result;
  }

  /// <summary>
  /// Gets the number of keys.
  /// </summary>
  public int Count { get; private set; }

  /// <summary>
  /// Gets the values of a key; none if the key is missing.
  /// </summary>
  /// <param name="key">The key.</param>
  public IEnumerable<TElement> this[TKey key] => (IEnumerable<TElement>)this._Find(key, this._GetHashCode(key)) ?? [];

  /// <summary>
  /// Determines whether a key is present.
  /// </summary>
  /// <param name="key">The key.</param>
  /// <returns><see langword="true"/> if there is at least one value for the key; otherwise, <see langword="false"/>.</returns>
  public bool Contains(TKey key) => this._Find(key, this._GetHashCode(key)) != null;

  /// <summary>
  /// Applies a function to each key and its values.
  /// </summary>
  /// <param name="resultSelector">The function that creates a result from a key and its values.</param>
  /// <returns>The results, in the order of the keys.</returns>
  public IEnumerable<TResult> ApplyResultSelector<TResult>(Func<TKey, IEnumerable<TElement>, TResult> resultSelector) {
    var group = this._last;
    if (group == null)
      yield break;

    do {
      group = group.Next;
      yield return resultSelector(group.Key, group.ToTrimmedArray());
    } while (group != this._last);
  }

  /// <summary>
  /// Returns an enumerator over the groups, in the order of their first element.
  /// </summary>
  public IEnumerator<IGrouping<TKey, TElement>> GetEnumerator() {
    var group = this._last;
    if (group == null)
      yield break;

    do {
      group = group.Next;
      yield return group;
    } while (group != this._last);
  }

  IEnumerator IEnumerable.GetEnumerator() => this.GetEnumerator();

  // a comparer may refuse null
  private int _GetHashCode(TKey key) => key == null ? 0 : this._comparer.GetHashCode(key) & int.MaxValue;

  private Grouping<TKey, TElement> _Find(TKey key, int hashCode) {
    for (var group = this._buckets[hashCode % this._buckets.Length]; group != null; group = group.NextInBucket)
      if (group.HashCode == hashCode && this._comparer.Equals(group.Key, key))
        return group;

    return null;
  }

  private Grouping<TKey, TElement> _GetOrCreate(TKey key) {
    var hashCode = this._GetHashCode(key);
    var result = this._Find(key, hashCode);
    if (result != null)
      return result;

    if (this.Count == this._buckets.Length)
      this._Grow();

    result = new(key, hashCode);
    this._AddToBucket(result);
    if (this._last == null)
      result.Next = result;
    else {
      result.Next = this._last.Next;
      this._last.Next = result;
    }

    this._last = result;
    ++this.Count;
    return result;
  }

  private void _AddToBucket(Grouping<TKey, TElement> group) {
    ref var bucket = ref this._buckets[group.HashCode % this._buckets.Length];
    group.NextInBucket = bucket;
    bucket = group;
  }

  private void _Grow() {
    this._buckets = new Grouping<TKey, TElement>[checked(this.Count * 2 + 1)];
    var group = this._last;
    do {
      group = group.Next;
      this._AddToBucket(group);
    } while (group != this._last);
  }

}

#endif
