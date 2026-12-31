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
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;

namespace Backports.Tests;

[TestFixture]
[Category("Unit")]
[Category("Backports")]
[Category("Threading")]
public class TaskCancellationTests {

  private const int _GUARD_MS = 10000;

  private CancellationTokenSource _source;

  [SetUp]
  public void SetUp() => this._source = new();

  [TearDown]
  public void TearDown() => this._source.Dispose();

  private CancellationToken _Canceled() {
    this._source.Cancel();
    return this._source.Token;
  }

  private void _CancelSoon() => new Thread(() => {
    Thread.Sleep(50);
    this._source.Cancel();
  }) { IsBackground = true }.Start();

  private static Task<int> _Endless() => new TaskCompletionSource<int>().Task;

  private static Task<int> _CanceledTask() {
    var source = new TaskCompletionSource<int>();
    source.SetCanceled();
    return source.Task;
  }

  private static Task<int> _FaultedTask(Exception exception) {
    var source = new TaskCompletionSource<int>();
    source.SetException(exception);
    return source.Task;
  }

  /// <summary>Waits without looking at the outcome, so a task that never ends fails the test instead of hanging it.</summary>
  private static TaskStatus _EndOf(Task task) {
    var watch = Stopwatch.StartNew();
    while (!task.IsCompleted && watch.ElapsedMilliseconds < _GUARD_MS)
      Thread.Sleep(1);

    return task.Status;
  }

  private static T _Awaited<T>(Task task) where T : Exception {
    _EndOf(task);
    return Assert.Catch<T>(() => task.GetAwaiter().GetResult());
  }

  #region Wait

  [Test]
  [Category("HappyPath")]
  public void Wait_CanceledWhileWaiting_EndsBeforeTheTimeout() {
    this._CancelSoon();
    var watch = Stopwatch.StartNew();

    var exception = Assert.Throws<OperationCanceledException>(() => _Endless().Wait(_GUARD_MS, this._source.Token));

    Assert.That(watch.ElapsedMilliseconds, Is.LessThan(_GUARD_MS / 2));
    Assert.That(exception.CancellationToken, Is.EqualTo(this._source.Token));
  }

  [Test]
  [Category("EdgeCase")]
  public void Wait_WithCanceledToken_ThrowsAtOnce() {
    var token = this._Canceled();
    var watch = Stopwatch.StartNew();

    Assert.Throws<OperationCanceledException>(() => _Endless().Wait(_GUARD_MS, token));

    Assert.That(watch.ElapsedMilliseconds, Is.LessThan(_GUARD_MS / 2));
  }

  [Test]
  [Category("EdgeCase")]
  public void Wait_ZeroTimeoutWithCanceledToken_ReturnsFalse()
    => Assert.That(_Endless().Wait(0, this._Canceled()), Is.False);

  [Test]
  [Category("EdgeCase")]
  public void Wait_CompletedTaskWithCanceledToken_ReturnsTrue()
    => Assert.That(Task.FromResult(1).Wait(0, this._Canceled()), Is.True);

  [Test]
  [Category("EdgeCase")]
  public void Wait_FaultedTaskWithCanceledToken_ThrowsTheFault() {
    var fault = new InvalidOperationException();

    var exception = Assert.Throws<AggregateException>(() => _FaultedTask(fault).Wait(0, this._Canceled()));

    Assert.That(exception.InnerException, Is.SameAs(fault));
  }

  [Test]
  [Category("EdgeCase")]
  public void Wait_CanceledTaskWithCanceledToken_ThrowsForTheToken() {
    var token = this._Canceled();

    var exception = Assert.Throws<OperationCanceledException>(() => _CanceledTask().Wait(0, token));

    Assert.That(exception.CancellationToken, Is.EqualTo(token));
  }

  [Test]
  [Category("EdgeCase")]
  public void Wait_TokenNeverCanceled_TimesOutOrCompletes() {
    var source = new TaskCompletionSource<int>();
    Assert.That(source.Task.Wait(20, this._source.Token), Is.False);

    new Thread(() => {
      Thread.Sleep(50);
      source.SetResult(1);
    }) { IsBackground = true }.Start();

    Assert.That(source.Task.Wait(_GUARD_MS, this._source.Token), Is.True);
  }

  [Test]
  [Category("EdgeCase")]
  public void Wait_TokenOfADisposedSource_TimesOut() {
    var source = new CancellationTokenSource();
    var token = source.Token;
    source.Dispose();

    if (_FrameworkRefuses(token))
      Assert.Throws<ObjectDisposedException>(() => _Endless().Wait(20, token));
    else
      Assert.That(_Endless().Wait(20, token), Is.False);
  }

