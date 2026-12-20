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

// NativeLibrary arrived with .NET Core 3.0; it is in no .NET Standard and no .NET Framework.
#if !SUPPORTS_NATIVE_LIBRARY

using System.IO;
using System.Reflection;

namespace System.Runtime.InteropServices;

/// <summary>
/// Loads native libraries and resolves their exports at run time.
/// </summary>
/// <remarks>
/// On Windows this is <c>LoadLibraryW</c>/<c>GetProcAddress</c>/<c>FreeLibrary</c>; elsewhere (Mono on
/// Linux or macOS) it is <c>dlopen</c>/<c>dlsym</c>/<c>dlclose</c>, taken from <c>libdl</c> or, where
/// that does not exist, from the C library itself.
/// </remarks>
public static class NativeLibrary {

  /// <summary>Loads a native library by name or path.</summary>
  /// <param name="libraryPath">The library's file name or path.</param>
  /// <returns>The library's handle.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="libraryPath"/> is <see langword="null"/>.</exception>
  /// <exception cref="DllNotFoundException">The library could not be loaded.</exception>
  public static IntPtr Load(string libraryPath) {
    if (libraryPath == null)
      throw new ArgumentNullException(nameof(libraryPath));

    var handle = _Open(libraryPath);
    return handle != IntPtr.Zero ? handle : throw new DllNotFoundException($"Unable to load native library '{libraryPath}'.");
  }

  /// <summary>Loads a native library by name or path, reporting failure instead of throwing.</summary>
  /// <param name="libraryPath">The library's file name or path.</param>
  /// <param name="handle">The library's handle, or <see cref="IntPtr.Zero"/>.</param>
  /// <returns><see langword="true"/> when the library was loaded.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="libraryPath"/> is <see langword="null"/>.</exception>
  public static bool TryLoad(string libraryPath, out IntPtr handle) {
    if (libraryPath == null)
      throw new ArgumentNullException(nameof(libraryPath));

    handle = _Open(libraryPath);
    return handle != IntPtr.Zero;
  }

  /// <summary>Loads a native library the way a P/Invoke from <paramref name="assembly"/> would find it.</summary>
  /// <param name="libraryName">The library's file name or path.</param>
  /// <param name="assembly">The assembly whose directory is searched first.</param>
  /// <param name="searchPath">Where to look; <see langword="null"/> searches the assembly's directory and then the system's paths.</param>
  /// <returns>The library's handle.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="libraryName"/> or <paramref name="assembly"/> is <see langword="null"/>.</exception>
  /// <exception cref="DllNotFoundException">The library could not be loaded.</exception>
  public static IntPtr Load(string libraryName, Assembly assembly, DllImportSearchPath? searchPath)
    => TryLoad(libraryName, assembly, searchPath, out var handle)
      ? handle
      : throw new DllNotFoundException($"Unable to load native library '{libraryName}'.");

  /// <summary>Loads a native library the way a P/Invoke from <paramref name="assembly"/> would find it, reporting failure instead of throwing.</summary>
  /// <param name="libraryName">The library's file name or path.</param>
  /// <param name="assembly">The assembly whose directory is searched first.</param>
  /// <param name="searchPath">Where to look; <see langword="null"/> searches the assembly's directory and then the system's paths.</param>
  /// <param name="handle">The library's handle, or <see cref="IntPtr.Zero"/>.</param>
  /// <returns><see langword="true"/> when the library was loaded.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="libraryName"/> or <paramref name="assembly"/> is <see langword="null"/>.</exception>
  public static bool TryLoad(string libraryName, Assembly assembly, DllImportSearchPath? searchPath, out IntPtr handle) {
    if (libraryName == null)
      throw new ArgumentNullException(nameof(libraryName));
    if (assembly == null)
      throw new ArgumentNullException(nameof(assembly));

    handle = IntPtr.Zero;
    if (Path.IsPathRooted(libraryName))
      return (handle = _Open(libraryName)) != IntPtr.Zero;

    var paths = searchPath ?? (DllImportSearchPath.AssemblyDirectory | DllImportSearchPath.LegacyBehavior);
    if ((paths & DllImportSearchPath.AssemblyDirectory) != 0) {
      var location = string.IsNullOrEmpty(assembly.Location) ? null : Path.GetDirectoryName(assembly.Location);
      if (location != null && (handle = _Open(Path.Combine(location, libraryName))) != IntPtr.Zero)
        return true;
    }

    if ((paths & ~DllImportSearchPath.AssemblyDirectory) == 0)
      return false;

    return (handle = _Open(libraryName)) != IntPtr.Zero;
  }

  /// <summary>Gets the address of an exported symbol.</summary>
  /// <param name="handle">A handle from <see cref="Load(string)"/>.</param>
  /// <param name="name">The symbol's name.</param>
  /// <returns>The symbol's address.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="handle"/> is zero or <paramref name="name"/> is <see langword="null"/>.</exception>
  /// <exception cref="EntryPointNotFoundException">The library does not export <paramref name="name"/>.</exception>
  public static IntPtr GetExport(IntPtr handle, string name)
    => TryGetExport(handle, name, out var address)
      ? address
      : throw new EntryPointNotFoundException($"Unable to find an entry point named '{name}' in the native library.");

