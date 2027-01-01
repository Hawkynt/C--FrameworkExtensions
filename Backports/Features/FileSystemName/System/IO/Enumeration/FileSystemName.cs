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

// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// Ported from https://github.com/dotnet/runtime (release/10.0), System.IO.Enumeration.FileSystemName

#if !SUPPORTS_ENUMERATION_OPTIONS

using System.Text;

namespace System.IO.Enumeration;

/// <summary>
/// Provides methods for matching file system names.
/// </summary>
public static class FileSystemName {

  /// <summary>
  /// Translates the given Win32 expression: changes '*' and '?' to '&lt;', '&gt;' and '"' to match Win32 behavior.
  /// </summary>
  /// <param name="expression">The expression to translate.</param>
  /// <returns>The translated expression.</returns>
  public static string TranslateWin32Expression(string? expression) {
    if (string.IsNullOrEmpty(expression) || expression is "*" or "*.*")
      return "*";

    if (expression!.IndexOf('.') < 0 && expression.IndexOf('?') < 0)
      return expression;

    StringBuilder result = new(expression.Length);
    var last = expression.Length - 1;
    for (var i = 0; i <= last; ++i)
      switch (expression[i]) {
        case '.' when i >= 1 && i == last && expression[i - 1] == '*':
          result[result.Length - 1] = '<'; // DOS_STAR (ends in *.)
          break;
        case '.' when i < last && expression[i + 1] is '?' or '*':
          result.Append('"'); // DOS_DOT
          break;
        case '?':
          result.Append('>'); // DOS_QM
          break;
        default:
          result.Append(expression[i]);
          break;
      }

    return result.ToString();
  }

  /// <summary>
  /// Verifies whether the given Win32 expression matches the given name. Supports the wildcards '*', '?', '&lt;',
  /// '&gt;' and '"'; the backslash escapes.
  /// </summary>
  /// <param name="expression">The expression to match with; see <see cref="TranslateWin32Expression"/>.</param>
  /// <param name="name">The name to check against the expression.</param>
  /// <param name="ignoreCase"><see langword="true"/> to ignore case (default).</param>
  /// <returns><see langword="true"/> if the expression matches the name; otherwise, <see langword="false"/>.</returns>
  public static bool MatchesWin32Expression(ReadOnlySpan<char> expression, ReadOnlySpan<char> name, bool ignoreCase = true)
    => _MatchPattern(expression, name, ignoreCase, true)
    ;

  /// <summary>
  /// Verifies whether the given expression matches the given name. Supports the wildcards '*' and '?'; the
  /// backslash escapes.
  /// </summary>
  /// <param name="expression">The expression to match with.</param>
  /// <param name="name">The name to check against the expression.</param>
  /// <param name="ignoreCase"><see langword="true"/> to ignore case (default).</param>
  /// <returns><see langword="true"/> if the expression matches the name; otherwise, <see langword="false"/>.</returns>
  public static bool MatchesSimpleExpression(ReadOnlySpan<char> expression, ReadOnlySpan<char> name, bool ignoreCase = true)
    => _MatchPattern(expression, name, ignoreCase, false)
    ;

  /// <summary>
  /// Escapes the given expression so that only '*' and '?' are treated as wildcards.
  /// </summary>
  internal static string EscapeExpression(string expression) {
    StringBuilder? result = null;
    for (var i = 0; i < expression.Length; ++i) {
      var c = expression[i];
      if (c is '\\' or '"' or '<' or '>')
        (result ??= new(expression, 0, i, expression.Length + 8)).Append('\\');

      result?.Append(c);
    }

    return result?.ToString() ?? expression;
  }

  private static bool _HasWildcards(ReadOnlySpan<char> expression, bool useExtendedWildcards) {
    foreach (var c in expression)
      if (c is '*' or '?' || (useExtendedWildcards && c is '"' or '<' or '>'))
        return true;

    return false;
  }

