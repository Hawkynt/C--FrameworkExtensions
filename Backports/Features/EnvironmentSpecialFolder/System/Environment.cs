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

// The members of Environment.SpecialFolder from MyVideos to CDBurning, Environment.SpecialFolderOption and
// GetFolderPath(SpecialFolder, SpecialFolderOption) were added in .NET Framework 4.0
#if !SUPPORTS_ENVIRONMENT_SPECIAL_FOLDER_OPTION

using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

namespace System;

public static partial class EnvironmentPolyfills {

  /// <summary>
  /// A folder of <see cref="Environment.SpecialFolder"/>, including those the enumeration got in .NET Framework 4.0.
  /// </summary>
  /// <remarks>
  /// <see cref="Environment.GetFolderPath(Environment.SpecialFolder)"/> of .NET Framework 2.0 and 3.5 rejects the newer values.
  /// They have a type of their own, so that the compiler picks the overload that knows them; that is also why the way
  /// back to the enumeration takes a cast.
  /// </remarks>
  public readonly struct AnySpecialFolder : IEquatable<AnySpecialFolder> {

    private readonly int _value;

    internal AnySpecialFolder(int value) => this._value = value;

    public static implicit operator AnySpecialFolder(Environment.SpecialFolder folder) => new((int)folder);
    public static explicit operator Environment.SpecialFolder(AnySpecialFolder folder) => (Environment.SpecialFolder)folder._value;
    public static explicit operator int(AnySpecialFolder folder) => folder._value;

    public static bool operator ==(AnySpecialFolder left, AnySpecialFolder right) => left._value == right._value;
    public static bool operator !=(AnySpecialFolder left, AnySpecialFolder right) => left._value != right._value;

    /// <inheritdoc />
    public bool Equals(AnySpecialFolder other) => this._value == other._value;

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj switch {
      AnySpecialFolder other => this._value == other._value,
      Environment.SpecialFolder other => this._value == (int)other,
      _ => false
    };

    /// <inheritdoc />
    public override int GetHashCode() => this._value;

    /// <inheritdoc />
    public override string ToString() => this._value switch {
      0x0E => "MyVideos",
      0x13 => "NetworkShortcuts",
      0x14 => "Fonts",
      0x16 => "CommonStartMenu",
      0x17 => "CommonPrograms",
      0x18 => "CommonStartup",
      0x19 => "CommonDesktopDirectory",
      0x1B => "PrinterShortcuts",
      0x24 => "Windows",
      0x28 => "UserProfile",
      0x29 => "SystemX86",
      0x2A => "ProgramFilesX86",
      0x2C => "CommonProgramFilesX86",
      0x2D => "CommonTemplates",
      0x2E => "CommonDocuments",
      0x2F => "CommonAdminTools",
      0x30 => "AdminTools",
      0x35 => "CommonMusic",
      0x36 => "CommonPictures",
      0x37 => "CommonVideos",
      0x38 => "Resources",
      0x39 => "LocalizedResources",
      0x3A => "CommonOemLinks",
      0x3B => "CDBurning",
      _ => ((Environment.SpecialFolder)this._value).ToString()
    };

    internal bool IsDefined => this._value
      is 0x00 or 0x02
      or >= 0x05 and <= 0x09
      or 0x0B or 0x0D or 0x0E or 0x10 or 0x11
      or >= 0x13 and <= 0x1C
      or >= 0x20 and <= 0x30
      or >= 0x35 and <= 0x3B;

  }

  /// <summary>
  /// The values of <c>Environment.SpecialFolderOption</c>.
  /// </summary>
  public enum FolderOption {
    /// <summary>The path is returned if the folder exists, an empty string otherwise.</summary>
    None = 0,

    /// <summary>The path is returned without looking whether the folder exists.</summary>
    DoNotVerify = 0x4000,

    /// <summary>The folder is created if it does not exist.</summary>
    Create = 0x8000,
  }

  /// <summary>
  /// Stands where the nested type <c>Environment.SpecialFolderOption</c> would: a type cannot be added to a class from outside.
  /// </summary>
  public readonly struct FolderOptionNames {
    /// <inheritdoc cref="FolderOption.None" />
    public FolderOption None => FolderOption.None;

    /// <inheritdoc cref="FolderOption.DoNotVerify" />
    public FolderOption DoNotVerify => FolderOption.DoNotVerify;

    /// <inheritdoc cref="FolderOption.Create" />
    public FolderOption Create => FolderOption.Create;
  }

  extension(Environment.SpecialFolder) {

    /// <summary>The user's videos.</summary>
    public static AnySpecialFolder MyVideos => new(0x0E);

    /// <summary>The link objects of the network neighborhood.</summary>
    public static AnySpecialFolder NetworkShortcuts => new(0x13);

    /// <summary>The fonts of the system.</summary>
    public static AnySpecialFolder Fonts => new(0x14);

    /// <summary>The start menu entries all users share.</summary>
    public static AnySpecialFolder CommonStartMenu => new(0x16);

    /// <summary>The program groups all users share.</summary>
    public static AnySpecialFolder CommonPrograms => new(0x17);

    /// <summary>The programs that start for every user.</summary>
    public static AnySpecialFolder CommonStartup => new(0x18);

    /// <summary>The files on the desktop of all users.</summary>
    public static AnySpecialFolder CommonDesktopDirectory => new(0x19);

    /// <summary>The link objects of the printers.</summary>
    public static AnySpecialFolder PrinterShortcuts => new(0x1B);

