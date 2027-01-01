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

#if !SUPPORTS_STRING_REPLACE_COMPARISON

using System.Globalization;
using System.Text;
using Guard;

namespace System;

/// <remarks>Follows String.Manipulation.cs of https://github.com/dotnet/runtime (MIT, .NET Foundation and Contributors).</remarks>
public static partial class StringPolyfills {
  /// <param name="this">This <see cref="string" /></param>
  extension(string @this) {

    /// <summary>
    /// Returns a new string in which all occurrences of a specified string in the current instance are replaced with another specified string, using the provided comparison type.
    /// </summary>
    /// <param name="oldValue">The string to be replaced.</param>
    /// <param name="newValue">The string to replace all occurrences of <paramref name="oldValue"/>.</param>
    /// <param name="comparisonType">One of the enumeration values that determines how <paramref name="oldValue"/> is searched within this instance.</param>
    /// <returns>
    /// A string that is equivalent to the current string except that all instances of <paramref name="oldValue"/>
    /// are replaced with <paramref name="newValue"/>. If <paramref name="oldValue"/> is not found in the current instance,
    /// the method returns the current instance unchanged.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="this"/> or <paramref name="oldValue"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="oldValue"/> is the empty string (""), or <paramref name="comparisonType"/> is not a <see cref="StringComparison"/> value.</exception>
    public string Replace(string oldValue, string? newValue, StringComparison comparisonType) {
      Against.ThisIsNull(@this);

      return comparisonType switch {
        StringComparison.CurrentCulture => _ReplaceByCulture(@this, oldValue, newValue, CultureInfo.CurrentCulture, CompareOptions.None),
        StringComparison.CurrentCultureIgnoreCase => _ReplaceByCulture(@this, oldValue, newValue, CultureInfo.CurrentCulture, CompareOptions.IgnoreCase),
        StringComparison.InvariantCulture => _ReplaceByCulture(@this, oldValue, newValue, CultureInfo.InvariantCulture, CompareOptions.None),
        StringComparison.InvariantCultureIgnoreCase => _ReplaceByCulture(@this, oldValue, newValue, CultureInfo.InvariantCulture, CompareOptions.IgnoreCase),
        StringComparison.Ordinal => @this.Replace(oldValue, newValue),
        StringComparison.OrdinalIgnoreCase => _ReplaceOrdinalIgnoreCase(@this, oldValue, newValue),
        _ => throw new ArgumentException("The string comparison type passed in is currently not supported.", nameof(comparisonType))
      };
    }

    /// <summary>
    /// Returns a new string in which all occurrences of a specified string in the current instance are replaced with another specified string, using the provided culture and case sensitivity.
    /// </summary>
    /// <param name="oldValue">The string to be replaced.</param>
    /// <param name="newValue">The string to replace all occurrences of <paramref name="oldValue"/>.</param>
    /// <param name="ignoreCase"><see langword="true"/> to ignore casing when comparing; <see langword="false"/> otherwise.</param>
    /// <param name="culture">The culture to use when comparing, or <see langword="null"/> for the current culture.</param>
    /// <returns>
    /// A string that is equivalent to the current string except that all instances of <paramref name="oldValue"/>
    /// are replaced with <paramref name="newValue"/>. If <paramref name="oldValue"/> is not found in the current instance,
    /// the method returns the current instance unchanged.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="this"/> or <paramref name="oldValue"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="oldValue"/> is the empty string ("").</exception>
    public string Replace(string oldValue, string? newValue, bool ignoreCase, CultureInfo? culture) {
      Against.ThisIsNull(@this);

      return _ReplaceByCulture(@this, oldValue, newValue, culture ?? CultureInfo.CurrentCulture, ignoreCase ? CompareOptions.IgnoreCase : CompareOptions.None);
    }

  }

  private static string _ReplaceOrdinalIgnoreCase(string text, string oldValue, string? newValue) {
    ArgumentException.ThrowIfNullOrEmpty(oldValue);

    StringBuilder? result = null;
    var start = 0;
    for (int index; (index = text.IndexOf(oldValue, start, StringComparison.OrdinalIgnoreCase)) >= 0; start = index + oldValue.Length)
      (result ??= new(text.Length)).Append(text, start, index - start).Append(newValue);

    return result == null ? text : result.Append(text, start, text.Length - start).ToString();
  }

