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
using System.Globalization;
using System.Reflection;
using System.Runtime.Serialization;
using System.Threading;
using NUnit.Framework;

namespace Backports.Tests;

[TestFixture]
[NonParallelizable]
[Category("Unit")]
[Category("Backports")]
[Category("CultureInfo")]
[Category("CultureSensitive")]
public class CultureInfoTests {

  private sealed class NamedCulture(string name) : CultureInfo("en-US") {
    public override string Name => name;
  }

  private CultureInfo _culture;
  private CultureInfo _uiCulture;

  [SetUp]
  public void SetUp() {
    this._culture = CultureInfo.DefaultThreadCurrentCulture;
    this._uiCulture = CultureInfo.DefaultThreadCurrentUICulture;
    CultureInfo.DefaultThreadCurrentCulture = null;
    CultureInfo.DefaultThreadCurrentUICulture = null;
  }

  [TearDown]
  public void TearDown() {
    CultureInfo.DefaultThreadCurrentCulture = this._culture;
    CultureInfo.DefaultThreadCurrentUICulture = this._uiCulture;
  }

  /// <summary>Starts a thread that does not take over the culture of the calling one, as later frameworks do.</summary>
  private static Thread _Start(ThreadStart action) {
    var result = new Thread(action) { IsBackground = true };
    var flow = ExecutionContext.IsFlowSuppressed() ? default(AsyncFlowControl?) : ExecutionContext.SuppressFlow();
    try {
      result.Start();
    } finally {
      flow?.Undo();
    }

    return result;
  }

  private static string _OnNewThread(Func<string> getter) {
    string result = null;
    _Start(() => result = getter()).Join();
    return result;
  }

  private static string _NewCulture() => _OnNewThread(() => CultureInfo.CurrentCulture.Name);
  private static string _NewUICulture() => _OnNewThread(() => CultureInfo.CurrentUICulture.Name);

  #region DefaultThreadCurrentCulture

  [Test]
  [Category("HappyPath")]
  [TestCase("de-DE", "1,5")]
  [TestCase("en-US", "1.5")]
  [TestCase("", "1.5")]
  public void DefaultThreadCurrentCulture_Set_IsUsedByNewThreads(string name, string expected) {
    var culture = new CultureInfo(name, false);
    var uiCulture = _NewUICulture();

    CultureInfo.DefaultThreadCurrentCulture = culture;

    Assert.That(CultureInfo.DefaultThreadCurrentCulture, Is.SameAs(culture));
    Assert.That(_NewCulture(), Is.EqualTo(name));
    Assert.That(_OnNewThread(() => 1.5.ToString()), Is.EqualTo(expected));
    Assert.That(CultureInfo.DefaultThreadCurrentUICulture, Is.Null);
    Assert.That(_NewUICulture(), Is.EqualTo(uiCulture));
  }

  [Test]
  [Category("EdgeCase")]
  public void DefaultThreadCurrentCulture_Null_RestoresTheUserDefault() {
    var before = _NewCulture();
    CultureInfo.DefaultThreadCurrentCulture = new("ja-JP");
    Assert.That(_NewCulture(), Is.EqualTo("ja-JP"));

    CultureInfo.DefaultThreadCurrentCulture = null;

    Assert.That(CultureInfo.DefaultThreadCurrentCulture, Is.Null);
    Assert.That(_NewCulture(), Is.EqualTo(before));
  }

  [Test]
  [Category("EdgeCase")]
  public void DefaultThreadCurrentCulture_RunningThreads_ChangeOnlyWithoutOwnCulture() {
    string without = null, with = null;
    using var ready = new ManualResetEvent(false);
    using var changed = new ManualResetEvent(false);
    var first = _Start(() => {
      changed.WaitOne();
      without = CultureInfo.CurrentCulture.Name;
    });
    var second = _Start(() => {
      Thread.CurrentThread.CurrentCulture = new("fr-FR");
      ready.Set();
      changed.WaitOne();
      with = CultureInfo.CurrentCulture.Name;
    });

    ready.WaitOne();
    CultureInfo.DefaultThreadCurrentCulture = new("ja-JP");
    changed.Set();
    first.Join();
    second.Join();

    Assert.That(without, Is.EqualTo("ja-JP"));
    Assert.That(with, Is.EqualTo("fr-FR"));
  }

  [Test]
  [Category("EdgeCase")]
  public void DefaultThreadCurrentCulture_Neutral_FollowsTheRunningFramework() {
    var neutral = new CultureInfo("de");
#if NETFRAMEWORK
    // .NET Core 3.1 reports 3.1 here, so the number alone does not tell the runtime of .NET Framework 2.0 and 3.5
    if (Environment.Version.Major < 4) {
      Assert.Throws<NotSupportedException>(() => CultureInfo.DefaultThreadCurrentCulture = neutral);
      Assert.That(CultureInfo.DefaultThreadCurrentCulture, Is.Null);
      return;
    }
#endif

    CultureInfo.DefaultThreadCurrentCulture = neutral;
    Assert.That(_NewCulture(), Is.EqualTo("de"));
  }

