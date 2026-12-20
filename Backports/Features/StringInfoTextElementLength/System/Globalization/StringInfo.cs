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

// StringInfo.GetNextTextElementLength arrived with .NET 6.
#if !SUPPORTS_STRINGINFO_GETNEXTTEXTELEMENTLENGTH

namespace System.Globalization;

public static partial class StringInfoPolyfills {

  extension(StringInfo) {

    /// <summary>Gets the length of the first text element (extended grapheme cluster) in <paramref name="str"/>.</summary>
    /// <param name="str">The string to inspect.</param>
    /// <returns>The length, in chars, of the first text element; 0 for an empty string.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="str"/> is <see langword="null"/>.</exception>
    /// <remarks>Uses the running framework's own text-element segmentation, which predates the extended grapheme cluster rules on older frameworks.</remarks>
    public static int GetNextTextElementLength(string str) {
      if (str == null)
        throw new ArgumentNullException(nameof(str));

      return str.Length == 0 ? 0 : StringInfo.GetNextTextElement(str, 0).Length;
    }

    /// <summary>Gets the length of the text element (extended grapheme cluster) starting at <paramref name="index"/> in <paramref name="str"/>.</summary>
    /// <param name="str">The string to inspect.</param>
    /// <param name="index">The position at which to begin.</param>
    /// <returns>The length, in chars, of the text element; 0 when <paramref name="index"/> is the end of the string.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="str"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is outside the string.</exception>
    public static int GetNextTextElementLength(string str, int index) {
      if (str == null)
        throw new ArgumentNullException(nameof(str));
      if ((uint)index > (uint)str.Length)
        throw new ArgumentOutOfRangeException(nameof(index));

      return index == str.Length ? 0 : StringInfo.GetNextTextElement(str, index).Length;
    }

    /// <summary>Gets the length of the first text element (extended grapheme cluster) in <paramref name="str"/>.</summary>
    /// <param name="str">The characters to inspect.</param>
    /// <returns>The length, in chars, of the first text element; 0 for an empty span.</returns>
    public static int GetNextTextElementLength(ReadOnlySpan<char> str)
      => str.Length == 0 ? 0 : StringInfo.GetNextTextElement(str.ToString(), 0).Length;

  }
}

#endif