  private static string _ReplaceByCulture(string text, string oldValue, string? newValue, CultureInfo culture, CompareOptions options) {
    ArgumentException.ThrowIfNullOrEmpty(oldValue);

    // a text without weight is found everywhere, but there is nothing to replace
    var compareInfo = culture.CompareInfo;
    if (compareInfo.Compare(oldValue, string.Empty, options) == 0)
      return text;

    StringBuilder? result = null;
    var start = 0;
    while (start < text.Length) {
      var index = compareInfo.IndexOf(text, oldValue, start, options);
      if (index < 0)
        break;

      var length = _GetMatchLength(compareInfo, text, index, oldValue, options);
      if (length <= 0)
        break;

      (result ??= new(text.Length)).Append(text, start, index - start).Append(newValue);
      start = index + length;
    }

    return result == null ? text : result.Append(text, start, text.Length - start).ToString();
  }

  /// <summary>
  /// Finds how many characters of <paramref name="text"/> equal <paramref name="value"/>, which the older frameworks do not tell.
  /// </summary>
  /// <remarks>
  /// Several lengths may be equal, because some characters have no weight. .NET takes the shortest one and adds the
  /// weightless characters that belong to the last text element.
  /// </remarks>
  /// <returns>The length, or 0 when the match has no weight: some cultures find a lone mark everywhere, but it equals nothing there.</returns>
  private static int _GetMatchLength(CompareInfo compareInfo, string text, int index, string value, CompareOptions options) {
    var available = text.Length - index;
    var guess = Math.Min(value.Length, available);

    // nearly always the match is as long as the value, so start there and move away from it in both directions
    var length = string.CompareOrdinal(text, index, value, 0, value.Length) == 0 || IsMatch(guess) ? guess : 0;
    for (var distance = 1; length == 0 && (distance < guess || guess + distance <= available); ++distance)
      if (distance < guess && IsMatch(guess - distance))
        length = guess - distance;
      else if (guess + distance <= available && IsMatch(guess + distance))
        length = guess + distance;

    if (length == 0)
      return 0;

    // a letter or digit at the end always has weight, so nothing shorter is equal
    while (!IsAsciiLetterOrDigit(text[index + length - 1])) {
      var shorter = length - (length > 2 && char.IsSurrogatePair(text, index + length - 2) ? 2 : 1);
      if (shorter <= 0 || !IsMatch(shorter))
        break;

      length = shorter;
    }

    while (length < available && ExtendsTextElement(index + length)) {
      var longer = length + (char.IsSurrogatePair(text, index + length) ? 2 : 1);
      if (!IsMatch(longer))
        break;

      length = longer;
    }

    return length;

    bool IsMatch(int count) => compareInfo.Compare(text, index, count, value, 0, value.Length, options) == 0;

    bool ExtendsTextElement(int position) {
      var character = text[position];
      if (character < '\u0300')
        return false;

      // nothing extends a control character
      var previous = position - (position > 1 && char.IsSurrogatePair(text, position - 2) ? 2 : 1);
      if (!IsJoiner(text[previous]) && CharUnicodeInfo.GetUnicodeCategory(text, previous) is UnicodeCategory.Control or UnicodeCategory.Format or UnicodeCategory.LineSeparator or UnicodeCategory.ParagraphSeparator)
        return false;

      return IsJoiner(character) || CharUnicodeInfo.GetUnicodeCategory(text, position) is UnicodeCategory.NonSpacingMark or UnicodeCategory.EnclosingMark or UnicodeCategory.SpacingCombiningMark;
    }

    static bool IsJoiner(char character) => character is '\u200C' or '\u200D';

    static bool IsAsciiLetterOrDigit(char character) => character is >= 'a' and <= 'z' or >= 'A' and <= 'Z' or >= '0' and <= '9';
  }

}

#endif
