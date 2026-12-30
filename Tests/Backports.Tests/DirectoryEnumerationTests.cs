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
public class DirectoryEnumerationTests {

  private static readonly string[] _ALL_FILES = ["a.txt", "b.dat", "sub/c.txt", "sub/deep/d.txt"];
  private static readonly string[] _TEXT_FILES = ["a.txt", "sub/c.txt", "sub/deep/d.txt"];
  private static readonly string[] _ALL_DIRECTORIES = ["empty", "sub", "sub/deep"];

  private string _root;

  [SetUp]
  public void SetUp() {
    this._root = Path.Combine(Path.GetTempPath(), "DirectoryEnumerationTests_" + Guid.NewGuid().ToString("N"));
    foreach (var directory in _ALL_DIRECTORIES)
      Directory.CreateDirectory(this._Full(directory));

    foreach (var file in _ALL_FILES)
      File.WriteAllText(this._Full(file), file);
  }

  [TearDown]
  public void TearDown() {
    if (Directory.Exists(this._root))
      Directory.Delete(this._root, true);
  }

  private string _Full(string relative) => Path.Combine(this._root, relative.Replace('/', Path.DirectorySeparatorChar));

  private string[] _Full(IEnumerable<string> relative) => relative.Select(this._Full).ToArray();

  private DirectoryInfo _Info => new(this._root);

  #region Directory

  [Test]
  [Category("HappyPath")]
  public void Enumerate_WithPathOnly_ReturnsTheTopLevel() {
    Assert.That(Directory.EnumerateFiles(this._root), Is.EquivalentTo(this._Full(["a.txt", "b.dat"])));
    Assert.That(Directory.EnumerateDirectories(this._root), Is.EquivalentTo(this._Full(["empty", "sub"])));
    Assert.That(Directory.EnumerateFileSystemEntries(this._root), Is.EquivalentTo(this._Full(["a.txt", "b.dat", "empty", "sub"])));
  }

  [Test]
  [Category("HappyPath")]
  public void Enumerate_WithPattern_ReturnsMatchesOfTheTopLevel() {
    Assert.That(Directory.EnumerateFiles(this._root, "*.txt"), Is.EquivalentTo(this._Full(["a.txt"])));
    Assert.That(Directory.EnumerateDirectories(this._root, "s*"), Is.EquivalentTo(this._Full(["sub"])));
    Assert.That(Directory.EnumerateFileSystemEntries(this._root, "?.*"), Is.EquivalentTo(this._Full(["a.txt", "b.dat"])));
  }

  [Test]
  [Category("HappyPath")]
  public void Enumerate_AllDirectories_ReturnsTheWholeTree() {
    Assert.That(Directory.EnumerateFiles(this._root, "*", SearchOption.AllDirectories), Is.EquivalentTo(this._Full(_ALL_FILES)));
    Assert.That(Directory.EnumerateDirectories(this._root, "*", SearchOption.AllDirectories), Is.EquivalentTo(this._Full(_ALL_DIRECTORIES)));
    Assert.That(Directory.EnumerateFileSystemEntries(this._root, "*", SearchOption.AllDirectories), Is.EquivalentTo(this._Full(_ALL_FILES.Concat(_ALL_DIRECTORIES))));
  }

  [Test]
  [Category("HappyPath")]
  public void Enumerate_AllDirectoriesWithPattern_DescendsIntoDirectoriesThatDoNotMatch() {
    Assert.That(Directory.EnumerateFiles(this._root, "*.txt", SearchOption.AllDirectories), Is.EquivalentTo(this._Full(_TEXT_FILES)));
    Assert.That(Directory.EnumerateDirectories(this._root, "deep", SearchOption.AllDirectories), Is.EquivalentTo(this._Full(["sub/deep"])));
    Assert.That(Directory.EnumerateFileSystemEntries(this._root, "d*", SearchOption.AllDirectories), Is.EquivalentTo(this._Full(["sub/deep", "sub/deep/d.txt"])));
  }

  [Test]
  [Category("HappyPath")]
  public void Enumerate_TopDirectoryOnly_StaysInTheDirectory()
    => Assert.That(Directory.EnumerateFiles(this._root, "*.txt", SearchOption.TopDirectoryOnly), Is.EquivalentTo(this._Full(["a.txt"])))
    ;

  [Test]
  [Category("EdgeCase")]
  public void EnumerateFiles_WithDirectoryInPattern_SearchesThatDirectory() {
    var pattern = "sub" + Path.DirectorySeparatorChar + "*.txt";
    Assert.That(Directory.EnumerateFiles(this._root, pattern), Is.EquivalentTo(this._Full(["sub/c.txt"])));
    Assert.That(Directory.EnumerateFiles(this._root, pattern, SearchOption.AllDirectories), Is.EquivalentTo(this._Full(["sub/c.txt", "sub/deep/d.txt"])));
  }

