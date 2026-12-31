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

// RegexMatchTimeoutException was added in .NET Framework 4.5
// Ported from https://github.com/dotnet/runtime, src/libraries/System.Text.RegularExpressions
// Copyright (c) .NET Foundation and Contributors, MIT license
#if !SUPPORTS_REGEX_MATCHTIMEOUT

using System.Runtime.Serialization;

namespace System.Text.RegularExpressions;

/// <summary>
/// The exception that is thrown when the execution time of a regular expression pattern-matching method exceeds its time-out interval.
/// </summary>
/// <example>
/// <code>
/// try {
///   return Regex.IsMatch(text, userPattern, RegexOptions.None, TimeSpan.FromSeconds(1));
/// } catch (RegexMatchTimeoutException e) {
///   Console.WriteLine($"{e.Pattern} took longer than {e.MatchTimeout}");
/// }
/// </code>
/// </example>
[Serializable]
public class RegexMatchTimeoutException : TimeoutException, ISerializable {

  private const string _DEFAULT_MESSAGE = "The Regex engine has timed out while trying to match a pattern to an input string. This can occur for many reasons, including very large inputs or excessive backtracking caused by nested quantifiers, back-references and other factors.";

  /// <summary>
  /// Gets the input text that the regular expression engine was processing when the time-out occurred.
  /// </summary>
  public string Input { get; } = string.Empty;

  /// <summary>
  /// Gets the regular expression pattern that was used in the matching operation when the time-out occurred.
  /// </summary>
  public string Pattern { get; } = string.Empty;

  /// <summary>
  /// Gets the time-out interval for a regular expression match.
  /// </summary>
  public TimeSpan MatchTimeout { get; } = TimeSpan.FromTicks(-1);

  /// <summary>
  /// Initializes a new instance of the <see cref="RegexMatchTimeoutException"/> class with information about the regular expression pattern, the input text, and the time-out interval.
  /// </summary>
  /// <param name="regexInput">The input text processed by the regular expression engine when the time-out occurred.</param>
  /// <param name="regexPattern">The pattern used by the regular expression engine when the time-out occurred.</param>
  /// <param name="matchTimeout">The time-out interval.</param>
  public RegexMatchTimeoutException(string regexInput, string regexPattern, TimeSpan matchTimeout) : base(_DEFAULT_MESSAGE) {
    this.Input = regexInput;
    this.Pattern = regexPattern;
    this.MatchTimeout = matchTimeout;
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="RegexMatchTimeoutException"/> class with a system-supplied message.
  /// </summary>
  public RegexMatchTimeoutException() : base(_DEFAULT_MESSAGE) { }

  /// <summary>
  /// Initializes a new instance of the <see cref="RegexMatchTimeoutException"/> class with the specified message string.
  /// </summary>
  /// <param name="message">A string that describes the exception.</param>
  public RegexMatchTimeoutException(string message) : base(message ?? _DEFAULT_MESSAGE) { }

  /// <summary>
  /// Initializes a new instance of the <see cref="RegexMatchTimeoutException"/> class with a specified error message and a reference to the inner exception that is the cause of this exception.
  /// </summary>
  /// <param name="message">A string that describes the exception.</param>
  /// <param name="inner">The exception that is the cause of the current exception.</param>
  public RegexMatchTimeoutException(string message, Exception inner) : base(message ?? _DEFAULT_MESSAGE, inner) { }

  /// <summary>
  /// Initializes a new instance of the <see cref="RegexMatchTimeoutException"/> class with serialized data.
  /// </summary>
  /// <param name="info">The object that contains the serialized data.</param>
  /// <param name="context">The stream that contains the serialized data.</param>
  protected RegexMatchTimeoutException(SerializationInfo info, StreamingContext context) : base(info, context) {
    this.Input = info.GetString("regexInput")!;
    this.Pattern = info.GetString("regexPattern")!;
    this.MatchTimeout = new(info.GetInt64("timeoutTicks"));
  }

  /// <inheritdoc />
  void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) {
    base.GetObjectData(info, context);
    info.AddValue("regexInput", this.Input);
    info.AddValue("regexPattern", this.Pattern);
    info.AddValue("timeoutTicks", this.MatchTimeout.Ticks);
  }

}

#endif
