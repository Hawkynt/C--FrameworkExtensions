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

#if !SUPPORTS_ENUMERATING_IO

using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Guard;
using MethodImplOptions = Utilities.MethodImplOptions;

namespace System.IO;

public static partial class DirectoryInfoPolyfills {

  private static IEnumerable<TInfo> _Enumerate<TInfo>(DirectoryInfo @this, string searchPattern, SearchOption searchOption, Func<DirectoryInfo, string, TInfo[]> reader) where TInfo : FileSystemInfo {
    Against.ThisIsNull(@this);
    DirectorySearch.CheckOption(searchOption); // the framework looks at it before the other arguments
    var subDirectory = DirectorySearch.SplitPattern(ref searchPattern);

    return new DirectoryTree<DirectoryInfo, TInfo>(
      subDirectory.Length == 0 ? @this : new(Path.Combine(@this.FullName, subDirectory)),
      searchOption,
      d => reader(d, searchPattern),
      static d => d.GetDirectories()
    );
  }

  extension(DirectoryInfo @this) {

    /// <summary>
    /// Enumerates the files in this directory.
    /// </summary>
    /// <returns>The files; they are read while enumerating.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<FileInfo> EnumerateFiles()
      => _Enumerate(@this, DirectorySearch.EVERYTHING, SearchOption.TopDirectoryOnly, static (d, p) => d.GetFiles(p))
      ;

    /// <summary>
    /// Enumerates the files in this directory whose names match a pattern.
    /// </summary>
    /// <param name="searchPattern">The names to look for; may contain the wildcards * and ?.</param>
    /// <returns>The files; they are read while enumerating.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<FileInfo> EnumerateFiles(string searchPattern)
      => _Enumerate(@this, searchPattern, SearchOption.TopDirectoryOnly, static (d, p) => d.GetFiles(p))
      ;

    /// <summary>
    /// Enumerates the files in this directory, and optionally below it, whose names match a pattern.
    /// </summary>
    /// <param name="searchPattern">The names to look for; may contain the wildcards * and ?.</param>
    /// <param name="searchOption">Whether to search the subdirectories, too.</param>
    /// <returns>The files; they are read while enumerating.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<FileInfo> EnumerateFiles(string searchPattern, SearchOption searchOption)
      => _Enumerate(@this, searchPattern, searchOption, static (d, p) => d.GetFiles(p))
      ;

    /// <summary>
    /// Enumerates the directories in this directory.
    /// </summary>
    /// <returns>The directories; they are read while enumerating.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<DirectoryInfo> EnumerateDirectories()
      => _Enumerate(@this, DirectorySearch.EVERYTHING, SearchOption.TopDirectoryOnly, static (d, p) => d.GetDirectories(p))
      ;

    /// <summary>
    /// Enumerates the directories in this directory whose names match a pattern.
    /// </summary>
    /// <param name="searchPattern">The names to look for; may contain the wildcards * and ?.</param>
    /// <returns>The directories; they are read while enumerating.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<DirectoryInfo> EnumerateDirectories(string searchPattern)
      => _Enumerate(@this, searchPattern, SearchOption.TopDirectoryOnly, static (d, p) => d.GetDirectories(p))
      ;

    /// <summary>
    /// Enumerates the directories in this directory, and optionally below it, whose names match a pattern.
    /// </summary>
    /// <param name="searchPattern">The names to look for; may contain the wildcards * and ?.</param>
    /// <param name="searchOption">Whether to search the subdirectories, too.</param>
    /// <returns>The directories; they are read while enumerating.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<DirectoryInfo> EnumerateDirectories(string searchPattern, SearchOption searchOption)
      => _Enumerate(@this, searchPattern, searchOption, static (d, p) => d.GetDirectories(p))
      ;

    /// <summary>
    /// Enumerates the files and directories in this directory.
    /// </summary>
    /// <returns>The files and directories; they are read while enumerating.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<FileSystemInfo> EnumerateFileSystemInfos()
      => _Enumerate(@this, DirectorySearch.EVERYTHING, SearchOption.TopDirectoryOnly, static (d, p) => d.GetFileSystemInfos(p))
      ;

    /// <summary>
    /// Enumerates the files and directories in this directory whose names match a pattern.
    /// </summary>
    /// <param name="searchPattern">The names to look for; may contain the wildcards * and ?.</param>
    /// <returns>The files and directories; they are read while enumerating.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<FileSystemInfo> EnumerateFileSystemInfos(string searchPattern)
      => _Enumerate(@this, searchPattern, SearchOption.TopDirectoryOnly, static (d, p) => d.GetFileSystemInfos(p))
      ;

    /// <summary>
    /// Enumerates the files and directories in this directory, and optionally below it, whose names match a pattern.
    /// </summary>
    /// <param name="searchPattern">The names to look for; may contain the wildcards * and ?.</param>
    /// <param name="searchOption">Whether to search the subdirectories, too.</param>
    /// <returns>The files and directories; they are read while enumerating.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<FileSystemInfo> EnumerateFileSystemInfos(string searchPattern, SearchOption searchOption)
      => _Enumerate(@this, searchPattern, searchOption, static (d, p) => d.GetFileSystemInfos(p))
      ;

    /// <summary>
    /// Gets the files and directories in this directory, and optionally below it, whose names match a pattern.
    /// </summary>
    /// <param name="searchPattern">The names to look for; may contain the wildcards * and ?.</param>
    /// <param name="searchOption">Whether to search the subdirectories, too.</param>
    /// <returns>The files and directories.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public FileSystemInfo[] GetFileSystemInfos(string searchPattern, SearchOption searchOption)
      => _Enumerate(@this, searchPattern, searchOption, static (d, p) => d.GetFileSystemInfos(p)).ToArray()
      ;

  }

}

#endif
