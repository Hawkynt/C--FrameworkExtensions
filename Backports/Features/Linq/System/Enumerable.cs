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
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using MethodImplOptions = Utilities.MethodImplOptions;

namespace System.Linq;

// Classic extension methods in the type the framework has them in, with its signatures: calls compiled here bind to
// the framework's own members, once a newer asset forwards the type.
public static partial class Enumerable {

  #region Min

  /// <summary>
  /// Returns the smallest value of a sequence.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static int Min(this IEnumerable<int> source)
    => source.Min<int>()
    ;

  /// <summary>
  /// Returns the smallest value of a sequence, leaving nulls out; <see langword="null"/> if there is none.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static int? Min(this IEnumerable<int?> source)
    => source.Min<int?>()
    ;

  /// <summary>
  /// Returns the smallest value of a sequence.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static long Min(this IEnumerable<long> source)
    => source.Min<long>()
    ;

  /// <summary>
  /// Returns the smallest value of a sequence, leaving nulls out; <see langword="null"/> if there is none.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static long? Min(this IEnumerable<long?> source)
    => source.Min<long?>()
    ;

  /// <summary>
  /// Returns the smallest value of a sequence.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static float Min(this IEnumerable<float> source)
    => source.Min<float>()
    ;

  /// <summary>
  /// Returns the smallest value of a sequence, leaving nulls out; <see langword="null"/> if there is none.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static float? Min(this IEnumerable<float?> source)
    => source.Min<float?>()
    ;

  /// <summary>
  /// Returns the smallest value of a sequence.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static double Min(this IEnumerable<double> source)
    => source.Min<double>()
    ;

  /// <summary>
  /// Returns the smallest value of a sequence, leaving nulls out; <see langword="null"/> if there is none.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static double? Min(this IEnumerable<double?> source)
    => source.Min<double?>()
    ;

  /// <summary>
  /// Returns the smallest value of a sequence.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static decimal Min(this IEnumerable<decimal> source)
    => source.Min<decimal>()
    ;

  /// <summary>
  /// Returns the smallest value of a sequence, leaving nulls out; <see langword="null"/> if there is none.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static decimal? Min(this IEnumerable<decimal?> source)
    => source.Min<decimal?>()
    ;

  /// <summary>
  /// Returns the smallest of the values selected from the elements of a sequence.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static int Min<TSource>(this IEnumerable<TSource> source, Func<TSource, int> selector)
    => source.Min<TSource, int>(selector)
    ;

  /// <summary>
  /// Returns the smallest of the values selected from the elements of a sequence, leaving nulls out; <see langword="null"/> if there is none.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static int? Min<TSource>(this IEnumerable<TSource> source, Func<TSource, int?> selector)
    => source.Min<TSource, int?>(selector)
    ;

  /// <summary>
  /// Returns the smallest of the values selected from the elements of a sequence.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static long Min<TSource>(this IEnumerable<TSource> source, Func<TSource, long> selector)
    => source.Min<TSource, long>(selector)
    ;

  /// <summary>
  /// Returns the smallest of the values selected from the elements of a sequence, leaving nulls out; <see langword="null"/> if there is none.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static long? Min<TSource>(this IEnumerable<TSource> source, Func<TSource, long?> selector)
    => source.Min<TSource, long?>(selector)
    ;

  /// <summary>
  /// Returns the smallest of the values selected from the elements of a sequence.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static float Min<TSource>(this IEnumerable<TSource> source, Func<TSource, float> selector)
    => source.Min<TSource, float>(selector)
    ;

  /// <summary>
  /// Returns the smallest of the values selected from the elements of a sequence, leaving nulls out; <see langword="null"/> if there is none.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static float? Min<TSource>(this IEnumerable<TSource> source, Func<TSource, float?> selector)
    => source.Min<TSource, float?>(selector)
    ;

  /// <summary>
  /// Returns the smallest of the values selected from the elements of a sequence.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static double Min<TSource>(this IEnumerable<TSource> source, Func<TSource, double> selector)
    => source.Min<TSource, double>(selector)
    ;

  /// <summary>
  /// Returns the smallest of the values selected from the elements of a sequence, leaving nulls out; <see langword="null"/> if there is none.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static double? Min<TSource>(this IEnumerable<TSource> source, Func<TSource, double?> selector)
    => source.Min<TSource, double?>(selector)
    ;

