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
// <https://github.com/Hawkynt/C--FrameworkExtensions/blob/main/LICENSE>.

#endregion

// Match time-outs were added in .NET Framework 4.5
// The constructor taking one cannot be added to the framework's class from outside.
#if !SUPPORTS_REGEX_MATCHTIMEOUT

namespace System.Text.RegularExpressions;

public static partial class RegexPolyfills {

  extension(Regex @this) {

    /// <summary>
    /// Gets the time-out interval of the current instance.
    /// </summary>
    /// <value>Always <c>Regex.InfiniteMatchTimeout</c>: this framework has no constructor that takes a time-out.</value>
    public TimeSpan MatchTimeout {
      get {
        ArgumentNullException.ThrowIfNull(@this);
        return TimeLimitedRegex.Infinite;
      }
    }

  }

  extension(Regex) {

    /// <summary>
    /// Specifies that a pattern-matching operation should not time out.
    /// </summary>
    public static TimeSpan InfiniteMatchTimeout => TimeLimitedRegex.Infinite;

    /// <summary>
    /// Indicates whether the specified regular expression finds a match in the specified input string, using the specified matching options and time-out interval.
    /// </summary>
    /// <param name="input">The string to search for a match.</param>
    /// <param name="pattern">The regular expression pattern to match.</param>
    /// <param name="options">A bitwise combination of the enumeration values that provide options for matching.</param>
    /// <param name="matchTimeout">A time-out interval, or <c>Regex.InfiniteMatchTimeout</c> to indicate that the method should not time out.</param>
    /// <returns><see langword="true"/> if the regular expression finds a match; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="input"/> or <paramref name="pattern"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">A regular expression parsing error occurred.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="options"/> is not a valid combination, or <paramref name="matchTimeout"/> is negative, zero, or greater than approximately 24 days.</exception>
    /// <exception cref="RegexMatchTimeoutException">A time-out occurred.</exception>
    public static bool IsMatch(string input, string pattern, RegexOptions options, TimeSpan matchTimeout)
      => TimeLimitedRegex.GetOrCreate(pattern, options, matchTimeout).IsMatch(input);

    /// <summary>
    /// Searches the input string for the first occurrence of the specified regular expression, using the specified matching options and time-out interval.
    /// </summary>
    /// <param name="input">The string to search for a match.</param>
    /// <param name="pattern">The regular expression pattern to match.</param>
    /// <param name="options">A bitwise combination of the enumeration values that provide options for matching.</param>
    /// <param name="matchTimeout">A time-out interval, or <c>Regex.InfiniteMatchTimeout</c> to indicate that the method should not time out.</param>
    /// <returns>An object that contains information about the match; its <see cref="System.Text.RegularExpressions.Match.NextMatch"/> has the same time-out.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="input"/> or <paramref name="pattern"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">A regular expression parsing error occurred.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="options"/> is not a valid combination, or <paramref name="matchTimeout"/> is negative, zero, or greater than approximately 24 days.</exception>
    /// <exception cref="RegexMatchTimeoutException">A time-out occurred.</exception>
    public static Match Match(string input, string pattern, RegexOptions options, TimeSpan matchTimeout)
      => TimeLimitedRegex.GetOrCreate(pattern, options, matchTimeout).Match(input);

    /// <summary>
    /// Searches the specified input string for all occurrences of a specified regular expression, using the specified matching options and time-out interval.
    /// </summary>
    /// <param name="input">The string to search for a match.</param>
    /// <param name="pattern">The regular expression pattern to match.</param>
    /// <param name="options">A bitwise combination of the enumeration values that provide options for matching.</param>
    /// <param name="matchTimeout">A time-out interval, or <c>Regex.InfiniteMatchTimeout</c> to indicate that the method should not time out.</param>
    /// <returns>The matches, searched for while the collection is read; so that is when a time-out occurs, and each match has the whole interval.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="input"/> or <paramref name="pattern"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">A regular expression parsing error occurred.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="options"/> is not a valid combination, or <paramref name="matchTimeout"/> is negative, zero, or greater than approximately 24 days.</exception>
    /// <exception cref="RegexMatchTimeoutException">A time-out occurred.</exception>
    public static MatchCollection Matches(string input, string pattern, RegexOptions options, TimeSpan matchTimeout)
      => TimeLimitedRegex.GetOrCreate(pattern, options, matchTimeout).Matches(input);