  // Matching routine description
  // ============================
  // (copied from native impl)
  //
  // This routine compares a Dbcs name and an expression and tells the caller
  // if the name is in the language defined by the expression.  The input name
  // cannot contain wildcards, while the expression may contain wildcards.
  //
  // Expression wild cards are evaluated as shown in the nondeterministic
  // finite automata below.  Note that ~* and ~? are DOS_STAR and DOS_QM.
  //
  //        ~* is DOS_STAR, ~? is DOS_QM, and ~. is DOS_DOT
  //
  //                                  S
  //                               <-----<
  //                            X  |     |  e       Y
  //        X * Y ==       (0)----->-(1)->-----(2)-----(3)
  //
  //                                 S-.
  //                               <-----<
  //                            X  |     |  e       Y
  //        X ~* Y ==      (0)----->-(1)->-----(2)-----(3)
  //
  //                           X     S     S     Y
  //        X ?? Y ==      (0)---(1)---(2)---(3)---(4)
  //
  //                           X     .        .      Y
  //        X ~.~. Y ==    (0)---(1)----(2)------(3)---(4)
  //                              |      |________|
  //                              |           ^   |
  //                              |_______________|
  //                                 ^EOF or .^
  //
  //                           X     S-.     S-.     Y
  //        X ~?~? Y ==    (0)---(1)-----(2)-----(3)---(4)
  //                              |      |________|
  //                              |           ^   |
  //                              |_______________|
  //                                 ^EOF or .^
  //
  //    where S is any single character
  //          S-. is any single character except the final .
  //          e is a null character transition
  //          EOF is the end of the name string
  //
  //   In words:
  //
  //       * matches 0 or more characters.
  //       ? matches exactly 1 character.
  //       DOS_STAR matches 0 or more characters until encountering and matching
  //           the final . in the name.
  //       DOS_QM matches any single character, or upon encountering a period or
  //           end of name string, advances the expression to the end of the
  //           set of contiguous DOS_QMs.
  //       DOS_DOT matches either a . or zero characters beyond name string.

