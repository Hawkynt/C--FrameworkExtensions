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
using NUnit.Framework;

namespace Backports.Tests;

[TestFixture]
[Category("Unit")]
[Category("Backports")]
[Category("Path")]
public class PathTests {

  #region Path.Join

  [Test]
  [Category("HappyPath")]
  public void PathJoin_TwoPaths_JoinsThem() {
    var result = Path.Join("folder", "file.txt");
    var expected = "folder" + Path.DirectorySeparatorChar + "file.txt";
    Assert.That(result, Is.EqualTo(expected));
  }

  [Test]
  [Category("HappyPath")]
  public void PathJoin_FirstPathEndsWithSeparator_DoesNotAddExtra() {
    var result = Path.Join("folder" + Path.DirectorySeparatorChar, "file.txt");
    var expected = "folder" + Path.DirectorySeparatorChar + "file.txt";
    Assert.That(result, Is.EqualTo(expected));
  }

  [Test]
  [Category("HappyPath")]
  public void PathJoin_EmptyFirstPath_ReturnsSecondPath() {
    var result = Path.Join("", "file.txt");
    Assert.That(result, Is.EqualTo("file.txt"));
  }

  [Test]
  [Category("HappyPath")]
  public void PathJoin_EmptySecondPath_ReturnsFirstPath() {
    var result = Path.Join("folder", "");
    Assert.That(result, Is.EqualTo("folder"));
  }

  [Test]
  [Category("HappyPath")]
  public void PathJoin_NullFirstPath_ReturnsSecondPath() {
    var result = Path.Join(null, "file.txt");
    Assert.That(result, Is.EqualTo("file.txt"));
  }

  [Test]
  [Category("HappyPath")]
  public void PathJoin_ThreePaths_JoinsThem() {
    var result = Path.Join("a", "b", "c");
    var expected = "a" + Path.DirectorySeparatorChar + "b" + Path.DirectorySeparatorChar + "c";
    Assert.That(result, Is.EqualTo(expected));
  }

  [Test]
  [Category("HappyPath")]
  public void PathJoin_FourPaths_JoinsThem() {
    var result = Path.Join("a", "b", "c", "d");
    var expected = "a" + Path.DirectorySeparatorChar + "b" + Path.DirectorySeparatorChar + "c" + Path.DirectorySeparatorChar + "d";
    Assert.That(result, Is.EqualTo(expected));
  }

  [Test]
  [Category("HappyPath")]
  public void PathJoin_ParamsArray_JoinsThem() {
    var result = Path.Join(new[] { "a", "b", "c", "d", "e" });
    var sep = Path.DirectorySeparatorChar.ToString();
    Assert.That(result, Is.EqualTo("a" + sep + "b" + sep + "c" + sep + "d" + sep + "e"));
  }

  [Test]
  [Category("EdgeCase")]
  public void PathJoin_EmptyArray_ReturnsEmpty() {
    var result = Path.Join(new string[0]);
    Assert.That(result, Is.EqualTo(string.Empty));
  }

  [Test]
  [Category("Exception")]
  public void PathJoin_NullArray_ThrowsArgumentNullException() {
    Assert.Throws<ArgumentNullException>(() => Path.Join((string[])null));
  }

  #endregion

  #region Path.GetRelativePath

  [Test]
  [Category("HappyPath")]
  public void GetRelativePath_SubDirectory_ReturnsRelativePath() {
    var relativeTo = Path.Combine(Path.GetTempPath(), "base");
    var path = Path.Combine(Path.Combine(Path.Combine(Path.GetTempPath(), "base"), "sub"), "file.txt");
    var result = Path.GetRelativePath(relativeTo, path);
    var expected = "sub" + Path.DirectorySeparatorChar + "file.txt";
    Assert.That(result, Is.EqualTo(expected));
  }

  [Test]
  [Category("HappyPath")]
  public void GetRelativePath_ParentDirectory_ReturnsParentNotation() {
    var relativeTo = Path.Combine(Path.Combine(Path.GetTempPath(), "base"), "sub");
    var path = Path.Combine(Path.Combine(Path.GetTempPath(), "base"), "file.txt");
    var result = Path.GetRelativePath(relativeTo, path);
    Assert.That(result, Does.Contain(".."));
  }

  [Test]
  [Category("HappyPath")]
  public void GetRelativePath_SamePath_ReturnsDot() {
    var path = Path.Combine(Path.GetTempPath(), "base");
    var result = Path.GetRelativePath(path, path);
    Assert.That(result, Is.EqualTo("."));
  }

