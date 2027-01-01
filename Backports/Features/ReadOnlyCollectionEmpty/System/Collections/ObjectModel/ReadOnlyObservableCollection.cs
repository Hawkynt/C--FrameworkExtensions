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
// Not for .NET Framework 3.5: the type is in WindowsBase.dll there, and a project that does not reference it could no
// longer compile ReadOnlyCollection<T>.Empty (CS0012). Not for 2.0 either, whose members every later asset has to keep.
#if !SUPPORTS_READONLYCOLLECTION_EMPTY && !NET20 && !NET35

namespace System.Collections.ObjectModel;

/// <summary>
/// Polyfills for the Empty property of <see cref="ReadOnlyObservableCollection{T}"/> added in .NET 8.0.
/// </summary>
public static partial class ReadOnlyObservableCollectionPolyfills {
  extension<T>(ReadOnlyObservableCollection<T>) {
    /// <summary>
    /// Gets an empty <see cref="ReadOnlyObservableCollection{T}"/>.
    /// </summary>
    /// <returns>An empty <see cref="ReadOnlyObservableCollection{T}"/>.</returns>
    public static ReadOnlyObservableCollection<T> Empty => EmptyReadOnlyObservableCollection<T>.Instance;
  }

  private static class EmptyReadOnlyObservableCollection<T> {
    internal static readonly ReadOnlyObservableCollection<T> Instance = new(new ObservableCollection<T>());
  }
}

#endif
