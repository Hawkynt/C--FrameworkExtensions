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
using System.Threading;
using NUnit.Framework;

namespace Backports.Tests;

[TestFixture]
[Category("Unit")]
[Category("Backports")]
[Category("Environment")]
public class EnvironmentTests {

  #region Environment.TickCount64

  [Test]
  [Category("HappyPath")]
  public void TickCount64_ReturnsPositiveValue() {
    var ticks = Environment.TickCount64;
    Assert.That(ticks, Is.GreaterThan(0));
  }

  [Test]
  [Category("HappyPath")]
  public void TickCount64_Increases_OverTime() {
    var ticks1 = Environment.TickCount64;
    Thread.Sleep(50);
    var ticks2 = Environment.TickCount64;
    Assert.That(ticks2, Is.GreaterThan(ticks1));
  }

  [Test]
  [Category("HappyPath")]
  public void TickCount64_ReturnsMilliseconds() {
    var ticks1 = Environment.TickCount64;
    Thread.Sleep(100);
    var ticks2 = Environment.TickCount64;
    var elapsed = ticks2 - ticks1;
    Assert.That(elapsed, Is.GreaterThanOrEqualTo(80));
    Assert.That(elapsed, Is.LessThan(300));
  }

  #endregion

  #region Environment.ProcessId

  [Test]
  [Category("HappyPath")]
  public void ProcessId_ReturnsPositiveValue() {
    var id = Environment.ProcessId;
    Assert.That(id, Is.GreaterThan(0));
  }

  [Test]
  [Category("HappyPath")]
  public void ProcessId_ReturnsConsistentValue() {
    var id1 = Environment.ProcessId;
    var id2 = Environment.ProcessId;
    Assert.That(id1, Is.EqualTo(id2));
  }

  [Test]
  [Category("HappyPath")]
  public void ProcessId_MatchesDiagnostics() {
    using var process = System.Diagnostics.Process.GetCurrentProcess();
    var expected = process.Id;
    var actual = Environment.ProcessId;
    Assert.That(actual, Is.EqualTo(expected));
  }

  #endregion

  #region Environment.ProcessPath

  [Test]
  [Category("HappyPath")]
  public void ProcessPath_ReturnsNonEmptyString() {
    var path = Environment.ProcessPath;
    Assert.That(path, Is.Not.Null.And.Not.Empty);
  }

  [Test]
  [Category("HappyPath")]
  public void ProcessPath_ReturnsExistingFile() {
    var path = Environment.ProcessPath;
    Assert.That(System.IO.File.Exists(path), Is.True, $"Path does not exist: {path}");
  }

  [Test]
  [Category("HappyPath")]
  public void ProcessPath_ReturnsConsistentValue() {
    var path1 = Environment.ProcessPath;
    var path2 = Environment.ProcessPath;
    Assert.That(path1, Is.EqualTo(path2));
  }

  #endregion

  #region Environment.CurrentManagedThreadId

  [Test]
  [Category("HappyPath")]
  public void CurrentManagedThreadId_ReturnsPositiveValue() {
    var id = Environment.CurrentManagedThreadId;
    Assert.That(id, Is.GreaterThan(0));
  }

  [Test]
  [Category("HappyPath")]
  public void CurrentManagedThreadId_ReturnsConsistentValueOnSameThread() {
    var id1 = Environment.CurrentManagedThreadId;
    var id2 = Environment.CurrentManagedThreadId;
    Assert.That(id1, Is.EqualTo(id2));
  }

  [Test]
  [Category("HappyPath")]
  public void CurrentManagedThreadId_MatchesThreadCurrentManagedThreadId() {
    var expected = Thread.CurrentThread.ManagedThreadId;
    var actual = Environment.CurrentManagedThreadId;
    Assert.That(actual, Is.EqualTo(expected));
  }

  [Test]
  [Category("HappyPath")]
  public void CurrentManagedThreadId_DifferentOnDifferentThreads() {
    var mainThreadId = Environment.CurrentManagedThreadId;
    var otherThreadId = 0;

    var thread = new Thread(() => otherThreadId = Environment.CurrentManagedThreadId);
    thread.Start();
    thread.Join();

    Assert.That(otherThreadId, Is.GreaterThan(0));
    Assert.That(otherThreadId, Is.Not.EqualTo(mainThreadId));
  }

