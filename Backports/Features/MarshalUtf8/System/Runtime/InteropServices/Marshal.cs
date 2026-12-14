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

// Marshal.PtrToStringUTF8 arrived with .NET Core 1.1 and Marshal.StringToCoTaskMemUTF8 with .NET Core 3.0;
// .NET Standard 2.1 has both.
#if !SUPPORTS_MARSHAL_UTF8

using System.Text;

namespace System.Runtime.InteropServices;

public static partial class MarshalPolyfills {

  extension(Marshal) {

    /// <summary>Copies a NUL-terminated UTF-8 string from unmanaged memory into a managed string.</summary>
    /// <param name="ptr">The address of the first byte of the unmanaged string.</param>
    /// <returns>The managed string, or <see langword="null"/> when <paramref name="ptr"/> is zero.</returns>
    public static unsafe string? PtrToStringUTF8(IntPtr ptr) {
      if (ptr == IntPtr.Zero)
        return null;

      var bytes = (byte*)ptr;
      var length = 0;
      while (bytes[length] != 0)
        ++length;

      return _Decode(bytes, length);
    }

    /// <summary>Copies the given number of UTF-8 bytes from unmanaged memory into a managed string.</summary>
    /// <param name="ptr">The address of the first byte of the unmanaged string.</param>
    /// <param name="byteLen">The number of bytes to decode.</param>
    /// <returns>The managed string, or <see langword="null"/> when <paramref name="ptr"/> is zero.</returns>
    public static unsafe string? PtrToStringUTF8(IntPtr ptr, int byteLen) {
      if (byteLen < 0)
        throw new ArgumentOutOfRangeException(nameof(byteLen));

      return ptr == IntPtr.Zero ? null : _Decode((byte*)ptr, byteLen);
    }

    /// <summary>Copies a managed string into a NUL-terminated UTF-8 block allocated with <see cref="Marshal.AllocCoTaskMem(int)"/>.</summary>
    /// <param name="s">The string to copy.</param>
    /// <returns>The address of the block, or zero when <paramref name="s"/> is <see langword="null"/>; free it with <see cref="Marshal.FreeCoTaskMem(IntPtr)"/>.</returns>
    public static unsafe IntPtr StringToCoTaskMemUTF8(string? s) {
      if (s == null)
        return IntPtr.Zero;

      var bytes = Encoding.UTF8.GetBytes(s);
      var result = Marshal.AllocCoTaskMem(bytes.Length + 1);
      Marshal.Copy(bytes, 0, result, bytes.Length);
      ((byte*)result)[bytes.Length] = 0;
      return result;
    }

  }

  private static unsafe string _Decode(byte* bytes, int length) {
    if (length == 0)
      return string.Empty;

    var buffer = new byte[length];
    Marshal.Copy((IntPtr)bytes, buffer, 0, length);
    return Encoding.UTF8.GetString(buffer, 0, length);
  }
}

#endif
