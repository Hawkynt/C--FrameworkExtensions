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

using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Guard;
using MethodImplOptions = Utilities.MethodImplOptions;

namespace System.IO;

public static partial class DirectoryPolyfills {

  /// <summary>
  /// A directory with the path it is read from and the path the caller wants to see. They differ for relative
  /// paths, which have to survive a change of the current directory in the middle of the enumeration.
  /// </summary>
  private readonly struct Location(string fullPath, string shownPath) {

    public string[] Read(Func<string, string, string[]> reader, string searchPattern) {
      var result = reader(fullPath, searchPattern);
      if (fullPath == shownPath)
        return result;

      for (var i = 0; i < result.Length; ++i)
        result[i] = Path.Combine(shownPath, Path.GetFileName(result[i]));

      return result;
    }

    public Location[] ReadDirectories() {
      var paths = Directory.GetDirectories(fullPath);
      var result = new Location[paths.Length];
      for (var i = 0; i < paths.Length; ++i)
        result[i] = new(paths[i], fullPath == shownPath ? paths[i] : Path.Combine(shownPath, Path.GetFileName(paths[i])));

      return result;
    }

  }

  private static IEnumerable<string> _Enumerate(string path, string searchPattern, SearchOption searchOption, Func<string, string, string[]> reader) {
    DirectorySearch.CheckOption(searchOption); // the framework looks at it before the other arguments
    Against.ArgumentIsNull(path);
    var subDirectory = DirectorySearch.SplitPattern(ref searchPattern);

    return new DirectoryTree<Location, string>(
      new(Path.Combine(Path.GetFullPath(path), subDirectory), Path.Combine(path, subDirectory)),
      searchOption,
      l => l.Read(reader, searchPattern),
      static l => l.ReadDirectories()
    );
  }

  extension(Directory) {

    /// <summary>
    /// Enumerates the files in a directory.
    /// </summary>
    /// <param name="path">The directory to search, relative or absolute.</param>
    /// <returns>The paths of the files, starting with the given path; they are read while enumerating.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<string> EnumerateFiles(string path)
      => _Enumerate(path, DirectorySearch.EVERYTHING, SearchOption.TopDirectoryOnly, Directory.GetFiles)
      ;

    /// <summary>
    /// Enumerates the files in a directory whose names match a pattern.
    /// </summary>
    /// <param name="path">The directory to search, relative or absolute.</param>
    /// <param name="searchPattern">The names to look for; may contain the wildcards * and ?.</param>
    /// <returns>The paths of the files, starting with the given path; they are read while enumerating.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<string> EnumerateFiles(string path, string searchPattern)
      => _Enumerate(path, searchPattern, SearchOption.TopDirectoryOnly, Directory.GetFiles)
      ;

    /// <summary>
    /// Enumerates the files in a directory, and optionally below it, whose names match a pattern.
    /// </summary>
    /// <param name="path">The directory to search, relative or absolute.</param>
    /// <param name="searchPattern">The names to look for; may contain the wildcards * and ?.</param>
    /// <param name="searchOption">Whether to search the subdirectories, too.</param>
    /// <returns>The paths of the files, starting with the given path; they are read while enumerating.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<string> EnumerateFiles(string path, string searchPattern, SearchOption searchOption)
      => _Enumerate(path, searchPattern, searchOption, Directory.GetFiles)
      ;

    /// <summary>
    /// Enumerates the directories in a directory.
    /// </summary>
    /// <param name="path">The directory to search, relative or absolute.</param>
    /// <returns>The paths of the directories, starting with the given path; they are read while enumerating.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<string> EnumerateDirectories(string path)
      => _Enumerate(path, DirectorySearch.EVERYTHING, SearchOption.TopDirectoryOnly, Directory.GetDirectories)
      ;

    /// <summary>
    /// Enumerates the directories in a directory whose names match a pattern.
    /// </summary>
    /// <param name="path">The directory to search, relative or absolute.</param>
    /// <param name="searchPattern">The names to look for; may contain the wildcards * and ?.</param>
    /// <returns>The paths of the directories, starting with the given path; they are read while enumerating.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<string> EnumerateDirectories(string path, string searchPattern)
      => _Enumerate(path, searchPattern, SearchOption.TopDirectoryOnly, Directory.GetDirectories)
      ;

    /// <summary>
    /// Enumerates the directories in a directory, and optionally below it, whose names match a pattern.
    /// </summary>
    /// <param name="path">The directory to search, relative or absolute.</param>
    /// <param name="searchPattern">The names to look for; may contain the wildcards * and ?.</param>
    /// <param name="searchOption">Whether to search the subdirectories, too.</param>
    /// <returns>The paths of the directories, starting with the given path; they are read while enumerating.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<string> EnumerateDirectories(string path, string searchPattern, SearchOption searchOption)
      => _Enumerate(path, searchPattern, searchOption, Directory.GetDirectories)
      ;

    /// <summary>
    /// Enumerates the files and directories in a directory.
    /// </summary>
    /// <param name="path">The directory to search, relative or absolute.</param>
    /// <returns>The paths of the files and directories, starting with the given path; they are read while enumerating.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<string> EnumerateFileSystemEntries(string path)
      => _Enumerate(path, DirectorySearch.EVERYTHING, SearchOption.TopDirectoryOnly, Directory.GetFileSystemEntries)
      ;

    /// <summary>
    /// Enumerates the files and directories in a directory whose names match a pattern.
    /// </summary>
    /// <param name="path">The directory to search, relative or absolute.</param>
    /// <param name="searchPattern">The names to look for; may contain the wildcards * and ?.</param>
    /// <returns>The paths of the files and directories, starting with the given path; they are read while enumerating.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<string> EnumerateFileSystemEntries(string path, string searchPattern)
      => _Enumerate(path, searchPattern, SearchOption.TopDirectoryOnly, Directory.GetFileSystemEntries)
      ;

    /// <summary>
    /// Enumerates the files and directories in a directory, and optionally below it, whose names match a pattern.
    /// </summary>
    /// <param name="path">The directory to search, relative or absolute.</param>
    /// <param name="searchPattern">The names to look for; may contain the wildcards * and ?.</param>
    /// <param name="searchOption">Whether to search the subdirectories, too.</param>
    /// <returns>The paths of the files and directories, starting with the given path; they are read while enumerating.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<string> EnumerateFileSystemEntries(string path, string searchPattern, SearchOption searchOption)
      => _Enumerate(path, searchPattern, searchOption, Directory.GetFileSystemEntries)
      ;

    /// <summary>
    /// Gets the files and directories in a directory, and optionally below it, whose names match a pattern.
    /// </summary>
    /// <param name="path">The directory to search, relative or absolute.</param>
    /// <param name="searchPattern">The names to look for; may contain the wildcards * and ?.</param>
    /// <param name="searchOption">Whether to search the subdirectories, too.</param>
    /// <returns>The paths of the files and directories, starting with the given path.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string[] GetFileSystemEntries(string path, string searchPattern, SearchOption searchOption)
      => _Enumerate(path, searchPattern, searchOption, Directory.GetFileSystemEntries).ToArray()
      ;

  }

}

#endif