  /// <summary>
  /// Programs built for .NET Framework 4.0 to 4.5.2 get the tasks of the framework, and those take no token of a disposed source.
  /// </summary>
  private static bool _FrameworkRefuses(CancellationToken token) {
    if (typeof(Task).Assembly != typeof(object).Assembly)
      return false;

    try {
      token.Register(() => { }).Dispose();
      return false;
    } catch (ObjectDisposedException) {
      return true;
    }
  }

  [TestCase(-2)]
  [TestCase(int.MinValue)]
  [Category("Exception")]
  public void Wait_InvalidTimeout_Throws(int timeout) {
    Assert.Throws<ArgumentOutOfRangeException>(() => _Endless().Wait(timeout, this._source.Token));
    Assert.Throws<ArgumentOutOfRangeException>(() => Task.FromResult(1).Wait(timeout));
  }

  #endregion

  #region started tasks

  [Test]
  [Category("HappyPath")]
  public void Run_WithCanceledToken_DoesNotRunTheWork() {
    var token = this._Canceled();
    var runs = 0;

    var action = Task.Run(() => { Interlocked.Increment(ref runs); }, token);
    var function = Task.Run(() => Interlocked.Increment(ref runs), token);
    var withState = Task.Factory.StartNew(_ => Interlocked.Increment(ref runs), null, token, TaskCreationOptions.None, TaskScheduler.Default);

    Assert.That(_EndOf(action), Is.EqualTo(TaskStatus.Canceled));
    Assert.That(_EndOf(function), Is.EqualTo(TaskStatus.Canceled));
    Assert.That(_EndOf(withState), Is.EqualTo(TaskStatus.Canceled));
    Assert.That(runs, Is.Zero);
    Assert.That(_Awaited<TaskCanceledException>(function).CancellationToken, Is.EqualTo(token));
  }

  [Test]
  [Category("HappyPath")]
  public void Run_CanceledByItsOwnToken_IsCanceled() {
    var token = this._source.Token;
    Action action = () => {
      this._source.Cancel();
      token.ThrowIfCancellationRequested();
    };
    Func<int> function = () => {
      action();
      return 1;
    };

    var first = Task.Run(action, token);
    Assert.That(_EndOf(first), Is.EqualTo(TaskStatus.Canceled));
    Assert.That(first.Exception, Is.Null);

    using var source = new CancellationTokenSource();
    var second = Task.Run<int>(() => {
      source.Cancel();
      source.Token.ThrowIfCancellationRequested();
      return 1;
    }, source.Token);
    Assert.That(_EndOf(second), Is.EqualTo(TaskStatus.Canceled));
    Assert.That(Assert.Throws<AggregateException>(() => _ = second.Result).InnerException, Is.TypeOf<TaskCanceledException>());

    // without the token the same exception is a fault
    Assert.That(_EndOf(Task.Run(function)), Is.EqualTo(TaskStatus.Faulted));
  }

  [Test]
  [Category("EdgeCase")]
  public void Run_CanceledByAForeignToken_IsFaulted() {
    using var foreign = new CancellationTokenSource();
    foreign.Cancel();
    Action action = () => foreign.Token.ThrowIfCancellationRequested();
    Func<int> function = () => {
      action();
      return 1;
    };

    foreach (var task in new[] { Task.Run(action), Task.Run(action, this._source.Token), Task.Run(function), Task.Run(function, this._source.Token) }) {
      Assert.That(_EndOf(task), Is.EqualTo(TaskStatus.Faulted));
      Assert.That(task.Exception!.InnerException, Is.TypeOf<OperationCanceledException>());
    }
  }

  [Test]
  [Category("EdgeCase")]
  public void Run_AsyncWorkThrowingBeforeItsTask_IsCanceled() {
    using var foreign = new CancellationTokenSource();
    foreign.Cancel();
    Func<Task> action = () => {
      foreign.Token.ThrowIfCancellationRequested();
      return Task.FromResult(1);
    };
    Func<Task<int>> function = () => {
      foreign.Token.ThrowIfCancellationRequested();
      return Task.FromResult(1);
    };

    foreach (var task in new[] { Task.Run(action), Task.Run(function) }) {
      Assert.That(_EndOf(task), Is.EqualTo(TaskStatus.Canceled));
      Assert.That(_Awaited<OperationCanceledException>(task).CancellationToken, Is.EqualTo(foreign.Token));
    }
  }

  [Test]
  [Category("EdgeCase")]
  public void Run_AsyncWorkCanceledLater_KeepsTheThrownException() {
    var thrown = new OperationCanceledException("mine");
    Func<Task<int>> function = async () => {
      await Task.Delay(1);
      throw thrown;
    };
    Func<Task> action = () => function();

    foreach (var task in new[] { Task.Run(action), Task.Run(function) }) {
      Assert.That(_EndOf(task), Is.EqualTo(TaskStatus.Canceled));
      Assert.That(_Awaited<OperationCanceledException>(task), Is.SameAs(thrown));
    }
  }