  [Test]
  [Category("Exception")]
  public void GetRelativePath_NullRelativeTo_ThrowsArgumentNullException() {
    Assert.Throws<ArgumentNullException>(() => Path.GetRelativePath(null, "path"));
  }

  [Test]
  [Category("Exception")]
  public void GetRelativePath_NullPath_ThrowsArgumentNullException() {
    Assert.Throws<ArgumentNullException>(() => Path.GetRelativePath("base", null));
  }

  [Test]
  [Category("Exception")]
  public void GetRelativePath_EmptyRelativeTo_ThrowsArgumentException() {
    Assert.Throws<ArgumentException>(() => Path.GetRelativePath("", "path"));
  }

  [Test]
  [Category("Exception")]
  public void GetRelativePath_EmptyPath_ThrowsArgumentException() {
    Assert.Throws<ArgumentException>(() => Path.GetRelativePath("base", ""));
  }

  #endregion

  #region Path.TrimEndingDirectorySeparator

  [Test]
  [Category("HappyPath")]
  public void TrimEndingDirectorySeparator_PathWithSeparator_TrimsSeparator() {
    var path = "folder" + Path.DirectorySeparatorChar;
    var result = Path.TrimEndingDirectorySeparator(path);
    Assert.That(result, Is.EqualTo("folder"));
  }

  [Test]
  [Category("HappyPath")]
  public void TrimEndingDirectorySeparator_PathWithoutSeparator_ReturnsUnchanged() {
    var path = "folder";
    var result = Path.TrimEndingDirectorySeparator(path);
    Assert.That(result, Is.EqualTo("folder"));
  }

  [Test]
  [Category("EdgeCase")]
  public void TrimEndingDirectorySeparator_EmptyString_ReturnsEmpty() {
    var result = Path.TrimEndingDirectorySeparator("");
    Assert.That(result, Is.EqualTo(""));
  }

  [Test]
  [Category("EdgeCase")]
  public void TrimEndingDirectorySeparator_JustSeparator_ReturnsUnchanged() {
    var path = Path.DirectorySeparatorChar.ToString();
    var result = Path.TrimEndingDirectorySeparator(path);
    Assert.That(result, Is.EqualTo(path));
  }

  #endregion

  #region Path.EndsInDirectorySeparator

  [Test]
  [Category("HappyPath")]
  public void EndsInDirectorySeparator_PathWithSeparator_ReturnsTrue() {
    var path = "folder" + Path.DirectorySeparatorChar;
    var result = Path.EndsInDirectorySeparator(path);
    Assert.That(result, Is.True);
  }

  [Test]
  [Category("HappyPath")]
  public void EndsInDirectorySeparator_PathWithoutSeparator_ReturnsFalse() {
    var path = "folder";
    var result = Path.EndsInDirectorySeparator(path);
    Assert.That(result, Is.False);
  }

  [Test]
  [Category("EdgeCase")]
  public void EndsInDirectorySeparator_EmptyString_ReturnsFalse() {
    var result = Path.EndsInDirectorySeparator("");
    Assert.That(result, Is.False);
  }

  [Test]
  [Category("EdgeCase")]
  public void EndsInDirectorySeparator_Null_ReturnsFalse() {
    var result = Path.EndsInDirectorySeparator(null);
    Assert.That(result, Is.False);
  }

  #endregion

  #region Path.Exists

  [Test]
  [Category("HappyPath")]
  public void Exists_ExistingDirectory_ReturnsTrue() {
    var path = Path.GetTempPath();
    var result = Path.Exists(path);
    Assert.That(result, Is.True);
  }

  [Test]
  [Category("HappyPath")]
  public void Exists_NonExistentPath_ReturnsFalse() {
    var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
    var result = Path.Exists(path);
    Assert.That(result, Is.False);
  }

  [Test]
  [Category("EdgeCase")]
  public void Exists_NullPath_ReturnsFalse() {
    var result = Path.Exists(null);
    Assert.That(result, Is.False);
  }

  [Test]
  [Category("EdgeCase")]
  public void Exists_EmptyPath_ReturnsFalse() {
    var result = Path.Exists("");
    Assert.That(result, Is.False);
  }

  #endregion

  #region Path.Combine (3/4/params overloads)

