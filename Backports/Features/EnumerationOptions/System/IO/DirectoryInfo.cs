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

public static partial class DirectoryInfoPolyfills {

  private static IEnumerable<TInfo> _Enumerate<TInfo>(DirectoryInfo @this, string searchPattern, EnumerationOptions enumerationOptions, DirectoryEntryKinds kinds) where TInfo : FileSystemInfo {
    Against.ThisIsNull(@this);
    Against.ArgumentIsNull(searchPattern);
    Against.ArgumentIsNull(enumerationOptions);
    return new FilteredDirectoryTree<TInfo>(@this.FullName, searchPattern, enumerationOptions, kinds, static (_, _, info) => (TInfo)info);
  }

  extension(DirectoryInfo @this) {

    /// <summary>
    /// Enumerates the files in this directory whose names match a pattern.
    /// </summary>
    /// <param name="searchPattern">The names to look for; may contain the wildcards * and ?.</param>
    /// <param name="enumerationOptions">How to search and what to leave out.</param>
    /// <returns>The files; they are read while enumerating.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<FileInfo> EnumerateFiles(string searchPattern, EnumerationOptions enumerationOptions)
      => _Enumerate<FileInfo>(@this, searchPattern, enumerationOptions, DirectoryEntryKinds.Files)
      ;

    /// <summary>
    /// Gets the files in this directory whose names match a pattern.
    /// </summary>
    /// <param name="searchPattern">The names to look for; may contain the wildcards * and ?.</param>
    /// <param name="enumerationOptions">How to search and what to leave out.</param>
    /// <returns>The files.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public FileInfo[] GetFiles(string searchPattern, EnumerationOptions enumerationOptions)
      => _Enumerate<FileInfo>(@this, searchPattern, enumerationOptions, DirectoryEntryKinds.Files).ToArray()
      ;

    /// <summary>
    /// Enumerates the directories in this directory whose names match a pattern.
    /// </summary>
    /// <param name="searchPattern">The names to look for; may contain the wildcards * and ?.</param>
    /// <param name="enumerationOptions">How to search and what to leave out.</param>
    /// <returns>The directories; they are read while enumerating.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<DirectoryInfo> EnumerateDirectories(string searchPattern, EnumerationOptions enumerationOptions)
      => _Enumerate<DirectoryInfo>(@this, searchPattern, enumerationOptions, DirectoryEntryKinds.Directories)
      ;

    /// <summary>
    /// Gets the directories in this directory whose names match a pattern.
    /// </summary>
    /// <param name="searchPattern">The names to look for; may contain the wildcards * and ?.</param>
    /// <param name="enumerationOptions">How to search and what to leave out.</param>
    /// <returns>The directories.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DirectoryInfo[] GetDirectories(string searchPattern, EnumerationOptions enumerationOptions)
      => _Enumerate<DirectoryInfo>(@this, searchPattern, enumerationOptions, DirectoryEntryKinds.Directories).ToArray()
      ;

    /// <summary>
    /// Enumerates the files and directories in this directory whose names match a pattern.
    /// </summary>
    /// <param name="searchPattern">The names to look for; may contain the wildcards * and ?.</param>
    /// <param name="enumerationOptions">How to search and what to leave out.</param>
    /// <returns>The files and directories; they are read while enumerating.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<FileSystemInfo> EnumerateFileSystemInfos(string searchPattern, EnumerationOptions enumerationOptions)
      => _Enumerate<FileSystemInfo>(@this, searchPattern, enumerationOptions, DirectoryEntryKinds.Both)
      ;

    /// <summary>
    /// Gets the files and directories in this directory whose names match a pattern.
    /// </summary>
    /// <param name="searchPattern">The names to look for; may contain the wildcards * and ?.</param>
    /// <param name="enumerationOptions">How to search and what to leave out.</param>
    /// <returns>The files and directories.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public FileSystemInfo[] GetFileSystemInfos(string searchPattern, EnumerationOptions enumerationOptions)
      => _Enumerate<FileSystemInfo>(@this, searchPattern, enumerationOptions, DirectoryEntryKinds.Both).ToArray()
      ;

  }

}

#endif
