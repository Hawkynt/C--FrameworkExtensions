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

// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Path.GetRelativePath ported from https://github.com/dotnet/runtime (release/10.0), System.IO.Path

using System.Runtime.CompilerServices;
using MethodImplOptions = Utilities.MethodImplOptions;

namespace System.IO;

public static partial class PathPolyfills {
  extension(Path) {

#if !SUPPORTS_PATH_JOIN

  /// <summary>
  /// Concatenates two paths into a single path.
  /// </summary>
  /// <param name="path1">The first path to join.</param>
  /// <param name="path2">The second path to join.</param>
  /// <returns>The concatenated path.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static string Join(string path1, string path2) {
    if (string.IsNullOrEmpty(path1))
      return path2 ?? string.Empty;
    if (string.IsNullOrEmpty(path2))
      return path1;

    return PathSyntax.IsSeparator(path1[^1]) || PathSyntax.IsSeparator(path2[0])
      ? path1 + path2
      : path1 + Path.DirectorySeparatorChar + path2;
  }

  /// <summary>
  /// Concatenates three paths into a single path.
  /// </summary>
  /// <param name="path1">The first path to join.</param>
  /// <param name="path2">The second path to join.</param>
  /// <param name="path3">The third path to join.</param>
  /// <returns>The concatenated path.</returns>
  public static string Join(string path1, string path2, string path3)
    => PathSyntax.Join(path1, path2, path3);

  /// <summary>
  /// Concatenates four paths into a single path.
  /// </summary>
  /// <param name="path1">The first path to join.</param>
  /// <param name="path2">The second path to join.</param>
  /// <param name="path3">The third path to join.</param>
  /// <param name="path4">The fourth path to join.</param>
  /// <returns>The concatenated path.</returns>
  public static string Join(string path1, string path2, string path3, string path4)
    => PathSyntax.Join(path1, path2, path3, path4);

  /// <summary>
  /// Concatenates an array of paths into a single path.
  /// </summary>
  /// <param name="paths">An array of paths.</param>
  /// <returns>The concatenated path.</returns>
  public static string Join(params string[] paths) {
    ArgumentNullException.ThrowIfNull(paths);
    return PathSyntax.Join(paths);
  }

  /// <summary>
  /// Concatenates two path components into a single path.
  /// </summary>
  /// <param name="path1">A character span that contains the first path to join.</param>
  /// <param name="path2">A character span that contains the second path to join.</param>
  /// <returns>The concatenated path.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static string Join(ReadOnlySpan<char> path1, ReadOnlySpan<char> path2)
    => Join(path1.ToString(), path2.ToString());

  /// <summary>
  /// Concatenates three path components into a single path.
  /// </summary>
  /// <param name="path1">A character span that contains the first path to join.</param>
  /// <param name="path2">A character span that contains the second path to join.</param>
  /// <param name="path3">A character span that contains the third path to join.</param>
  /// <returns>The concatenated path.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static string Join(ReadOnlySpan<char> path1, ReadOnlySpan<char> path2, ReadOnlySpan<char> path3)
    => Join(path1.ToString(), path2.ToString(), path3.ToString());

  /// <summary>
  /// Concatenates four path components into a single path.
  /// </summary>
  /// <param name="path1">A character span that contains the first path to join.</param>
  /// <param name="path2">A character span that contains the second path to join.</param>
  /// <param name="path3">A character span that contains the third path to join.</param>
  /// <param name="path4">A character span that contains the fourth path to join.</param>
  /// <returns>The concatenated path.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static string Join(ReadOnlySpan<char> path1, ReadOnlySpan<char> path2, ReadOnlySpan<char> path3, ReadOnlySpan<char> path4)
    => Join(path1.ToString(), path2.ToString(), path3.ToString(), path4.ToString());

#endif

#if !SUPPORTS_PATH_EXISTS

  /// <summary>
  /// Determines whether the specified path exists as a file or directory.
  /// </summary>
  /// <param name="path">The path to check.</param>
  /// <returns><see langword="true"/> if the path exists as a file or directory; otherwise, <see langword="false"/>.</returns>
  /// <remarks>
  /// This method returns <see langword="false"/> if <paramref name="path"/> is <see langword="null"/> or empty.
  /// A path that ends in a directory separator names a directory, never a file.
  /// Unlike <see cref="File.Exists"/> and <see cref="Directory.Exists"/>, this method checks for both files and directories.
  /// </remarks>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool Exists(string? path)
    => !string.IsNullOrEmpty(path) && (Directory.Exists(path) || (!PathSyntax.IsSeparator(path![^1]) && File.Exists(path)));

#endif

#if !SUPPORTS_PATH_ENDSINDIRECTORYSEPARATOR

  /// <summary>
  /// Returns a value that indicates whether the specified path ends in a directory separator.
  /// </summary>
  /// <param name="path">The path to check.</param>
  /// <returns><see langword="true"/> if the path ends in a directory separator; otherwise, <see langword="false"/>.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool EndsInDirectorySeparator(string? path) {
    if (string.IsNullOrEmpty(path))
      return false;
    var c = path![^1];
    return c == Path.DirectorySeparatorChar || c == Path.AltDirectorySeparatorChar;
  }

  /// <summary>
  /// Returns a value that indicates whether the specified path ends in a directory separator.
  /// </summary>
  /// <param name="path">The path to check.</param>
  /// <returns><see langword="true"/> if the path ends in a directory separator; otherwise, <see langword="false"/>.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool EndsInDirectorySeparator(ReadOnlySpan<char> path) {
    if (path.IsEmpty)
      return false;
    var c = path[^1];
    return c == Path.DirectorySeparatorChar || c == Path.AltDirectorySeparatorChar;
  }

