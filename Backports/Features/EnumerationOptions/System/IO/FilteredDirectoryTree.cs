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

// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from https://github.com/dotnet/runtime (release/10.0), System.IO.Enumeration

#if !SUPPORTS_ENUMERATION_OPTIONS

using System.Collections;
using System.Collections.Generic;
using System.IO.Enumeration;
using System.Security;
using System.Threading;
using Guard;

namespace System.IO;

/// <summary>
/// What an enumeration returns.
/// </summary>
[Flags]
internal enum DirectoryEntryKinds {
  Files = 1,
  Directories = 2,
  Both = Files | Directories
}

/// <summary>
/// The rules for paths and attributes, which depend on the platform but not on the type of the result.
/// </summary>
internal static class FilteredDirectoryTree {

  public static readonly bool IsWindows = Path.DirectorySeparatorChar == '\\';
  public static readonly bool IsCaseSensitive = !IsWindows && !OperatingSystem.IsMacOS();

  /// <summary>
  /// The attributes that can be skipped: Windows compares all of them, elsewhere .NET knows only these.
  /// </summary>
  public static readonly FileAttributes SkippableAttributes = IsWindows
    ? (FileAttributes)(-1)
    : FileAttributes.Directory | FileAttributes.ReparsePoint | FileAttributes.Hidden | FileAttributes.ReadOnly
    ;

  public static bool IsSeparator(char c) => c == Path.DirectorySeparatorChar || c == Path.AltDirectorySeparatorChar;

  /// <summary>
  /// Appends a name to the path the caller has given. A drive without a separator ("C:") means its current
  /// directory and must not become its root.
  /// </summary>
  public static string Join(string directory, string name)
    => IsSeparator(directory[directory.Length - 1]) || (IsWindows && directory.Length == 2 && directory[1] == ':')
      ? directory + name
      : directory + Path.DirectorySeparatorChar + name
      ;

  /// <summary>
  /// Moves a directory the pattern starts with ("sub\*.txt") to the path and translates the DOS wildcards.
  /// </summary>
  public static void Normalize(ref string path, ref string searchPattern, MatchType matchType) {
    // Path.IsPathRooted of .NET Framework throws for characters that are allowed here
    if (searchPattern.Length > 0 && (IsSeparator(searchPattern[0]) || (IsWindows && searchPattern.Length > 1 && searchPattern[1] == ':' && searchPattern[0] is (>= 'a' and <= 'z') or (>= 'A' and <= 'Z'))))
      AlwaysThrow.ArgumentException(nameof(searchPattern), "The search pattern must not be an absolute path");

    if (searchPattern.IndexOf('\0') >= 0)
      AlwaysThrow.ArgumentException(nameof(searchPattern), "Null character in path");

    if (path.IndexOf('\0') >= 0)
      AlwaysThrow.ArgumentException(nameof(path), "Null character in path");

    var end = searchPattern.Length;
    while (--end >= 0 && !IsSeparator(searchPattern[end])) { }

    while (end > 0 && IsSeparator(searchPattern[end - 1]))
      --end;

    if (end > 0) {
      var directory = searchPattern.Substring(0, end);
      path = path.Length == 0 ? directory : IsSeparator(path[path.Length - 1]) ? path + directory : path + Path.DirectorySeparatorChar + directory;
      searchPattern = searchPattern.Substring(end + 1);
    }

    switch (matchType) {
      case MatchType.Simple:
        break;
      case MatchType.Win32:
        searchPattern = searchPattern is "" or "." or "*.*"
          ? "*"
          : FileSystemName.TranslateWin32Expression(IsWindows ? searchPattern : FileSystemName.EscapeExpression(searchPattern))
          ;
        break;
      default:
        AlwaysThrow.ArgumentOutOfRangeException(nameof(matchType), "Unknown match type");
        break;
    }
  }

}

/// <summary>
/// The entries of a directory or of a whole tree, breadth-first, as <see cref="EnumerationOptions"/> asks for them.
/// </summary>
/// <remarks>
/// The root is opened when the object is created, thus a missing or inaccessible directory is reported by the
/// call and not by the first iteration. Enumerating again reads everything again.
/// </remarks>
internal sealed class FilteredDirectoryTree<TResult> : IEnumerable<TResult> {

  private readonly struct Location(string fullPath, string shownPath, int remainingDepth) {
    public readonly string FullPath = fullPath;
    public readonly string ShownPath = shownPath;
    public readonly int RemainingDepth = remainingDepth;
  }

  private readonly string _fullPath;
  private readonly string _shownPath;
  private readonly string _pattern;
  private readonly EnumerationOptions _options;
  private readonly DirectoryEntryKinds _kinds;
  private readonly Func<string, string, FileSystemInfo, TResult> _transform;
  private IEnumerator<FileSystemInfo>? _rootEntries;

