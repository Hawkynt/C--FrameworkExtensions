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

// Convert.ToBase64String over a span arrived with .NET Core 2.1 and .NET Standard 2.1.
#if !SUPPORTS_CONVERT_TOBASE64STRING_SPAN

namespace System;

public static partial class ConvertToBase64StringSpanPolyfills {

  extension(Convert) {

    /// <summary>Converts the bytes in a span to their base-64 string representation.</summary>
    /// <param name="bytes">The bytes to convert.</param>
    /// <param name="options">Whether to insert a line break every 76 characters.</param>
    /// <returns>The base-64 representation of <paramref name="bytes"/>.</returns>
    public static string ToBase64String(ReadOnlySpan<byte> bytes, Base64FormattingOptions options = Base64FormattingOptions.None)
      => bytes.IsEmpty ? string.Empty : Convert.ToBase64String(bytes.ToArray(), options);

  }
}

#endif