  [Test]
  [Category("HappyPath")]
  public void PathCombine_ThreePaths_CombinesThem() {
    var result = Path.Combine("a", "b", "c");
    var expected = "a" + Path.DirectorySeparatorChar + "b" + Path.DirectorySeparatorChar + "c";
    Assert.That(result, Is.EqualTo(expected));
  }

  [Test]
  [Category("HappyPath")]
  public void PathCombine_FourPaths_CombinesThem() {
    var result = Path.Combine("a", "b", "c", "d");
    var expected = "a" + Path.DirectorySeparatorChar + "b" + Path.DirectorySeparatorChar + "c" + Path.DirectorySeparatorChar + "d";
    Assert.That(result, Is.EqualTo(expected));
  }

  [Test]
  [Category("HappyPath")]
  public void PathCombine_ParamsArray_CombinesThem() {
    var result = Path.Combine(new[] { "a", "b", "c", "d", "e" });
    var sep = Path.DirectorySeparatorChar.ToString();
    Assert.That(result, Is.EqualTo("a" + sep + "b" + sep + "c" + sep + "d" + sep + "e"));
  }

  [Test]
  [Category("HappyPath")]
  public void PathCombine_ThreePathsWithRooted_ReturnsRooted() {
    var rooted = Path.DirectorySeparatorChar + "rooted";
    var result = Path.Combine("a", rooted, "c");
    Assert.That(result, Does.StartWith(Path.DirectorySeparatorChar.ToString()));
  }

  [Test]
  [Category("EdgeCase")]
  public void PathCombine_EmptyArray_ReturnsEmpty() {
    var result = Path.Combine(new string[0]);
    Assert.That(result, Is.EqualTo(string.Empty));
  }

  [Test]
  [Category("EdgeCase")]
  public void PathCombine_SingleElementArray_ReturnsThatElement() {
    var result = Path.Combine(new[] { "single" });
    Assert.That(result, Is.EqualTo("single"));
  }

  [Test]
  [Category("EdgeCase")]
  public void PathCombine_ThreePathsWithEmptyMiddle_SkipsEmpty() {
    var result = Path.Combine("a", "", "c");
    var expected = "a" + Path.DirectorySeparatorChar + "c";
    Assert.That(result, Is.EqualTo(expected));
  }

  [Test]
  [Category("Exception")]
  public void PathCombine_NullArray_ThrowsArgumentNullException() {
    Assert.Throws<ArgumentNullException>(() => Path.Combine((string[])null));
  }

  [Test]
  [Category("Exception")]
  public void PathCombine_ThreePathsWithNullFirst_ThrowsArgumentNullException() {
    Assert.Throws<ArgumentNullException>(() => Path.Combine(null, "b", "c"));
  }

  [Test]
  [Category("Exception")]
  public void PathCombine_FourPathsWithNullSecond_ThrowsArgumentNullException() {
    Assert.Throws<ArgumentNullException>(() => Path.Combine("a", null, "c", "d"));
  }

  #endregion

  #region results as in .NET

  private static readonly bool _isWindows = Path.DirectorySeparatorChar == '\\';

  /// <summary>Writes a path with the separator of the platform the test runs on.</summary>
  private static string _Native(string path) => path.Replace('/', Path.DirectorySeparatorChar);

  [Test]
  [Category("Regression")]
  [TestCase("a", "/b", "a/b")]
  [TestCase("a/", "/b", "a//b")]
  [TestCase("a", "//b", "a//b")]
  [TestCase("/", "/", "//")]
  [TestCase("a:", "b", "a:/b")]
  [TestCase("a:", "/b", "a:/b")]
  public void PathJoin_SecondPathStartsWithSeparatorOrFirstEndsWithColon_AddsOnlyAMissingSeparator(string path1, string path2, string expected) {
    path1 = _Native(path1);
    path2 = _Native(path2);
    expected = _Native(expected);
    Assert.That(Path.Join(path1, path2), Is.EqualTo(expected));
    Assert.That(Path.Join(path1.AsSpan(), path2.AsSpan()), Is.EqualTo(expected));
    Assert.That(Path.Join(new[] { path1, null, path2, string.Empty }), Is.EqualTo(expected));
    Assert.That(Path.Join("x", path1, path2), Is.EqualTo(Path.Join("x", expected)));
    Assert.That(Path.Join("x", path1, path2, "y"), Is.EqualTo(Path.Join(Path.Join("x", expected), "y")));
  }