  #endregion

  #region DefaultThreadCurrentUICulture

  [Test]
  [Category("HappyPath")]
  [TestCase("de-DE")]
  [TestCase("de")]
  [TestCase("")]
  public void DefaultThreadCurrentUICulture_Set_IsUsedByNewThreads(string name) {
    var before = _NewUICulture();
    var formats = _NewCulture();
    var culture = new CultureInfo(name);

    CultureInfo.DefaultThreadCurrentUICulture = culture;

    Assert.That(CultureInfo.DefaultThreadCurrentUICulture, Is.SameAs(culture));
    Assert.That(_NewUICulture(), Is.EqualTo(name));
    Assert.That(CultureInfo.DefaultThreadCurrentCulture, Is.Null);
    Assert.That(_NewCulture(), Is.EqualTo(formats));

    CultureInfo.DefaultThreadCurrentUICulture = null;

    Assert.That(CultureInfo.DefaultThreadCurrentUICulture, Is.Null);
    Assert.That(_NewUICulture(), Is.EqualTo(before));
  }

  [Test]
  [Category("Exception")]
  [TestCase("a/b")]
  [TestCase("a b")]
  [TestCase("a.b")]
  public void DefaultThreadCurrentUICulture_NameUnfitForResources_ThrowsAndKeepsTheValue(string name) {
    var culture = new CultureInfo("fr-FR");
    CultureInfo.DefaultThreadCurrentUICulture = culture;

    var exception = Assert.Catch<Exception>(() => CultureInfo.DefaultThreadCurrentUICulture = new NamedCulture(name));

    Assert.That(exception, Is.TypeOf<ArgumentException>());
    Assert.That(CultureInfo.DefaultThreadCurrentUICulture, Is.SameAs(culture));
  }

  [Test]
  [Category("EdgeCase")]
  [TestCase("")]
  [TestCase("my-Own_1")]
  public void DefaultThreadCurrentUICulture_DerivedCultureWithFitName_IsTaken(string name) {
    var culture = new NamedCulture(name);
    CultureInfo.DefaultThreadCurrentUICulture = culture;
    Assert.That(CultureInfo.DefaultThreadCurrentUICulture, Is.SameAs(culture));
  }

  #endregion

  #region CultureNotFoundException

  [Test]
  [Category("HappyPath")]
  public void CultureNotFoundException_WithName_ReportsIt() {
    var exception = new CultureNotFoundException("culture", "xx-Wrong", "Unknown.");

    Assert.That(exception, Is.InstanceOf<ArgumentException>());
    Assert.That(exception.ParamName, Is.EqualTo("culture"));
    Assert.That(exception.InvalidCultureName, Is.EqualTo("xx-Wrong"));
    Assert.That(exception.InvalidCultureId, Is.Null);
    Assert.That(exception.Message, Does.StartWith("Unknown."));
    Assert.That(exception.Message, Does.Contain("xx-Wrong"));
  }

  [Test]
  [Category("HappyPath")]
  public void CultureNotFoundException_WithId_ReportsIt() {
    var inner = new InvalidOperationException();
    var exception = new CultureNotFoundException("Unknown.", 4660, inner);

    Assert.That(exception.InnerException, Is.SameAs(inner));
    Assert.That(exception.InvalidCultureName, Is.Null);
    Assert.That(exception.InvalidCultureId, Is.EqualTo(4660));
    Assert.That(exception.Message, Does.Contain("4660 (0x1234)"));
  }

  [Test]
  [Category("EdgeCase")]
  public void CultureNotFoundException_WithoutCulture_HasOnlyTheMessage() {
    Assert.That(new CultureNotFoundException().Message, Is.Not.Empty);
    Assert.That(new CultureNotFoundException("Unknown.").Message, Is.EqualTo("Unknown."));
    Assert.That(new CultureNotFoundException("Unknown.").InvalidCultureId, Is.Null);
    Assert.That(new CultureNotFoundException("Unknown.").InvalidCultureName, Is.Null);
  }

  [Test]
  [Category("HappyPath")]
  public void CultureNotFoundException_Serialized_KeepsTheCulture() {
#pragma warning disable SYSLIB0050, SYSLIB0051
    var constructor = typeof(CultureNotFoundException).GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic, null, [typeof(SerializationInfo), typeof(StreamingContext)], null);
    foreach (var source in new[] { new CultureNotFoundException("p", "xx", "m"), new CultureNotFoundException("p", 7, "m") }) {
      var info = new SerializationInfo(typeof(CultureNotFoundException), new FormatterConverter());
      source.GetObjectData(info, default);
      var copy = (CultureNotFoundException)constructor.Invoke([info, default(StreamingContext)]);

      Assert.That(copy.InvalidCultureName, Is.EqualTo(source.InvalidCultureName));
      Assert.That(copy.InvalidCultureId, Is.EqualTo(source.InvalidCultureId));
      Assert.That(copy.Message, Is.EqualTo(source.Message));
    }
#pragma warning restore SYSLIB0050, SYSLIB0051
  }

  #endregion

}
