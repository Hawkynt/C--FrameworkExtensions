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

// File.Move with an overwrite flag arrived with .NET Core 3.0.
#if !SUPPORTS_FILE_MOVE_OVERWRITE

namespace System.IO;

public static partial class FilePolyfills {

  extension(File) {

    /// <summary>Moves a file to a new location, optionally replacing a file already there.</summary>
    /// <param name="sourceFileName">The name of the file to move.</param>
    /// <param name="destFileName">The new path and name for the file.</param>
    /// <param name="overwrite"><see langword="true"/> to replace an existing destination file; <see langword="false"/> to fail with an <see cref="IOException"/> instead.</param>
    public static void Move(string sourceFileName, string destFileName, bool overwrite) {
      if (overwrite && File.Exists(destFileName) && File.Exists(sourceFileName))
        File.Delete(destFileName);

      File.Move(sourceFileName, destFileName);
    }

  }
}

#endif
