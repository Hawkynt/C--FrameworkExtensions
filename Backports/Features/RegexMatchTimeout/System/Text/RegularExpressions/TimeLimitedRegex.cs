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

#if !SUPPORTS_REGEX_MATCHTIMEOUT

using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Runtime.Serialization;

namespace System.Text.RegularExpressions;

/// <summary>
/// A regular expression whose every single match has to be found within a time-out.
/// </summary>
/// <remarks>
/// The engine of these frameworks never looks at a clock, but it lets a derived class bring its own
/// <see cref="RegexRunner"/> - that is how assemblies written by <see cref="Regex.CompileToAssembly(RegexCompilationInfo[], AssemblyName)"/>
/// work. The runner here has the framework's engine find the match on a <see cref="RegexWorker"/>, which can be
/// stopped, and copies the result. Everything above it - lazy <see cref="MatchCollection"/>s,
/// <see cref="Match.NextMatch"/>, replacing, splitting - is the framework's own code and thereby keeps the time-out.
/// </remarks>
[Serializable]
internal sealed class TimeLimitedRegex : Regex, ISerializable {

  /// <summary>
  /// The runner of a <see cref="TimeLimitedRegex"/>. The framework uses an instance for one search at a time.
  /// </summary>
  private sealed class Runner(TimeLimitedRegex owner) : RegexRunner {

    private const int _LARGEST_BATCH = 256;
    private static readonly Match _NO_MATCH = System.Text.RegularExpressions.Match.Empty;

    // Consecutive matches the worker found in one go, as a thread switch per match would dominate the run time.
    private RegexWorker.Result _batch;
    private int _batchPosition;
    private int _batchSize;

    // Where the search has to go on for the rest of the batch to be the answer.
    private string? _text;
    private int _beginning;
    private int _end;
    private int _nextStart;
    private bool _nextIsBumped;

    private Match _current = _NO_MATCH;

    /// <inheritdoc />
    protected override void InitTrackCount() => this.runtrackcount = 1;

    /// <inheritdoc />
    protected override bool FindFirstChar() {
      this._current = this._NextMatch();
      if (this._current.Success)
        return true;

      this.runtextpos = owner.RightToLeft ? this.runtextbeg : this.runtextend;
      return false;
    }

    /// <inheritdoc />
    protected override void Go() {
      var match = this._current;
      var groups = match.Groups;
      var numbers = owner._groupNumbers;
      for (var i = 0; i < numbers.Length; ++i)
        foreach (Capture capture in groups[numbers[i]].Captures)
          this.Capture(i, capture.Index, capture.Index + capture.Length);

      this.runtextpos = _EndOf(match);
      this._current = _NO_MATCH;
    }

    private int _EndOf(Match match) => owner.RightToLeft ? match.Index : match.Index + match.Length;

    private Match _NextMatch() {

      // After an empty match the framework moves one character on, but leaves the start where it was.
      var isBumped = this.runtextpos != this.runtextstart;
      var isContinued =
        ReferenceEquals(this._text, this.runtext)
        && this._beginning == this.runtextbeg
        && this._end == this.runtextend
        && this._nextStart == this.runtextstart
        && this._nextIsBumped == isBumped
        ;

      if (!isContinued || this._batchPosition >= this._batch.Count) {
        this._batchSize = isContinued ? Math.Min(this._batchSize * 4, _LARGEST_BATCH) : 1;
        this._text = null;
        this._batchPosition = 0;
        this._batch = RegexWorker.Run(
          new(owner._engine, this.runtext, this.runtextbeg, this.runtextend - this.runtextbeg, this.runtextstart, isBumped ? 0 : -1, this._batchSize),
          owner._milliseconds
        );

        if (this._batch.Count == 0)
          throw new RegexMatchTimeoutException(this.runtext, owner.pattern, owner._timeout);
      }

      var result = this._batch.Matches[this._batchPosition++];
      if (!result.Success) {
        this._text = null;
        this._batch = default;
        return result;
      }

      this._text = this.runtext;
      this._beginning = this.runtextbeg;
      this._end = this.runtextend;
      this._nextStart = this._EndOf(result);
      this._nextIsBumped = result.Length == 0;
      return result;
    }

  }