  /// <summary>
  /// Returns the smallest of the values selected from the elements of a sequence.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static decimal Min<TSource>(this IEnumerable<TSource> source, Func<TSource, decimal> selector)
    => source.Min<TSource, decimal>(selector)
    ;

  /// <summary>
  /// Returns the smallest of the values selected from the elements of a sequence, leaving nulls out; <see langword="null"/> if there is none.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static decimal? Min<TSource>(this IEnumerable<TSource> source, Func<TSource, decimal?> selector)
    => source.Min<TSource, decimal?>(selector)
    ;

  /// <summary>
  /// Returns the smallest of the values selected from the elements of a sequence.
  /// </summary>
  public static TResult Min<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, TResult> selector) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(selector);

    return source.Select(selector).Min<TResult>();
  }

  #endregion

  #region Max

  /// <summary>
  /// Returns the largest value of a sequence.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static int Max(this IEnumerable<int> source)
    => source.Max<int>()
    ;

  /// <summary>
  /// Returns the largest value of a sequence, leaving nulls out; <see langword="null"/> if there is none.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static int? Max(this IEnumerable<int?> source)
    => source.Max<int?>()
    ;

  /// <summary>
  /// Returns the largest value of a sequence.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static long Max(this IEnumerable<long> source)
    => source.Max<long>()
    ;

  /// <summary>
  /// Returns the largest value of a sequence, leaving nulls out; <see langword="null"/> if there is none.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static long? Max(this IEnumerable<long?> source)
    => source.Max<long?>()
    ;

  /// <summary>
  /// Returns the largest value of a sequence.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static float Max(this IEnumerable<float> source)
    => source.Max<float>()
    ;

  /// <summary>
  /// Returns the largest value of a sequence, leaving nulls out; <see langword="null"/> if there is none.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static float? Max(this IEnumerable<float?> source)
    => source.Max<float?>()
    ;

  /// <summary>
  /// Returns the largest value of a sequence.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static double Max(this IEnumerable<double> source)
    => source.Max<double>()
    ;

  /// <summary>
  /// Returns the largest value of a sequence, leaving nulls out; <see langword="null"/> if there is none.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static double? Max(this IEnumerable<double?> source)
    => source.Max<double?>()
    ;

  /// <summary>
  /// Returns the largest value of a sequence.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static decimal Max(this IEnumerable<decimal> source)
    => source.Max<decimal>()
    ;

  /// <summary>
  /// Returns the largest value of a sequence, leaving nulls out; <see langword="null"/> if there is none.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static decimal? Max(this IEnumerable<decimal?> source)
    => source.Max<decimal?>()
    ;

  /// <summary>
  /// Returns the largest of the values selected from the elements of a sequence.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static int Max<TSource>(this IEnumerable<TSource> source, Func<TSource, int> selector)
    => source.Max<TSource, int>(selector)
    ;

  /// <summary>
  /// Returns the largest of the values selected from the elements of a sequence, leaving nulls out; <see langword="null"/> if there is none.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static int? Max<TSource>(this IEnumerable<TSource> source, Func<TSource, int?> selector)
    => source.Max<TSource, int?>(selector)
    ;

  /// <summary>
  /// Returns the largest of the values selected from the elements of a sequence.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static long Max<TSource>(this IEnumerable<TSource> source, Func<TSource, long> selector)
    => source.Max<TSource, long>(selector)
    ;

  /// <summary>
  /// Returns the largest of the values selected from the elements of a sequence, leaving nulls out; <see langword="null"/> if there is none.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static long? Max<TSource>(this IEnumerable<TSource> source, Func<TSource, long?> selector)
    => source.Max<TSource, long?>(selector)
    ;

  /// <summary>
  /// Returns the largest of the values selected from the elements of a sequence.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static float Max<TSource>(this IEnumerable<TSource> source, Func<TSource, float> selector)
    => source.Max<TSource, float>(selector)
    ;

  /// <summary>
  /// Returns the largest of the values selected from the elements of a sequence, leaving nulls out; <see langword="null"/> if there is none.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static float? Max<TSource>(this IEnumerable<TSource> source, Func<TSource, float?> selector)
    => source.Max<TSource, float?>(selector)
    ;

  /// <summary>
  /// Returns the largest of the values selected from the elements of a sequence.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static double Max<TSource>(this IEnumerable<TSource> source, Func<TSource, double> selector)
    => source.Max<TSource, double>(selector)
    ;

  /// <summary>
  /// Returns the largest of the values selected from the elements of a sequence, leaving nulls out; <see langword="null"/> if there is none.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static double? Max<TSource>(this IEnumerable<TSource> source, Func<TSource, double?> selector)
    => source.Max<TSource, double?>(selector)
    ;

  /// <summary>
  /// Returns the largest of the values selected from the elements of a sequence.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static decimal Max<TSource>(this IEnumerable<TSource> source, Func<TSource, decimal> selector)
    => source.Max<TSource, decimal>(selector)
    ;

  /// <summary>
  /// Returns the largest of the values selected from the elements of a sequence, leaving nulls out; <see langword="null"/> if there is none.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static decimal? Max<TSource>(this IEnumerable<TSource> source, Func<TSource, decimal?> selector)
    => source.Max<TSource, decimal?>(selector)
    ;

  /// <summary>
  /// Returns the largest of the values selected from the elements of a sequence.
  /// </summary>
  public static TResult Max<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, TResult> selector) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(selector);

    return source.Select(selector).Max<TResult>();
  }

  #endregion

  #region Average

  /// <summary>
  /// Computes the average of a sequence.
  /// </summary>
  public static double Average(this IEnumerable<int> source) {
    ArgumentNullException.ThrowIfNull(source);

    var sum = 0L;
    var count = 0L;
    foreach (var item in source) {
      sum = checked(sum + item);
      ++count;
    }

    if (count <= 0)
      _ThrowNoElements();

    return (double)sum / count;
  }

  /// <summary>
  /// Computes the average of a sequence, leaving nulls out; <see langword="null"/> if there is no value.
  /// </summary>
  public static double? Average(this IEnumerable<int?> source) {
    ArgumentNullException.ThrowIfNull(source);

    var sum = 0L;
    var count = 0L;
    foreach (var item in source) {
      if (item == null)
        continue;

      sum = checked(sum + item.GetValueOrDefault());
      ++count;
    }

    if (count <= 0)
      return null;

    return (double)sum / count;
  }

  /// <summary>
  /// Computes the average of a sequence.
  /// </summary>
  public static double Average(this IEnumerable<long> source) {
    ArgumentNullException.ThrowIfNull(source);

    var sum = 0L;
    var count = 0L;
    foreach (var item in source) {
      sum = checked(sum + item);
      ++count;
    }

    if (count <= 0)
      _ThrowNoElements();

    return (double)sum / count;
  }

  /// <summary>
  /// Computes the average of a sequence, leaving nulls out; <see langword="null"/> if there is no value.
  /// </summary>
  public static double? Average(this IEnumerable<long?> source) {
    ArgumentNullException.ThrowIfNull(source);

    var sum = 0L;
    var count = 0L;
    foreach (var item in source) {
      if (item == null)
        continue;

      sum = checked(sum + item.GetValueOrDefault());
      ++count;
    }

    if (count <= 0)
      return null;

    return (double)sum / count;
  }

  /// <summary>
  /// Computes the average of a sequence.
  /// </summary>
  public static float Average(this IEnumerable<float> source) {
    ArgumentNullException.ThrowIfNull(source);

    var sum = 0d;
    var count = 0L;
    foreach (var item in source) {
      sum += item;
      ++count;
    }

    if (count <= 0)
      _ThrowNoElements();

    return (float)(sum / count);
  }

  /// <summary>
  /// Computes the average of a sequence, leaving nulls out; <see langword="null"/> if there is no value.
  /// </summary>
  public static float? Average(this IEnumerable<float?> source) {
    ArgumentNullException.ThrowIfNull(source);

    var sum = 0d;
    var count = 0L;
    foreach (var item in source) {
      if (item == null)
        continue;

      sum += item.GetValueOrDefault();
      ++count;
    }

    if (count <= 0)
      return null;

    return (float)(sum / count);
  }

  /// <summary>
  /// Computes the average of a sequence.
  /// </summary>
  public static double Average(this IEnumerable<double> source) {
    ArgumentNullException.ThrowIfNull(source);

    var sum = 0d;
    var count = 0L;
    foreach (var item in source) {
      sum += item;
      ++count;
    }

    if (count <= 0)
      _ThrowNoElements();

    return sum / count;
  }

  /// <summary>
  /// Computes the average of a sequence, leaving nulls out; <see langword="null"/> if there is no value.
  /// </summary>
  public static double? Average(this IEnumerable<double?> source) {
    ArgumentNullException.ThrowIfNull(source);

    var sum = 0d;
    var count = 0L;
    foreach (var item in source) {
      if (item == null)
        continue;

      sum += item.GetValueOrDefault();
      ++count;
    }

    if (count <= 0)
      return null;

    return sum / count;
  }

  /// <summary>
  /// Computes the average of a sequence.
  /// </summary>
  public static decimal Average(this IEnumerable<decimal> source) {
    ArgumentNullException.ThrowIfNull(source);

    var sum = 0m;
    var count = 0L;
    foreach (var item in source) {
      sum += item;
      ++count;
    }

    if (count <= 0)
      _ThrowNoElements();

    return sum / count;
  }

  /// <summary>
  /// Computes the average of a sequence, leaving nulls out; <see langword="null"/> if there is no value.
  /// </summary>
  public static decimal? Average(this IEnumerable<decimal?> source) {
    ArgumentNullException.ThrowIfNull(source);

    var sum = 0m;
    var count = 0L;
    foreach (var item in source) {
      if (item == null)
        continue;

      sum += item.GetValueOrDefault();
      ++count;
    }

    if (count <= 0)
      return null;

    return sum / count;
  }

  /// <summary>
  /// Computes the average of the values selected from the elements of a sequence.
  /// </summary>
  public static double Average<TSource>(this IEnumerable<TSource> source, Func<TSource, int> selector) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(selector);

    return source.Select(selector).Average();
  }

  /// <summary>
  /// Computes the average of the values selected from the elements of a sequence, leaving nulls out; <see langword="null"/> if there is no value.
  /// </summary>
  public static double? Average<TSource>(this IEnumerable<TSource> source, Func<TSource, int?> selector) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(selector);

    return source.Select(selector).Average();
  }

  /// <summary>
  /// Computes the average of the values selected from the elements of a sequence.
  /// </summary>
  public static double Average<TSource>(this IEnumerable<TSource> source, Func<TSource, long> selector) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(selector);

    return source.Select(selector).Average();
  }

  /// <summary>
  /// Computes the average of the values selected from the elements of a sequence, leaving nulls out; <see langword="null"/> if there is no value.
  /// </summary>
  public static double? Average<TSource>(this IEnumerable<TSource> source, Func<TSource, long?> selector) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(selector);

    return source.Select(selector).Average();
  }

  /// <summary>
  /// Computes the average of the values selected from the elements of a sequence.
  /// </summary>
  public static float Average<TSource>(this IEnumerable<TSource> source, Func<TSource, float> selector) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(selector);

    return source.Select(selector).Average();
  }

  /// <summary>
  /// Computes the average of the values selected from the elements of a sequence, leaving nulls out; <see langword="null"/> if there is no value.
  /// </summary>
  public static float? Average<TSource>(this IEnumerable<TSource> source, Func<TSource, float?> selector) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(selector);

    return source.Select(selector).Average();
  }

  /// <summary>
  /// Computes the average of the values selected from the elements of a sequence.
  /// </summary>
  public static double Average<TSource>(this IEnumerable<TSource> source, Func<TSource, double> selector) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(selector);

    return source.Select(selector).Average();
  }

  /// <summary>
  /// Computes the average of the values selected from the elements of a sequence, leaving nulls out; <see langword="null"/> if there is no value.
  /// </summary>
  public static double? Average<TSource>(this IEnumerable<TSource> source, Func<TSource, double?> selector) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(selector);

    return source.Select(selector).Average();
  }

  /// <summary>
  /// Computes the average of the values selected from the elements of a sequence.
  /// </summary>
  public static decimal Average<TSource>(this IEnumerable<TSource> source, Func<TSource, decimal> selector) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(selector);

    return source.Select(selector).Average();
  }

  /// <summary>
  /// Computes the average of the values selected from the elements of a sequence, leaving nulls out; <see langword="null"/> if there is no value.
  /// </summary>
  public static decimal? Average<TSource>(this IEnumerable<TSource> source, Func<TSource, decimal?> selector) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(selector);

    return source.Select(selector).Average();
  }

  #endregion

  #region LongCount/SequenceEqual/AsEnumerable

  /// <summary>
  /// Returns the number of elements in a sequence.
  /// </summary>
  public static long LongCount<TSource>(this IEnumerable<TSource> source) {
    ArgumentNullException.ThrowIfNull(source);

    var result = 0L;
    foreach (var _ in source)
      ++result;

    return result;
  }

  /// <summary>
  /// Returns the number of elements in a sequence that satisfy a condition.
  /// </summary>
  public static long LongCount<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(predicate);

    var result = 0L;
    foreach (var item in source)
      if (predicate(item))
        ++result;

    return result;
  }

  /// <summary>
  /// Determines whether two sequences have the same length and equal elements.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool SequenceEqual<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second)
    => first.SequenceEqual(second, null)
    ;

  /// <summary>
  /// Determines whether two sequences have the same length and elements that are equal for a comparer.
  /// </summary>
  public static bool SequenceEqual<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer) {
    ArgumentNullException.ThrowIfNull(first);
    ArgumentNullException.ThrowIfNull(second);

    if (first is ICollection<TSource> firstCollection && second is ICollection<TSource> secondCollection && firstCollection.Count != secondCollection.Count)
      return false;

    comparer ??= EqualityComparer<TSource>.Default;
    using var left = first.GetEnumerator();
    using var right = second.GetEnumerator();
    while (left.MoveNext())
      if (!right.MoveNext() || !comparer.Equals(left.Current, right.Current))
        return false;

    return !right.MoveNext();
  }

  /// <summary>
  /// Returns the sequence itself, typed as <see cref="IEnumerable{T}"/>.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IEnumerable<TSource> AsEnumerable<TSource>(this IEnumerable<TSource> source) => source;

  #endregion

  #region Join/GroupJoin

  /// <summary>
  /// Correlates the elements of two sequences that have equal keys; a null key matches nothing.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IEnumerable<TResult> Join<TOuter, TInner, TKey, TResult>(this IEnumerable<TOuter> outer, IEnumerable<TInner> inner, Func<TOuter, TKey> outerKeySelector, Func<TInner, TKey> innerKeySelector, Func<TOuter, TInner, TResult> resultSelector)
    => outer.Join(inner, outerKeySelector, innerKeySelector, resultSelector, null)
    ;

  /// <summary>
  /// Correlates the elements of two sequences that have equal keys for a comparer; a null key matches nothing.
  /// </summary>
  public static IEnumerable<TResult> Join<TOuter, TInner, TKey, TResult>(this IEnumerable<TOuter> outer, IEnumerable<TInner> inner, Func<TOuter, TKey> outerKeySelector, Func<TInner, TKey> innerKeySelector, Func<TOuter, TInner, TResult> resultSelector, IEqualityComparer<TKey> comparer) {
    ArgumentNullException.ThrowIfNull(outer);
    ArgumentNullException.ThrowIfNull(inner);
    ArgumentNullException.ThrowIfNull(outerKeySelector);
    ArgumentNullException.ThrowIfNull(innerKeySelector);
    ArgumentNullException.ThrowIfNull(resultSelector);

    return Invoke(outer, inner, outerKeySelector, innerKeySelector, resultSelector, comparer);

    static IEnumerable<TResult> Invoke(IEnumerable<TOuter> outer, IEnumerable<TInner> inner, Func<TOuter, TKey> outerKeySelector, Func<TInner, TKey> innerKeySelector, Func<TOuter, TInner, TResult> resultSelector, IEqualityComparer<TKey> comparer) {
      using var enumerator = outer.GetEnumerator();
      if (!enumerator.MoveNext())
        yield break;

      var lookup = _ToJoinLookup(inner, innerKeySelector, comparer);
      if (lookup.Count <= 0)
        yield break;

      do {
        var item = enumerator.Current;
        foreach (var match in _GetMatches(lookup, outerKeySelector(item)))
          yield return resultSelector(item, match);
      } while (enumerator.MoveNext());
    }
  }

  /// <summary>
  /// Correlates each element of a sequence with all those of another that have an equal key; a null key matches nothing.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IEnumerable<TResult> GroupJoin<TOuter, TInner, TKey, TResult>(this IEnumerable<TOuter> outer, IEnumerable<TInner> inner, Func<TOuter, TKey> outerKeySelector, Func<TInner, TKey> innerKeySelector, Func<TOuter, IEnumerable<TInner>, TResult> resultSelector)
    => outer.GroupJoin(inner, outerKeySelector, innerKeySelector, resultSelector, null)
    ;

  /// <summary>
  /// Correlates each element of a sequence with all those of another that have an equal key for a comparer; a null key matches nothing.
  /// </summary>
  public static IEnumerable<TResult> GroupJoin<TOuter, TInner, TKey, TResult>(this IEnumerable<TOuter> outer, IEnumerable<TInner> inner, Func<TOuter, TKey> outerKeySelector, Func<TInner, TKey> innerKeySelector, Func<TOuter, IEnumerable<TInner>, TResult> resultSelector, IEqualityComparer<TKey> comparer) {
    ArgumentNullException.ThrowIfNull(outer);
    ArgumentNullException.ThrowIfNull(inner);
    ArgumentNullException.ThrowIfNull(outerKeySelector);
    ArgumentNullException.ThrowIfNull(innerKeySelector);
    ArgumentNullException.ThrowIfNull(resultSelector);

    return Invoke(outer, inner, outerKeySelector, innerKeySelector, resultSelector, comparer);

    static IEnumerable<TResult> Invoke(IEnumerable<TOuter> outer, IEnumerable<TInner> inner, Func<TOuter, TKey> outerKeySelector, Func<TInner, TKey> innerKeySelector, Func<TOuter, IEnumerable<TInner>, TResult> resultSelector, IEqualityComparer<TKey> comparer) {
      using var enumerator = outer.GetEnumerator();
      if (!enumerator.MoveNext())
        yield break;

      var lookup = _ToJoinLookup(inner, innerKeySelector, comparer);
      do {
        var item = enumerator.Current;
        yield return resultSelector(item, _GetMatches(lookup, outerKeySelector(item)));
      } while (enumerator.MoveNext());
    }
  }

  // pairs of key and element, so that each key is read once
  private static ILookup<TKey, TInner> _ToJoinLookup<TInner, TKey>(IEnumerable<TInner> inner, Func<TInner, TKey> keySelector, IEqualityComparer<TKey> comparer)
    => inner
      .Select(item => new KeyValuePair<TKey, TInner>(keySelector(item), item))
      .Where(pair => pair.Key != null)
      .ToLookup(pair => pair.Key, pair => pair.Value, comparer)
    ;

  private static IEnumerable<TInner> _GetMatches<TInner, TKey>(ILookup<TKey, TInner> lookup, TKey key)
    => key == null ? Empty<TInner>() : lookup[key]
    ;

  #endregion

  #region GroupBy

  /// <summary>
  /// Groups the values selected from the elements of a sequence by a key.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IEnumerable<IGrouping<TKey, TElement>> GroupBy<TSource, TKey, TElement>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector)
    => source.GroupBy(keySelector, elementSelector, (IEqualityComparer<TKey>)null)
    ;

  /// <summary>
  /// Groups the values selected from the elements of a sequence by a key, using a comparer.
  /// </summary>
  public static IEnumerable<IGrouping<TKey, TElement>> GroupBy<TSource, TKey, TElement>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(keySelector);
    ArgumentNullException.ThrowIfNull(elementSelector);

    return Invoke(source, keySelector, elementSelector, comparer);

    static IEnumerable<IGrouping<TKey, TElement>> Invoke(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer) {
      foreach (var group in source.ToLookup(keySelector, elementSelector, comparer))
        yield return group;
    }
  }

  /// <summary>
  /// Groups the elements of a sequence by a key and creates a result from each group.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IEnumerable<TResult> GroupBy<TSource, TKey, TResult>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TKey, IEnumerable<TSource>, TResult> resultSelector)
    => source.GroupBy(keySelector, resultSelector, null)
    ;

  /// <summary>
  /// Groups the elements of a sequence by a key, using a comparer, and creates a result from each group.
  /// </summary>
  public static IEnumerable<TResult> GroupBy<TSource, TKey, TResult>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TKey, IEnumerable<TSource>, TResult> resultSelector, IEqualityComparer<TKey> comparer) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(keySelector);
    ArgumentNullException.ThrowIfNull(resultSelector);

    return source.GroupBy(keySelector, comparer).Select(group => resultSelector(group.Key, group));
  }

  /// <summary>
  /// Groups the values selected from the elements of a sequence by a key and creates a result from each group.
  /// </summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static IEnumerable<TResult> GroupBy<TSource, TKey, TElement, TResult>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, Func<TKey, IEnumerable<TElement>, TResult> resultSelector)
    => source.GroupBy(keySelector, elementSelector, resultSelector, null)
    ;

  /// <summary>
  /// Groups the values selected from the elements of a sequence by a key, using a comparer, and creates a result from each group.
  /// </summary>
  public static IEnumerable<TResult> GroupBy<TSource, TKey, TElement, TResult>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, Func<TKey, IEnumerable<TElement>, TResult> resultSelector, IEqualityComparer<TKey> comparer) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(keySelector);
    ArgumentNullException.ThrowIfNull(elementSelector);
    ArgumentNullException.ThrowIfNull(resultSelector);

    return source.GroupBy(keySelector, elementSelector, comparer).Select(group => resultSelector(group.Key, group));
  }

  #endregion

  #region SelectMany/SkipWhile/TakeWhile with an index

  /// <summary>
  /// Projects each element and its index to a sequence and flattens the results.
  /// </summary>
  public static IEnumerable<TResult> SelectMany<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, int, IEnumerable<TResult>> selector) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(selector);

    return Invoke(source, selector);

    static IEnumerable<TResult> Invoke(IEnumerable<TSource> source, Func<TSource, int, IEnumerable<TResult>> selector) {
      var index = 0;
      foreach (var item in source)
        foreach (var subItem in selector(item, index++))
          yield return subItem;
    }
  }

  /// <summary>
  /// Projects each element and its index to a sequence, flattens them and creates a result from each pair.
  /// </summary>
  public static IEnumerable<TResult> SelectMany<TSource, TCollection, TResult>(this IEnumerable<TSource> source, Func<TSource, int, IEnumerable<TCollection>> collectionSelector, Func<TSource, TCollection, TResult> resultSelector) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(collectionSelector);
    ArgumentNullException.ThrowIfNull(resultSelector);

    return Invoke(source, collectionSelector, resultSelector);

    static IEnumerable<TResult> Invoke(IEnumerable<TSource> source, Func<TSource, int, IEnumerable<TCollection>> collectionSelector, Func<TSource, TCollection, TResult> resultSelector) {
      var index = 0;
      foreach (var item in source)
        foreach (var subItem in collectionSelector(item, index++))
          yield return resultSelector(item, subItem);
    }
  }

  /// <summary>
  /// Leaves out the elements at the start of a sequence as long as a condition on element and index holds.
  /// </summary>
  public static IEnumerable<TSource> SkipWhile<TSource>(this IEnumerable<TSource> source, Func<TSource, int, bool> predicate) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(predicate);

    return Invoke(source, predicate);

    static IEnumerable<TSource> Invoke(IEnumerable<TSource> source, Func<TSource, int, bool> predicate) {
      var index = 0;
      var skipping = true;
      foreach (var item in source) {
        if (skipping && predicate(item, index++))
          continue;

        skipping = false;
        yield return item;
      }
    }
  }

  /// <summary>
  /// Returns the elements at the start of a sequence as long as a condition on element and index holds.
  /// </summary>
  public static IEnumerable<TSource> TakeWhile<TSource>(this IEnumerable<TSource> source, Func<TSource, int, bool> predicate) {
    ArgumentNullException.ThrowIfNull(source);
    ArgumentNullException.ThrowIfNull(predicate);

    return Invoke(source, predicate);

    static IEnumerable<TSource> Invoke(IEnumerable<TSource> source, Func<TSource, int, bool> predicate) {
      var index = 0;
      foreach (var item in source) {
        if (!predicate(item, index++))
          yield break;

        yield return item;
      }
    }
  }

  #endregion

  [DoesNotReturn]
  private static void _ThrowNoElements() => AlwaysThrow.InvalidOperationException("Sequence contains no elements");

}

#endif
