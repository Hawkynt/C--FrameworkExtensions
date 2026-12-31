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

using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using MethodImplOptions = Utilities.MethodImplOptions;

namespace System.Collections.Generic;

/// <summary>
/// Hands out arrays, lists and other collections as <see cref="IReadOnlyList{T}"/> and <see cref="IReadOnlyCollection{T}"/>.
/// </summary>
/// <remarks>
/// From .NET 4.5 on the framework's own classes implement these interfaces; before, they cannot be made to, so a wrapper stands in.
/// The same source therefore works on every target, and costs an allocation only where there is no other way.
/// </remarks>
public static class ReadOnlyViewPolyfills {

  /// <summary>
  /// Returns a view of the list as an <see cref="IReadOnlyList{T}"/>, without copying the items.
  /// </summary>
  /// <typeparam name="T">The type of the items.</typeparam>
  /// <param name="this">The array, <see cref="List{T}"/>, <see cref="Collection{T}"/> or any other list.</param>
  /// <returns>The list itself if it implements the interface (the framework's own do from .NET 4.5 on); otherwise a wrapper around it.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="this"/> is <see langword="null"/>.</exception>
  /// <remarks>
  /// Later changes of the list show in the view. Where a wrapper is needed, each call creates one: keep it if it is asked for often.
  /// </remarks>
  public static IReadOnlyList<T> AsReadOnlyList<T>(this IList<T> @this) {
    ArgumentNullException.ThrowIfNull(@this);
    return @this as IReadOnlyList<T> ?? new ReadOnlyList<T>(@this);
  }

  /// <summary>
  /// Returns a view of the collection as an <see cref="IReadOnlyCollection{T}"/>, without copying the items.
  /// </summary>
  /// <typeparam name="T">The type of the items.</typeparam>
  /// <param name="this">The list, set, dictionary, key collection or any other collection.</param>
  /// <returns>The collection itself if it implements the interface (the framework's own do from .NET 4.5 or 4.6 on); otherwise a wrapper around it.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="this"/> is <see langword="null"/>.</exception>
  /// <remarks>
  /// Later changes of the collection show in the view. Where a wrapper is needed, each call creates one: keep it if it is asked for often.
  /// </remarks>
  public static IReadOnlyCollection<T> AsReadOnlyCollection<T>(this ICollection<T> @this) {
    ArgumentNullException.ThrowIfNull(@this);
    return @this switch {
      IReadOnlyCollection<T> view => view,
      IList<T> list => new ReadOnlyList<T>(list),
      _ => new CollectionView<T>(@this)
    };
  }

  /// <summary>
  /// The wrapper for what has no index; still an <see cref="ICollection{T}"/>, so counting and copying need no enumeration.
  /// </summary>
  private sealed class CollectionView<T>(ICollection<T> items) : IReadOnlyCollection<T>, ICollection<T> {

    public int Count => items.Count;

    public bool IsReadOnly => true;

    public bool Contains(T item) => items.Contains(item);

    public void CopyTo(T[] array, int arrayIndex) => items.CopyTo(array, arrayIndex);

    public IEnumerator<T> GetEnumerator() => items.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => this.GetEnumerator();

    void ICollection<T>.Add(T item) => _ThrowReadOnly();

    void ICollection<T>.Clear() => _ThrowReadOnly();

    bool ICollection<T>.Remove(T item) => _ThrowReadOnly();

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool _ThrowReadOnly() => throw new NotSupportedException("Collection is read-only.");

  }

}
