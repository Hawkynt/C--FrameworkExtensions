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
// Ported from https://github.com/dotnet/runtime (release/10.0), System.IO.PathInternal

#if !SUPPORTS_PATH_EXISTS

namespace System.IO;

/// <summary>
/// What the platform takes for a separator, a root and a fully qualified path. The parts of .NET for Windows and
/// for Unix are both here, because one assembly serves both.
/// </summary>
internal static class PathSyntax {

  private const int _DEVICE_PREFIX_LENGTH = 4; // \\?\, \\.\, \??\
  private const int _UNC_PREFIX_LENGTH = 2; // \\
  private const int _DEVICE_UNC_PREFIX_LENGTH = 8; // \\?\UNC\, \\.\UNC\

  private static readonly bool _isWindows = Path.DirectorySeparatorChar == '\\';
  private static readonly bool _ignoresCase = _isWindows || OperatingSystem.IsMacOS() || OperatingSystem.IsIOS() || OperatingSystem.IsTvOS();
  private static readonly string _separator = Path.DirectorySeparatorChar.ToString();

  public static bool IsSeparator(char c) => c == Path.DirectorySeparatorChar || c == Path.AltDirectorySeparatorChar;

  /// <summary>
  /// Joins the paths that are neither <see langword="null"/> nor empty, with a separator where neither side has one.
  /// </summary>
  public static string Join(params string?[] paths) {
    if (paths.Length == 0)
      return string.Empty;

    var parts = new string?[paths.Length * 2 - 1];
    string? previous = null;
    for (var i = 0; i < paths.Length; ++i) {
      var path = paths[i];
      if (string.IsNullOrEmpty(path))
        continue;

      if (previous != null && !IsSeparator(previous[previous.Length - 1]) && !IsSeparator(path![0]))
        parts[i * 2 - 1] = _separator;

      parts[i * 2] = previous = path;
    }

    return string.Concat(parts);
  }

  /// <summary>
  /// Windows ignores a path of nothing but spaces.
  /// </summary>
  public static bool IsEffectivelyEmpty(string path) {
    if (!_isWindows)
      return path.Length == 0;

    foreach (var c in path)
      if (c != ' ')
        return false;

    return true;
  }

  public static bool IsFullyQualified(ReadOnlySpan<char> path) {
    if (!_isWindows)
      return path.Length > 0 && IsSeparator(path[0]);

    if (path.Length < 2)
      return false;

    // "\a" is relative to the current drive; "\\" and "\?" are not
    if (IsSeparator(path[0]))
      return path[1] == '?' || IsSeparator(path[1]);

    return path.Length >= 3 && path[1] == ':' && IsSeparator(path[2]) && _IsDriveLetter(path[0]);
  }

  /// <summary>
  /// Gets the length of the root: "/" on Unix; "C:", "C:\", "\", "\\server\share", "\\?\C:\" and the like on Windows.
  /// </summary>
  public static int GetRootLength(ReadOnlySpan<char> path) {
    var length = path.Length;
    if (length == 0)
      return 0;

    if (!_isWindows)
      return IsSeparator(path[0]) ? 1 : 0;

    var isDevice = _IsDevice(path);
    var isDeviceUnc = isDevice && length >= _DEVICE_UNC_PREFIX_LENGTH && path[4] == 'U' && path[5] == 'N' && path[6] == 'C' && IsSeparator(path[7]);
    int result;
    if (isDevice && !isDeviceUnc) {
      result = _DEVICE_PREFIX_LENGTH;
      while (result < length && !IsSeparator(path[result]))
        ++result;

      // the separator belongs to the root when there is a name before it
      return result < length && result > _DEVICE_PREFIX_LENGTH ? result + 1 : result;
    }

    if (IsSeparator(path[0])) {
      if (!isDeviceUnc && (length == 1 || !IsSeparator(path[1])))
        return 1;

      // past server and share
      result = isDeviceUnc ? _DEVICE_UNC_PREFIX_LENGTH : _UNC_PREFIX_LENGTH;
      for (var separators = 0; result < length; ++result)
        if (IsSeparator(path[result]) && ++separators == 2)
          break;

      return result;
    }

    if (length < 2 || path[1] != ':' || !_IsDriveLetter(path[0]))
      return 0;

    return length > 2 && IsSeparator(path[2]) ? 3 : 2;
  }

  public static bool AreRootsEqual(string first, string second) {
    var length = GetRootLength(first.AsSpan());
    return length == GetRootLength(second.AsSpan())
      && string.Compare(first, 0, second, 0, length, _ignoresCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal) == 0
      ;
  }

  /// <summary>
  /// Gets the length of the beginning two paths have in common, in whole segments.
  /// </summary>
  public static int GetCommonLength(string first, string second) {
    var minimum = Math.Min(first.Length, second.Length);
    var result = 0;
    while (result < minimum && (first[result] == second[result] || (_ignoresCase && char.ToUpperInvariant(first[result]) == char.ToUpperInvariant(second[result]))))
      ++result;

    if (result == 0)
      return 0;

    if (result == first.Length && (result == second.Length || IsSeparator(second[result])))
      return result;

    if (result == second.Length && IsSeparator(first[result]))
      return result;

    // the difference may be in the middle of a name: "C:\Foodie" and "C:\Foobar"
    while (result > 0 && !IsSeparator(first[result - 1]))
      --result;

    return result;
  }

  private static bool _IsDriveLetter(char c) => c is (>= 'a' and <= 'z') or (>= 'A' and <= 'Z');

  /// <summary>
  /// "\\?\" and "\\.\" with either separator, "\??\" with backslashes only.
  /// </summary>
  private static bool _IsDevice(ReadOnlySpan<char> path) {
    if (path.Length < _DEVICE_PREFIX_LENGTH)
      return false;

    if (path[0] == '\\' && path[1] == '?' && path[2] == '?' && path[3] == '\\')
      return true;

    return IsSeparator(path[0]) && IsSeparator(path[1]) && path[2] is '.' or '?' && IsSeparator(path[3]);
  }

}

#endif
