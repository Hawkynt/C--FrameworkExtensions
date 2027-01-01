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
// Ported from https://github.com/dotnet/runtime (release/10.0), System.IO.PathInternal and Path

#if !SUPPORTS_PATH_PARAMS_SPAN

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
  public static string Join(params ReadOnlySpan<string?> paths) {
    if (paths.IsEmpty)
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
  public static bool IsEffectivelyEmpty(ReadOnlySpan<char> path) {
    if (!_isWindows)
      return path.IsEmpty;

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
  /// Unlike a fully qualified path, a rooted one may depend on the current drive ("\a") or its directory ("C:a").
  /// </summary>
  public static bool IsRooted(ReadOnlySpan<char> path)
    => path.Length > 0 && (IsSeparator(path[0]) || (_isWindows && path.Length > 1 && path[1] == ':' && _IsDriveLetter(path[0])));

  /// <summary>
  /// Determines whether two paths, neither of them empty, have no separator where they meet.
  /// </summary>
  public static bool NeedsSeparator(ReadOnlySpan<char> first, ReadOnlySpan<char> second) => !IsSeparator(first[^1]) && !IsSeparator(second[0]);

  public static bool TryJoin(ReadOnlySpan<char> first, ReadOnlySpan<char> second, Span<char> destination, out int charsWritten) {
    var needsSeparator = !first.IsEmpty && !second.IsEmpty && NeedsSeparator(first, second);
    var length = first.Length + second.Length + (needsSeparator ? 1 : 0);
    if (destination.Length < length) {
      charsWritten = 0;
      return false;
    }

    first.CopyTo(destination);
    if (needsSeparator)
      destination[first.Length] = Path.DirectorySeparatorChar;

    second.CopyTo(destination[(length - second.Length)..]);
    charsWritten = length;
    return true;
  }

  /// <summary>
  /// Gets where the file name begins: after the last separator, but never within the root, so "C:a" gives "a".
  /// </summary>
  public static int GetFileNameStart(ReadOnlySpan<char> path) {
    var rootLength = IsEffectivelyEmpty(path) ? 0 : GetRootLength(path);
    var result = path.Length;
    while (result > rootLength && !IsSeparator(path[result - 1]))
      --result;

    return result;
  }

  /// <summary>
  /// Gets where the extension begins, at its period, or -1 if there is none.
  /// </summary>
  public static int GetExtensionStart(ReadOnlySpan<char> path) {
    for (var i = path.Length - 1; i >= 0; --i) {
      var c = path[i];
      if (c == '.')
        return i == path.Length - 1 ? -1 : i;
      if (IsSeparator(c))
        break;
    }

    return -1;
  }

  /// <summary>
  /// Makes a path absolute. The base path must be fully qualified.
  /// </summary>
  public static string GetFullPath(string path, string basePath) {
    if (IsFullyQualified(path.AsSpan()))
      return _Normalize(path);

    if (!_isWindows)
      return _Normalize(Join(basePath, path));

    if (IsEffectivelyEmpty(path.AsSpan()))
      return basePath;

    string combined;
    if (IsSeparator(path[0]))
      combined = Join(basePath[..GetRootLength(basePath.AsSpan())], path[1..]);
    else if (!IsRooted(path.AsSpan()))
      combined = Join(basePath, path);
    else if (_IsOnDrive(basePath.AsSpan(), path[0]))
      combined = Join(basePath, path[2..]);
    else {
      // "D:a" has nothing to do with "C:\b" but its kind: "\\?\C:\b" makes "\\?\D:\a" of it
      combined = path.Insert(2, _separator);
      if (_IsDevice(basePath.AsSpan()))
        combined = basePath[.._DEVICE_PREFIX_LENGTH] + combined;
    }

    // Windows does not remove the relative segments of a device path
    return _IsDevice(combined.AsSpan())
      ? _RemoveRelativeSegments(combined, GetRootLength(combined.AsSpan()))
      : _Normalize(combined);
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
    var isDeviceUnc = isDevice && _IsDeviceUnc(path);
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

  /// <summary>
  /// Windows takes "\\?\" and "\??\" as they are, and .NET Framework before 4.6.2 refuses them.
  /// </summary>
  private static string _Normalize(string path)
    => _isWindows && path.Length >= _DEVICE_PREFIX_LENGTH && path[0] == '\\' && path[1] is '\\' or '?' && path[2] == '?' && path[3] == '\\'
      ? path
      : Path.GetFullPath(path);

  /// <summary>
  /// Determines whether a fully qualified path begins with the given drive, with or without a prefix.
  /// </summary>
  private static bool _IsOnDrive(ReadOnlySpan<char> path, char drive) {
    var start = !_IsDevice(path)
      ? path[0] == '\\' && path[1] == '\\' ? _UNC_PREFIX_LENGTH : 0
      : _IsDeviceUnc(path) ? _DEVICE_UNC_PREFIX_LENGTH : _DEVICE_PREFIX_LENGTH
      ;

    var root = path[start..GetRootLength(path)];
    return root.Length is 2 or 3
      && root[1] == ':'
      && char.ToUpperInvariant(root[0]) == char.ToUpperInvariant(drive)
      && (root.Length == 2 || IsSeparator(root[2]))
      ;
  }

  /// <summary>
  /// Resolves "." and ".." behind the root and merges separators, without asking the system.
  /// </summary>
  private static string _RemoveRelativeSegments(string path, int rootLength) {
    // a separator at the end of the root is looked at again, because it may begin a relative segment
    var skip = IsSeparator(path[rootLength - 1]) ? rootLength - 1 : rootLength;
    System.Text.StringBuilder result = new(path, 0, skip, path.Length);
    for (var i = skip; i < path.Length; ++i) {
      var c = path[i];
      if (!IsSeparator(c)) {
        result.Append(c);
        continue;
      }

      var next = i + 1;
      if (next < path.Length) {
        if (IsSeparator(path[next]))
          continue;

        if (path[next] == '.') {
          if (next + 1 == path.Length || IsSeparator(path[next + 1])) {
            ++i;
            continue;
          }

          if (path[next + 1] == '.' && (next + 2 == path.Length || IsSeparator(path[next + 2]))) {
            var last = result.Length - 1;
            while (last >= skip && !IsSeparator(result[last]))
              --last;

            // the separator of the root stays when nothing follows
            result.Length = last < skip ? skip : last == skip && next + 2 >= path.Length ? last + 1 : last;
            i += 2;
            continue;
          }
        }
      }

      result.Append(Path.DirectorySeparatorChar);
    }

    if (result.Length < rootLength)
      result.Append(path[rootLength - 1]);

    return result.ToString();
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

  /// <summary>
  /// Determines whether a device path names a share: "\\?\UNC\server\share".
  /// </summary>
  private static bool _IsDeviceUnc(ReadOnlySpan<char> path)
    => path.Length >= _DEVICE_UNC_PREFIX_LENGTH && path[4] == 'U' && path[5] == 'N' && path[6] == 'C' && IsSeparator(path[7]);

}

#endif
