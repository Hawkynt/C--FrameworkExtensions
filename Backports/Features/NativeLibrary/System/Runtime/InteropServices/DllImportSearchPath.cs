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

// DllImportSearchPath arrived with .NET Framework 4.5.
#if !SUPPORTS_DLLIMPORT_SEARCH_PATH

namespace System.Runtime.InteropServices;

/// <summary>Specifies the paths that are used to search for native libraries.</summary>
[Flags]
public enum DllImportSearchPath {
  /// <summary>Search the application directory, then the platform's default paths.</summary>
  LegacyBehavior = 0,

  /// <summary>Include the directory that contains the assembly that requested the library.</summary>
  AssemblyDirectory = 2,

  /// <summary>Search dependencies of a library in the library's own directory.</summary>
  UseDllDirectoryForDependencies = 0x100,

  /// <summary>Include the application directory.</summary>
  ApplicationDirectory = 0x200,

  /// <summary>Include directories added explicitly to the process-wide search path.</summary>
  UserDirectories = 0x400,

  /// <summary>Include the system directory.</summary>
  System32 = 0x800,

  /// <summary>Include the application directory, the system directory and user directories.</summary>
  SafeDirectories = 0x1000,
}

#endif
