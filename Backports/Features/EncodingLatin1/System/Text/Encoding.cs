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

// Encoding.Latin1 was added in .NET 5.0
#if !SUPPORTS_ENCODING_LATIN1

namespace System.Text;

public static partial class EncodingPolyfills {

  extension(Encoding) {

    /// <summary>
    /// Gets an encoding for the Latin1 character set (ISO-8859-1).
    /// </summary>
    /// <remarks>Code page 28591, which every .NET Framework and .NET Core runtime carries without an encoding provider.</remarks>
    public static Encoding Latin1 => _latin1 ??= Encoding.GetEncoding(28591);

  }

  private static Encoding? _latin1;

}

#endif
