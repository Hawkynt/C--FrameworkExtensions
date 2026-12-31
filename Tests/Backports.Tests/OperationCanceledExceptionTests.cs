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
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;

namespace Backports.Tests;

[TestFixture]
[Category("Unit")]
[Category("Backports")]
[Category("Threading")]
public class OperationCanceledExceptionTests {

  private CancellationTokenSource _source;

  [SetUp]
  public void SetUp() => this._source = new();

  [TearDown]
  public void TearDown() => this._source.Dispose();

  private CancellationToken _Canceled() {
    this._source.Cancel();
    return this._source.Token;
  }

  private static OperationCanceledException _CancellationOf(Task task)
    => Assert.Catch<OperationCanceledException>(() => task.GetAwaiter().GetResult());

  [Test]
  [Category("HappyPath")]
  public void CancellationToken_FromThrowIfCancellationRequested_IsTheCanceledToken() {
    var token = this._Canceled();

    var exception = Assert.Throws<OperationCanceledException>(() => token.ThrowIfCancellationRequested());

    Assert.That(exception.CancellationToken, Is.EqualTo(token));
    Assert.That(exception.CancellationToken.IsCancellationRequested, Is.True);
  }

  [Test]
  [Category("HappyPath")]
  public void CancellationToken_InAFilter_TellsOwnFromForeignCancellation() {
    using var foreign = new CancellationTokenSource();
    var token = this._Canceled();

    var caught = "nothing";
    try {
      token.ThrowIfCancellationRequested();
    } catch (OperationCanceledException e) when (e.CancellationToken == foreign.Token) {
      caught = "foreign";
    } catch (OperationCanceledException e) when (e.CancellationToken == token) {
      caught = "own";
    }

    Assert.That(caught, Is.EqualTo("own"));
  }

  [Test]
  [Category("EdgeCase")]
  public void CancellationToken_OfExceptionsCreatedWithoutOne_IsNone() {
    Assert.That(new OperationCanceledException().CancellationToken, Is.EqualTo(CancellationToken.None));
    Assert.That(new OperationCanceledException("text").CancellationToken, Is.EqualTo(CancellationToken.None));
    Assert.That(new OperationCanceledException("text", new Exception()).CancellationToken, Is.EqualTo(CancellationToken.None));
    Assert.That(new TaskCanceledException().CancellationToken, Is.EqualTo(CancellationToken.None));
    Assert.That(new TaskCanceledException("text", new Exception()).CancellationToken, Is.EqualTo(CancellationToken.None));
    Assert.That(new TaskCanceledException((Task)null).CancellationToken, Is.EqualTo(CancellationToken.None));
  }

  [Test]
  [Category("Exception")]
  public void CancellationToken_OfNull_Throws()
    => Assert.Throws<NullReferenceException>(() => _ = ((OperationCanceledException)null).CancellationToken);

  [Test]
  [Category("EdgeCase")]
  public void CancellationToken_AfterGarbageCollections_IsStillThere() {
    var token = this._Canceled();
    var exceptions = new OperationCanceledException[100];
    for (var i = 0; i < exceptions.Length; ++i)
      exceptions[i] = Assert.Throws<OperationCanceledException>(() => token.ThrowIfCancellationRequested());

    GC.Collect();
    GC.WaitForPendingFinalizers();
    GC.Collect();

    foreach (var exception in exceptions)
      Assert.That(exception.CancellationToken, Is.EqualTo(token));
  }

  [Test]
  [Category("EdgeCase")]
  public void CancellationToken_OfConcurrentCancellations_AreNotMixedUp() {
    var mistakes = 0;
    var threads = new Thread[4];
    for (var i = 0; i < threads.Length; ++i)
      (threads[i] = new(() => {
        for (var j = 0; j < 200; ++j) {
          using var source = new CancellationTokenSource();
          source.Cancel();
          try {
            source.Token.ThrowIfCancellationRequested();
          } catch (OperationCanceledException e) {
            if (e.CancellationToken != source.Token)
              Interlocked.Increment(ref mistakes);
          }
        }
      })).Start();

    foreach (var thread in threads)
      thread.Join();

    Assert.That(mistakes, Is.Zero);
  }

  [Test]
  [Category("HappyPath")]
  public void CancellationToken_OfTaskWait_IsTheTokenOfTheWait() {
    var token = this._Canceled();
    var endless = new TaskCompletionSource<int>().Task;

    var exception = Assert.Throws<OperationCanceledException>(() => endless.Wait(5000, token));

    Assert.That(exception.CancellationToken, Is.EqualTo(token));
  }

  [Test]
  [Category("HappyPath")]
  public void CancellationToken_OfSemaphoreWait_IsTheTokenOfTheWait() {
    var token = this._Canceled();
    using var semaphore = new SemaphoreSlim(0);

    var exception = Assert.Throws<OperationCanceledException>(() => semaphore.Wait(50, token));

    Assert.That(exception.CancellationToken, Is.EqualTo(token));
  }