  private sealed class RunnerFactory(TimeLimitedRegex owner) : RegexRunnerFactory {

    /// <inheritdoc />
    protected override RegexRunner CreateInstance() => new Runner(owner);

  }

  private readonly struct CacheEntry(string pattern, RegexOptions options, TimeSpan timeout, string culture, Regex regex) {

    public readonly Regex Regex = regex;

    public bool Is(string otherPattern, RegexOptions otherOptions, TimeSpan otherTimeout, string otherCulture)
      => options == otherOptions && timeout == otherTimeout && pattern == otherPattern && culture == otherCulture;

  }

  /// <summary>The value of <c>Regex.InfiniteMatchTimeout</c>.</summary>
  public static readonly TimeSpan Infinite = new(-TimeSpan.TicksPerMillisecond);

  private const long _MAXIMUM_TICKS = (int.MaxValue - 1) * TimeSpan.TicksPerMillisecond;

  // Below that, starting the worker would count more than the match. .NET Framework 4.5 and later never fail a
  // short match either, however small the time-out: they read the clock only every thousand steps.
  private const int _SHORTEST_MILLISECONDS = 50;

  // Most recently used first; as large as the framework's own cache for its static methods.
  private static readonly LinkedList<CacheEntry> _CACHE = new();

  private readonly Regex _engine;
  private readonly TimeSpan _timeout;
  private readonly int _milliseconds;
  private readonly int[] _groupNumbers;

  private TimeLimitedRegex(string pattern, RegexOptions options, TimeSpan timeout) : base(pattern, options & ~RegexOptions.Compiled) {
    this._engine = new(pattern, options);
    this._timeout = timeout;
    this._milliseconds = Math.Max(_SHORTEST_MILLISECONDS, (int)Math.Ceiling(timeout.TotalMilliseconds));
    this._groupNumbers = this.GetGroupNumbers();
    this.roptions = options;
    this.factory = new RunnerFactory(this);
  }

  // Matches are serializable and take their expression with them.
  private TimeLimitedRegex(SerializationInfo info, StreamingContext context)
    : this(info.GetString("pattern")!, (RegexOptions)info.GetInt32("options"), new(info.GetInt64("matchTimeout"))) { }

  /// <inheritdoc />
  void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) {
    info.AddValue("pattern", this.pattern);
    info.AddValue("options", (int)this.roptions);
    info.AddValue("matchTimeout", this._timeout.Ticks);
  }

  /// <summary>
  /// Gets the expression for the static methods, which like the framework's keep the last ones used.
  /// </summary>
  public static Regex GetOrCreate(string pattern, RegexOptions options, TimeSpan timeout) {
    ArgumentNullException.ThrowIfNull(pattern);
    if (timeout != Infinite && timeout.Ticks is <= 0 or > _MAXIMUM_TICKS) {

      // wrong options are reported before a wrong time-out, a wrong pattern after it
      _ = new Regex(string.Empty, options);
      throw new ArgumentOutOfRangeException("matchTimeout");
    }

    var culture = ((options & RegexOptions.CultureInvariant) != 0 ? CultureInfo.InvariantCulture : CultureInfo.CurrentCulture).ToString();
    lock (_CACHE)
      for (var node = _CACHE.First; node != null; node = node.Next) {
        if (!node.Value.Is(pattern, options, timeout, culture))
          continue;

        _CACHE.Remove(node);
        _CACHE.AddFirst(node);
        return node.Value.Regex;
      }

    var result = timeout == Infinite ? new Regex(pattern, options) : new TimeLimitedRegex(pattern, options, timeout);
    lock (_CACHE) {
      _CACHE.AddFirst(new CacheEntry(pattern, options, timeout, culture, result));
      while (_CACHE.Count > CacheSize)
        _CACHE.RemoveLast();
    }

    return result;
  }

}

#endif
