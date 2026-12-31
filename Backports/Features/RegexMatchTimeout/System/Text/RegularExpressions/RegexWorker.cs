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
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Threading;

namespace System.Text.RegularExpressions;

/// <summary>
/// A thread that searches for matches and is aborted when they take too long.
/// </summary>
/// <remarks>
/// Aborting is the only way to stop the engine of these frameworks. It is safe here: the thread runs nothing but
/// that engine, which touches no state beside its own, and is never used again afterwards.
/// </remarks>
internal sealed class RegexWorker {

  /// <summary>
  /// What <c>Regex.Run</c> needs to know, and how many consecutive matches to look for at most.
  /// </summary>
  internal readonly struct Job(Regex regex, string text, int beginning, int length, int start, int previousLength, int limit) {

    public readonly int Limit = limit;

    public Match FindFirst() => _RUN(regex, false, previousLength, text, beginning, length, start);

  }

  /// <summary>
  /// The consecutive matches found, the last one maybe unsuccessful; none at all after a time-out.
  /// </summary>
  internal readonly struct Result(Match[] matches, int count) {
    public readonly Match[] Matches = matches;
    public readonly int Count = count;
  }

  private delegate Match RunMethod(Regex regex, bool quick, int previousLength, string input, int beginning, int length, int startAt);

  private const int _REQUESTED = 0;
  private const int _RUNNING = 1;
  private const int _DONE = 2;
  private const int _ABANDONED = 3;

  private const int _IDLE_MILLISECONDS = 10000;

  // Looking ahead ends after the first match that is complete later than this.
  private const int _BATCH_MILLISECONDS = 1;

  // How long matches already found wait for the one the worker is looking ahead for.
  private const int _BATCH_PATIENCE_MILLISECONDS = 5;

  // No public method takes the part to search, the start and "the last match was empty" at once, and \G, ^ and
  // lookbehinds depend on all of them.
  private static readonly RunMethod _RUN = (RunMethod)Delegate.CreateDelegate(
    typeof(RunMethod),
    typeof(Regex).GetMethod(
      "Run",
      BindingFlags.Instance | BindingFlags.NonPublic,
      null,
      [typeof(bool), typeof(int), typeof(string), typeof(int), typeof(int), typeof(int)],
      null
    )!
  );

  private static readonly Stack<RegexWorker> _IDLE = new();

  private readonly AutoResetEvent _requested = new(false);
  private readonly AutoResetEvent _finished = new(false);
  private readonly Thread _thread;

  private int _state;
  private Job _job;
  private CultureInfo _culture = CultureInfo.InvariantCulture;
  private Match[] _matches = [];
  private volatile int _count;
  private Exception? _error;

  private RegexWorker() {
    this._thread = new(this._Loop) { IsBackground = true, Name = "Regex with time-out" };
    this._thread.Start();
  }

  /// <summary>
  /// Runs a job on a worker and waits for it.
  /// </summary>
  /// <param name="job">The job.</param>
  /// <param name="milliseconds">The time a single match may take.</param>
  /// <returns>The matches; none when the first one took too long.</returns>
  public static Result Run(Job job, int milliseconds) {
    RegexWorker? worker = null;
    lock (_IDLE)
      if (_IDLE.Count > 0)
        worker = _IDLE.Pop();

    worker ??= new();

    var isReusable = false;
    Result result;
    Exception? error;
    try {
      isReusable = worker._Run(job, milliseconds);
      result = new(worker._matches, worker._count);
      error = isReusable ? worker._error : null;
    } finally {

      // also when the waiting thread itself is interrupted or aborted
      if (!isReusable)
        worker._Abandon();
    }

    worker._job = default;
    worker._matches = [];
    worker._error = null;
    lock (_IDLE)
      if (isReusable)
        _IDLE.Push(worker);

    // when a later match of the batch fails, it does so again once somebody asks for it
    if (error != null && result.Count == 0)
      ExceptionDispatchInfo.Capture(error).Throw();

    return result;
  }

  /// <returns><see langword="true"/> when the job is complete; <see langword="false"/> when the worker had to be given up.</returns>
  private bool _Run(Job job, int milliseconds) {
    this._job = job;
    this._culture = CultureInfo.CurrentCulture;
    this._matches = new Match[job.Limit];
    this._count = 0;
    this._error = null;
    Interlocked.Exchange(ref this._state, _REQUESTED);
    this._requested.Set();

    var isLookingAhead = job.Limit > 1;
    if (isLookingAhead) {
      if (this._finished.WaitOne(_BATCH_PATIENCE_MILLISECONDS, false))
        return true;

      isLookingAhead = this._count > 0;
    }

    for (;;) {
      if (!isLookingAhead && this._finished.WaitOne(milliseconds, false))
        return true;

      switch (Interlocked.CompareExchange(ref this._state, _ABANDONED, _RUNNING)) {
        case _RUNNING:
          this._thread.Abort();
          return false;
        case _DONE:
          this._finished.WaitOne();
          return true;
        default: // the machine is so busy that the thread has not even started
          isLookingAhead = false;
          break;
      }
    }
  }

  private void _Abandon() {
    if (Interlocked.Exchange(ref this._state, _ABANDONED) == _RUNNING)
      this._thread.Abort();
  }

  private void _Loop() {
    for (;;) {
      while (!this._requested.WaitOne(_IDLE_MILLISECONDS, false))
        if (this._CanRetire())
          return;

      if (Interlocked.CompareExchange(ref this._state, _RUNNING, _REQUESTED) != _REQUESTED)
        return;

      try {
        this._Search();
      } catch (Exception e) {
        this._error = e;
      }

      if (Interlocked.CompareExchange(ref this._state, _DONE, _RUNNING) != _RUNNING)
        return;

      this._finished.Set();
    }
  }

  private void _Search() {

    // the engine compares back-references without case by the rules of the thread's culture
    Thread.CurrentThread.CurrentCulture = this._culture;

    var watch = Stopwatch.StartNew();
    var match = this._job.FindFirst();
    for (;;) {
      this._matches[this._count] = match;
      ++this._count;
      if (this._count >= this._job.Limit || !match.Success || watch.ElapsedMilliseconds >= _BATCH_MILLISECONDS)
        return;

      match = match.NextMatch();
    }
  }

  /// <summary>
  /// Takes this worker out of the idle ones, unless somebody has just picked it.
  /// </summary>
  private bool _CanRetire() {
    lock (_IDLE) {
      if (this._state == _ABANDONED)
        return true;

      // the bottom of the stack is the one unused for longest
      var idle = _IDLE.ToArray();
      if (Array.IndexOf(idle, this) < 0)
        return false;

      _IDLE.Clear();
      for (var i = idle.Length - 1; i >= 0; --i)
        if (idle[i] != this)
          _IDLE.Push(idle[i]);

      return true;
    }
  }

}

#endif