  [Test]
  [Category("EdgeCase")]
  [TestCase(null, null, null, null, "")]
  [TestCase(null, "a", "", "b", "a/b")]
  [TestCase("a", "", null, "", "a")]
  [TestCase("", "", "", "/a", "/a")]
  public void PathJoin_FourPathsWithNullOrEmpty_SkipsThem(string path1, string path2, string path3, string path4, string expected) {
    Assert.That(Path.Join(path1, path2, path3, path4), Is.EqualTo(_Native(expected)).Or.EqualTo(expected));
    Assert.That(Path.Join(new[] { path1, path2, path3, path4 }), Is.EqualTo(Path.Join(path1, path2, path3, path4)));
  }

  [Test]
  [Category("Regression")]
  public void GetRelativePath_TrailingSeparatorOfThePath_IsKept() {
    var root = Path.Combine(Path.GetTempPath(), "base");
    var separator = Path.DirectorySeparatorChar.ToString();
    Assert.That(Path.GetRelativePath(root, root + separator + "sub" + separator), Is.EqualTo("sub" + separator));
    Assert.That(Path.GetRelativePath(root + separator, root), Is.EqualTo("."));
    Assert.That(Path.GetRelativePath(root, root + separator), Is.EqualTo("."));
  }

  [Test]
  [Category("Regression")]
  public void GetRelativePath_OnlyTheRootInCommon_GoesUpToIt() {
    var root = Path.GetPathRoot(Path.GetFullPath(Path.GetTempPath()));
    Assert.That(Path.GetRelativePath(root + "a", root + "b"), Is.EqualTo(_Native("../b")));
    Assert.That(Path.GetRelativePath(root + "foo", root + "foobar"), Is.EqualTo(_Native("../foobar")));
    Assert.That(Path.GetRelativePath(root, root + "b"), Is.EqualTo("b"));
    Assert.That(Path.GetRelativePath(root + _Native("a/b"), root), Is.EqualTo(_Native("../..") + Path.DirectorySeparatorChar).Or.EqualTo(_Native("../..")));
  }

  [Test]
  [Category("Regression")]
  public void GetRelativePath_DifferentCase_FollowsTheFileSystemOfThePlatform() {
    var root = Path.GetPathRoot(Path.GetFullPath(Path.GetTempPath()));
    var ignoresCase = _isWindows || OperatingSystem.IsMacOS();
    Assert.That(Path.GetRelativePath(root + "Base", root + _Native("base/x")), Is.EqualTo(ignoresCase ? "x" : _Native("../base/x")));
  }

  [Test]
  [Category("Exception")]
  public void GetRelativePath_Empty_NamesItsParameter() {
    Assert.That(Assert.Throws<ArgumentException>(() => Path.GetRelativePath("", "a")).ParamName, Is.EqualTo("relativeTo"));
    Assert.That(Assert.Throws<ArgumentException>(() => Path.GetRelativePath("a", "")).ParamName, Is.EqualTo("path"));
  }

  [Test]
  [Category("Platform")]
  public void GetRelativePath_WindowsRoots_ReturnsThePathForAnother() {
    if (!_isWindows)
      Assert.Ignore("Windows paths");

    Assert.That(Path.GetRelativePath(@"C:\a", @"D:\a"), Is.EqualTo(@"D:\a"));
    Assert.That(Path.GetRelativePath(@"c:\A\b", @"C:\a\C"), Is.EqualTo(@"..\C"));
    Assert.That(Path.GetRelativePath(@"\\server\one\a", @"\\server\two\a"), Is.EqualTo(@"\\server\two\a"));
    Assert.That(Path.GetRelativePath(@"\\server\one\a", @"\\server\one\b"), Is.EqualTo(@"..\b"));
    Assert.That(Assert.Throws<ArgumentException>(() => Path.GetRelativePath("  ", @"C:\a")).ParamName, Is.EqualTo("relativeTo"));
  }