  [Test]
  [Category("EdgeCase")]
  public void Enumerate_EmptyDirectoryOrNoMatch_ReturnsNothing() {
    Assert.That(Directory.EnumerateFileSystemEntries(this._Full("empty"), "*", SearchOption.AllDirectories), Is.Empty);
    Assert.That(Directory.EnumerateFiles(this._root, "*.none", SearchOption.AllDirectories), Is.Empty);
  }

  [Test]
  [Category("EdgeCase")]
  public void EnumerateFiles_PathWithTrailingSeparator_AddsNoSecondOne() {
    var path = this._root + Path.DirectorySeparatorChar;
    Assert.That(Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories), Is.EquivalentTo(this._Full(_ALL_FILES)));
  }

  [Test]
  [Category("EdgeCase")]
  public void EnumerateFiles_RelativePath_ReturnsRelativePaths() {
    var separator = Path.DirectorySeparatorChar;
    var before = Directory.GetCurrentDirectory();
    try {
      Directory.SetCurrentDirectory(this._root);
      Assert.That(
        Directory.EnumerateFiles("sub", "*", SearchOption.AllDirectories),
        Is.EquivalentTo(new[] { $"sub{separator}c.txt", $"sub{separator}deep{separator}d.txt" })
      );
      Assert.That(Directory.EnumerateDirectories(".", "s*"), Is.EquivalentTo(new[] { $".{separator}sub" }));
    } finally {
      Directory.SetCurrentDirectory(before);
    }
  }

  [Test]
  [Category("EdgeCase")]
  public void EnumerateFiles_CurrentDirectoryChangesMeanwhile_StaysInTheTree() {
    var before = Directory.GetCurrentDirectory();
    try {
      Directory.SetCurrentDirectory(this._root);
      var files = Directory.EnumerateFiles("sub", "*", SearchOption.AllDirectories);
      Directory.SetCurrentDirectory(before);
      Assert.That(files.Count(), Is.EqualTo(2));
    } finally {
      Directory.SetCurrentDirectory(before);
    }
  }

  [Test]
  [Category("EdgeCase")]
  public void EnumerateFiles_EnumeratedAgain_ReadsTheDirectoryAgain() {
    var files = Directory.EnumerateFiles(this._root);
    Assert.That(files.Count(), Is.EqualTo(2));

    File.WriteAllText(this._Full("later.txt"), string.Empty);
    Assert.That(files.Count(), Is.EqualTo(3));
  }

  [Test]
  [Category("EdgeCase")]
  public void EnumerateFiles_StoppedEarly_CanBeEnumeratedAgain() {
    var files = Directory.EnumerateFiles(this._root, "*", SearchOption.AllDirectories);
    Assert.That(files.Take(1).Count(), Is.EqualTo(1));
    Assert.That(files, Is.EquivalentTo(this._Full(_ALL_FILES)));
  }

  [Test]
  [Category("Exception")]
  public void Enumerate_NullArgument_ThrowsBeforeEnumerating() {
    Assert.Throws<ArgumentNullException>(() => Directory.EnumerateFiles(null));
    Assert.Throws<ArgumentNullException>(() => Directory.EnumerateDirectories(null, "*"));
    Assert.Throws<ArgumentNullException>(() => Directory.EnumerateFileSystemEntries(null, "*", SearchOption.AllDirectories));
    Assert.Throws<ArgumentNullException>(() => Directory.EnumerateFiles(this._root, null));
    Assert.Throws<ArgumentNullException>(() => Directory.EnumerateDirectories(this._root, null));
    Assert.Throws<ArgumentNullException>(() => Directory.EnumerateFileSystemEntries(this._root, null, SearchOption.AllDirectories));
  }

  [Test]
  [Category("Exception")]
  public void Enumerate_EmptyPath_ThrowsArgumentException()
    => Assert.Throws<ArgumentException>(() => Directory.EnumerateFiles(string.Empty))
    ;

  [Test]
  [Category("Exception")]
  public void Enumerate_RootedPattern_ThrowsArgumentException()
    => Assert.Throws<ArgumentException>(() => Directory.EnumerateFiles(this._root, this._Full("*.txt")))
    ;

  [Test]
  [Category("Exception")]
  [TestCase(-1)]
  [TestCase(2)]
  public void Enumerate_UnknownSearchOption_ThrowsArgumentOutOfRangeException(int searchOption) {
    var option = (SearchOption)searchOption;
    Assert.Throws<ArgumentOutOfRangeException>(() => Directory.EnumerateFiles(this._root, "*", option));
    Assert.Throws<ArgumentOutOfRangeException>(() => Directory.EnumerateDirectories(this._root, "*", option));
    Assert.Throws<ArgumentOutOfRangeException>(() => Directory.EnumerateFileSystemEntries(this._root, "*", option));
    Assert.Throws<ArgumentOutOfRangeException>(() => this._Info.EnumerateFiles("*", option));
  }

  [Test]
  [Category("Exception")]
  public void Enumerate_MissingDirectory_ThrowsBeforeEnumerating() {
    var missing = this._Full("missing");
    Assert.Throws<DirectoryNotFoundException>(() => Directory.EnumerateFiles(missing));
    Assert.Throws<DirectoryNotFoundException>(() => Directory.EnumerateDirectories(missing, "*"));
    Assert.Throws<DirectoryNotFoundException>(() => Directory.EnumerateFileSystemEntries(missing, "*", SearchOption.AllDirectories));
    Assert.Throws<DirectoryNotFoundException>(() => new DirectoryInfo(missing).EnumerateFiles());
  }

  [Test]
  [Category("HappyPath")]
  public void GetFileSystemEntries_WithSearchOption_ReturnsTheWholeTree() {
    Assert.That(Directory.GetFileSystemEntries(this._root, "*", SearchOption.AllDirectories), Is.EquivalentTo(this._Full(_ALL_FILES.Concat(_ALL_DIRECTORIES))));
    Assert.That(Directory.GetFileSystemEntries(this._root, "*.txt", SearchOption.TopDirectoryOnly), Is.EquivalentTo(this._Full(["a.txt"])));
  }

  #endregion

  #region DirectoryInfo

  private static IEnumerable<string> _Names<TInfo>(IEnumerable<TInfo> infos) where TInfo : FileSystemInfo => infos.Select(i => i.FullName);

  [Test]
  [Category("HappyPath")]
  public void InfoEnumerate_WithoutPattern_ReturnsTheTopLevel() {
    Assert.That(_Names(this._Info.EnumerateFiles()), Is.EquivalentTo(this._Full(["a.txt", "b.dat"])));
    Assert.That(_Names(this._Info.EnumerateDirectories()), Is.EquivalentTo(this._Full(["empty", "sub"])));
    Assert.That(_Names(this._Info.EnumerateFileSystemInfos()), Is.EquivalentTo(this._Full(["a.txt", "b.dat", "empty", "sub"])));
  }

  [Test]
  [Category("HappyPath")]
  public void InfoEnumerate_WithPattern_ReturnsMatchesOfTheTopLevel() {
    Assert.That(_Names(this._Info.EnumerateFiles("*.txt")), Is.EquivalentTo(this._Full(["a.txt"])));
    Assert.That(_Names(this._Info.EnumerateDirectories("s*")), Is.EquivalentTo(this._Full(["sub"])));
    Assert.That(_Names(this._Info.EnumerateFileSystemInfos("?.*")), Is.EquivalentTo(this._Full(["a.txt", "b.dat"])));
  }

  [Test]
  [Category("HappyPath")]
  public void InfoEnumerate_AllDirectories_ReturnsMatchesOfTheWholeTree() {
    Assert.That(_Names(this._Info.EnumerateFiles("*.txt", SearchOption.AllDirectories)), Is.EquivalentTo(this._Full(_TEXT_FILES)));
    Assert.That(_Names(this._Info.EnumerateDirectories("deep", SearchOption.AllDirectories)), Is.EquivalentTo(this._Full(["sub/deep"])));
    Assert.That(_Names(this._Info.EnumerateFileSystemInfos("d*", SearchOption.AllDirectories)), Is.EquivalentTo(this._Full(["sub/deep", "sub/deep/d.txt"])));
    Assert.That(_Names(this._Info.GetFileSystemInfos("*", SearchOption.AllDirectories)), Is.EquivalentTo(this._Full(_ALL_FILES.Concat(_ALL_DIRECTORIES))));
  }

  [Test]
  [Category("HappyPath")]
  public void InfoEnumerateFileSystemInfos_ReturnsFilesAndDirectoriesAsTheirOwnType() {
    var infos = this._Info.EnumerateFileSystemInfos("*", SearchOption.AllDirectories).ToArray();
    Assert.That(_Names(infos.OfType<FileInfo>()), Is.EquivalentTo(this._Full(_ALL_FILES)));
    Assert.That(_Names(infos.OfType<DirectoryInfo>()), Is.EquivalentTo(this._Full(_ALL_DIRECTORIES)));
  }

  [Test]
  [Category("Exception")]
  public void InfoEnumerate_NullPattern_ThrowsBeforeEnumerating() {
    Assert.Throws<ArgumentNullException>(() => this._Info.EnumerateFiles(null));
    Assert.Throws<ArgumentNullException>(() => this._Info.EnumerateDirectories(null));
    Assert.Throws<ArgumentNullException>(() => this._Info.EnumerateFileSystemInfos(null, SearchOption.AllDirectories));
  }

  #endregion

}
