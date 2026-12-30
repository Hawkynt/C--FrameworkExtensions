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

#if !SUPPORTS_READ_ONLY_COLLECTIONS

using System.Collections.ObjectModel;

namespace System.Collections.Generic;

/// <summary>
/// Builds the read-only interfaces from collection expressions.
/// </summary>
/// <remarks>
/// The compiler does this by itself only where arrays and <see cref="List{T}"/> implement the interfaces, from .NET 4.5.
/// </remarks>
public static class ReadOnlyCollectionBuilder {

  /// <summary>
  /// Creates a read-only list that holds a copy of the items.
  /// </summary>
  /// <param name="items">The items.</param>
  /// <typeparam name="T">The type of the items.</typeparam>
  /// <returns>The read-only list.</returns>
  public static IReadOnlyList<T> CreateList<T>(ReadOnlySpan<T> items) => new ReadOnlyList<T>(items.ToArray());

  /// <summary>
  /// Creates a read-only collection that holds a copy of the items.
  /// </summary>
  /// <param name="items">The items.</param>
  /// <typeparam name="T">The type of the items.</typeparam>
  /// <returns>The read-only collection.</returns>
  public static IReadOnlyCollection<T> CreateCollection<T>(ReadOnlySpan<T> items) => new ReadOnlyList<T>(items.ToArray());

}

#endif