  #endregion

  #region Environment.SpecialFolder

  private static bool _RunsOnWindows => Environment.OSVersion.Platform == PlatformID.Win32NT;

  [Test]
  [Category("HappyPath")]
  public void SpecialFolder_MembersOfFramework40_HaveTheirValues() {
    Assert.That((int)Environment.SpecialFolder.MyVideos, Is.EqualTo(0x0E));
    Assert.That((int)Environment.SpecialFolder.NetworkShortcuts, Is.EqualTo(0x13));
    Assert.That((int)Environment.SpecialFolder.Fonts, Is.EqualTo(0x14));
    Assert.That((int)Environment.SpecialFolder.CommonStartMenu, Is.EqualTo(0x16));
    Assert.That((int)Environment.SpecialFolder.CommonPrograms, Is.EqualTo(0x17));
    Assert.That((int)Environment.SpecialFolder.CommonStartup, Is.EqualTo(0x18));
    Assert.That((int)Environment.SpecialFolder.CommonDesktopDirectory, Is.EqualTo(0x19));
    Assert.That((int)Environment.SpecialFolder.PrinterShortcuts, Is.EqualTo(0x1B));
    Assert.That((int)Environment.SpecialFolder.Windows, Is.EqualTo(0x24));
    Assert.That((int)Environment.SpecialFolder.UserProfile, Is.EqualTo(0x28));
    Assert.That((int)Environment.SpecialFolder.SystemX86, Is.EqualTo(0x29));
    Assert.That((int)Environment.SpecialFolder.ProgramFilesX86, Is.EqualTo(0x2A));
    Assert.That((int)Environment.SpecialFolder.CommonProgramFilesX86, Is.EqualTo(0x2C));
    Assert.That((int)Environment.SpecialFolder.CommonTemplates, Is.EqualTo(0x2D));
    Assert.That((int)Environment.SpecialFolder.CommonDocuments, Is.EqualTo(0x2E));
    Assert.That((int)Environment.SpecialFolder.CommonAdminTools, Is.EqualTo(0x2F));
    Assert.That((int)Environment.SpecialFolder.AdminTools, Is.EqualTo(0x30));
    Assert.That((int)Environment.SpecialFolder.CommonMusic, Is.EqualTo(0x35));
    Assert.That((int)Environment.SpecialFolder.CommonPictures, Is.EqualTo(0x36));
    Assert.That((int)Environment.SpecialFolder.CommonVideos, Is.EqualTo(0x37));
    Assert.That((int)Environment.SpecialFolder.Resources, Is.EqualTo(0x38));
    Assert.That((int)Environment.SpecialFolder.LocalizedResources, Is.EqualTo(0x39));
    Assert.That((int)Environment.SpecialFolder.CommonOemLinks, Is.EqualTo(0x3A));
    Assert.That((int)Environment.SpecialFolder.CDBurning, Is.EqualTo(0x3B));
  }

  [Test]
  [Category("HappyPath")]
  public void SpecialFolderOption_Members_HaveTheirValues() {
    Assert.That((int)Environment.SpecialFolderOption.None, Is.EqualTo(0));
    Assert.That((int)Environment.SpecialFolderOption.DoNotVerify, Is.EqualTo(0x4000));
    Assert.That((int)Environment.SpecialFolderOption.Create, Is.EqualTo(0x8000));
  }