  [Test]
  [Category("EdgeCase")]
  public void Run_AsyncWorkWithoutATask_IsCanceled() {
    Assert.That(_EndOf(Task.Run(() => (Task)null)), Is.EqualTo(TaskStatus.Canceled));
    Assert.That(_EndOf(Task.Run(() => (Task<int>)null)), Is.EqualTo(TaskStatus.Canceled));
    Assert.That(_EndOf(Task.FromResult<Task>(null).Unwrap()), Is.EqualTo(TaskStatus.Canceled));
    Assert.That(_EndOf(Task.FromResult<Task<int>>(null).Unwrap()), Is.EqualTo(TaskStatus.Canceled));
  }

  [Test]
  [Category("EdgeCase")]
  public void ContinueWith_NotRunBecauseOfItsOptions_IsCanceled() {
    var runs = 0;

    var action = Task.FromResult(1).ContinueWith(_ => { Interlocked.Increment(ref runs); }, CancellationToken.None, TaskContinuationOptions.OnlyOnFaulted, TaskScheduler.Default);
    var function = Task.FromResult(1).ContinueWith(_ => Interlocked.Increment(ref runs), CancellationToken.None, TaskContinuationOptions.OnlyOnCanceled, TaskScheduler.Default);

    Assert.That(_EndOf(action), Is.EqualTo(TaskStatus.Canceled));
    Assert.That(_EndOf(function), Is.EqualTo(TaskStatus.Canceled));
    Assert.That(runs, Is.Zero);
  }

  #endregion

  #region async methods

  [TestCase(false)]
  [TestCase(true)]
  [Category("HappyPath")]
  public void AsyncMethod_ThrowingACancellation_IsCanceled(bool afterAnAwait) {
    var token = this._Canceled();

    var action = Action();
    var function = Function();

    Assert.That(_EndOf(action), Is.EqualTo(TaskStatus.Canceled));
    Assert.That(_EndOf(function), Is.EqualTo(TaskStatus.Canceled));
    Assert.That(action.Exception, Is.Null);
    Assert.That(Assert.Throws<AggregateException>(() => action.Wait()).InnerException, Is.TypeOf<TaskCanceledException>());
    Assert.That(Assert.Throws<AggregateException>(() => _ = function.Result).InnerException, Is.TypeOf<TaskCanceledException>());
    return;

    async Task Action() {
      if (afterAnAwait)
        await Task.Delay(10);

      token.ThrowIfCancellationRequested();
    }

    async Task<int> Function() {
      await Action();
      return 1;
    }
  }

  [Test]
  [Category("HappyPath")]
  public void AsyncMethod_AwaitingACancellation_GetsTheThrownException() {
    var thrown = new OperationCanceledException("mine");

    Assert.That(_Awaited<OperationCanceledException>(Action()), Is.SameAs(thrown));
    Assert.That(_Awaited<OperationCanceledException>(Function()), Is.SameAs(thrown));
    Assert.That(_Awaited<OperationCanceledException>(Configured()), Is.SameAs(thrown));
    Assert.That(_Awaited<OperationCanceledException>(OfValueTask()), Is.SameAs(thrown));
    return;

    async Task Action() {
      await Task.Delay(1);
      throw thrown;
    }

    async Task<int> Function() {
      await Action();
      return 1;
    }

    async Task<int> Configured() {
      await Action().ConfigureAwait(false);
      return await Function().ConfigureAwait(false);
    }

    async Task OfValueTask() => await new ValueTask<int>(Configured()).ConfigureAwait(false);
  }

  [Test]
  [Category("EdgeCase")]
  public void AsyncMethod_ThrowingAnotherException_IsFaulted() {
    var fault = new InvalidOperationException();

    var task = Action();

    Assert.That(_EndOf(task), Is.EqualTo(TaskStatus.Faulted));
    Assert.That(_Awaited<InvalidOperationException>(task), Is.SameAs(fault));
    return;

    async Task Action() {
      await Task.Delay(1);
      throw fault;
    }
  }

  [Test]
  [Category("EdgeCase")]
  public void AsyncMethod_AwaitingSeveralFaults_ThrowsTheFirst() {
    var faults = new Exception[] { new OperationCanceledException("1"), new InvalidOperationException("2") };
    var source = new TaskCompletionSource<int>();
    source.SetException(faults);

    Assert.That(_Awaited<OperationCanceledException>(source.Task), Is.SameAs(faults[0]));
    Assert.That(_Awaited<OperationCanceledException>((Task)source.Task), Is.SameAs(faults[0]));
    Assert.That(_EndOf(Action()), Is.EqualTo(TaskStatus.Canceled));
    return;

    async Task Action() => await source.Task;
  }

