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
// Ported from https://github.com/dotnet/runtime (release/10.0), System.IO.Path

#if !SUPPORTS_PATH_PARAMS_SPAN

namespace System.IO;

public static partial class PathPolyfills {
  extension(Path) {

#if !SUPPORTS_PATH_SPAN

    /// <summary>
    /// Returns an absolute path from a relative path and a fully qualified base path.
    /// </summary>
    /// <param name="path">A relative path to concatenate to <paramref name="basePath"/>.</param>
    /// <param name="basePath">The beginning of a fully qualified path.</param>
    /// <returns>The absolute path.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="path"/> or <paramref name="basePath"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="basePath"/> is not a fully qualified path, or one of the paths contains a null character.</exception>
    /// <remarks>
    /// The current directory and the current drive do not matter. On Windows "\a" is taken from the root of
    /// <paramref name="basePath"/>, and "D:a" from the root of its own drive, unless that is the one of <paramref name="basePath"/>.
    /// </remarks>
    public static string GetFullPath(string path, string basePath) {
      ArgumentNullException.ThrowIfNull(path);
      ArgumentNullException.ThrowIfNull(basePath);
      if (!PathSyntax.IsFullyQualified(basePath.AsSpan()))
        throw new ArgumentException("The base path is not fully qualified.", nameof(basePath));
      if (basePath.IndexOf('\0') >= 0 || path.IndexOf('\0') >= 0)
        throw new ArgumentException("The path contains a null character.");

      return PathSyntax.GetFullPath(path, basePath);
    }

    /// <summary>
    /// Returns the directory portion of a path.
    /// </summary>
    /// <param name="path">The path to read.</param>
    /// <returns>Everything before the last name, or an empty span if <paramref name="path"/> is empty or a root.</returns>
    /// <remarks>Unlike the overload for strings, this one leaves the separators as they are.</remarks>
    public static ReadOnlySpan<char> GetDirectoryName(ReadOnlySpan<char> path) {
      if (PathSyntax.IsEffectivelyEmpty(path))
        return default;

      var rootLength = PathSyntax.GetRootLength(path);
      var end = path.Length;
      if (end <= rootLength)
        return default;

      while (end > rootLength && !PathSyntax.IsSeparator(path[--end])) { }

      // several separators in a row count as one
      while (end > rootLength && PathSyntax.IsSeparator(path[end - 1]))
        --end;

      return path[..end];
    }

    /// <summary>
    /// Returns the file name and extension of a path.
    /// </summary>
    /// <param name="path">The path to read.</param>
    /// <returns>The characters after the last separator.</returns>
    public static ReadOnlySpan<char> GetFileName(ReadOnlySpan<char> path) => path[PathSyntax.GetFileNameStart(path)..];

    /// <summary>
    /// Returns the file name of a path without its extension.
    /// </summary>
    /// <param name="path">The path to read.</param>
    /// <returns>The characters between the last separator and the last period after it.</returns>
    public static ReadOnlySpan<char> GetFileNameWithoutExtension(ReadOnlySpan<char> path) {
      var start = PathSyntax.GetFileNameStart(path);
      for (var i = path.Length - 1; i >= start; --i)
        if (path[i] == '.')
          return path[start..i];

      return path[start..];
    }

    /// <summary>
    /// Returns the extension of a path, with its period.
    /// </summary>
    /// <param name="path">The path to read.</param>
    /// <returns>The extension, or an empty span if there is none or the path ends in a period.</returns>
    public static ReadOnlySpan<char> GetExtension(ReadOnlySpan<char> path) {
      var start = PathSyntax.GetExtensionStart(path);
      return start < 0 ? default : path[start..];
    }

    /// <summary>
    /// Determines whether a path ends in a file name extension.
    /// </summary>
    /// <param name="path">The path to search.</param>
    /// <returns><see langword="true"/> if there is a period followed by at least one character after the last separator; otherwise, <see langword="false"/>.</returns>
    public static bool HasExtension(ReadOnlySpan<char> path) => PathSyntax.GetExtensionStart(path) >= 0;

