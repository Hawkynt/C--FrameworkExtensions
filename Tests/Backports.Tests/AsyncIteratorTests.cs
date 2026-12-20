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

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Threading.Tasks.Sources;
using NUnit.Framework;

namespace Backports.Tests;

/// <summary>
/// Async iterators, which the compiler builds on <see cref="ValueTask"/>s backed by an <see cref="IValueTaskSource"/>,
/// and such value tasks themselves. On frameworks that ship these types the tests run against the real ones.
/// </summary>
[TestFixture]
[Category("Unit")]
[Category("Backports")]
[Category("AsyncIterator")]
public class AsyncIteratorTests {

  private static Task _Later() {
    var completion = new TaskCompletionSource<bool>();
    ThreadPool.QueueUserWorkItem(_ => {
      Thread.Sleep(1);
      completion.SetResult(true);
    });
    return completion.Task;
  }

  private static async IAsyncEnumerable<int> _Range(int count, [EnumeratorCancellation] CancellationToken cancellationToken = default) {
    for (var i = 0; i < count; ++i) {
      cancellationToken.ThrowIfCancellationRequested();
      if (i % 2 == 1)
        await _Later();

      yield return i;
    }
  }

  private static async IAsyncEnumerable<int> _ThrowsAfter(int count) {
    for (var i = 0; i < count; ++i) {
      await _Later();
      yield return i;
    }

    throw new InvalidOperationException("after " + count);
  }

  private sealed class Flag { public bool Value; }

  private static async IAsyncEnumerable<int> _Tracked(Flag disposed) {
    try {
      for (var i = 0; ; ++i) {
        await _Later();
        yield return i;
      }
    } finally {
      disposed.Value = true;
    }
  }

  private static async Task<List<int>> _CollectAsync(IAsyncEnumerable<int> source, int limit = int.MaxValue) {
    var result = new List<int>();
    await foreach (var item in source) {
      if (result.Count >= limit)
        break;

      result.Add(item);
    }

    return result;
  }

  private static List<int> _CollectByHand(IAsyncEnumerable<int> source) {
    var result = new List<int>();
    var enumerator = source.GetAsyncEnumerator();
    try {
      while (enumerator.MoveNextAsync().AsTask().Result)
        result.Add(enumerator.Current);
    } finally {
      enumerator.DisposeAsync().AsTask().Wait();
    }

    return result;
  }

  [Test]
  [Category("HappyPath")]
  public void AsyncIterator_AwaitForeach_YieldsEveryValueInOrder()
    => Assert.That(_CollectAsync(_Range(7)).Result, Is.EqualTo(new[] { 0, 1, 2, 3, 4, 5, 6 }));

  [Test]
  [Category("HappyPath")]
  public void AsyncIterator_DrivenByHand_YieldsEveryValueInOrder()
    => Assert.That(_CollectByHand(_Range(5)), Is.EqualTo(new[] { 0, 1, 2, 3, 4 }));

  [Test]
  [Category("EdgeCase")]
  public void AsyncIterator_Empty_YieldsNothing()
    => Assert.That(_CollectAsync(_Range(0)).Result, Is.Empty);

  [Test]
  [Category("HappyPath")]
  public void AsyncIterator_BreakingEarly_RunsTheFinallyBlock() {
    var disposed = new Flag();
    var values = _CollectAsync(_Tracked(disposed), 3).Result;
    Assert.That(values, Is.EqualTo(new[] { 0, 1, 2 }));
    Assert.That(disposed.Value, Is.True);
  }

  [Test]
  [Category("Exception")]
  public void AsyncIterator_Throwing_SurfacesTheExceptionAfterTheValues() {
    var seen = new List<int>();
    var enumerator = _ThrowsAfter(2).GetAsyncEnumerator();
    var error = Assert.Throws<InvalidOperationException>(() => {
      while (enumerator.MoveNextAsync().AsTask().GetAwaiter().GetResult())
        seen.Add(enumerator.Current);
    });
    Assert.That(error!.Message, Is.EqualTo("after 2"));
    Assert.That(seen, Is.EqualTo(new[] { 0, 1 }));
  }

