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
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace Backports.Tests;

[TestFixture]
[Category("Unit")]
[Category("Backports")]
[Category("Directory")]
public class DirectoryEnumerationOptionsTests {

  private static readonly string[] _FILES = [".hidden.txt", "a.txt", "B.TXT", "noDot", "sub/c.txt", "sub/deep/d.txt", ".secret/e.txt"];
  private static readonly string[] _DIRECTORIES = ["sub", "sub/deep", ".secret"];
  private static readonly string[] _HIDDEN = [".hidden.txt", ".secret"];

  private string _root;

  [SetUp]
  public void SetUp() {
    this._root = Path.Combine(Path.GetTempPath(), "DirectoryEnumerationOptionsTests_" + Guid.NewGuid().ToString("N"));
    foreach (var directory in _DIRECTORIES)
      Directory.CreateDirectory(this._Full(directory));

    foreach (var file in _FILES)
      File.WriteAllText(this._Full(file), file);

    // hidden by its name on Unix, by its attribute on Windows
    foreach (var hidden in _HIDDEN)
      File.SetAttributes(this._Full(hidden), File.GetAttributes(this._Full(hidden)) | FileAttributes.Hidden);
  }

  [TearDown]
  public void TearDown() {
    if (!Directory.Exists(this._root))
      return;

    foreach (var hidden in _HIDDEN)
      File.SetAttributes(this._Full(hidden), File.GetAttributes(this._Full(hidden)) & ~FileAttributes.Hidden);

    Directory.Delete(this._root, true);
  }

  private string _Full(string relative) => Path.Combine(this._root, relative.Replace('/', Path.DirectorySeparatorChar));

  private string[] _All(params string[] relative) => relative.Select(this._Full).ToArray();

  private DirectoryInfo _Info => new(this._root);

  private static IEnumerable<string> _Names<TInfo>(IEnumerable<TInfo> infos) where TInfo : FileSystemInfo => infos.Select(i => i.FullName);

  [Test]
  [Category("HappyPath")]
  public void Enumerate_DefaultOptions_SkipsHiddenEntriesOfTheTopLevel() {
    EnumerationOptions options = new();
    var files = this._All("a.txt", "B.TXT", "noDot");
    var directories = this._All("sub");
    Assert.That(Directory.EnumerateFiles(this._root, "*", options), Is.EquivalentTo(files));
    Assert.That(Directory.GetFiles(this._root, "*", options), Is.EquivalentTo(files));
    Assert.That(Directory.EnumerateDirectories(this._root, "*", options), Is.EquivalentTo(directories));
    Assert.That(Directory.GetDirectories(this._root, "*", options), Is.EquivalentTo(directories));
    Assert.That(Directory.EnumerateFileSystemEntries(this._root, "*", options), Is.EquivalentTo(files.Concat(directories)));
    Assert.That(Directory.GetFileSystemEntries(this._root, "*", options), Is.EquivalentTo(files.Concat(directories)));
  }

  [Test]
  [Category("HappyPath")]
  public void InfoEnumerate_DefaultOptions_SkipsHiddenEntriesOfTheTopLevel() {
    EnumerationOptions options = new();
    var files = this._All("a.txt", "B.TXT", "noDot");
    var directories = this._All("sub");
    Assert.That(_Names(this._Info.EnumerateFiles("*", options)), Is.EquivalentTo(files));
    Assert.That(_Names(this._Info.GetFiles("*", options)), Is.EquivalentTo(files));
    Assert.That(_Names(this._Info.EnumerateDirectories("*", options)), Is.EquivalentTo(directories));
    Assert.That(_Names(this._Info.GetDirectories("*", options)), Is.EquivalentTo(directories));
    Assert.That(_Names(this._Info.EnumerateFileSystemInfos("*", options)), Is.EquivalentTo(files.Concat(directories)));
    Assert.That(_Names(this._Info.GetFileSystemInfos("*", options)), Is.EquivalentTo(files.Concat(directories)));
  }

  [Test]
  [Category("HappyPath")]
  public void Enumerate_Recursive_DescendsIntoDirectoriesThatDoNotMatchButNotIntoSkippedOnes() {
    EnumerationOptions options = new() { RecurseSubdirectories = true, MatchCasing = MatchCasing.CaseSensitive };
    Assert.That(Directory.EnumerateFiles(this._root, "?.txt", options), Is.EquivalentTo(this._All("a.txt", "sub/c.txt", "sub/deep/d.txt")));
    Assert.That(Directory.EnumerateDirectories(this._root, "deep", options), Is.EquivalentTo(this._All("sub/deep")));
  }