  [Test]
  [Category("HappyPath")]
  public void GetFolderPath_FoldersWithAnEnvironmentVariable_MatchIt() {
    if (!_RunsOnWindows)
      Assert.Ignore("Only Windows names these folders in the environment");

    Assert.That(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), Is.EqualTo(Environment.GetEnvironmentVariable("USERPROFILE")).IgnoreCase);
    Assert.That(Environment.GetFolderPath(Environment.SpecialFolder.Windows), Is.EqualTo(Environment.GetEnvironmentVariable("windir")).IgnoreCase);
    Assert.That(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), Is.EqualTo(Environment.GetEnvironmentVariable("windir") + @"\Fonts").IgnoreCase);
  }

  [Test]
  [Category("HappyPath")]
  public void GetFolderPath_UserProfile_IsAnExistingDirectory()
    => Assert.That(System.IO.Directory.Exists(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)), Is.True);

  [Test]
  [Category("EdgeCase")]
  public void GetFolderPath_EveryDefinedFolder_IsAcceptedWithEveryOption() {
    for (var i = -1; i <= 0x40; ++i) {
      var folder = (Environment.SpecialFolder)i;
      var isDefined = i is 0x00 or 0x02 or 0x05 or 0x06 or 0x07 or 0x08 or 0x09 or 0x0B or 0x0D or 0x0E or 0x10 or 0x11
        or >= 0x13 and <= 0x1C or >= 0x20 and <= 0x30 or >= 0x35 and <= 0x3B;

      if (!isDefined) {
        Assert.That(() => Environment.GetFolderPath(folder, Environment.SpecialFolderOption.None), Throws.InstanceOf<ArgumentException>(), $"0x{i:X}");
        Assert.That(() => Environment.GetFolderPath(folder, Environment.SpecialFolderOption.DoNotVerify), Throws.InstanceOf<ArgumentException>(), $"0x{i:X}");
        continue;
      }

      Assert.That(Environment.GetFolderPath(folder, Environment.SpecialFolderOption.None), Is.Not.Null, $"0x{i:X}");
      Assert.That(Environment.GetFolderPath(folder, Environment.SpecialFolderOption.DoNotVerify), Is.Not.Null, $"0x{i:X}");
    }
  }

  [Test]
  [Category("HappyPath")]
  public void GetFolderPath_WithoutOption_EqualsOptionNone() {
    Assert.That(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.None), Is.EqualTo(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)));
    Assert.That(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile, Environment.SpecialFolderOption.None), Is.EqualTo(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)));
  }

  [Test]
  [Category("HappyPath")]
  public void GetFolderPath_DoNotVerify_NamesTheFolder() {
    if (!_RunsOnWindows)
      Assert.Ignore("Other systems have no such folder");

    Assert.That(Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments, Environment.SpecialFolderOption.DoNotVerify), Is.Not.Empty);
  }

  [Test]
  [Category("Exception")]
  public void GetFolderPath_UndefinedOption_Throws() {
    var both = Environment.SpecialFolderOption.Create | Environment.SpecialFolderOption.DoNotVerify;
    Assert.That(() => Environment.GetFolderPath(Environment.SpecialFolder.UserProfile, both), Throws.InstanceOf<ArgumentException>());
    Assert.That(() => Environment.GetFolderPath(Environment.SpecialFolder.Desktop, both + 1), Throws.InstanceOf<ArgumentException>());
  }

  [Test]
  [Category("HappyPath")]
  public void SpecialFolder_NewMembers_MixWithTheOlderOnes() {
    foreach (var wantsProfile in new[] { false, true }) {
      var folder = wantsProfile ? Environment.SpecialFolder.UserProfile : Environment.SpecialFolder.LocalApplicationData;
      Assert.That(folder == Environment.SpecialFolder.UserProfile, Is.EqualTo(wantsProfile));
      Assert.That(folder != Environment.SpecialFolder.LocalApplicationData, Is.EqualTo(wantsProfile));
      Assert.That(folder.Equals(Environment.SpecialFolder.UserProfile), Is.EqualTo(wantsProfile));
      Assert.That(folder.ToString(), Is.EqualTo(wantsProfile ? "UserProfile" : "LocalApplicationData"));
      Assert.That(
        Environment.GetFolderPath(folder),
        Is.EqualTo(wantsProfile ? Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) : Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData))
      );
    }
  }

  [Test]
  [Category("EdgeCase")]
  public void SpecialFolder_NewMember_CastsToTheEnumAndBack() {
    var folder = (Environment.SpecialFolder)Environment.SpecialFolder.Fonts;
    Assert.That((int)folder, Is.EqualTo(0x14));
    Assert.That(folder == Environment.SpecialFolder.Fonts, Is.True);
    Assert.That(Environment.GetFolderPath(folder, Environment.SpecialFolderOption.None), Is.EqualTo(Environment.GetFolderPath(Environment.SpecialFolder.Fonts)));
  }

  #endregion

}
