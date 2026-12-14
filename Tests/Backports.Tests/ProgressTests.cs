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
using System.Threading;
using NUnit.Framework;

namespace Backports.Tests;

[TestFixture]
[Category("Unit")]
[Category("Backports")]
[Category("Progress")]
public class ProgressTests {

  private sealed class RecordingProgress : IProgress<int> {
    public readonly List<int> Values = new();
    public void Report(int value) => this.Values.Add(value);
  }

  [Test]
  [Category("HappyPath")]
  public void IProgress_CustomImplementation_ReceivesReportedValues() {
    var progress = new RecordingProgress();
    IProgress<int> sink = progress;
    sink.Report(1);
    sink.Report(2);
    Assert.That(progress.Values, Is.EqualTo(new[] { 1, 2 }));
  }

  [Test]
  [Category("HappyPath")]
  public void Progress_Report_InvokesHandlerWithValue() {
    using var reported = new ManualResetEvent(false);
    var received = 0;
    IProgress<int> progress = new Progress<int>(value => {
      received = value;
      reported.Set();
    });

    progress.Report(42);

    Assert.That(reported.WaitOne(TimeSpan.FromSeconds(10)), Is.True);
    Assert.That(received, Is.EqualTo(42));
  }

  [Test]
  [Category("HappyPath")]
  public void Progress_WithoutHandler_ReportDoesNotThrow() {
    IProgress<string> progress = new Progress<string>();
    Assert.DoesNotThrow(() => progress.Report("ignored"));
  }

  [Test]
  [Category("Exception")]
  public void Progress_NullHandler_Throws()
    => Assert.Throws<ArgumentNullException>(() => _ = new Progress<int>(null!));
}