  [Test]
  [Category("HappyPath")]
  public void Enumerate_NoAttributesToSkip_ReturnsEverything() {
    EnumerationOptions options = new() { RecurseSubdirectories = true, AttributesToSkip = 0 };
    Assert.That(Directory.EnumerateFiles(this._root, "*", options), Is.EquivalentTo(this._All(_FILES)));
    Assert.That(Directory.EnumerateDirectories(this._root, "*", options), Is.EquivalentTo(this._All(_DIRECTORIES)));
    Assert.That(_Names(this._Info.EnumerateFileSystemInfos("*", options)), Is.EquivalentTo(this._All(_FILES).Concat(this._All(_DIRECTORIES))));
  }

  [Test]
  [Category("EdgeCase")]
  public void Enumerate_DirectoriesSkipped_DoesNotDescend() {
    EnumerationOptions options = new() { RecurseSubdirectories = true, AttributesToSkip = FileAttributes.Directory };
    Assert.That(Directory.EnumerateFileSystemEntries(this._root, "*", options), Is.EquivalentTo(this._All(".hidden.txt", "a.txt", "B.TXT", "noDot")));
  }

  [Test]
  [Category("HappyPath")]
  public void Enumerate_MatchCasing_DecidesAboutCasing() {
    Assert.That(Directory.EnumerateFiles(this._root, "?.txt", new EnumerationOptions { MatchCasing = MatchCasing.CaseInsensitive }), Is.EquivalentTo(this._All("a.txt", "B.TXT")));
    Assert.That(Directory.EnumerateFiles(this._root, "?.txt", new EnumerationOptions { MatchCasing = MatchCasing.CaseSensitive }), Is.EquivalentTo(this._All("a.txt")));
  }

  [Test]
  [Category("HappyPath")]
  public void Enumerate_MatchType_DecidesAboutDosRules() {
    EnumerationOptions simple = new() { MatchType = MatchType.Simple };
    EnumerationOptions win32 = new() { MatchType = MatchType.Win32 };
    Assert.That(Directory.EnumerateFiles(this._root, "*.*", simple), Is.EquivalentTo(this._All("a.txt", "B.TXT")));
    Assert.That(Directory.EnumerateFiles(this._root, "*.*", win32), Is.EquivalentTo(this._All("a.txt", "B.TXT", "noDot")));
    Assert.That(Directory.EnumerateFiles(this._root, "*.", win32), Is.EquivalentTo(this._All("noDot")));
    Assert.That(Directory.EnumerateFiles(this._root, "noDot??", simple), Is.Empty);
    Assert.That(Directory.EnumerateFiles(this._root, "noDot??", win32), Is.EquivalentTo(this._All("noDot")));
  }

  [Test]
  [Category("EdgeCase")]
  public void Enumerate_EmptyPattern_MatchesNothingUnlessWin32() {
    Assert.That(Directory.EnumerateFiles(this._root, string.Empty, new EnumerationOptions()), Is.Empty);
    Assert.That(Directory.EnumerateFiles(this._root, string.Empty, new EnumerationOptions { MatchType = MatchType.Win32 }).Count(), Is.EqualTo(3));
  }

  [Test]
  [Category("EdgeCase")]
  public void Enumerate_ReturnSpecialDirectories_ReturnsThemForEachDirectory() {
    EnumerationOptions options = new() { RecurseSubdirectories = true, ReturnSpecialDirectories = true };
    Assert.That(
      Directory.EnumerateDirectories(this._root, "*", options),
      Is.EquivalentTo(
        this._All("sub", "sub/deep")
          .Concat(new[] { this._root, this._Full("sub"), this._Full("sub/deep") }.SelectMany(d => new[] { d + Path.DirectorySeparatorChar + ".", d + Path.DirectorySeparatorChar + ".." }))
      )
    );
    Assert.That(Directory.EnumerateFiles(this._root, "*", options).Count(), Is.EqualTo(5));
  }

