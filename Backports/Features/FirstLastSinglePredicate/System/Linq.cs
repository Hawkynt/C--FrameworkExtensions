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

#if !SUPPORTS_FIRSTLASTSINGLE_PREDICATE

using System.Collections.Generic;
using System.ComponentModel;

namespace System.Linq;

// Classic extension methods in the type the framework has them in, as the other members of .NET Framework 3.5.
public static partial class Enumerable {

  /// <summary>
  /// Returns the first element of a sequence that satisfies a condition, or a default value if there is none.
  /// </summary>
  public static TSource? FirstOrDefault<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate) {
    ArgumentNullException.ThrowIfNull(source);

    return source.FirstOrDefault(predicate, default!);
  }

  /// <summary>
  /// Returns the only element of a sequence that satisfies a condition, or a default value if there is none.
  /// </summary>
  public static TSource? SingleOrDefault<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate) {
    ArgumentNullException.ThrowIfNull(source);

    return source.SingleOrDefault(predicate, default!);
  }

  /// <summary>
  /// Returns the last element of a sequence that satisfies a condition, or a default value if there is none.
  /// </summary>
  public static TSource? LastOrDefault<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate) {
    ArgumentNullException.ThrowIfNull(source);

    return source.LastOrDefault(predicate, default!);
  }

}

// Where these members were before, with the signatures they had: only for libraries built against an earlier release,
// thus no extension methods.
public static partial class EnumerablePolyfills {

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static TSource? FirstOrDefault<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate)
    => Enumerable.FirstOrDefault(source, predicate)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static TSource? SingleOrDefault<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate)
    => Enumerable.SingleOrDefault(source, predicate)
    ;

  [EditorBrowsable(EditorBrowsableState.Never)]
  public static TSource? LastOrDefault<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate)
    => Enumerable.LastOrDefault(source, predicate)
    ;

}

#endif