  /// <summary>Gets the address of an exported symbol, reporting failure instead of throwing.</summary>
  /// <param name="handle">A handle from <see cref="Load(string)"/>.</param>
  /// <param name="name">The symbol's name.</param>
  /// <param name="address">The symbol's address, or <see cref="IntPtr.Zero"/>.</param>
  /// <returns><see langword="true"/> when the symbol was found.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="handle"/> is zero or <paramref name="name"/> is <see langword="null"/>.</exception>
  public static bool TryGetExport(IntPtr handle, string name, out IntPtr address) {
    if (handle == IntPtr.Zero)
      throw new ArgumentNullException(nameof(handle));
    if (name == null)
      throw new ArgumentNullException(nameof(name));

    address = _IsWindows ? _Windows.GetProcAddress(handle, name) : _Unix.Symbol(handle, name);
    return address != IntPtr.Zero;
  }

  /// <summary>Releases a library loaded by <see cref="Load(string)"/>; zero is ignored.</summary>
  /// <param name="handle">The library's handle.</param>
  public static void Free(IntPtr handle) {
    if (handle == IntPtr.Zero)
      return;

    if (_IsWindows)
      _Windows.FreeLibrary(handle);
    else
      _Unix.Close(handle);
  }

  private static bool _IsWindows => Environment.OSVersion.Platform is PlatformID.Win32NT or PlatformID.Win32Windows or PlatformID.Win32S or PlatformID.WinCE;

  private static IntPtr _Open(string path) => _IsWindows ? _Windows.LoadLibraryW(path) : _Unix.Open(path);

  private static class _Windows {
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
    internal static extern IntPtr LoadLibraryW(string lpLibFileName);

    [DllImport("kernel32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true, BestFitMapping = false)]
    internal static extern IntPtr GetProcAddress(IntPtr hModule, string lpProcName);

    [DllImport("kernel32.dll", ExactSpelling = true, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool FreeLibrary(IntPtr hLibModule);
  }

  /// <summary>
  /// dlopen and friends. glibc before 2.34 keeps them in libdl.so.2 only; macOS has them in
  /// libSystem; a musl or newer glibc libc exports them itself. The first library that resolves wins.
  /// </summary>
  private static class _Unix {
    private const int _RTLD_LAZY = 1;

    private static int _source = -1;

    internal static IntPtr Open(string path) {
      for (;;)
        try {
          switch (_Source) {
            case 0: return _LibDl2.dlopen(path, _RTLD_LAZY);
            case 1: return _LibDl.dlopen(path, _RTLD_LAZY);
            case 2: return _LibSystem.dlopen(path, _RTLD_LAZY);
            default: return _LibC.dlopen(path, _RTLD_LAZY);
          }
        } catch (DllNotFoundException) when (_Advance()) {
        } catch (EntryPointNotFoundException) when (_Advance()) {
        }
    }

    internal static IntPtr Symbol(IntPtr handle, string name) {
      switch (_Source) {
        case 0: return _LibDl2.dlsym(handle, name);
        case 1: return _LibDl.dlsym(handle, name);
        case 2: return _LibSystem.dlsym(handle, name);
        default: return _LibC.dlsym(handle, name);
      }
    }

    internal static void Close(IntPtr handle) {
      switch (_Source) {
        case 0: _LibDl2.dlclose(handle); break;
        case 1: _LibDl.dlclose(handle); break;
        case 2: _LibSystem.dlclose(handle); break;
        default: _LibC.dlclose(handle); break;
      }
    }

    private static int _Source => _source < 0 ? (_source = 0) : _source;

    // Moves on to the next candidate library; false once all have failed, so the exception surfaces.
    private static bool _Advance() {
      if (_source >= 3)
        return false;

      ++_source;
      return true;
    }

    private static class _LibDl2 {
      [DllImport("libdl.so.2", CharSet = CharSet.Ansi, BestFitMapping = false)] internal static extern IntPtr dlopen(string fileName, int flags);
      [DllImport("libdl.so.2", CharSet = CharSet.Ansi, BestFitMapping = false)] internal static extern IntPtr dlsym(IntPtr handle, string symbol);
      [DllImport("libdl.so.2")] internal static extern int dlclose(IntPtr handle);
    }

    private static class _LibDl {
      [DllImport("libdl", CharSet = CharSet.Ansi, BestFitMapping = false)] internal static extern IntPtr dlopen(string fileName, int flags);
      [DllImport("libdl", CharSet = CharSet.Ansi, BestFitMapping = false)] internal static extern IntPtr dlsym(IntPtr handle, string symbol);
      [DllImport("libdl")] internal static extern int dlclose(IntPtr handle);
    }

    private static class _LibSystem {
      [DllImport("/usr/lib/libSystem.dylib", CharSet = CharSet.Ansi, BestFitMapping = false)] internal static extern IntPtr dlopen(string fileName, int flags);
      [DllImport("/usr/lib/libSystem.dylib", CharSet = CharSet.Ansi, BestFitMapping = false)] internal static extern IntPtr dlsym(IntPtr handle, string symbol);
      [DllImport("/usr/lib/libSystem.dylib")] internal static extern int dlclose(IntPtr handle);
    }

    private static class _LibC {
      [DllImport("libc", CharSet = CharSet.Ansi, BestFitMapping = false)] internal static extern IntPtr dlopen(string fileName, int flags);
      [DllImport("libc", CharSet = CharSet.Ansi, BestFitMapping = false)] internal static extern IntPtr dlsym(IntPtr handle, string symbol);
      [DllImport("libc")] internal static extern int dlclose(IntPtr handle);
    }
  }
}

#endif
