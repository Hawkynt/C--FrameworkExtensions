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
using System.ComponentModel;
using System.Runtime.CompilerServices;
using MethodImplOptions = Utilities.MethodImplOptions;

namespace System.Linq;

/// <summary>
/// Represents a sorted sequence.
/// </summary>
/// <typeparam name="TElement">The type of the elements of the sequence.</typeparam>
public interface IOrderedEnumerable<TElement> : IEnumerable<TElement> {

  /// <summary>
  /// Performs a subsequent ordering on the elements of the sequence according to a key.
  /// </summary>
  /// <param name="keySelector">The function that extracts the key of an element.</param>
  /// <param name="comparer">The comparer of the keys; <see langword="null"/> for the default one.</param>
  /// <param name="descending"><see langword="true"/> to sort in descending order; otherwise, <see langword="false"/>.</param>
  IOrderedEnumerable<TElement> CreateOrderedEnumerable<TKey>(Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending);

}

// Classic extension methods in the type the framework has them in, with its signatures: calls compiled here bind to
// the framework's own members, once a newer asset forwards the type.
public static partial class Enumerable {

  #region nested types

  /// <summary>
  /// One level of a sort; follows OrderedEnumerable of https://github.com/dotnet/runtime (MIT, .NET Foundation and Contributors).
  /// </summary>
  private abstract class AOrderedEnumerable<TElement>(IEnumerable<TElement> source) : IOrderedEnumerable<TElement> {

    /// <summary>Creates the sorter for this level and those before it, followed by the given one.</summary>
    internal abstract ASorter<TElement> CreateSorter(ASorter<TElement> next);

    public IOrderedEnumerable<TElement> CreateOrderedEnumerable<TKey>(Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending)
      => new OrderedEnumerable<TElement, TKey>(source, keySelector, comparer, descending, this)
      ;

    public IEnumerator<TElement> GetEnumerator() {
      var elements = new List<TElement>(source);
      if (elements.Count <= 0)
        yield break;

      foreach (var index in this.CreateSorter(null).Sort(elements))
        yield return elements[index];
    }

    IEnumerator IEnumerable.GetEnumerator() => this.GetEnumerator();

  }

  private sealed class OrderedEnumerable<TElement, TKey> : AOrderedEnumerable<TElement> {
    private readonly AOrderedEnumerable<TElement> _parent;
    private readonly Func<TElement, TKey> _keySelector;
    private readonly IComparer<TKey> _comparer;
    private readonly bool _isDescending;

    internal OrderedEnumerable(IEnumerable<TElement> source, Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool isDescending, AOrderedEnumerable<TElement> parent) : base(source) {
      ArgumentNullException.ThrowIfNull(source);
      ArgumentNullException.ThrowIfNull(keySelector);

      this._parent = parent;
      this._keySelector = keySelector;
      this._comparer = comparer ?? Comparer<TKey>.Default;
      this._isDescending = isDescending;
    }

    internal override ASorter<TElement> CreateSorter(ASorter<TElement> next) {
      ASorter<TElement> result = new Sorter<TElement, TKey>(this._keySelector, this._comparer, this._isDescending, next);
      return this._parent == null ? result : this._parent.CreateSorter(result);
    }

  }

  /// <summary>
  /// Sorts the indices of the elements; equal keys fall back to the index, which keeps the sort stable.
  /// </summary>
  private abstract class ASorter<TElement> : IComparer<int> {

    public abstract int Compare(int x, int y);

    /// <summary>Reads the keys of all elements, once per element.</summary>
    protected internal abstract void ReadKeys(List<TElement> elements);

    internal int[] Sort(List<TElement> elements) {
      this.ReadKeys(elements);

      var result = new int[elements.Count];
      for (var i = 0; i < result.Length; ++i)
        result[i] = i;

      Array.Sort(result, this);
      return result;
    }

  }

  private sealed class Sorter<TElement, TKey>(Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool isDescending, ASorter<TElement> next) : ASorter<TElement> {
    private TKey[] _keys;

    protected internal override void ReadKeys(List<TElement> elements) {
      var keys = new TKey[elements.Count];
      for (var i = 0; i < keys.Length; ++i)
        keys[i] = keySelector(elements[i]);

      this._keys = keys;
      next?.ReadKeys(elements);
    }

