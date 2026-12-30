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
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using NUnit.Framework;

namespace Backports.Tests;

[TestFixture]
[Category("Unit")]
[Category("Backports")]
[Category("WeakReference")]
public class WeakReferenceTests {

  #region Target

  [Test]
  [Category("HappyPath")]
  [TestCase(false)]
  [TestCase(true)]
  public void WeakReference_LiveTarget_IsReturned(bool trackResurrection) {
    var target = new object();
    var reference = new WeakReference<object>(target, trackResurrection);

    Assert.That(reference.TryGetTarget(out var actual), Is.True);
    Assert.That(actual, Is.SameAs(target));
    GC.KeepAlive(target);
  }

  [Test]
  [Category("EdgeCase")]
  [TestCase(false)]
  [TestCase(true)]
  public void WeakReference_NullTarget_IsNotFound(bool trackResurrection) {
    var reference = new WeakReference<string>(null, trackResurrection);

    Assert.That(reference.TryGetTarget(out var actual), Is.False);
    Assert.That(actual, Is.Null);
  }

  [Test]
  [Category("HappyPath")]
  public void WeakReference_SetTarget_ReplacesTheTarget() {
    var first = new object();
    var second = new object();
    var reference = new WeakReference<object>(first);

    reference.SetTarget(second);

    Assert.That(reference.TryGetTarget(out var actual), Is.True);
    Assert.That(actual, Is.SameAs(second));
    GC.KeepAlive(first);
    GC.KeepAlive(second);
  }

  [Test]
  [Category("EdgeCase")]
  public void WeakReference_SetTarget_NullClearsAndAnObjectRefills() {
    var target = new object();
    var reference = new WeakReference<object>(target);

    reference.SetTarget(null);
    Assert.That(reference.TryGetTarget(out var cleared), Is.False);
    Assert.That(cleared, Is.Null);

    reference.SetTarget(target);
    Assert.That(reference.TryGetTarget(out var refilled), Is.True);
    Assert.That(refilled, Is.SameAs(target));
    GC.KeepAlive(target);
  }

  #endregion

  #region Garbage Collection

  [Test]
  [Category("HappyPath")]
  public void WeakReference_ReferencedTarget_SurvivesACollection() {
    var target = new object();
    var reference = new WeakReference<object>(target);

    _Collect();

    Assert.That(reference.TryGetTarget(out var actual), Is.True);
    Assert.That(actual, Is.SameAs(target));
    GC.KeepAlive(target);
  }

  [Test]
  [Category("HappyPath")]
  public void WeakReference_UnreferencedTarget_IsCollected() {
    var reference = _CreateUnreferenced(false);

    _Collect();

    Assert.That(_IsAlive(reference), Is.False);
  }

  [Test]
  [Category("EdgeCase")]
  public void WeakReference_FinalizedTarget_IsOnlyFoundWhenTrackingResurrection() {
    var shortReference = _CreateUnreferenced(false);
    var longReference = _CreateUnreferenced(true);

    _Collect();
    Assert.That(_IsAlive(shortReference), Is.False);
    Assert.That(_IsAlive(longReference), Is.True);

    _Collect();
    Assert.That(_IsAlive(longReference), Is.False);
  }

  private sealed class Finalizable {
    private static int _finalized;
    ~Finalizable() => ++_finalized;
  }

  // Separate, never inlined methods: no local or register of the test itself may keep the target alive.
  [MethodImpl(MethodImplOptions.NoInlining)]
  private static WeakReference<Finalizable> _CreateUnreferenced(bool trackResurrection) => new(new(), trackResurrection);

  [MethodImpl(MethodImplOptions.NoInlining)]
  private static bool _IsAlive(WeakReference<Finalizable> reference) => reference.TryGetTarget(out _);

  [MethodImpl(MethodImplOptions.NoInlining)]
  private static void _Collect() {
    GC.Collect();
    GC.WaitForPendingFinalizers();
  }

  #endregion

  #region Serialization

#pragma warning disable SYSLIB0050, SYSLIB0051 // the type is serializable on every framework, formatter or not

  [Test]
  [Category("HappyPath")]
  [TestCase(false)]
  [TestCase(true)]
  public void WeakReference_GetObjectData_RoundTripsTheTarget(bool trackResurrection) {
    var target = new string('x', 3);
    var info = new SerializationInfo(typeof(WeakReference<string>), new FormatterConverter());
    new WeakReference<string>(target, trackResurrection).GetObjectData(info, default);

    Assert.That(info.MemberCount, Is.EqualTo(2));
    Assert.That(info.GetValue("TrackedObject", typeof(string)), Is.SameAs(target));
    Assert.That(info.GetBoolean("TrackResurrection"), Is.EqualTo(trackResurrection));

    var constructor = typeof(WeakReference<string>).GetConstructor(
      BindingFlags.Instance | BindingFlags.NonPublic,
      null,
      new[] { typeof(SerializationInfo), typeof(StreamingContext) },
      null
    );
    Assert.That(constructor, Is.Not.Null);

    var copy = (WeakReference<string>)constructor.Invoke(new object[] { info, default(StreamingContext) });
    Assert.That(copy.TryGetTarget(out var actual), Is.True);
    Assert.That(actual, Is.SameAs(target));
    GC.KeepAlive(target);
  }

  [Test]
  [Category("Exception")]
  public void WeakReference_GetObjectData_NullInfo_ThrowsArgumentNullException() {
    var exception = Assert.Throws<ArgumentNullException>(() => new WeakReference<string>("x").GetObjectData(null, default));
    Assert.That(exception.ParamName, Is.EqualTo("info"));
  }

#pragma warning restore SYSLIB0050, SYSLIB0051

  #endregion

}
