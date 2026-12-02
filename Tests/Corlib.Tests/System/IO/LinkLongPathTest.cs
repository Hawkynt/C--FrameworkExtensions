#if NETCOREAPP
using System.ComponentModel;
using System.Linq;
using NUnit.Framework;

namespace System.IO;

/// <summary>
///   Paths of 260+ characters must work in <see cref="LinkExtensions" /> even when the OS-wide
///   <c>LongPathsEnabled</c> switch is off, because P/Invoke bypasses .NET's own long-path handling.
/// </summary>
[TestFixture]
[Platform("Win")]
public class LinkLongPathTest {
  private const int MAX_PATH = 260;

  private string _root = null!;
  private string _longDirectory = null!;

  [SetUp]
  public void Setup() {
    this._root = Path.Combine(Path.GetTempPath(), $"LinkLongPath_{Guid.NewGuid():N}");
    this._longDirectory = Path.Combine(this._root, new('a', 100), new('b', 100), new('c', 60));
    Directory.CreateDirectory(this._longDirectory);
  }

  [TearDown]
  public void TearDown() {
    try {
      Directory.Delete(this._root, true);
    } catch {
      // best effort
    }
  }

  private FileInfo _CreateLongFile(string name, string content = "long path content") {
    var result = new FileInfo(Path.Combine(this._longDirectory, name));
    File.WriteAllText(result.FullName, content);
    result.Refresh();
    Assert.That(result.FullName.Length, Is.GreaterThan(MAX_PATH), "precondition: path must exceed MAX_PATH");
    return result;
  }

  [Test]
  public void GetHardLinkTargets_GivenLongPathWithoutOtherLinks_ReturnsEmpty() {
    var file = this._CreateLongFile("single.txt");

    var targets = file.GetHardLinkTargets().ToArray();

    Assert.That(targets, Is.Empty);
  }

  [Test]
  public void CreateHardLinkFrom_GivenLongPaths_CreatesLinkWithSameContent() {
    var source = this._CreateLongFile("source.txt", "shared content");
    var target = new FileInfo(Path.Combine(this._longDirectory, "target.txt"));

    target.CreateHardLinkFrom(source);

    target.Refresh();
    Assert.That(target.Exists, Is.True);
    Assert.That(File.ReadAllText(target.FullName), Is.EqualTo("shared content"));
  }

  [Test]
  public void GetHardLinkTargets_GivenLongPathWithLink_ReturnsTheOtherLinkInNormalForm() {
    var source = this._CreateLongFile("source.txt");
    var target = new FileInfo(Path.Combine(this._longDirectory, "target.txt"));
    target.CreateHardLinkFrom(source);

    var targets = source.GetHardLinkTargets().Select(f => f.FullName).ToArray();

    Assert.That(targets, Is.EqualTo(new[] { target.FullName }).IgnoreCase);
  }

  [Test]
  public void GetHardLinkTargets_GivenAlreadyExtendedLengthPath_DoesNotPrefixTwice() {
    var source = this._CreateLongFile("source.txt");
    var target = new FileInfo(Path.Combine(this._longDirectory, "target.txt"));
    target.CreateHardLinkFrom(source);
    var prefixed = new FileInfo(@"\\?\" + source.FullName);

    var targets = prefixed.GetHardLinkTargets().Select(f => f.FullName).ToArray();

    Assert.That(targets, Has.Length.EqualTo(1));
    Assert.That(targets[0], Does.EndWith(target.FullName.Substring(2)).IgnoreCase);
  }

  [Test]
  public void TryCreateHardLinkFrom_GivenMissingLongDirectory_ReturnsFalseWithoutThrowing() {
    var source = this._CreateLongFile("source.txt");
    var target = new FileInfo(Path.Combine(this._longDirectory, "missing", "target.txt"));

    Assert.That(target.TryCreateHardLinkFrom(source), Is.False);
  }

  [Test]
  public void GetSymbolicLinkTarget_GivenLongRegularFile_ReturnsNull() {
    var file = this._CreateLongFile("regular.txt");

    Assert.That(file.GetSymbolicLinkTarget(), Is.Null);
    Assert.That(file.IsSymbolicLink(), Is.False);
  }

  [Test]
  public void CreateSymbolicLinkFrom_GivenShortPaths_StoresTheTargetVerbatim() {
    var source = new FileInfo(Path.Combine(this._root, "source.txt"));
    File.WriteAllText(source.FullName, "via short symlink");
    var link = new FileInfo(Path.Combine(this._root, "link.txt"));

    try {
      link.CreateSymbolicLinkFrom(source);
    } catch (Win32Exception e) when (e.NativeErrorCode == 1314 /* ERROR_PRIVILEGE_NOT_HELD */) {
      Assert.Inconclusive("Creating symbolic links needs developer mode or the SeCreateSymbolicLinkPrivilege");
    }

    link.Refresh();
    Assert.That(link.IsSymbolicLink(), Is.True);
    Assert.That(link.GetSymbolicLinkTarget(), Is.EqualTo(source.FullName));
    Assert.That(File.ReadAllText(link.FullName), Is.EqualTo("via short symlink"));
  }

  [Test]
  public void CreateSymbolicLinkFrom_GivenLongLinkPath_CreatesReadableLink() {
    var source = this._CreateLongFile("source.txt", "via symlink");
    var link = new FileInfo(Path.Combine(this._longDirectory, "link.txt"));

    try {
      link.CreateSymbolicLinkFrom(source);
    } catch (Win32Exception e) when (e.NativeErrorCode == 1314 /* ERROR_PRIVILEGE_NOT_HELD */) {
      Assert.Inconclusive("Creating symbolic links needs developer mode or the SeCreateSymbolicLinkPrivilege");
    }

    link.Refresh();
    Assert.That(link.IsSymbolicLink(), Is.True);
    Assert.That(link.GetSymbolicLinkTarget(), Is.EqualTo(source.FullName));
    Assert.That(File.ReadAllText(link.FullName), Is.EqualTo("via symlink"));
  }
}
#endif
