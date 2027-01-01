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
using Guard;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using MethodImplOptions = Utilities.MethodImplOptions;

namespace System.Linq;

// ReSharper disable PartialTypeWithSinglePart
// ReSharper disable UnusedMember.Global

/// <summary>
/// Provides static methods for querying objects that implement IEnumerable.
/// This class is required for reflection-based LINQ method access (e.g., typeof(Enumerable).GetMethod("Cast")).
/// </summary>
public static partial class Enumerable {

  /// <summary>
  /// Casts the elements of an IEnumerable to the specified type.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IEnumerable<TResult> Cast<TResult>(this IEnumerable source) {
    ArgumentNullException.ThrowIfNull(source);

    return source as IEnumerable<TResult> ?? Invoke(source);

    static IEnumerable<TResult> Invoke(IEnumerable items) {
      foreach (var item in items)
        yield return (TResult)item;
    }
  }

  /// <summary>
  /// Filters the elements of an IEnumerable based on a specified type.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IEnumerable<TResult> OfType<TResult>(this IEnumerable source) {
    ArgumentNullException.ThrowIfNull(source);

    return Invoke(source);

    static IEnumerable<TResult> Invoke(IEnumerable items) {
      foreach (var item in items)
        if (item is TResult result)
          yield return result;
    }
  }

  /// <summary>
  /// Generates a sequence of integral numbers within a specified range.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IEnumerable<int> Range(int start, int count) {
    if (count < 0)
      AlwaysThrow.ArgumentOutOfRangeException(nameof(count));
    if ((long)start + count - 1 > int.MaxValue)
      AlwaysThrow.ArgumentOutOfRangeException(nameof(count));

    return Invoke(start, count);

    static IEnumerable<int> Invoke(int start, int count) {
      for (var i = 0; i < count; ++i)
        yield return start + i;
    }
  }

  /// <summary>
  /// Generates a sequence that contains one repeated value.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IEnumerable<TResult> Repeat<TResult>(TResult element, int count) {
    if (count < 0)
      AlwaysThrow.ArgumentOutOfRangeException(nameof(count));

    return Invoke(element, count);

    static IEnumerable<TResult> Invoke(TResult element, int count) {
      for (var i = 0; i < count; ++i)
        yield return element;
    }
  }

  /// <summary>
  /// Returns an empty IEnumerable that has the specified type argument.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IEnumerable<TResult> Empty<TResult>() => [];

  /// <summary>
  /// Computes the sum of a sequence of numbers.
  /// </summary>
  public static int Sum(this IEnumerable<int> source) {
    ArgumentNullException.ThrowIfNull(source);
    var result = 0;
    foreach (var item in source)
      result = checked(result + item);
    return result;
  }

  /// <summary>
  /// Computes the sum of a sequence of numbers.
  /// </summary>
  public static int? Sum(this IEnumerable<int?> source) {
    ArgumentNullException.ThrowIfNull(source);
    var result = 0;
    foreach (var item in source)
      result = checked(result + item.GetValueOrDefault());
    return result;
  }

  /// <summary>
  /// Computes the sum of a sequence of numbers.
  /// </summary>
  public static long Sum(this IEnumerable<long> source) {
    ArgumentNullException.ThrowIfNull(source);
    var result = 0L;
    foreach (var item in source)
      result = checked(result + item);
    return result;
  }

  /// <summary>
  /// Computes the sum of a sequence of numbers.
  /// </summary>
  public static long? Sum(this IEnumerable<long?> source) {
    ArgumentNullException.ThrowIfNull(source);
    var result = 0L;
    foreach (var item in source)
      result = checked(result + item.GetValueOrDefault());
    return result;
  }

  /// <summary>
  /// Computes the sum of a sequence of numbers.
  /// </summary>
  public static float Sum(this IEnumerable<float> source) {
    ArgumentNullException.ThrowIfNull(source);
    var result = 0d;
    foreach (var item in source)
      result += item;
    return (float)result;
  }

  /// <summary>
  /// Computes the sum of a sequence of numbers.
  /// </summary>
  public static float? Sum(this IEnumerable<float?> source) {
    ArgumentNullException.ThrowIfNull(source);
    var result = 0d;
    foreach (var item in source)
      result += item.GetValueOrDefault();
    return (float)result;
  }

  /// <summary>
  /// Computes the sum of a sequence of numbers.
  /// </summary>
  public static double Sum(this IEnumerable<double> source) {
    ArgumentNullException.ThrowIfNull(source);
    var result = 0d;
    foreach (var item in source)
      result += item;
    return result;
  }

  /// <summary>
  /// Computes the sum of a sequence of numbers.
  /// </summary>
  public static double? Sum(this IEnumerable<double?> source) {
    ArgumentNullException.ThrowIfNull(source);
    var result = 0d;
    foreach (var item in source)
      result += item.GetValueOrDefault();
    return result;
  }

  /// <summary>
  /// Computes the sum of a sequence of numbers.
  /// </summary>
  public static decimal Sum(this IEnumerable<decimal> source) {
    ArgumentNullException.ThrowIfNull(source);
    var result = 0m;
    foreach (var item in source)
      result += item;
    return result;
  }

  /// <summary>
  /// Computes the sum of a sequence of numbers.
  /// </summary>
  public static decimal? Sum(this IEnumerable<decimal?> source) {
    ArgumentNullException.ThrowIfNull(source);
    var result = 0m;
    foreach (var item in source)
      result += item.GetValueOrDefault();
    return result;
  }

  /// <summary>
  /// Computes the sum of the numbers selected from the elements of a sequence.
  /// </summary>
  public static int Sum<TSource>(this IEnumerable<TSource> source, Func<TSource, int> selector) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(selector);
    var result = 0;
    foreach (var item in source)
      result = checked(result + selector(item));
    return result;
  }

  /// <summary>
  /// Computes the sum of the numbers selected from the elements of a sequence.
  /// </summary>
  public static int? Sum<TSource>(this IEnumerable<TSource> source, Func<TSource, int?> selector) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(selector);
    var result = 0;
    foreach (var item in source)
      result = checked(result + selector(item).GetValueOrDefault());
    return result;
  }

  /// <summary>
  /// Computes the sum of the numbers selected from the elements of a sequence.
  /// </summary>
  public static long Sum<TSource>(this IEnumerable<TSource> source, Func<TSource, long> selector) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(selector);
    var result = 0L;
    foreach (var item in source)
      result = checked(result + selector(item));
    return result;
  }

  /// <summary>
  /// Computes the sum of the numbers selected from the elements of a sequence.
  /// </summary>
  public static long? Sum<TSource>(this IEnumerable<TSource> source, Func<TSource, long?> selector) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(selector);
    var result = 0L;
    foreach (var item in source)
      result = checked(result + selector(item).GetValueOrDefault());
    return result;
  }

  /// <summary>
  /// Computes the sum of the numbers selected from the elements of a sequence.
  /// </summary>
  public static float Sum<TSource>(this IEnumerable<TSource> source, Func<TSource, float> selector) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(selector);
    var result = 0d;
    foreach (var item in source)
      result += selector(item);
    return (float)result;
  }

  /// <summary>
  /// Computes the sum of the numbers selected from the elements of a sequence.
  /// </summary>
  public static float? Sum<TSource>(this IEnumerable<TSource> source, Func<TSource, float?> selector) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(selector);
    var result = 0d;
    foreach (var item in source)
      result += selector(item).GetValueOrDefault();
    return (float)result;
  }

  /// <summary>
  /// Computes the sum of the numbers selected from the elements of a sequence.
  /// </summary>
  public static double Sum<TSource>(this IEnumerable<TSource> source, Func<TSource, double> selector) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(selector);
    var result = 0d;
    foreach (var item in source)
      result += selector(item);
    return result;
  }

  /// <summary>
  /// Computes the sum of the numbers selected from the elements of a sequence.
  /// </summary>
  public static double? Sum<TSource>(this IEnumerable<TSource> source, Func<TSource, double?> selector) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(selector);
    var result = 0d;
    foreach (var item in source)
      result += selector(item).GetValueOrDefault();
    return result;
  }

  /// <summary>
  /// Computes the sum of the numbers selected from the elements of a sequence.
  /// </summary>
  public static decimal Sum<TSource>(this IEnumerable<TSource> source, Func<TSource, decimal> selector) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(selector);
    var result = 0m;
    foreach (var item in source)
      result += selector(item);
    return result;
  }

  /// <summary>
  /// Computes the sum of the numbers selected from the elements of a sequence.
  /// </summary>
  public static decimal? Sum<TSource>(this IEnumerable<TSource> source, Func<TSource, decimal?> selector) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(selector);
    var result = 0m;
    foreach (var item in source)
      result += selector(item).GetValueOrDefault();
    return result;
  }

  /// <summary>
  /// Creates an array from a sequence.
  /// </summary>
  public static TSource[] ToArray<TSource>(this IEnumerable<TSource> source) {
    ArgumentNullException.ThrowIfNull(source);

    switch (source) {
      case ICollection<TSource> collection: {
        var result = new TSource[collection.Count];
        collection.CopyTo(result, 0);
        return result;
      }
      default:
        return new List<TSource>(source).ToArray();
    }
  }

  /// <summary>
  /// Creates a <see cref="List{T}"/> from a sequence.
  /// </summary>
  public static List<TSource> ToList<TSource>(this IEnumerable<TSource> source) {
    ArgumentNullException.ThrowIfNull(source);

    return source switch {
      ICollection<TSource> collection => new(collection),
      _ => new(source)
    };
  }

  /// <summary>
  /// Creates an <see cref="ILookup{TKey,TElement}"/> from a sequence according to a key.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static ILookup<TKey, TSource> ToLookup<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
    => source.ToLookup(keySelector, EqualityComparer<TKey>.Default)
    ;

  /// <summary>
  /// Creates an <see cref="ILookup{TKey,TElement}"/> from a sequence according to a key.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static ILookup<TKey, TSource> ToLookup<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IEqualityComparer<TKey> comparer)
    => source.ToLookup(keySelector, i => i, comparer)
    ;

  /// <summary>
  /// Creates an <see cref="ILookup{TKey,TElement}"/> from a sequence according to a key.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static ILookup<TKey, TElement> ToLookup<TSource, TKey, TElement>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector)
    => source.ToLookup(keySelector, elementSelector, EqualityComparer<TKey>.Default)
    ;

  /// <summary>
  /// Creates an <see cref="ILookup{TKey,TElement}"/> from a sequence according to a key.
  /// </summary>
  public static ILookup<TKey, TElement> ToLookup<TSource, TKey, TElement>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(keySelector);
    ArgumentNullException.ThrowIfNull(elementSelector);

    comparer ??= EqualityComparer<TKey>.Default;
    var lookup = new Lookup<TKey, TElement>(comparer);
    foreach (var item in source)
      lookup.Add(keySelector(item), elementSelector(item));

    return lookup;
  }

  /// <summary>
  /// Filters a sequence of values based on a predicate.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IEnumerable<TSource> Where<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(predicate);

    return Invoke(source, predicate);

    static IEnumerable<TSource> Invoke(IEnumerable<TSource> source, Func<TSource, bool> predicate) {
      foreach (var item in source)
        if (predicate(item))
          yield return item;
    }
  }

  /// <summary>
  /// Filters a sequence of values based on a predicate.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IEnumerable<TSource> Where<TSource>(this IEnumerable<TSource> source, Func<TSource, int, bool> predicate) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(predicate);

    return Invoke(source, predicate);

    static IEnumerable<TSource> Invoke(IEnumerable<TSource> source, Func<TSource, int, bool> predicate) {
      var i = 0;
      foreach (var item in source)
        if (predicate(item, i++))
          yield return item;
    }
  }

  /// <summary>
  /// Projects each element of a sequence into a new form.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IEnumerable<TResult> Select<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, TResult> selector) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(selector);

    return Invoke(source, selector);

    static IEnumerable<TResult> Invoke(IEnumerable<TSource> source, Func<TSource, TResult> selector) {
      foreach (var item in source)
        yield return selector(item);
    }
  }

  /// <summary>
  /// Projects each element of a sequence into a new form.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IEnumerable<TResult> Select<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, int, TResult> selector) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(selector);

    return Invoke(source, selector);

    static IEnumerable<TResult> Invoke(IEnumerable<TSource> source, Func<TSource, int, TResult> selector) {
      var index = 0;
      foreach (var item in source)
        yield return selector(item, index++);
    }
  }

  /// <summary>
  /// Returns the first element of a sequence.
  /// </summary>
  public static TSource First<TSource>(this IEnumerable<TSource> source) {
    ArgumentNullException.ThrowIfNull(source);

    foreach (var item in source)
      return item;

    _ThrowNoElements();
    return default;
  }

  /// <summary>
  /// Returns the first element of a sequence that satisfies a condition.
  /// </summary>
  public static TSource First<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(predicate);

    foreach (var item in source)
      if (predicate(item))
        return item;

    _ThrowNoElements();
    return default;
  }

  /// <summary>
  /// Returns the first element of a sequence, or a default value if there is none.
  /// </summary>
  public static TSource? FirstOrDefault<TSource>(this IEnumerable<TSource> source) {
    ArgumentNullException.ThrowIfNull(source);

    foreach (var item in source)
      return item;

    return default;
  }

  /// <summary>
  /// Returns the only element of a sequence.
  /// </summary>
  public static TSource Single<TSource>(this IEnumerable<TSource> source) {
    ArgumentNullException.ThrowIfNull(source);

    var result = default(TSource);
    var found = false;
    foreach (var item in source) {
      if (found)
        AlwaysThrow.InvalidOperationException("Sequence contains more than one element");

      result = item;
      found = true;
    }

    if (!found)
      _ThrowNoElements();

    return result!;
  }

  /// <summary>
  /// Returns the only element of a sequence that satisfies a condition.
  /// </summary>
  public static TSource Single<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(predicate);

    var result = default(TSource);
    var found = false;
    foreach (var item in source) {
      if (!predicate(item))
        continue;

      if (found)
        AlwaysThrow.InvalidOperationException("Sequence contains more than one element");

      result = item;
      found = true;
    }

    if (!found)
      _ThrowNoElements();

    return result!;
  }

  /// <summary>
  /// Returns the only element of a sequence, or a default value if there is none.
  /// </summary>
  public static TSource? SingleOrDefault<TSource>(this IEnumerable<TSource> source) {
    ArgumentNullException.ThrowIfNull(source);

    var result = default(TSource);
    var found = false;
    foreach (var item in source) {
      if (found)
        AlwaysThrow.InvalidOperationException("Sequence contains more than one element");

      result = item;
      found = true;
    }

    return result;
  }

  /// <summary>
  /// Returns the last element of a sequence.
  /// </summary>
  public static TSource Last<TSource>(this IEnumerable<TSource> source) {
    ArgumentNullException.ThrowIfNull(source);

    var result = default(TSource);
    var found = false;
    foreach (var item in source) {
      result = item;
      found = true;
    }

    if (!found)
      _ThrowNoElements();

    return result!;
  }

  /// <summary>
  /// Returns the last element of a sequence that satisfies a condition.
  /// </summary>
  public static TSource Last<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(predicate);

    var result = default(TSource);
    var found = false;
    foreach (var item in source) {
      if (!predicate(item))
        continue;

      result = item;
      found = true;
    }

    if (!found)
      _ThrowNoElements();

    return result!;
  }

  /// <summary>
  /// Returns the last element of a sequence, or a default value if there is none.
  /// </summary>
  public static TSource? LastOrDefault<TSource>(this IEnumerable<TSource> source) {
    ArgumentNullException.ThrowIfNull(source);

    var result = default(TSource);
    foreach (var item in source)
      result = item;

    return result;
  }

  /// <summary>
  /// Returns the smallest value of a sequence, leaving nulls out.
  /// </summary>
  public static TSource Min<TSource>(this IEnumerable<TSource> source) {
    ArgumentNullException.ThrowIfNull(source);

    var comparer = Comparer<TSource>.Default;
    using var enumerator = source.GetEnumerator();

    // types that have a null leave it out, and get it when there is nothing else
    TSource min = default;
    if (min == null) {
      do {
        if (!enumerator.MoveNext())
          return min;

        min = enumerator.Current;
      } while (min == null);

      while (enumerator.MoveNext()) {
        var current = enumerator.Current;
        if (current != null && comparer.Compare(current, min) < 0)
          min = current;
      }

      return min;
    }

    if (!enumerator.MoveNext())
      _ThrowNoElements();

    min = enumerator.Current;
    while (enumerator.MoveNext()) {
      var current = enumerator.Current;
      if (comparer.Compare(current, min) < 0)
        min = current;
    }

    return min;
  }

  /// <summary>
  /// Returns the largest value of a sequence, leaving nulls out.
  /// </summary>
  public static TSource Max<TSource>(this IEnumerable<TSource> source) {
    ArgumentNullException.ThrowIfNull(source);

    var comparer = Comparer<TSource>.Default;
    using var enumerator = source.GetEnumerator();

    // types that have a null leave it out, and get it when there is nothing else
    TSource max = default;
    if (max == null) {
      do {
        if (!enumerator.MoveNext())
          return max;

        max = enumerator.Current;
      } while (max == null);

      while (enumerator.MoveNext()) {
        var current = enumerator.Current;
        if (current != null && comparer.Compare(current, max) > 0)
          max = current;
      }

      return max;
    }

    if (!enumerator.MoveNext())
      _ThrowNoElements();

    max = enumerator.Current;
    while (enumerator.MoveNext()) {
      var current = enumerator.Current;
      if (comparer.Compare(current, max) > 0)
        max = current;
    }

    return max;
  }

  /// <summary>
  /// Determines whether a sequence has any elements.
  /// </summary>
  public static bool Any<TSource>(this IEnumerable<TSource> source) {
    ArgumentNullException.ThrowIfNull(source);

    using var enumerator = source.GetEnumerator();
    return enumerator.MoveNext();
  }

  /// <summary>
  /// Determines whether any element of a sequence satisfies a condition.
  /// </summary>
  public static bool Any<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(predicate);

    foreach (var item in source)
      if (predicate(item))
        return true;

    return false;
  }

  /// <summary>
  /// Determines whether all elements of a sequence satisfy a condition.
  /// </summary>
  public static bool All<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(predicate);

    foreach (var item in source)
      if (!predicate(item))
        return false;

    return true;
  }

  /// <summary>
  /// Returns the number of elements in a sequence.
  /// </summary>
  public static int Count<TSource>(this IEnumerable<TSource> source) {
    ArgumentNullException.ThrowIfNull(source);

    if (source is ICollection<TSource> collection)
      return collection.Count;

    var count = 0;
    foreach (var _ in source)
      ++count;

    return count;
  }

  /// <summary>
  /// Returns how many elements of a sequence satisfy a condition.
  /// </summary>
  public static int Count<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(predicate);

    var count = 0;
    foreach (var item in source)
      if (predicate(item))
        ++count;

    return count;
  }

  /// <summary>
  /// Applies an accumulator function over a sequence.
  /// </summary>
  public static TAccumulate Aggregate<TSource, TAccumulate>(this IEnumerable<TSource> source, TAccumulate seed, Func<TAccumulate, TSource, TAccumulate> func) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(func);

    var result = seed;
    foreach (var item in source)
      result = func(result, item);

    return result;
  }

  /// <summary>
  /// Applies an accumulator function over a sequence.
  /// </summary>
  public static TResult Aggregate<TSource, TAccumulate, TResult>(this IEnumerable<TSource> source, TAccumulate seed, Func<TAccumulate, TSource, TAccumulate> func, Func<TAccumulate, TResult> resultSelector) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(func);
    ArgumentNullException.ThrowIfNull(resultSelector);

    var result = seed;
    foreach (var item in source)
      result = func(result, item);

    return resultSelector(result);
  }

  /// <summary>
  /// Applies an accumulator function over a sequence.
  /// </summary>
  public static TSource Aggregate<TSource>(this IEnumerable<TSource> source, Func<TSource, TSource, TSource> func) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(func);

    using var enumerator = source.GetEnumerator();
    if (!enumerator.MoveNext())
      _ThrowNoElements();

    var result = enumerator.Current;
    while (enumerator.MoveNext())
      result = func(result, enumerator.Current);

    return result;
  }

  /// <summary>
  /// Projects each element of a sequence to a sequence and flattens the results into one.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IEnumerable<TResult> SelectMany<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, IEnumerable<TResult>> selector) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(selector);

    return Invoke(source, selector);

    static IEnumerable<TResult> Invoke(IEnumerable<TSource> source, Func<TSource, IEnumerable<TResult>> selector) {
      foreach (var item in source)
        foreach (var subItem in selector(item))
          yield return subItem;
    }
  }

  /// <summary>
  /// Projects each element of a sequence to a sequence and flattens the results into one.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IEnumerable<TResult> SelectMany<TSource, TCollection, TResult>(this IEnumerable<TSource> source, Func<TSource, IEnumerable<TCollection>> collectionSelector, Func<TSource, TCollection, TResult> resultSelector) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(collectionSelector);
    ArgumentNullException.ThrowIfNull(resultSelector);

    return Invoke(source, collectionSelector, resultSelector);

    static IEnumerable<TResult> Invoke(IEnumerable<TSource> source, Func<TSource, IEnumerable<TCollection>> collectionSelector, Func<TSource, TCollection, TResult> resultSelector) {
      foreach (var item in source)
        foreach (var subItem in collectionSelector(item))
          yield return resultSelector(item, subItem);
    }
  }

  /// <summary>
  /// Inverts the order of the elements in a sequence.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IEnumerable<TSource> Reverse<TSource>(this IEnumerable<TSource> source) {
    ArgumentNullException.ThrowIfNull(source);

    return Invoke(source);

    static IEnumerable<TSource> Invoke(IEnumerable<TSource> source) {
      var list = source.ToList();
      for (var i = list.Count - 1; i >= 0; --i)
        yield return list[i];
    }
  }

  /// <summary>
  /// Returns the distinct elements of a sequence.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IEnumerable<TSource> Distinct<TSource>(this IEnumerable<TSource> source)
    => source.Distinct(EqualityComparer<TSource>.Default)
    ;

  /// <summary>
  /// Returns the distinct elements of a sequence.
  /// </summary>
  public static IEnumerable<TSource> Distinct<TSource>(this IEnumerable<TSource> source, IEqualityComparer<TSource> comparer) {
    ArgumentNullException.ThrowIfNull(source);

    return Invoke(source, comparer ?? EqualityComparer<TSource>.Default);

    static IEnumerable<TSource> Invoke(IEnumerable<TSource> source, IEqualityComparer<TSource> comparer) {
      var seen = new Dictionary<EnumerablePolyfills.Wrapper<TSource>, bool>(new EnumerablePolyfills.WrapperComparer<TSource>());
      foreach (var item in source) {
        var wrapper = new EnumerablePolyfills.Wrapper<TSource>(item, comparer);
        if (seen.ContainsKey(wrapper))
          continue;

        seen[wrapper] = true;
        yield return item;
      }
    }
  }

  /// <summary>
  /// Returns the distinct elements of the first sequence that the second one lacks.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IEnumerable<TSource> Except<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second)
    => first.Except(second, EqualityComparer<TSource>.Default)
    ;

  /// <summary>
  /// Returns the distinct elements of the first sequence that the second one lacks.
  /// </summary>
  public static IEnumerable<TSource> Except<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource>? comparer) {
    ArgumentNullException.ThrowIfNull(first);
    ArgumentNullException.ThrowIfNull(second);

    return Invoke(first, second, comparer ?? EqualityComparer<TSource>.Default);

    static IEnumerable<TSource> Invoke(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer) {
      var set = new Dictionary<EnumerablePolyfills.Wrapper<TSource>, bool>(new EnumerablePolyfills.WrapperComparer<TSource>());
      foreach (var item in second)
        set[new EnumerablePolyfills.Wrapper<TSource>(item, comparer)] = true;

      foreach (var item in first) {
        var wrapper = new EnumerablePolyfills.Wrapper<TSource>(item, comparer);
        if (set.ContainsKey(wrapper))
          continue;

        set[wrapper] = true;
        yield return item;
      }
    }
  }

  /// <summary>
  /// Returns the distinct elements that both sequences have.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IEnumerable<TSource> Intersect<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second)
    => first.Intersect(second, EqualityComparer<TSource>.Default)
    ;

  /// <summary>
  /// Returns the distinct elements that both sequences have.
  /// </summary>
  public static IEnumerable<TSource> Intersect<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource>? comparer) {
    ArgumentNullException.ThrowIfNull(first);
    ArgumentNullException.ThrowIfNull(second);

    return Invoke(first, second, comparer ?? EqualityComparer<TSource>.Default);

    static IEnumerable<TSource> Invoke(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer) {
      var set = new Dictionary<EnumerablePolyfills.Wrapper<TSource>, bool>(new EnumerablePolyfills.WrapperComparer<TSource>());
      foreach (var item in second)
        set[new EnumerablePolyfills.Wrapper<TSource>(item, comparer)] = true;

      var returned = new Dictionary<EnumerablePolyfills.Wrapper<TSource>, bool>(new EnumerablePolyfills.WrapperComparer<TSource>());
      foreach (var item in first) {
        var wrapper = new EnumerablePolyfills.Wrapper<TSource>(item, comparer);
        if (set.ContainsKey(wrapper) && !returned.ContainsKey(wrapper)) {
          returned[wrapper] = true;
          yield return item;
        }
      }
    }
  }

  /// <summary>
  /// Returns the distinct elements of both sequences.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IEnumerable<TSource> Union<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second)
    => first.Union(second, EqualityComparer<TSource>.Default)
    ;

  /// <summary>
  /// Returns the distinct elements of both sequences.
  /// </summary>
  public static IEnumerable<TSource> Union<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource>? comparer) {
    ArgumentNullException.ThrowIfNull(first);
    ArgumentNullException.ThrowIfNull(second);

    return Invoke(first, second, comparer ?? EqualityComparer<TSource>.Default);

    static IEnumerable<TSource> Invoke(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer) {
      var set = new Dictionary<EnumerablePolyfills.Wrapper<TSource>, bool>(new EnumerablePolyfills.WrapperComparer<TSource>());
      foreach (var item in first) {
        var wrapper = new EnumerablePolyfills.Wrapper<TSource>(item, comparer);
        if (!set.ContainsKey(wrapper)) {
          set[wrapper] = true;
          yield return item;
        }
      }
      foreach (var item in second) {
        var wrapper = new EnumerablePolyfills.Wrapper<TSource>(item, comparer);
        if (!set.ContainsKey(wrapper)) {
          set[wrapper] = true;
          yield return item;
        }
      }
    }
  }

  /// <summary>
  /// Determines whether a sequence contains a specified element.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool Contains<TSource>(this IEnumerable<TSource> source, TSource value)
    => source is ICollection<TSource> collection ? collection.Contains(value) : source.Contains(value, EqualityComparer<TSource>.Default)
    ;

  /// <summary>
  /// Determines whether a sequence contains a specified element.
  /// </summary>
  public static bool Contains<TSource>(this IEnumerable<TSource> source, TSource value, IEqualityComparer<TSource> comparer) {
    ArgumentNullException.ThrowIfNull(source);

    comparer ??= EqualityComparer<TSource>.Default;
    foreach (var item in source)
      if (comparer.Equals(item, value))
        return true;

    return false;
  }

  /// <summary>
  /// Bypasses a number of elements and returns the remaining ones.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IEnumerable<TSource> Skip<TSource>(this IEnumerable<TSource> source, int count) {
    ArgumentNullException.ThrowIfNull(source);

    return Invoke(source, count);

    static IEnumerable<TSource> Invoke(IEnumerable<TSource> source, int count) {
      var skipped = 0;
      foreach (var item in source) {
        if (skipped < count) {
          ++skipped;
          continue;
        }
        yield return item;
      }
    }
  }

  /// <summary>
  /// Returns a number of elements from the start of a sequence.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IEnumerable<TSource> Take<TSource>(this IEnumerable<TSource> source, int count) {
    ArgumentNullException.ThrowIfNull(source);

    return Invoke(source, count);

    static IEnumerable<TSource> Invoke(IEnumerable<TSource> source, int count) {
      if (count <= 0)
        yield break;

      foreach (var item in source) {
        yield return item;
        if (--count <= 0)
          yield break;
      }
    }
  }

  /// <summary>
  /// Concatenates two sequences.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IEnumerable<TSource> Concat<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second) {
    ArgumentNullException.ThrowIfNull(first);
    ArgumentNullException.ThrowIfNull(second);

    return Invoke(first, second);

    static IEnumerable<TSource> Invoke(IEnumerable<TSource> first, IEnumerable<TSource> second) {
      foreach (var item in first)
        yield return item;
      foreach (var item in second)
        yield return item;
    }
  }

  /// <summary>
  /// Returns the elements of a sequence, or a single default value if it is empty.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IEnumerable<TSource> DefaultIfEmpty<TSource>(this IEnumerable<TSource> source)
    => source.DefaultIfEmpty(default!)
    ;

  /// <summary>
  /// Returns the elements of a sequence, or a single default value if it is empty.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IEnumerable<TSource> DefaultIfEmpty<TSource>(this IEnumerable<TSource> source, TSource defaultValue) {
    ArgumentNullException.ThrowIfNull(source);

    return Invoke(source, defaultValue);

    static IEnumerable<TSource> Invoke(IEnumerable<TSource> source, TSource defaultValue) {
      var hasElements = false;
      foreach (var item in source) {
        hasElements = true;
        yield return item;
      }
      if (!hasElements)
        yield return defaultValue;
    }
  }

  /// <summary>
  /// Returns the element at a specified index in a sequence.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static TSource ElementAt<TSource>(this IEnumerable<TSource> source, int index) {
    ArgumentNullException.ThrowIfNull(source);
    if (index < 0)
      AlwaysThrow.ArgumentOutOfRangeException(nameof(index));

    var currentIndex = 0;
    foreach (var item in source) {
      if (currentIndex == index)
        return item;
      ++currentIndex;
    }

    AlwaysThrow.ArgumentOutOfRangeException(nameof(index));
    return default!;
  }

  /// <summary>
  /// Returns the element at a specified index in a sequence, or a default value if the index is out of range.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static TSource? ElementAtOrDefault<TSource>(this IEnumerable<TSource> source, int index) {
    ArgumentNullException.ThrowIfNull(source);
    if (index < 0)
      return default;

    var currentIndex = 0;
    foreach (var item in source) {
      if (currentIndex == index)
        return item;
      ++currentIndex;
    }

    return default;
  }

  /// <summary>
  /// Groups the elements of a sequence according to a key.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IEnumerable<IGrouping<TKey, TSource>> GroupBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
    => _GroupByCore(source, keySelector, EqualityComparer<TKey>.Default)
    ;

  /// <summary>
  /// Groups the elements of a sequence according to a key.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IEnumerable<IGrouping<TKey, TSource>> GroupBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IEqualityComparer<TKey>? comparer)
    => _GroupByCore(source, keySelector, comparer ?? EqualityComparer<TKey>.Default)
    ;

  /// <summary>
  /// Creates a <see cref="Dictionary{TKey,TValue}"/> from a sequence according to a key.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Dictionary<TKey, TSource> ToDictionary<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector) where TKey : notnull
    => source.ToDictionary(keySelector, EqualityComparer<TKey>.Default)
    ;

  /// <summary>
  /// Creates a <see cref="Dictionary{TKey,TValue}"/> from a sequence according to a key.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Dictionary<TKey, TSource> ToDictionary<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IEqualityComparer<TKey>? comparer) where TKey : notnull
    => source.ToDictionary(keySelector, x => x, comparer)
    ;

  /// <summary>
  /// Creates a <see cref="Dictionary{TKey,TValue}"/> from a sequence according to a key.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Dictionary<TKey, TElement> ToDictionary<TSource, TKey, TElement>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector) where TKey : notnull
    => source.ToDictionary(keySelector, elementSelector, EqualityComparer<TKey>.Default)
    ;

  /// <summary>
  /// Creates a <see cref="Dictionary{TKey,TValue}"/> from a sequence according to a key.
  /// </summary>
  public static Dictionary<TKey, TElement> ToDictionary<TSource, TKey, TElement>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey>? comparer) where TKey : notnull {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(keySelector);
    ArgumentNullException.ThrowIfNull(elementSelector);

    var result = new Dictionary<TKey, TElement>(comparer ?? EqualityComparer<TKey>.Default);
    foreach (var item in source)
      result.Add(keySelector(item), elementSelector(item));

    return result;
  }

  /// <summary>
  /// Bypasses elements as long as a condition is true and returns the remaining ones.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IEnumerable<TSource> SkipWhile<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(predicate);

    return Invoke(source, predicate);

    static IEnumerable<TSource> Invoke(IEnumerable<TSource> source, Func<TSource, bool> predicate) {
      var skipping = true;
      foreach (var item in source) {
        if (skipping && predicate(item))
          continue;
        skipping = false;
        yield return item;
      }
    }
  }

  /// <summary>
  /// Returns elements as long as a condition is true.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IEnumerable<TSource> TakeWhile<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(predicate);

    return Invoke(source, predicate);

    static IEnumerable<TSource> Invoke(IEnumerable<TSource> source, Func<TSource, bool> predicate) {
      foreach (var item in source) {
        if (!predicate(item))
          yield break;
        yield return item;
      }
    }
  }

  private static IEnumerable<IGrouping<TKey, TSource>> _GroupByCore<TSource, TKey>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IEqualityComparer<TKey> comparer) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(keySelector);

    return Invoke(source, keySelector, comparer);

    static IEnumerable<IGrouping<TKey, TSource>> Invoke(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IEqualityComparer<TKey> comparer) {
      foreach (var group in source.ToLookup(keySelector, comparer))
        yield return group;
    }
  }

  private sealed class Grouping<TKey, TSource>(TKey key) : IGrouping<TKey, TSource> {
    private readonly List<TSource> _items = [];

    public TKey Key { get; } = key;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Add(TSource item) => this._items.Add(item);

    #region Implementation of IEnumerable

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerator<TSource> GetEnumerator() => this._items.GetEnumerator();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    IEnumerator IEnumerable.GetEnumerator() => this.GetEnumerator();

    #endregion
  }

  private sealed class Lookup<TKey, TElement> : ILookup<TKey, TElement> {
    private readonly Dictionary<EnumerablePolyfills.Wrapper<TKey>, Grouping<TKey, TElement>> _groups;
    private readonly List<Grouping<TKey, TElement>> _orderedGroups = [];
    private readonly IEqualityComparer<TKey> _comparer;

    internal Lookup(IEqualityComparer<TKey> comparer) {
      this._comparer = comparer ?? EqualityComparer<TKey>.Default;
      this._groups = [];
    }

    public int Count => this._orderedGroups.Count;

    public IEnumerable<TElement> this[TKey key] {
      get {
        var wrapper = new EnumerablePolyfills.Wrapper<TKey>(key, this._comparer);
        return this._groups.TryGetValue(wrapper, out var grouping) ? grouping : [];
      }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Contains(TKey key) => this._groups.ContainsKey(new EnumerablePolyfills.Wrapper<TKey>(key, this._comparer));

    internal void Add(TKey key, TElement element) {
      var wrapper = new EnumerablePolyfills.Wrapper<TKey>(key, this._comparer);
      if (!this._groups.TryGetValue(wrapper, out var grouping)) {
        grouping = new(key);
        this._groups[wrapper] = grouping;
        this._orderedGroups.Add(grouping);
      }

      grouping.Add(element);
    }

    #region Implementation of IEnumerable

    public IEnumerator<IGrouping<TKey, TElement>> GetEnumerator() {
      foreach (var group in this._orderedGroups)
        yield return group;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    IEnumerator IEnumerable.GetEnumerator() => this.GetEnumerator();

    #endregion
  }

}

public static partial class EnumerablePolyfills {

  internal readonly struct Wrapper<T>(T value, IEqualityComparer<T> comparer) {
    private readonly T value = value;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetHashCode() => this.value == null ? 0 : comparer.GetHashCode(this.value);

    #region Overrides of ValueType

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(object obj) => obj is Wrapper<T> w && comparer.Equals(this.value, w.value);

    #endregion
  }

  internal sealed class WrapperComparer<T> : IEqualityComparer<Wrapper<T>> {
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(Wrapper<T> x, Wrapper<T> y) => x.Equals(y);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int GetHashCode(Wrapper<T> obj) => obj.GetHashCode();
  }

  extension<TSource>(IEnumerable<TSource> @this) {

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<TSource[]> Chunk(int size) {
      ArgumentNullException.ThrowIfNull(@this);
      if (size < 1)
        AlwaysThrow.ArgumentOutOfRangeException(nameof(size));

      return Invoke(@this, size);

      static IEnumerable<TSource[]> Invoke(IEnumerable<TSource> source, int size) {
        var chunk = new List<TSource>(size);
        foreach (var item in source) {
          chunk.Add(item);
          if (chunk.Count == size) {
            yield return chunk.ToArray();
            chunk.Clear();
          }
        }
        if (chunk.Count > 0)
          yield return chunk.ToArray();
      }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<TSource> DistinctBy<TKey>(Func<TSource, TKey> keySelector)
      => @this.DistinctBy(keySelector, EqualityComparer<TKey>.Default);

    public IEnumerable<TSource> DistinctBy<TKey>(Func<TSource, TKey> keySelector, IEqualityComparer<TKey>? comparer) {
      ArgumentNullException.ThrowIfNull(@this);
      ArgumentNullException.ThrowIfNull(keySelector);

      return Invoke(@this, keySelector, comparer ?? EqualityComparer<TKey>.Default);

      static IEnumerable<TSource> Invoke(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IEqualityComparer<TKey> comparer) {
        var seen = new Dictionary<Wrapper<TKey>, bool>(new WrapperComparer<TKey>());
        foreach (var item in source) {
          var key = keySelector(item);
          var wrapper = new Wrapper<TKey>(key, comparer);
          if (seen.ContainsKey(wrapper))
            continue;

          seen[wrapper] = true;
          yield return item;
        }
      }
    }

  }

}

// Where these members were before, with the signatures they had: only for libraries built against an earlier release,
// thus no extension methods.
public static partial class EnumerablePolyfills {

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<TResult> Cast<TResult>(IEnumerable source)
    => Enumerable.Cast<TResult>(source)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<TResult> OfType<TResult>(IEnumerable source)
    => Enumerable.OfType<TResult>(source)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static int Sum(IEnumerable<int> source)
    => Enumerable.Sum(source)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static int? Sum(IEnumerable<int?> source)
    => Enumerable.Sum(source)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static long Sum(IEnumerable<long> source)
    => Enumerable.Sum(source)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static long? Sum(IEnumerable<long?> source)
    => Enumerable.Sum(source)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static float Sum(IEnumerable<float> source)
    => Enumerable.Sum(source)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static float? Sum(IEnumerable<float?> source)
    => Enumerable.Sum(source)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static double Sum(IEnumerable<double> source)
    => Enumerable.Sum(source)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static double? Sum(IEnumerable<double?> source)
    => Enumerable.Sum(source)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static decimal Sum(IEnumerable<decimal> source)
    => Enumerable.Sum(source)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static decimal? Sum(IEnumerable<decimal?> source)
    => Enumerable.Sum(source)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static int Sum<TSource>(IEnumerable<TSource> source, Func<TSource, int> selector)
    => Enumerable.Sum(source, selector)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static int? Sum<TSource>(IEnumerable<TSource> source, Func<TSource, int?> selector)
    => Enumerable.Sum(source, selector)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static long Sum<TSource>(IEnumerable<TSource> source, Func<TSource, long> selector)
    => Enumerable.Sum(source, selector)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static long? Sum<TSource>(IEnumerable<TSource> source, Func<TSource, long?> selector)
    => Enumerable.Sum(source, selector)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static float Sum<TSource>(IEnumerable<TSource> source, Func<TSource, float> selector)
    => Enumerable.Sum(source, selector)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static float? Sum<TSource>(IEnumerable<TSource> source, Func<TSource, float?> selector)
    => Enumerable.Sum(source, selector)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static double Sum<TSource>(IEnumerable<TSource> source, Func<TSource, double> selector)
    => Enumerable.Sum(source, selector)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static double? Sum<TSource>(IEnumerable<TSource> source, Func<TSource, double?> selector)
    => Enumerable.Sum(source, selector)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static decimal Sum<TSource>(IEnumerable<TSource> source, Func<TSource, decimal> selector)
    => Enumerable.Sum(source, selector)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static decimal? Sum<TSource>(IEnumerable<TSource> source, Func<TSource, decimal?> selector)
    => Enumerable.Sum(source, selector)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static TSource[] ToArray<TSource>(IEnumerable<TSource> source)
    => Enumerable.ToArray(source)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static List<TSource> ToList<TSource>(IEnumerable<TSource> source)
    => Enumerable.ToList(source)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static ILookup<TKey, TSource> ToLookup<TSource, TKey>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
    => Enumerable.ToLookup(source, keySelector)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static ILookup<TKey, TSource> ToLookup<TSource, TKey>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IEqualityComparer<TKey> comparer)
    => Enumerable.ToLookup(source, keySelector, comparer)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static ILookup<TKey, TElement> ToLookup<TSource, TKey, TElement>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector)
    => Enumerable.ToLookup(source, keySelector, elementSelector)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static ILookup<TKey, TElement> ToLookup<TSource, TKey, TElement>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer)
    => Enumerable.ToLookup(source, keySelector, elementSelector, comparer)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<TSource> Where<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate)
    => Enumerable.Where(source, predicate)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<TSource> Where<TSource>(IEnumerable<TSource> source, Func<TSource, int, bool> predicate)
    => Enumerable.Where(source, predicate)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<TResult> Select<TSource, TResult>(IEnumerable<TSource> source, Func<TSource, TResult> selector)
    => Enumerable.Select(source, selector)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<TResult> Select<TSource, TResult>(IEnumerable<TSource> source, Func<TSource, int, TResult> selector)
    => Enumerable.Select(source, selector)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static TSource First<TSource>(IEnumerable<TSource> source)
    => Enumerable.First(source)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static TSource First<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate)
    => Enumerable.First(source, predicate)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static TSource? FirstOrDefault<TSource>(IEnumerable<TSource> source)
    => Enumerable.FirstOrDefault(source)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static TSource Single<TSource>(IEnumerable<TSource> source)
    => Enumerable.Single(source)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static TSource Single<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate)
    => Enumerable.Single(source, predicate)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static TSource? SingleOrDefault<TSource>(IEnumerable<TSource> source)
    => Enumerable.SingleOrDefault(source)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static TSource Last<TSource>(IEnumerable<TSource> source)
    => Enumerable.Last(source)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static TSource Last<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate)
    => Enumerable.Last(source, predicate)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static TSource? LastOrDefault<TSource>(IEnumerable<TSource> source)
    => Enumerable.LastOrDefault(source)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static TSource Min<TSource>(IEnumerable<TSource> source)
    => Enumerable.Min(source)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static TSource Max<TSource>(IEnumerable<TSource> source)
    => Enumerable.Max(source)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static bool Any<TSource>(IEnumerable<TSource> source)
    => Enumerable.Any(source)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static bool Any<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate)
    => Enumerable.Any(source, predicate)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static bool All<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate)
    => Enumerable.All(source, predicate)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static int Count<TSource>(IEnumerable<TSource> source)
    => Enumerable.Count(source)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static int Count<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate)
    => Enumerable.Count(source, predicate)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static TAccumulate Aggregate<TSource, TAccumulate>(IEnumerable<TSource> source, TAccumulate seed, Func<TAccumulate, TSource, TAccumulate> func)
    => Enumerable.Aggregate(source, seed, func)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static TResult Aggregate<TSource, TAccumulate, TResult>(IEnumerable<TSource> source, TAccumulate seed, Func<TAccumulate, TSource, TAccumulate> func, Func<TAccumulate, TResult> resultSelector)
    => Enumerable.Aggregate(source, seed, func, resultSelector)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static TSource Aggregate<TSource>(IEnumerable<TSource> source, Func<TSource, TSource, TSource> func)
    => Enumerable.Aggregate(source, func)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<TResult> SelectMany<TSource, TResult>(IEnumerable<TSource> source, Func<TSource, IEnumerable<TResult>> selector)
    => Enumerable.SelectMany(source, selector)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<TResult> SelectMany<TSource, TCollection, TResult>(IEnumerable<TSource> source, Func<TSource, IEnumerable<TCollection>> collectionSelector, Func<TSource, TCollection, TResult> resultSelector)
    => Enumerable.SelectMany(source, collectionSelector, resultSelector)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<TSource> Reverse<TSource>(IEnumerable<TSource> source)
    => Enumerable.Reverse(source)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<TSource> Distinct<TSource>(IEnumerable<TSource> source)
    => Enumerable.Distinct(source)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<TSource> Distinct<TSource>(IEnumerable<TSource> source, IEqualityComparer<TSource> comparer)
    => Enumerable.Distinct(source, comparer)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<TSource> Except<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second)
    => Enumerable.Except(first, second)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<TSource> Except<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource>? comparer)
    => Enumerable.Except(first, second, comparer)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<TSource> Intersect<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second)
    => Enumerable.Intersect(first, second)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<TSource> Intersect<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource>? comparer)
    => Enumerable.Intersect(first, second, comparer)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<TSource> Union<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second)
    => Enumerable.Union(first, second)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<TSource> Union<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource>? comparer)
    => Enumerable.Union(first, second, comparer)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static bool Contains<TSource>(IEnumerable<TSource> source, TSource value)
    => Enumerable.Contains(source, value)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static bool Contains<TSource>(IEnumerable<TSource> source, TSource value, IEqualityComparer<TSource> comparer)
    => Enumerable.Contains(source, value, comparer)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<TSource> Skip<TSource>(IEnumerable<TSource> source, int count)
    => Enumerable.Skip(source, count)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<TSource> Take<TSource>(IEnumerable<TSource> source, int count)
    => Enumerable.Take(source, count)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<TSource> Concat<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second)
    => Enumerable.Concat(first, second)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<TSource> DefaultIfEmpty<TSource>(IEnumerable<TSource> source)
    => Enumerable.DefaultIfEmpty(source)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<TSource> DefaultIfEmpty<TSource>(IEnumerable<TSource> source, TSource defaultValue)
    => Enumerable.DefaultIfEmpty(source, defaultValue)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static TSource ElementAt<TSource>(IEnumerable<TSource> source, int index)
    => Enumerable.ElementAt(source, index)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static TSource? ElementAtOrDefault<TSource>(IEnumerable<TSource> source, int index)
    => Enumerable.ElementAtOrDefault(source, index)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<IGrouping<TKey, TSource>> GroupBy<TSource, TKey>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
    => Enumerable.GroupBy(source, keySelector)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<IGrouping<TKey, TSource>> GroupBy<TSource, TKey>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IEqualityComparer<TKey>? comparer)
    => Enumerable.GroupBy(source, keySelector, comparer)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static Dictionary<TKey, TSource> ToDictionary<TSource, TKey>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector) where TKey : notnull
    => Enumerable.ToDictionary(source, keySelector)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static Dictionary<TKey, TSource> ToDictionary<TSource, TKey>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IEqualityComparer<TKey>? comparer) where TKey : notnull
    => Enumerable.ToDictionary(source, keySelector, comparer)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static Dictionary<TKey, TElement> ToDictionary<TSource, TKey, TElement>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector) where TKey : notnull
    => Enumerable.ToDictionary(source, keySelector, elementSelector)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static Dictionary<TKey, TElement> ToDictionary<TSource, TKey, TElement>(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey>? comparer) where TKey : notnull
    => Enumerable.ToDictionary(source, keySelector, elementSelector, comparer)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<TSource> SkipWhile<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate)
    => Enumerable.SkipWhile(source, predicate)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static IEnumerable<TSource> TakeWhile<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate)
    => Enumerable.TakeWhile(source, predicate)
    ;

}

#endif
