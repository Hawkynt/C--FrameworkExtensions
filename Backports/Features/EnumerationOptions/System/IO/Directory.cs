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

#if !SUPPORTS_ENUMERATION_OPTIONS

using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Guard;
using MethodImplOptions = Utilities.MethodImplOptions;

namespace System.IO;

public static partial class DirectoryPolyfills {

  private static IEnumerable<string> _Enumerate(string path, string searchPattern, EnumerationOptions enumerationOptions, DirectoryEntryKinds kinds) {
    Against.ArgumentIsNull(path);
    Against.ArgumentIsNull(searchPattern);
    Against.ArgumentIsNull(enumerationOptions);
    return new FilteredDirectoryTree<string>(path, searchPattern, enumerationOptions, kinds, static (directory, name, _) => FilteredDirectoryTree.Join(directory, name));
  }

  extension(Directory) {

    /// <summary>
    /// Enumerates the files in a directory whose names match a pattern.
    /// </summary>
    /// <param name="path">The directory to search, relative or absolute.</param>
    /// <param name="searchPattern">The names to look for; may contain the wildcards * and ?.</param>
    /// <param name="enumerationOptions">How to search and what to leave out.</param>
    /// <returns>The paths of the files, starting with the given path; they are read while enumerating.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<string> EnumerateFiles(string path, string searchPattern, EnumerationOptions enumerationOptions)
      => _Enumerate(path, searchPattern, enumerationOptions, DirectoryEntryKinds.Files)
      ;

    /// <summary>
    /// Gets the files in a directory whose names match a pattern.
    /// </summary>
    /// <param name="path">The directory to search, relative or absolute.</param>
    /// <param name="searchPattern">The names to look for; may contain the wildcards * and ?.</param>
    /// <param name="enumerationOptions">How to search and what to leave out.</param>
    /// <returns>The paths of the files, starting with the given path.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string[] GetFiles(string path, string searchPattern, EnumerationOptions enumerationOptions)
      => _Enumerate(path, searchPattern, enumerationOptions, DirectoryEntryKinds.Files).ToArray()
      ;

    /// <summary>
    /// Enumerates the directories in a directory whose names match a pattern.
    /// </summary>
    /// <param name="path">The directory to search, relative or absolute.</param>
    /// <param name="searchPattern">The names to look for; may contain the wildcards * and ?.</param>
    /// <param name="enumerationOptions">How to search and what to leave out.</param>
    /// <returns>The paths of the directories, starting with the given path; they are read while enumerating.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<string> EnumerateDirectories(string path, string searchPattern, EnumerationOptions enumerationOptions)
      => _Enumerate(path, searchPattern, enumerationOptions, DirectoryEntryKinds.Directories)
      ;

    /// <summary>
    /// Gets the directories in a directory whose names match a pattern.
    /// </summary>
    /// <param name="path">The directory to search, relative or absolute.</param>
    /// <param name="searchPattern">The names to look for; may contain the wildcards * and ?.</param>
    /// <param name="enumerationOptions">How to search and what to leave out.</param>
    /// <returns>The paths of the directories, starting with the given path.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string[] GetDirectories(string path, string searchPattern, EnumerationOptions enumerationOptions)
      => _Enumerate(path, searchPattern, enumerationOptions, DirectoryEntryKinds.Directories).ToArray()
      ;

    /// <summary>
    /// Enumerates the files and directories in a directory whose names match a pattern.
    /// </summary>
    /// <param name="path">The directory to search, relative or absolute.</param>
    /// <param name="searchPattern">The names to look for; may contain the wildcards * and ?.</param>
    /// <param name="enumerationOptions">How to search and what to leave out.</param>
    /// <returns>The paths of the files and directories, starting with the given path; they are read while enumerating.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static IEnumerable<string> EnumerateFileSystemEntries(string path, string searchPattern, EnumerationOptions enumerationOptions)
      => _Enumerate(path, searchPattern, enumerationOptions, DirectoryEntryKinds.Both)
      ;

    /// <summary>
    /// Gets the files and directories in a directory whose names match a pattern.
    /// </summary>
    /// <param name="path">The directory to search, relative or absolute.</param>
    /// <param name="searchPattern">The names to look for; may contain the wildcards * and ?.</param>
    /// <param name="enumerationOptions">How to search and what to leave out.</param>
    /// <returns>The paths of the files and directories, starting with the given path.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string[] GetFileSystemEntries(string path, string searchPattern, EnumerationOptions enumerationOptions)
      => _Enumerate(path, searchPattern, enumerationOptions, DirectoryEntryKinds.Both).ToArray()
      ;

  }

}

#endif