  private static bool _MatchPattern(ReadOnlySpan<char> expression, ReadOnlySpan<char> name, bool ignoreCase, bool useExtendedWildcards) {
    // The idea behind the algorithm is pretty simple. We keep track of all possible locations
    // in the regular expression that are matching the name. When the name has been exhausted,
    // if one of the locations in the expression is also just exhausted, the name is in the
    // language defined by the regular expression.

    if (expression.Length == 0 || name.Length == 0)
      return false;

    if (expression[0] == '*') {
      // Just * matches everything
      if (expression.Length == 1)
        return true;

      // Handle the special case of a single starting *, which essentially means "ends with"
      var expressionEnd = expression.Slice(1);
      if (!_HasWildcards(expressionEnd, useExtendedWildcards))
        return name.Length >= expressionEnd.Length
          && name.Slice(name.Length - expressionEnd.Length).StartsWith(expressionEnd, ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal)
          ;
    }

    var nameOffset = 0;
    int expressionOffset;

    int priorMatch;
    int currentMatch;
    int priorMatchCount;
    var matchCount = 1;

    var nameChar = '\0';
    char expressionChar;

    scoped Span<int> temp = default;
    Span<int> currentMatches = stackalloc int[16];
    Span<int> priorMatches = stackalloc int[16];
    priorMatches[0] = 0;

    var maxState = expression.Length * 2;
    int currentState;
    var nameFinished = false;

    //  Walk through the name string, picking off characters.  We go one
    //  character beyond the end because some wild cards are able to match
    //  zero characters beyond the end of the string.
    //
    //  With each new name character we determine a new set of states that
    //  match the name so far.  We use two arrays that we swap back and forth
    //  for this purpose.  One array lists the possible expression states for
    //  all name characters up to but not including the current one, and other
    //  array is used to build up the list of states considering the current
    //  name character as well.  The arrays are then switched and the process
    //  repeated.
    //
    //  There is not a one-to-one correspondence between state number and
    //  offset into the expression. State numbering is not continuous.
    //  This allows a simple conversion between state number and expression
    //  offset.  Each character in the expression can represent one or two
    //  states.  * and DOS_STAR generate two states: expressionOffset * 2 and
    //  expressionOffset * 2 + 1.  All other expression characters can produce
    //  only a single state.  Thus expressionOffset = currentState / 2.

    while (!nameFinished) {
      if (nameOffset < name.Length) {
        // Not at the end of the name. Grab the current character and move the offset forward.
        nameChar = name[nameOffset++];
      } else {
        // At the end of the name. If the expression is exhausted, exit.
        if (priorMatches[matchCount - 1] == maxState)
          break;

        nameFinished = true;
      }

      // Now, for each of the previous stored expression matches, see what
      // we can do with this name character.
      priorMatch = 0;
      currentMatch = 0;
      priorMatchCount = 0;

      while (priorMatch < matchCount) {
        // We have to carry on our expression analysis as far as possible for each
        // character of name, so we loop here until the expression stops matching.

        expressionOffset = (priorMatches[priorMatch++] + 1) / 2;

        while (expressionOffset < expression.Length) {
          currentState = expressionOffset * 2;
          expressionChar = expression[expressionOffset];

          // We may be about to exhaust the local space for matches,
          // so we have to reallocate if this is the case.
          if (currentMatch >= currentMatches.Length - 2) {
            var newSize = currentMatches.Length * 2;
            temp = new int[newSize];
            currentMatches.CopyTo(temp);
            currentMatches = temp;

            temp = new int[newSize];
            priorMatches.CopyTo(temp);
            priorMatches = temp;
          }

          if (expressionChar == '*') {
            // '*' matches any character zero or more times.
            goto MatchZeroOrMore;
          } else if (useExtendedWildcards && expressionChar == '<') {
            // '<' (DOS_STAR) matches any character except '.' zero or more times.

            // If we are at a period, determine if we are allowed to
            // consume it, i.e. make sure it is not the last one.

            var notLastPeriod = false;
            if (!nameFinished && nameChar == '.') {
              for (var offset = nameOffset; offset < name.Length; ++offset) {
                if (name[offset] == '.') {
                  notLastPeriod = true;
                  break;
                }
              }
            }

            if (nameFinished || nameChar != '.' || notLastPeriod) {
              goto MatchZeroOrMore;
            } else {
              // We are at a period.  We can only match zero
              // characters (i.e. the epsilon transition).
              goto MatchZero;
            }
          } else {
            // The remaining expression characters all match by consuming a character,
            // so we need to force the expression and state forward.
            currentState += 2;

            if (useExtendedWildcards && expressionChar == '>') {
              // '>' (DOS_QM) is the most complicated. If the name is finished,
              // we can match zero characters. If this name is a '.', we
              // don't match, but look at the next expression.  Otherwise
              // we match a single character.
              if (nameFinished || nameChar == '.')
                goto NextExpressionCharacter;

              currentMatches[currentMatch++] = currentState;
              goto ExpressionFinished;
            } else if (useExtendedWildcards && expressionChar == '"') {
              // A '"' (DOS_DOT) can match either a period, or zero characters
              // beyond the end of name.
              if (nameFinished) {
                goto NextExpressionCharacter;
              } else if (nameChar == '.') {
                currentMatches[currentMatch++] = currentState;
              }
              goto ExpressionFinished;
            } else {
              if (expressionChar == '\\') {
                // Escape character, try to move the expression forward again and match literally.
                if (++expressionOffset == expression.Length) {
                  currentMatches[currentMatch++] = maxState;
                  goto ExpressionFinished;
                }

                currentState = expressionOffset * 2 + 2;
                expressionChar = expression[expressionOffset];
              }

              // From this point on a name character is required to even
              // continue, let alone make a match.
              if (nameFinished)
                goto ExpressionFinished;

              if (expressionChar == '?') {
                // If this expression was a '?' we can match it once.
                currentMatches[currentMatch++] = currentState;
              } else if (ignoreCase
                ? char.ToUpperInvariant(expressionChar) == char.ToUpperInvariant(nameChar)
                : expressionChar == nameChar) {
                // Matched a non-wildcard character
                currentMatches[currentMatch++] = currentState;
              }

              goto ExpressionFinished;
            }
          }

          MatchZeroOrMore:
            currentMatches[currentMatch++] = currentState;
          MatchZero:
            currentMatches[currentMatch++] = currentState + 1;
          NextExpressionCharacter:
            if (++expressionOffset == expression.Length)
              currentMatches[currentMatch++] = maxState;
        } // while (expressionOffset < expression.Length)

        ExpressionFinished:

        // Prevent duplication in the destination array.
        //
        // Each of the arrays is monotonically increasing and non-duplicating, thus we skip
        // over any source element in the source array if we just added the same element to
        // the destination array. This guarantees non-duplication in the destination array.

        if ((priorMatch < matchCount) && (priorMatchCount < currentMatch)) {
          while (priorMatchCount < currentMatch) {
            var previousLength = priorMatches.Length;
            while ((priorMatch < previousLength) && (priorMatches[priorMatch] < currentMatches[priorMatchCount])) {
              ++priorMatch;
            }
            ++priorMatchCount;
          }
        }
      } // while (sourceCount < matchesCount)

      // If we found no matches in the just finished iteration it's time to bail.
      if (currentMatch == 0)
        return false;

      // Swap the meaning the two arrays
      temp = priorMatches;
      priorMatches = currentMatches;
      currentMatches = temp;

      matchCount = currentMatch;
    } // while (!nameFinished)

    currentState = priorMatches[matchCount - 1];

    return currentState == maxState;
  }

}

#endif
