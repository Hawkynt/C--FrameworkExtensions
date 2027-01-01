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

#if !SUPPORTS_LINQ_ELEMENTAT_INDEX

using Guard;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MethodImplOptions = Utilities.MethodImplOptions;

namespace System.Linq;

public static partial class EnumerablePolyfills {

  extension<TSource>(IEnumerable<TSource> @this) {

    /// <summary>
    /// Returns the element at a specified index in a sequence.
    /// </summary>
    /// <param name="index">The index of the element to retrieve, which can be from the end of the sequence.</param>
    /// <returns>The element at the specified position in the source sequence.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="this"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is outside the bounds of the sequence.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TSource ElementAt(Index index) {
      ArgumentNullException.ThrowIfNull(@this);

      if (!index.IsFromEnd)
        return @this.ElementAt(index.Value);

      if (@this.TryGetNonEnumeratedCount(out var count))
        return @this.ElementAt(count - index.Value);

      if (!_TryGetElementFromEnd(@this, index.Value, out var result))
        AlwaysThrow.ArgumentOutOfRangeException(nameof(index));

      return result;
    }

    /// <summary>
    /// Returns the element at a specified index in a sequence or a default value if the index is out of range.
    /// </summary>
    /// <param name="index">The index of the element to retrieve, which can be from the end of the sequence.</param>
    /// <returns>
    /// The element at the specified position in the source sequence, or <see langword="default"/> if the index is out of range.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="this"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TSource? ElementAtOrDefault(Index index) {
      ArgumentNullException.ThrowIfNull(@this);

      if (!index.IsFromEnd)
        return @this.ElementAtOrDefault(index.Value);

      if (@this.TryGetNonEnumeratedCount(out var count))
        return @this.ElementAtOrDefault(count - index.Value);

      return _TryGetElementFromEnd(@this, index.Value, out var result) ? result : default;
    }

  }

  // follows TryGetElementFromEnd of https://github.com/dotnet/runtime (MIT, .NET Foundation and Contributors)
  private static bool _TryGetElementFromEnd<TSource>(IEnumerable<TSource> source, int offset, out TSource result) {
    result = default!;
    if (offset <= 0)
      return false;

    // grows with the sequence, as the offset may be far beyond its length
    var queue = new Queue<TSource>();
    foreach (var item in source) {
      if (queue.Count == offset)
        queue.Dequeue();

      queue.Enqueue(item);
    }

    if (queue.Count != offset)
      return false;

    result = queue.Dequeue();
    return true;
  }

}

#endif