  [Test]
  [Category("HappyPath")]
  public void CancellationToken_OfFromCanceled_IsItsToken() {
    var token = this._Canceled();

    Assert.That(_CancellationOf(Task.FromCanceled(token)).CancellationToken, Is.EqualTo(token));
    Assert.That(_CancellationOf(Task.FromCanceled<int>(token)).CancellationToken, Is.EqualTo(token));
    Assert.That(_CancellationOf(ValueTask.FromCanceled(token).AsTask()).CancellationToken, Is.EqualTo(token));
    Assert.That(_CancellationOf(ValueTask.FromCanceled<int>(token).AsTask()).CancellationToken, Is.EqualTo(token));
  }

  [Test]
  [Category("HappyPath")]
  public void CancellationToken_OfTaskCanceledException_IsThatOfItsTask() {
    var token = this._Canceled();

    var exception = new TaskCanceledException(Task.FromCanceled(token));

    Assert.That(exception.CancellationToken, Is.EqualTo(token));
    Assert.That(((OperationCanceledException)exception).CancellationToken, Is.EqualTo(token));
  }

  [Test]
  [Category("HappyPath")]
  public void CancellationToken_OfTaskCompletionSource_IsTheOneItWasCanceledWith() {
    var token = this._Canceled();
    var with = new TaskCompletionSource<int>();
    var without = new TaskCompletionSource<int>();

    Assert.That(with.TrySetCanceled(token), Is.True);
    Assert.That(with.TrySetCanceled(token), Is.False);
    Assert.That(without.TrySetCanceled(), Is.True);

    Assert.That(_CancellationOf(with.Task).CancellationToken, Is.EqualTo(token));
    Assert.That(_CancellationOf(without.Task).CancellationToken, Is.EqualTo(CancellationToken.None));
  }

  [Test]
  [Category("HappyPath")]
  public void CancellationToken_OfAStartedTask_IsItsOwn() {
    var token = this._source.Token;
    var task = new Task(() => {
      this._source.Cancel();
      token.ThrowIfCancellationRequested();
    }, token);
    task.Start();

    var exception = Assert.Throws<AggregateException>(() => task.Wait()).InnerException;

    Assert.That(exception, Is.TypeOf<TaskCanceledException>());
    Assert.That(((TaskCanceledException)exception).CancellationToken, Is.EqualTo(token));
  }

  [Test]
  [Category("HappyPath")]
  public void CancellationToken_OfAnUnwrappedTask_IsThatOfTheInnerTask() {
    var token = this._Canceled();
    var outer = new TaskCompletionSource<Task<int>>();
    outer.SetResult(Task.FromCanceled<int>(token));

    Assert.That(_CancellationOf(outer.Task.Unwrap()).CancellationToken, Is.EqualTo(token));
  }

  [TestCase(5000)]
  [TestCase(Timeout.Infinite)]
  [Category("HappyPath")]
  public void CancellationToken_OfDelay_IsItsToken(int milliseconds) {
    var running = Task.Delay(milliseconds, this._source.Token);
    var token = this._Canceled();

    Assert.That(_CancellationOf(running).CancellationToken, Is.EqualTo(token));
    Assert.That(_CancellationOf(Task.Delay(milliseconds, token)).CancellationToken, Is.EqualTo(token));
  }

  [Test]
  [Category("HappyPath")]
  public void CancellationToken_OfSemaphoreWaitAsync_IsItsToken() {
    using var semaphore = new SemaphoreSlim(0);
    var waiting = semaphore.WaitAsync(Timeout.Infinite, this._source.Token);
    var token = this._Canceled();

    Assert.That(_CancellationOf(waiting).CancellationToken, Is.EqualTo(token));
  }

  [Test]
  [Category("HappyPath")]
  public void CancellationToken_OfPeriodicTimer_IsThatOfTheWait() {
    using var timer = new PeriodicTimer(TimeSpan.FromHours(1));
    var waiting = timer.WaitForNextTickAsync(this._source.Token).AsTask();
    var token = this._Canceled();

    Assert.That(_CancellationOf(waiting).CancellationToken, Is.EqualTo(token));
  }

  [Test]
  [Category("HappyPath")]
  public void CancellationToken_OfStreamsAndReaders_IsTheirToken() {
    var token = this._Canceled();
    var buffer = new byte[4];
    using var stream = new MemoryStream(buffer);
    using var reader = new StringReader("text");

    Assert.That(_CancellationOf(stream.ReadAsync(buffer, 0, 4, token)).CancellationToken, Is.EqualTo(token));
    Assert.That(_CancellationOf(stream.WriteAsync(buffer, 0, 4, token)).CancellationToken, Is.EqualTo(token));
    Assert.That(_CancellationOf(reader.ReadLineAsync(token).AsTask()).CancellationToken, Is.EqualTo(token));
    Assert.That(_CancellationOf(ReadToEnd()).CancellationToken, Is.EqualTo(token));
    return;

    async Task ReadToEnd() => await reader.ReadToEndAsync(token);
  }

  [Test]
  [Category("HappyPath")]
  public void CancellationToken_ThroughAnAsyncMethod_IsKept() {
    var token = this._Canceled();

    Assert.That(_CancellationOf(Outer()).CancellationToken, Is.EqualTo(token));
    return;

    async Task Outer() => await Inner();

    async Task Inner() {
      await Task.Yield();
      token.ThrowIfCancellationRequested();
    }
  }

}