    public override int Compare(int x, int y) {
      // the framework's sort may compare an element with itself
      if (x == y)
        return 0;

      var result = comparer.Compare(this._keys[x], this._keys[y]);
      if (result == 0)
        return next?.Compare(x, y) ?? x.CompareTo(y);

      // not negated: that would keep int.MinValue negative
      return result > 0 != isDescending ? 1 : -1;
    }

  }

  #endregion

  /// <summary>
  /// Sorts the elements of a sequence in ascending order according to a key.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IOrderedEnumerable<TSource> OrderBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
    => new OrderedEnumerable<TSource, TKey>(source, keySelector, null, false, null)
    ;

  /// <summary>
  /// Sorts the elements of a sequence in ascending order by using a specified comparer.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IOrderedEnumerable<TSource> OrderBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IComparer<TKey> comparer)
    => new OrderedEnumerable<TSource, TKey>(source, keySelector, comparer, false, null)
    ;

  /// <summary>
  /// Sorts the elements of a sequence in descending order according to a key.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IOrderedEnumerable<TSource> OrderByDescending<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
    => new OrderedEnumerable<TSource, TKey>(source, keySelector, null, true, null)
    ;

  /// <summary>
  /// Sorts the elements of a sequence in descending order by using a specified comparer.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IOrderedEnumerable<TSource> OrderByDescending<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IComparer<TKey> comparer)
    => new OrderedEnumerable<TSource, TKey>(source, keySelector, comparer, true, null)
    ;

  /// <summary>
  /// Performs a subsequent ordering of the elements in a sequence in ascending order according to a key.
  /// </summary>
  public static IOrderedEnumerable<TSource> ThenBy<TSource, TKey>(this IOrderedEnumerable<TSource> source, Func<TSource, TKey> keySelector) {
    ArgumentNullException.ThrowIfNull(source);

    return source.CreateOrderedEnumerable(keySelector, null, false);
  }

  /// <summary>
  /// Performs a subsequent ordering of the elements in a sequence in ascending order by using a specified comparer.
  /// </summary>
  public static IOrderedEnumerable<TSource> ThenBy<TSource, TKey>(this IOrderedEnumerable<TSource> source, Func<TSource, TKey> keySelector, IComparer<TKey> comparer) {
    ArgumentNullException.ThrowIfNull(source);

    return source.CreateOrderedEnumerable(keySelector, comparer, false);
  }

  /// <summary>
  /// Performs a subsequent ordering of the elements in a sequence in descending order according to a key.
  /// </summary>
  public static IOrderedEnumerable<TSource> ThenByDescending<TSource, TKey>(this IOrderedEnumerable<TSource> source, Func<TSource, TKey> keySelector) {
    ArgumentNullException.ThrowIfNull(source);

    return source.CreateOrderedEnumerable(keySelector, null, true);
  }

  /// <summary>
  /// Performs a subsequent ordering of the elements in a sequence in descending order by using a specified comparer.
  /// </summary>
  public static IOrderedEnumerable<TSource> ThenByDescending<TSource, TKey>(this IOrderedEnumerable<TSource> source, Func<TSource, TKey> keySelector, IComparer<TKey> comparer) {
    ArgumentNullException.ThrowIfNull(source);

    return source.CreateOrderedEnumerable(keySelector, comparer, true);
  }

}

// Where these members were before, with the signatures they had: only for libraries built against an earlier release,
// thus no extension methods.
public static partial class EnumerablePolyfills {

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<TSource> OrderBy<TSource, TKey>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
    => Enumerable.OrderBy(source, keySelector)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<TSource> OrderBy<TSource, TKey>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IComparer<TKey> comparer)
    => Enumerable.OrderBy(source, keySelector, comparer)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<TSource> OrderByDescending<TSource, TKey>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
    => Enumerable.OrderByDescending(source, keySelector)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<TSource> OrderByDescending<TSource, TKey>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IComparer<TKey> comparer)
    => Enumerable.OrderByDescending(source, keySelector, comparer)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<TSource> ThenBy<TSource, TKey>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
    => source is IOrderedEnumerable<TSource> ordered ? Enumerable.ThenBy(ordered, keySelector) : Enumerable.OrderBy(source, keySelector)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<TSource> ThenBy<TSource, TKey>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IComparer<TKey> comparer)
    => source is IOrderedEnumerable<TSource> ordered ? Enumerable.ThenBy(ordered, keySelector, comparer) : Enumerable.OrderBy(source, keySelector, comparer)
    ;

}

#endif