  [Test]
  [Category("Exception")]
  public void AsyncIterator_Canceled_ThrowsOperationCanceled() {
    using var source = new CancellationTokenSource();
    var enumerator = _Range(10).GetAsyncEnumerator(source.Token);
    Assert.That(enumerator.MoveNextAsync().AsTask().Result, Is.True);
    source.Cancel();
    Assert.Catch<OperationCanceledException>(() => enumerator.MoveNextAsync().AsTask().GetAwaiter().GetResult());
  }

  [Test]
  [Category("HappyPath")]
  public void AsyncIterator_IsAnAsyncIteratorStateMachine() {
    var method = typeof(AsyncIteratorTests).GetMethod(nameof(_Range), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
    Assert.That(method!.GetCustomAttributes(typeof(AsyncIteratorStateMachineAttribute), false), Has.Length.EqualTo(1));
  }

  /// <summary>A minimal source: completes once, on demand, with a value or an exception.</summary>
  private sealed class ManualSource<T> : IValueTaskSource<T>, IValueTaskSource {
    private ManualResetValueTaskSourceCore<T> _core;

    public short Version => this._core.Version;
    public void SetResult(T value) => this._core.SetResult(value);
    public void SetException(Exception error) => this._core.SetException(error);
    public ValueTaskSourceStatus GetStatus(short token) => this._core.GetStatus(token);
    public void OnCompleted(Action<object?> continuation, object? state, short token, ValueTaskSourceOnCompletedFlags flags) => this._core.OnCompleted(continuation, state, token, flags);
    public T GetResult(short token) => this._core.GetResult(token);
    void IValueTaskSource.GetResult(short token) => this._core.GetResult(token);
  }

  [Test]
  [Category("HappyPath")]
  public void ValueTask_FromSource_ReportsStatusAndResult() {
    var source = new ManualSource<int>();
    var task = new ValueTask<int>(source, source.Version);
    Assert.That(task.IsCompleted, Is.False);
    source.SetResult(42);
    Assert.That(task.IsCompleted, Is.True);
    Assert.That(task.IsCompletedSuccessfully, Is.True);
    Assert.That(task.Result, Is.EqualTo(42));
  }

  [Test]
  [Category("HappyPath")]
  public void ValueTask_FromSource_AsTaskCompletesWhenTheSourceDoes() {
    var source = new ManualSource<int>();
    var task = new ValueTask<int>(source, source.Version).AsTask();
    Assert.That(task.IsCompleted, Is.False);
    ThreadPool.QueueUserWorkItem(_ => source.SetResult(7));
    Assert.That(task.Result, Is.EqualTo(7));
  }

  [Test]
  [Category("HappyPath")]
  public void ValueTask_FromSource_AwaitedWithoutContext_ResumesWithTheResult() {
    var source = new ManualSource<string>();
    var awaited = _AwaitAsync(new ValueTask<string>(source, source.Version));
    ThreadPool.QueueUserWorkItem(_ => source.SetResult("done"));
    Assert.That(awaited.Result, Is.EqualTo("done!"));

    static async Task<string> _AwaitAsync(ValueTask<string> task) => await task.ConfigureAwait(false) + "!";
  }

  [Test]
  [Category("Exception")]
  public void ValueTask_FromFaultedSource_IsFaultedAndRethrows() {
    var source = new ManualSource<int>();
    var task = new ValueTask(source, source.Version);
    source.SetException(new InvalidOperationException("boom"));
    Assert.That(task.IsFaulted, Is.True);
    Assert.Throws<InvalidOperationException>(() => task.GetAwaiter().GetResult());
  }

  [Test]
  [Category("HappyPath")]
  public void ValueTask_FromSource_PreservedCanBeAwaitedTwice() {
    var source = new ManualSource<int>();
    var preserved = new ValueTask<int>(source, source.Version).Preserve();
    source.SetResult(3);
    Assert.That(preserved.Result, Is.EqualTo(3));
    Assert.That(preserved.AsTask().Result, Is.EqualTo(3));
  }

  [Test]
  [Category("Exception")]
  public void ValueTask_NullSource_Throws()
    => Assert.Throws<ArgumentNullException>(() => _ = new ValueTask((IValueTaskSource)null!, 0));
}