  [Test]
  [Category("Platform")]
  [TestCase(@"C:\", @"C:\")]
  [TestCase(@"C:\a\", @"C:\a")]
  [TestCase(@"C:\a\\", @"C:\a\")]
  [TestCase(@"1:\", @"1:")]
  [TestCase(@"\\", @"\\")]
  [TestCase(@"\\server\", @"\\server\")]
  [TestCase(@"\\server\share\", @"\\server\share")]
  [TestCase(@"\\.\", @"\\.\")]
  [TestCase(@"\\?\C:\", @"\\?\C:\")]
  [TestCase(@"\\?\C:\a\", @"\\?\C:\a")]
  public void TrimEndingDirectorySeparator_Windows_KeepsTheRoot(string path, string expected) {
    if (!_isWindows)
      Assert.Ignore("Windows paths");

    Assert.That(Path.TrimEndingDirectorySeparator(path), Is.EqualTo(expected));
    Assert.That(Path.TrimEndingDirectorySeparator(path.AsSpan()).ToString(), Is.EqualTo(expected));
  }

  [Test]
  [Category("Platform")]
  [TestCase("//", "/")]
  [TestCase("a//", "a/")]
  [TestCase("a:/", "a:")]
  public void TrimEndingDirectorySeparator_Unix_KeepsOnlyOneSlashAsRoot(string path, string expected) {
    if (_isWindows)
      Assert.Ignore("Unix paths");

    Assert.That(Path.TrimEndingDirectorySeparator(path), Is.EqualTo(expected));
    Assert.That(Path.TrimEndingDirectorySeparator(path.AsSpan()).ToString(), Is.EqualTo(expected));
  }

  [Test]
  [Category("EdgeCase")]
  public void TrimEndingDirectorySeparator_Null_ReturnsNull()
    => Assert.That(Path.TrimEndingDirectorySeparator((string)null), Is.Null);

  [Test]
  [Category("Platform")]
  [TestCase("", false)]
  [TestCase("a", false)]
  [TestCase(@"\", false)]
  [TestCase(@"\a", false)]
  [TestCase(@"/a", false)]
  [TestCase(@"C:", false)]
  [TestCase(@"C:a", false)]
  [TestCase(@"1:\a", false)]
  [TestCase(@"C:\", true)]
  [TestCase(@"c:/a", true)]
  [TestCase(@"\\server", true)]
  [TestCase(@"//server", true)]
  [TestCase(@"\??\C:\a", true)]
  public void IsPathFullyQualified_Windows_NeedsDriveOrServer(string path, bool expected) {
    if (!_isWindows)
      Assert.Ignore("Windows paths");

    Assert.That(Path.IsPathFullyQualified(path), Is.EqualTo(expected));
    Assert.That(Path.IsPathFullyQualified(path.AsSpan()), Is.EqualTo(expected));
  }

  [Test]
  [Category("Platform")]
  [TestCase("", false)]
  [TestCase("a/b", false)]
  [TestCase("C:/a", false)]
  [TestCase("/", true)]
  [TestCase("/a", true)]
  public void IsPathFullyQualified_Unix_NeedsALeadingSlash(string path, bool expected) {
    if (_isWindows)
      Assert.Ignore("Unix paths");

    Assert.That(Path.IsPathFullyQualified(path), Is.EqualTo(expected));
    Assert.That(Path.IsPathFullyQualified(path.AsSpan()), Is.EqualTo(expected));
  }

  [Test]
  [Category("Exception")]
  public void IsPathFullyQualified_Null_ThrowsArgumentNullException()
    => Assert.That(Assert.Throws<ArgumentNullException>(() => Path.IsPathFullyQualified((string)null)).ParamName, Is.EqualTo("path"));

  [Test]
  [Category("EdgeCase")]
  public void Exists_FileWithTrailingSeparator_ReturnsFalse() {
    var file = Path.GetTempFileName();
    try {
      Assert.That(Path.Exists(file), Is.True);
      Assert.That(Path.Exists(file + Path.DirectorySeparatorChar), Is.False);
      Assert.That(Path.Exists(Path.GetDirectoryName(file) + Path.DirectorySeparatorChar), Is.True);
    } finally {
      File.Delete(file);
    }
  }

  [Test]
  [Category("Exception")]
  public void PathCombine_NullAmongThePaths_NamesItsParameter() {
    Assert.That(Assert.Throws<ArgumentNullException>(() => Path.Combine("a", "b", null)).ParamName, Is.EqualTo("path3"));
    Assert.That(Assert.Throws<ArgumentNullException>(() => Path.Combine("a", "b", null, "d")).ParamName, Is.EqualTo("path3"));
    Assert.That(Assert.Throws<ArgumentNullException>(() => Path.Combine("a", "b", "c", null)).ParamName, Is.EqualTo("path4"));
    Assert.Throws<ArgumentNullException>(() => Path.Combine(new[] { "a", "b", null, "d", "e" }));
    Assert.Throws<ArgumentNullException>(() => Path.Combine(new string[] { null }));
  }

  #endregion

}
