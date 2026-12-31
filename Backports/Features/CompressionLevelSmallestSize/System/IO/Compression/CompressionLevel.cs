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

#if !SUPPORTS_COMPRESSION_LEVEL_SMALLEST_SIZE

namespace System.IO.Compression;

public static partial class CompressionLevelPolyfills {

  extension(CompressionLevel) {

    /// <summary>
    /// The compression operation should create output as small as possible, even if the operation takes a longer time to complete.
    /// </summary>
    /// <value><see cref="CompressionLevel.Optimal"/>, the smallest output a framework before .NET 6 can create.</value>
    /// <remarks>The streams and archives of those frameworks reject the value .NET 6 gave this member. It is no constant here, so it fits no <see langword="case"/> label.</remarks>
    public static CompressionLevel SmallestSize => CompressionLevel.Optimal;

  }

}

#endif
