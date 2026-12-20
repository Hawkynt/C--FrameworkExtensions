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

// The generic Marshal.SizeOf<T>() overloads arrived with .NET Framework 4.5.1
#if !SUPPORTS_MARSHAL_SIZEOF_GENERIC

namespace System.Runtime.InteropServices;

public static partial class MarshalPolyfills {

  extension(Marshal) {

    /// <summary>Returns the size of an unmanaged type in bytes.</summary>
    /// <typeparam name="T">The type whose size is to be returned.</typeparam>
    /// <returns>The size, in bytes, of <typeparamref name="T"/> when marshalled.</returns>
    public static int SizeOf<T>() => Marshal.SizeOf(typeof(T));

    /// <summary>Returns the unmanaged size of an object in bytes.</summary>
    /// <typeparam name="T">The type of <paramref name="structure"/>.</typeparam>
    /// <param name="structure">The object whose size is to be returned.</param>
    /// <returns>The size, in bytes, of <paramref name="structure"/> when marshalled.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="structure"/> is <see langword="null"/>.</exception>
    public static int SizeOf<T>(T structure) => Marshal.SizeOf((object)structure!);

  }

}

#endif
