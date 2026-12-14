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

// WithX/WithY/WithZ are this library's own shorthand for WithRow: no framework has them (.NET 10
// settled on the settable X/Y/Z row properties instead), so they are compiled for every target.

using System.Runtime.CompilerServices;
using MethodImplOptions = Utilities.MethodImplOptions;

namespace System.Numerics;

public static partial class Matrix3x2Polyfills {

  /// <param name="this">The matrix.</param>
  extension(Matrix3x2 @this)
  {
    /// <summary>
    /// Creates a new Matrix3x2 with the first row replaced.
    /// </summary>
    /// <param name="value">The new first row.</param>
    /// <returns>A new matrix with the first row changed.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Matrix3x2 WithX(Vector2 value)
      => new(value.X, value.Y, @this.M21, @this.M22, @this.M31, @this.M32);

    /// <summary>
    /// Creates a new Matrix3x2 with the second row replaced.
    /// </summary>
    /// <param name="value">The new second row.</param>
    /// <returns>A new matrix with the second row changed.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Matrix3x2 WithY(Vector2 value)
      => new(@this.M11, @this.M12, value.X, value.Y, @this.M31, @this.M32);

    /// <summary>
    /// Creates a new Matrix3x2 with the third row replaced.
    /// </summary>
    /// <param name="value">The new third row.</param>
    /// <returns>A new matrix with the third row changed.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Matrix3x2 WithZ(Vector2 value)
      => new(@this.M11, @this.M12, @this.M21, @this.M22, value.X, value.Y);
  }

}