  /// <param name="transform">Creates a result from the path of the directory as the caller wants to see it, the name and the entry.</param>
  public FilteredDirectoryTree(string path, string searchPattern, EnumerationOptions options, DirectoryEntryKinds kinds, Func<string, string, FileSystemInfo, TResult> transform) {
    FilteredDirectoryTree.Normalize(ref path, ref searchPattern, options.MatchType);
    this._fullPath = Path.GetFullPath(path);
    this._shownPath = path;
    this._pattern = searchPattern;
    this._options = options;
    this._kinds = kinds;
    this._transform = transform;
    this._rootEntries = this._Open(this._fullPath, true);
  }

  /// <inheritdoc />
  public IEnumerator<TResult> GetEnumerator() => this._Walk(
    Interlocked.Exchange(ref this._rootEntries, null) ?? this._Open(this._fullPath, true),
    new(this._fullPath, this._shownPath, this._options.MaxRecursionDepth)
  );

  /// <inheritdoc />
  IEnumerator IEnumerable.GetEnumerator() => this.GetEnumerator();

  private IEnumerator<TResult> _Walk(IEnumerator<FileSystemInfo>? entries, Location current) {
    Queue<Location>? pending = null;
    var isRoot = true;
    for (;;) {
      if (entries != null)
        using (entries) {
          if (this._options.ReturnSpecialDirectories)
            foreach (var name in new[] { ".", ".." })
              if (this._IsSpecialDirectoryIncluded(current.FullPath, name, out var special))
                yield return this._transform(current.ShownPath, name, special);

          while (this._MoveNext(entries, isRoot)) {
            var entry = entries.Current!;
            if (this._IsSkipped(entry))
              continue;

            var isDirectory = entry is DirectoryInfo;
            if (isDirectory && this._options.RecurseSubdirectories && current.RemainingDepth > 0)
              (pending ??= new()).Enqueue(new(entry.FullName, FilteredDirectoryTree.Join(current.ShownPath, entry.Name), current.RemainingDepth - 1));

            if (this._IsIncluded(entry.Name, isDirectory))
              yield return this._transform(current.ShownPath, entry.Name, entry);
          }
        }

      if (pending is not { Count: > 0 })
        yield break;

      isRoot = false;
      current = pending.Dequeue();
      entries = this._Open(current.FullPath, false);
    }
  }

  private bool _IsIncluded(string name, bool isDirectory) {
    if ((this._kinds & (isDirectory ? DirectoryEntryKinds.Directories : DirectoryEntryKinds.Files)) == 0)
      return false;

    var options = this._options;
    var ignoreCase = options.MatchCasing == MatchCasing.CaseInsensitive || (options.MatchCasing == MatchCasing.PlatformDefault && !FilteredDirectoryTree.IsCaseSensitive);
    return options.MatchType == MatchType.Win32
      ? FileSystemName.MatchesWin32Expression(this._pattern.AsSpan(), name.AsSpan(), ignoreCase)
      : FileSystemName.MatchesSimpleExpression(this._pattern.AsSpan(), name.AsSpan(), ignoreCase)
      ;
  }

  private bool _IsSkipped(FileSystemInfo entry) {
    var attributesToSkip = this._options.AttributesToSkip & FilteredDirectoryTree.SkippableAttributes;
    if (attributesToSkip == 0)
      return false;

    try {
      return (entry.Attributes & attributesToSkip) != 0;
    } catch (FileNotFoundException) {
      return true; // deleted since its name was read
    } catch (DirectoryNotFoundException) {
      return true;
    }
  }

  /// <summary>
  /// The framework never returns "." and "..". On Windows the root of a drive does not have them, and they can be
  /// skipped by their attributes; elsewhere every directory has them, and they are never skipped.
  /// </summary>
  private bool _IsSpecialDirectoryIncluded(string directory, string name, out FileSystemInfo special) {
    special = null!;
    if (!this._IsIncluded(name, true) || (FilteredDirectoryTree.IsWindows && Path.GetDirectoryName(directory) == null))
      return false;

    special = new DirectoryInfo(FilteredDirectoryTree.Join(directory, name));
    return !FilteredDirectoryTree.IsWindows || !this._IsSkipped(special);
  }

  /// <returns><see langword="null"/> if the directory is to be left out.</returns>
  private IEnumerator<FileSystemInfo>? _Open(string path, bool isRoot) {
    try {
      return new DirectoryInfo(path).EnumerateFileSystemInfos().GetEnumerator();
    } catch (Exception e) when (this._IsToBeIgnored(e, isRoot)) {
      return null;
    }
  }

  private bool _MoveNext(IEnumerator<FileSystemInfo> entries, bool isRoot) {
    try {
      return entries.MoveNext();
    } catch (Exception e) when (this._IsToBeIgnored(e, isRoot)) {
      return false;
    }
  }

  /// <summary>
  /// A directory below the root may be deleted while the tree is walked, for example by the loop body.
  /// </summary>
  private bool _IsToBeIgnored(Exception exception, bool isRoot) => exception switch {
    DirectoryNotFoundException => !isRoot,
    UnauthorizedAccessException or SecurityException => this._options.IgnoreInaccessible,
    _ => false
  };

}

#endif