    /// <summary>
    /// Returns the root of a path.
    /// </summary>
    /// <param name="path">The path to read.</param>
    /// <returns>The root, or an empty span if there is none.</returns>
    /// <remarks>Unlike the overload for strings, this one leaves the separators as they are.</remarks>
    public static ReadOnlySpan<char> GetPathRoot(ReadOnlySpan<char> path)
      => PathSyntax.IsEffectivelyEmpty(path) ? default : path[..PathSyntax.GetRootLength(path)];

    /// <summary>
    /// Determines whether a path contains a root.
    /// </summary>
    /// <param name="path">The path to test.</param>
    /// <returns><see langword="true"/> if the path starts with a separator or, on Windows, with a drive; otherwise, <see langword="false"/>.</returns>
    public static bool IsPathRooted(ReadOnlySpan<char> path) => PathSyntax.IsRooted(path);

    /// <summary>
    /// Attempts to concatenate two paths into a span.
    /// </summary>
    /// <param name="path1">The first path to join.</param>
    /// <param name="path2">The second path to join.</param>
    /// <param name="destination">Receives the concatenated path.</param>
    /// <param name="charsWritten">The number of characters written to <paramref name="destination"/>.</param>
    /// <returns><see langword="false"/> if <paramref name="destination"/> is too short; otherwise, <see langword="true"/>.</returns>
    public static bool TryJoin(ReadOnlySpan<char> path1, ReadOnlySpan<char> path2, Span<char> destination, out int charsWritten)
      => PathSyntax.TryJoin(path1, path2, destination, out charsWritten);

    /// <summary>
    /// Attempts to concatenate three paths into a span.
    /// </summary>
    /// <param name="path1">The first path to join.</param>
    /// <param name="path2">The second path to join.</param>
    /// <param name="path3">The third path to join.</param>
    /// <param name="destination">Receives the concatenated path.</param>
    /// <param name="charsWritten">The number of characters written to <paramref name="destination"/>.</param>
    /// <returns><see langword="false"/> if <paramref name="destination"/> is too short; otherwise, <see langword="true"/>.</returns>
    public static bool TryJoin(ReadOnlySpan<char> path1, ReadOnlySpan<char> path2, ReadOnlySpan<char> path3, Span<char> destination, out int charsWritten) {
      if (path1.IsEmpty)
        return PathSyntax.TryJoin(path2, path3, destination, out charsWritten);
      if (path2.IsEmpty)
        return PathSyntax.TryJoin(path1, path3, destination, out charsWritten);
      if (path3.IsEmpty)
        return PathSyntax.TryJoin(path1, path2, destination, out charsWritten);

      // nothing is written unless everything fits
      var needsSeparator = PathSyntax.NeedsSeparator(path2, path3);
      var length = path1.Length + path2.Length + path3.Length + (PathSyntax.NeedsSeparator(path1, path2) ? 1 : 0) + (needsSeparator ? 1 : 0);
      if (destination.Length < length) {
        charsWritten = 0;
        return false;
      }

      PathSyntax.TryJoin(path1, path2, destination, out charsWritten);
      if (needsSeparator)
        destination[charsWritten++] = Path.DirectorySeparatorChar;

      path3.CopyTo(destination[charsWritten..]);
      charsWritten = length;
      return true;
    }

#endif

    /// <summary>
    /// Combines a span of strings into a path.
    /// </summary>
    /// <param name="paths">The parts of the path.</param>
    /// <returns>The combined paths.</returns>
    /// <exception cref="ArgumentNullException">One of the strings is <see langword="null"/>.</exception>
    public static string Combine(params ReadOnlySpan<string> paths) {
      foreach (var path in paths)
        ArgumentNullException.ThrowIfNull(path, nameof(paths));

      return paths.Length switch {
        0 => string.Empty,
        1 => Path.Combine(paths[0], string.Empty),
        2 => Path.Combine(paths[0], paths[1]),
        3 => Path.Combine(paths[0], paths[1], paths[2]),
        4 => Path.Combine(paths[0], paths[1], paths[2], paths[3]),
        _ => Path.Combine(paths.ToArray())
      };
    }

    /// <summary>
    /// Concatenates a span of paths into a single path.
    /// </summary>
    /// <param name="paths">The paths to join.</param>
    /// <returns>The concatenated path.</returns>
    public static string Join(params ReadOnlySpan<string?> paths) => PathSyntax.Join(paths);

  }
}

#endif