  [Test]
  [Category("EdgeCase")]
  public void AsyncMethod_ThrowingAnAggregateOfACancellation_IsFaulted() {
    var fault = new AggregateException(new TaskCanceledException());

    var task = Outer();

    Assert.That(_EndOf(task), Is.EqualTo(TaskStatus.Faulted));
    Assert.That(task.Exception!.InnerExceptions, Is.EqualTo(new Exception[] { fault }));
    Assert.That(_FaultedTask(fault).Exception!.InnerExceptions, Is.EqualTo(new Exception[] { fault }));
    return;

    async Task Outer() => await Inner();

    async Task Inner() {
      await Task.Delay(1);
      throw fault;
    }
  }

  #endregion

  #region WhenAll

  [Test]
  [Category("HappyPath")]
  public void WhenAll_WithACanceledTask_IsCanceled() {
    var token = this._Canceled();
    var canceled = Task.FromCanceled<int>(token);

    var action = Task.WhenAll(new Task[] { Task.FromResult(1), canceled, _CanceledTask() });
    var function = Task.WhenAll(new[] { Task.FromResult(1), canceled, _CanceledTask() });

    Assert.That(_EndOf(action), Is.EqualTo(TaskStatus.Canceled));
    Assert.That(_EndOf(function), Is.EqualTo(TaskStatus.Canceled));
    Assert.That(_Awaited<TaskCanceledException>(action).CancellationToken, Is.EqualTo(token));
    Assert.That(_Awaited<TaskCanceledException>(function).CancellationToken, Is.EqualTo(token));
  }

  [Test]
  [Category("EdgeCase")]
  public void WhenAll_WithCanceledAndFaultedTasks_IsFaulted() {
    var fault = new InvalidOperationException();

    var action = Task.WhenAll(new Task[] { _CanceledTask(), _FaultedTask(fault) });
    var function = Task.WhenAll(new[] { _CanceledTask(), _FaultedTask(fault) });

    Assert.That(_EndOf(action), Is.EqualTo(TaskStatus.Faulted));
    Assert.That(_EndOf(function), Is.EqualTo(TaskStatus.Faulted));
    Assert.That(action.Exception!.InnerExceptions, Is.EqualTo(new Exception[] { fault }));
    Assert.That(function.Exception!.InnerExceptions, Is.EqualTo(new Exception[] { fault }));
  }

  [Test]
  [Category("EdgeCase")]
  public void WhenAll_WaitsForTheOthersAfterACancellation() {
    var last = new TaskCompletionSource<int>();

    var all = Task.WhenAll(new[] { _CanceledTask(), last.Task });
    Thread.Sleep(20);
    Assert.That(all.IsCompleted, Is.False);

    last.SetResult(1);
    Assert.That(_EndOf(all), Is.EqualTo(TaskStatus.Canceled));
  }

  [Test]
  [Category("EdgeCase")]
  public void WhenAll_SeveralFaults_AreInTheOrderOfTheTasks() {
    var first = new TaskCompletionSource<int>();
    var second = new TaskCompletionSource<int>();
    var faults = new List<Exception> { new InvalidOperationException("1"), new ArgumentException("2") };

    var all = Task.WhenAll(new[] { first.Task, second.Task });
    second.SetException(faults[1]);
    first.SetException(faults[0]);

    Assert.That(_EndOf(all), Is.EqualTo(TaskStatus.Faulted));
    Assert.That(all.Exception!.InnerExceptions, Is.EqualTo(faults));
  }

  #endregion

  #region FromCanceled and WaitAsync

  [Test]
  [Category("Exception")]
  public void FromCanceled_TokenNotCanceled_Throws() {
    Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => Task.FromCanceled(this._source.Token)).ParamName, Is.EqualTo("cancellationToken"));
    Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => Task.FromCanceled<int>(CancellationToken.None)).ParamName, Is.EqualTo("cancellationToken"));
  }

  [Test]
  [Category("EdgeCase")]
  public void SemaphoreWaitAsync_WithCanceledToken_ReturnsACanceledTask() {
    var token = this._Canceled();
    using var semaphore = new SemaphoreSlim(1);

    var waiting = semaphore.WaitAsync(token);
    var withTimeout = semaphore.WaitAsync(10, token);

    Assert.That(_EndOf(waiting), Is.EqualTo(TaskStatus.Canceled));
    Assert.That(_EndOf(withTimeout), Is.EqualTo(TaskStatus.Canceled));
    Assert.That(_Awaited<TaskCanceledException>(withTimeout).CancellationToken, Is.EqualTo(token));
    Assert.That(semaphore.CurrentCount, Is.EqualTo(1));
  }

  #endregion

}