#endif

#if !SUPPORTS_PATH_TRIMENDINGDIRECTORYSEPARATOR

  /// <summary>
  /// Trims one trailing directory separator character from the specified path, unless it belongs to the root.
  /// </summary>
  /// <param name="path">The path to trim.</param>
  /// <returns>The path without its last directory separator.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static string TrimEndingDirectorySeparator(string? path)
    => !string.IsNullOrEmpty(path) && PathSyntax.IsSeparator(path![^1]) && PathSyntax.GetRootLength(path.AsSpan()) != path.Length
      ? path[..^1]
      : path!;

  /// <summary>
  /// Trims one trailing directory separator character from the specified path, unless it belongs to the root.
  /// </summary>
  /// <param name="path">The path to trim.</param>
  /// <returns>The path without its last directory separator.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static ReadOnlySpan<char> TrimEndingDirectorySeparator(ReadOnlySpan<char> path)
    => !path.IsEmpty && PathSyntax.IsSeparator(path[^1]) && PathSyntax.GetRootLength(path) != path.Length
      ? path[..^1]
      : path;

#endif

#if !SUPPORTS_PATH_ISPATHFULLYQUALIFIED

  /// <summary>
  /// Returns a value that indicates whether a file path is fixed to a specific drive or UNC path.
  /// </summary>
  /// <param name="path">A file path.</param>
  /// <returns><see langword="true"/> if the path is fixed to a specific drive or UNC path; <see langword="false"/> if it is relative to the current drive or working directory.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="path"/> is <see langword="null"/>.</exception>
  /// <remarks>
  /// On Windows "C:\a" and "\\server\share" are fully qualified, "\a" and "C:a" are not. Elsewhere every path that starts
  /// with a slash is.
  /// </remarks>
  public static bool IsPathFullyQualified(string path) {
    ArgumentNullException.ThrowIfNull(path);

    return PathSyntax.IsFullyQualified(path.AsSpan());
  }

  /// <summary>
  /// Returns a value that indicates whether a file path is fixed to a specific drive or UNC path.
  /// </summary>
  /// <param name="path">A file path.</param>
  /// <returns><see langword="true"/> if the path is fixed to a specific drive or UNC path; <see langword="false"/> if it is relative to the current drive or working directory.</returns>
  public static bool IsPathFullyQualified(ReadOnlySpan<char> path) => PathSyntax.IsFullyQualified(path);

#endif

#if !SUPPORTS_PATH_GETRELATIVEPATH

  /// <summary>
  /// Returns a relative path from one path to another.
  /// </summary>
  /// <param name="relativeTo">The source path the result should be relative to. This path is always considered to be a directory.</param>
  /// <param name="path">The destination path.</param>
  /// <returns>The relative path, or <paramref name="path"/> if the paths don't share the same root.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="relativeTo"/> or <paramref name="path"/> is <see langword="null"/>.</exception>
  /// <exception cref="ArgumentException"><paramref name="relativeTo"/> or <paramref name="path"/> is effectively empty.</exception>
  /// <remarks>Names are compared as the platform does: without case on Windows and macOS, with case elsewhere.</remarks>
  public static string GetRelativePath(string relativeTo, string path) {
    ArgumentNullException.ThrowIfNull(relativeTo);
    ArgumentNullException.ThrowIfNull(path);
    if (PathSyntax.IsEffectivelyEmpty(relativeTo.AsSpan()))
      throw new ArgumentException("The path is empty.", nameof(relativeTo));
    if (PathSyntax.IsEffectivelyEmpty(path.AsSpan()))
      throw new ArgumentException("The path is empty.", nameof(path));

    relativeTo = Path.GetFullPath(relativeTo);
    path = Path.GetFullPath(path);
    if (!PathSyntax.AreRootsEqual(relativeTo, path))
      return path;

    var commonLength = PathSyntax.GetCommonLength(relativeTo, path);
    if (commonLength == 0)
      return path;

    // a trailing separator does not matter for the comparison, but the one of the destination is kept
    var relativeToLength = PathSyntax.IsSeparator(relativeTo[^1]) ? relativeTo.Length - 1 : relativeTo.Length;
    var pathLength = PathSyntax.IsSeparator(path[^1]) ? path.Length - 1 : path.Length;
    if (relativeToLength == pathLength && commonLength >= relativeToLength)
      return ".";

    System.Text.StringBuilder result = new(Math.Max(relativeTo.Length, path.Length));
    if (commonLength < relativeToLength) {
      result.Append("..");
      for (var i = commonLength + 1; i < relativeToLength; ++i)
        if (PathSyntax.IsSeparator(relativeTo[i]))
          result.Append(Path.DirectorySeparatorChar).Append("..");

    } else if (PathSyntax.IsSeparator(path[commonLength]))
      ++commonLength;

    if (commonLength >= path.Length)
      return result.ToString();

    if (result.Length > 0)
      result.Append(Path.DirectorySeparatorChar);

    return result.Append(path, commonLength, path.Length - commonLength).ToString();
  }

#endif

  }
}