    /// <summary>The Windows directory.</summary>
    public static AnySpecialFolder Windows => new(0x24);

    /// <summary>The user's profile folder.</summary>
    public static AnySpecialFolder UserProfile => new(0x28);

    /// <summary>The system directory for 32-bit programs.</summary>
    public static AnySpecialFolder SystemX86 => new(0x29);

    /// <summary>The program files of 32-bit programs.</summary>
    public static AnySpecialFolder ProgramFilesX86 => new(0x2A);

    /// <summary>The components 32-bit programs share.</summary>
    public static AnySpecialFolder CommonProgramFilesX86 => new(0x2C);

    /// <summary>The templates all users share.</summary>
    public static AnySpecialFolder CommonTemplates => new(0x2D);

    /// <summary>The documents all users share.</summary>
    public static AnySpecialFolder CommonDocuments => new(0x2E);

    /// <summary>The administrative tools of all users.</summary>
    public static AnySpecialFolder CommonAdminTools => new(0x2F);

    /// <summary>The user's administrative tools.</summary>
    public static AnySpecialFolder AdminTools => new(0x30);

    /// <summary>The music all users share.</summary>
    public static AnySpecialFolder CommonMusic => new(0x35);

    /// <summary>The pictures all users share.</summary>
    public static AnySpecialFolder CommonPictures => new(0x36);

    /// <summary>The videos all users share.</summary>
    public static AnySpecialFolder CommonVideos => new(0x37);

    /// <summary>The resources of the system.</summary>
    public static AnySpecialFolder Resources => new(0x38);

    /// <summary>The localized resources of the system.</summary>
    public static AnySpecialFolder LocalizedResources => new(0x39);

    /// <summary>The links of the manufacturer.</summary>
    public static AnySpecialFolder CommonOemLinks => new(0x3A);

    /// <summary>The staging area for files to be written to a disc.</summary>
    public static AnySpecialFolder CDBurning => new(0x3B);

  }

  extension(Environment) {

    /// <summary>
    /// Gets the options for <c>GetFolderPath</c>: <c>None</c>, <c>DoNotVerify</c> and <c>Create</c>.
    /// </summary>
    public static FolderOptionNames SpecialFolderOption => default;

    /// <summary>
    /// Gets the path to the specified system special folder.
    /// </summary>
    /// <param name="folder">The folder.</param>
    /// <returns>The path, or an empty string if the folder does not exist.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="folder"/> is not a member of <see cref="Environment.SpecialFolder"/>.</exception>
    /// <example>
    /// <code>
    /// var settings = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".settings");
    /// </code>
    /// </example>
    public static string GetFolderPath(AnySpecialFolder folder) => _GetFolderPath(folder, FolderOption.None);

    /// <summary>
    /// Gets the path to the specified system special folder using a specified option for accessing it.
    /// </summary>
    /// <param name="folder">The folder.</param>
    /// <param name="option">What to do about a folder that may not exist.</param>
    /// <returns>The path, or an empty string if the folder does not exist and <paramref name="option"/> is <c>None</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="folder"/> or <paramref name="option"/> is not a member of its enumeration.</exception>
    /// <example>
    /// <code>
    /// var data = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.Create);
    /// </code>
    /// </example>
    public static string GetFolderPath(AnySpecialFolder folder, FolderOption option) => _GetFolderPath(folder, option);

  }

  private static string _GetFolderPath(AnySpecialFolder folder, FolderOption option) {
    if (option is not (FolderOption.None or FolderOption.DoNotVerify or FolderOption.Create))
      throw new ArgumentOutOfRangeException(nameof(option), option, $"Illegal enum value: {option}.");
    if (!folder.IsDefined)
      throw new ArgumentOutOfRangeException(nameof(folder), folder, $"Illegal enum value: {folder}.");

    return Environment.OSVersion.Platform == PlatformID.Win32NT
      ? _GetWindowsFolderPath((int)folder, (int)option)
      : _GetRuntimeFolderPath((int)folder, (int)option);
  }

  private static string _GetWindowsFolderPath(int folder, int option) {
    const int MAX_PATH = 260;
    const int SHGFP_TYPE_CURRENT = 0;

    // The members of both enumerations are the CSIDL_* values and flags of the shell.
    var result = new StringBuilder(MAX_PATH);
    return _SHGetFolderPath(IntPtr.Zero, folder | option, IntPtr.Zero, SHGFP_TYPE_CURRENT, result) == 0 ? result.ToString() : string.Empty;
  }

  // Other systems have no shell to ask. Only Mono runs this code there, and its class library has the method.
  private static string _GetRuntimeFolderPath(int folder, int option) {
    var optionType = typeof(Environment).GetNestedType("SpecialFolderOption");
    var method = optionType == null ? null : typeof(Environment).GetMethod("GetFolderPath", [typeof(Environment.SpecialFolder), optionType]);
    if (method == null)
      throw new PlatformNotSupportedException("The running framework does not know the special folders of this system.");

    return (string)method.Invoke(null, [(Environment.SpecialFolder)folder, Enum.ToObject(optionType!, option)])!;
  }

  [DllImport("shell32.dll", EntryPoint = "SHGetFolderPathW", CharSet = CharSet.Unicode, ExactSpelling = true)]
  private static extern int _SHGetFolderPath(IntPtr hwndOwner, int nFolder, IntPtr hToken, int dwFlags, StringBuilder pszPath);

}

#endif
