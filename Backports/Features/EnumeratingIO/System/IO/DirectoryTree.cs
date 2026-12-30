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
// <https://github.com/Hawkynt/C--FrameworkExtensions/blob/main/LICENSE>.

#endregion

#if !SUPPORTS_ENUMERATING_IO

using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Guard;

namespace System.IO;

/// <summary>
/// The entries of a directory or of a whole tree. One directory is read at a time, breadth-first, so the first
/// entries are there before the rest of the tree has been looked at.
/// </summary>
/// <remarks>
/// The root is read when the object is created, thus a missing or inaccessible directory is reported by the
/// call and not by the first iteration. Enumerating again reads everything again.
/// </remarks>
internal sealed class DirectoryTree<TDirectory, TEntry> : IEnumerable<TEntry> {

  private readonly TDirectory _root;
  private readonly bool _isRecursive;
  private readonly Func<TDirectory, TEntry[]> _entriesOf;
  private readonly Func<TDirectory, TDirectory[]> _directoriesOf;
  private TEntry[]? _rootEntries;

  public DirectoryTree(TDirectory root, SearchOption searchOption, Func<TDirectory, TEntry[]> entriesOf, Func<TDirectory, TDirectory[]> directoriesOf) {
    this._root = root;
    this._isRecursive = searchOption == SearchOption.AllDirectories;
    this._entriesOf = entriesOf;
    this._directoriesOf = directoriesOf;
    this._rootEntries = entriesOf(root);
  }

  /// <inheritdoc />
  public IEnumerator<TEntry> GetEnumerator() => this._Walk(Interlocked.Exchange(ref this._rootEntries, null) ?? this._entriesOf(this._root));

  /// <inheritdoc />
  IEnumerator IEnumerable.GetEnumerator() => this.GetEnumerator();

  private IEnumerator<TEntry> _Walk(TEntry[] entries) {
    foreach (var entry in entries)
      yield return entry;

    if (!this._isRecursive)
      yield break;

    Queue<TDirectory> pending = new(_ReadUnlessGone(this._directoriesOf, this._root));
    while (pending.Count > 0) {
      var directory = pending.Dequeue();
      foreach (var entry in _ReadUnlessGone(this._entriesOf, directory))
        yield return entry;

      foreach (var child in _ReadUnlessGone(this._directoriesOf, directory))
        pending.Enqueue(child);
    }
  }

  /// <summary>
  /// A directory below the root may be deleted while the tree is walked, for example by the loop body.
  /// </summary>
  private static T[] _ReadUnlessGone<T>(Func<TDirectory, T[]> reader, TDirectory directory) {
    try {
      return reader(directory);
    } catch (DirectoryNotFoundException) {
      return [];
    }
  }

}

/// <summary>
/// Splits and checks what the caller searches for.
/// </summary>
internal static class DirectorySearch {

  public const string EVERYTHING = "*";

  /// <summary>
  /// A pattern may start with a directory ("sub\*.txt"): the search then starts there.
  /// </summary>
  /// <returns>The directory part, empty if there is none.</returns>
  public static string SplitPattern(ref string searchPattern) {
    Against.ArgumentIsNull(searchPattern);
    if (Path.IsPathRooted(searchPattern))
      AlwaysThrow.ArgumentException(nameof(searchPattern), "The search pattern must not be an absolute path");

    var separator = Math.Max(searchPattern.LastIndexOf(Path.DirectorySeparatorChar), searchPattern.LastIndexOf(Path.AltDirectorySeparatorChar));
    if (separator < 0)
      return string.Empty;

    var directory = searchPattern.Substring(0, separator);
    searchPattern = separator + 1 < searchPattern.Length ? searchPattern.Substring(separator + 1) : EVERYTHING;
    return directory;
  }

  public static void CheckOption(SearchOption searchOption) {
    if (searchOption is not (SearchOption.TopDirectoryOnly or SearchOption.AllDirectories))
      AlwaysThrow.ArgumentOutOfRangeException(nameof(searchOption), "Unknown search option");
  }

}

#endif
