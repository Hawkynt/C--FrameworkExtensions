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
//

// WithX/WithY/WithZ/WithW are this library's own shorthand for WithRow: no framework has them (.NET 10
// settled on the settable X/Y/Z/W row properties instead), so they are compiled for every target.

using System.Runtime.CompilerServices;
using MethodImplOptions = Utilities.MethodImplOptions;

namespace System.Numerics;

public static partial class Matrix4x4Polyfills {

  extension(Matrix4x4 @this)
  {
    /// <summary>
    /// Creates a new Matrix4x4 with the first row replaced.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Matrix4x4 WithX(Vector4 value) => new(
      value.X, value.Y, value.Z, value.W,
      @this.M21, @this.M22, @this.M23, @this.M24,
      @this.M31, @this.M32, @this.M33, @this.M34,
      @this.M41, @this.M42, @this.M43, @this.M44
    );

    /// <summary>
    /// Creates a new Matrix4x4 with the second row replaced.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Matrix4x4 WithY(Vector4 value) => new(
      @this.M11, @this.M12, @this.M13, @this.M14,
      value.X, value.Y, value.Z, value.W,
      @this.M31, @this.M32, @this.M33, @this.M34,
      @this.M41, @this.M42, @this.M43, @this.M44
    );

    /// <summary>
    /// Creates a new Matrix4x4 with the third row replaced.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Matrix4x4 WithZ(Vector4 value) => new(
      @this.M11, @this.M12, @this.M13, @this.M14,
      @this.M21, @this.M22, @this.M23, @this.M24,
      value.X, value.Y, value.Z, value.W,
      @this.M41, @this.M42, @this.M43, @this.M44
    );

    /// <summary>
    /// Creates a new Matrix4x4 with the fourth row replaced.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Matrix4x4 WithW(Vector4 value) => new(
      @this.M11, @this.M12, @this.M13, @this.M14,
      @this.M21, @this.M22, @this.M23, @this.M24,
      @this.M31, @this.M32, @this.M33, @this.M34,
      value.X, value.Y, value.Z, value.W
    );
  }

}