  [Test]
  [Category("EdgeCase")]
  public void Enumerate_DirectoryInPattern_SearchesThatDirectory() {
    var pattern = "sub" + Path.DirectorySeparatorChar + "*.txt";
    EnumerationOptions options = new() { RecurseSubdirectories = true };
    Assert.That(Directory.EnumerateFiles(this._root, pattern, new EnumerationOptions()), Is.EquivalentTo(this._All("sub/c.txt")));
    Assert.That(_Names(this._Info.EnumerateFiles(pattern, options)), Is.EquivalentTo(this._All("sub/c.txt", "sub/deep/d.txt")));
  }

  [Test]
  [Category("EdgeCase")]
  public void Enumerate_RelativePath_ReturnsRelativePathsEvenIfTheCurrentDirectoryChanges() {
    var separator = Path.DirectorySeparatorChar;
    var before = Directory.GetCurrentDirectory();
    IEnumerable<string> files;
    try {
      Directory.SetCurrentDirectory(this._root);
      files = Directory.EnumerateFiles("sub" + separator, "*", new EnumerationOptions { RecurseSubdirectories = true });
    } finally {
      Directory.SetCurrentDirectory(before);
    }

    Assert.That(files, Is.EquivalentTo(new[] { $"sub{separator}c.txt", $"sub{separator}deep{separator}d.txt" }));
  }

  [Test]
  [Category("EdgeCase")]
  public void Enumerate_EnumeratedAgain_ReadsTheDirectoryAgain() {
    var files = Directory.EnumerateFiles(this._root, "*", new EnumerationOptions { RecurseSubdirectories = true });
    Assert.That(files.Take(1).Count(), Is.EqualTo(1));
    Assert.That(files.Count(), Is.EqualTo(5));

    File.WriteAllText(this._Full("later.txt"), string.Empty);
    Assert.That(files.Count(), Is.EqualTo(6));
  }

  [Test]
  [Category("EdgeCase")]
  public void Enumerate_DirectoryDeletedMeanwhile_IsLeftOut() {
    EnumerationOptions options = new() { RecurseSubdirectories = true };
    List<string> directories = [];
    foreach (var directory in Directory.EnumerateDirectories(this._root, "sub", options)) {
      directories.Add(directory);
      File.Delete(this._Full("sub/deep/d.txt"));
      Directory.Delete(this._Full("sub/deep"));
    }

    Assert.That(directories, Is.EqualTo(this._All("sub")));
  }

  [Test]
  [Category("Exception")]
  public void Enumerate_NullArgument_ThrowsBeforeEnumerating() {
    EnumerationOptions options = new();
    Assert.That(Assert.Throws<ArgumentNullException>(() => Directory.EnumerateFiles(null, "*", options)).ParamName, Is.EqualTo("path"));
    Assert.That(Assert.Throws<ArgumentNullException>(() => Directory.EnumerateDirectories(this._root, null, options)).ParamName, Is.EqualTo("searchPattern"));
    Assert.That(Assert.Throws<ArgumentNullException>(() => this._Info.EnumerateFiles(null, options)).ParamName, Is.EqualTo("searchPattern"));

    // .NET Core 3.1 throws a NullReferenceException, later versions an ArgumentNullException
    Assert.Catch(() => Directory.EnumerateFileSystemEntries(this._root, "*", (EnumerationOptions)null));
    Assert.Catch(() => this._Info.GetFileSystemInfos("*", (EnumerationOptions)null));
  }

  [Test]
  [Category("Exception")]
  public void Enumerate_WrongArgument_ThrowsBeforeEnumerating() {
    EnumerationOptions options = new();
    Assert.Throws<ArgumentException>(() => Directory.EnumerateFiles(string.Empty, "*", options));
    Assert.Throws<ArgumentException>(() => Directory.EnumerateFiles(this._root, this._Full("*.txt"), options));
    Assert.Throws<ArgumentException>(() => this._Info.EnumerateFiles("a\0", options));
    Assert.Throws<ArgumentOutOfRangeException>(() => Directory.EnumerateFiles(this._root, "*", new EnumerationOptions { MatchType = (MatchType)2 }));
  }

  [Test]
  [Category("Exception")]
  public void Enumerate_MissingDirectory_ThrowsBeforeEnumerating() {
    EnumerationOptions options = new() { RecurseSubdirectories = true };
    var missing = this._Full("missing");
    Assert.Throws<DirectoryNotFoundException>(() => Directory.EnumerateFiles(missing, "*", options));
    Assert.Throws<DirectoryNotFoundException>(() => new DirectoryInfo(missing).EnumerateFileSystemInfos("*", options));
  }

}