    /// <summary>
    /// In a specified input string, replaces all strings that match a specified regular expression with a specified replacement string.
    /// </summary>
    /// <param name="input">The string to search for a match.</param>
    /// <param name="pattern">The regular expression pattern to match.</param>
    /// <param name="replacement">The replacement string.</param>
    /// <param name="options">A bitwise combination of the enumeration values that provide options for matching.</param>
    /// <param name="matchTimeout">A time-out interval, or <c>Regex.InfiniteMatchTimeout</c> to indicate that the method should not time out.</param>
    /// <returns>A new string with the replacements, or the input string if nothing matches.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="input"/>, <paramref name="pattern"/> or <paramref name="replacement"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">A regular expression parsing error occurred.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="options"/> is not a valid combination, or <paramref name="matchTimeout"/> is negative, zero, or greater than approximately 24 days.</exception>
    /// <exception cref="RegexMatchTimeoutException">A time-out occurred.</exception>
    public static string Replace(string input, string pattern, string replacement, RegexOptions options, TimeSpan matchTimeout)
      => TimeLimitedRegex.GetOrCreate(pattern, options, matchTimeout).Replace(input, replacement);

    /// <summary>
    /// In a specified input string, replaces all strings that match a specified regular expression with a string returned by a <see cref="MatchEvaluator"/> delegate.
    /// </summary>
    /// <param name="input">The string to search for a match.</param>
    /// <param name="pattern">The regular expression pattern to match.</param>
    /// <param name="evaluator">A custom method that examines each match and returns either the original matched string or a replacement string.</param>
    /// <param name="options">A bitwise combination of the enumeration values that provide options for matching.</param>
    /// <param name="matchTimeout">A time-out interval, or <c>Regex.InfiniteMatchTimeout</c> to indicate that the method should not time out.</param>
    /// <returns>A new string with the replacements, or the input string if nothing matches.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="input"/>, <paramref name="pattern"/> or <paramref name="evaluator"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">A regular expression parsing error occurred.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="options"/> is not a valid combination, or <paramref name="matchTimeout"/> is negative, zero, or greater than approximately 24 days.</exception>
    /// <exception cref="RegexMatchTimeoutException">A time-out occurred.</exception>
    public static string Replace(string input, string pattern, MatchEvaluator evaluator, RegexOptions options, TimeSpan matchTimeout)
      => TimeLimitedRegex.GetOrCreate(pattern, options, matchTimeout).Replace(input, evaluator);

    /// <summary>
    /// Splits an input string into an array of substrings at the positions defined by a specified regular expression pattern.
    /// </summary>
    /// <param name="input">The string to search for a match.</param>
    /// <param name="pattern">The regular expression pattern to match.</param>
    /// <param name="options">A bitwise combination of the enumeration values that provide options for matching.</param>
    /// <param name="matchTimeout">A time-out interval, or <c>Regex.InfiniteMatchTimeout</c> to indicate that the method should not time out.</param>
    /// <returns>An array of strings.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="input"/> or <paramref name="pattern"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">A regular expression parsing error occurred.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="options"/> is not a valid combination, or <paramref name="matchTimeout"/> is negative, zero, or greater than approximately 24 days.</exception>
    /// <exception cref="RegexMatchTimeoutException">A time-out occurred.</exception>
    public static string[] Split(string input, string pattern, RegexOptions options, TimeSpan matchTimeout)
      => TimeLimitedRegex.GetOrCreate(pattern, options, matchTimeout).Split(input);

  }

}

#endif
