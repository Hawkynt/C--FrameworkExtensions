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

// The members .NET Core 3.0 added to Complex, for the frameworks whose own Complex lacks them.
#if SUPPORTS_COMPLEX && !SUPPORTS_COMPLEX_WAVE2

namespace System.Numerics;

public static partial class ComplexPolyfills {

  extension(Complex) {

    /// <summary>
    /// Represents infinity as a complex number.
    /// </summary>
    public static Complex Infinity => new(double.PositiveInfinity, double.PositiveInfinity);

    /// <summary>
    /// Represents a complex instance that is not a number (NaN).
    /// </summary>
    public static Complex NaN => new(double.NaN, double.NaN);

    /// <summary>
    /// Determines whether the specified complex number is finite.
    /// </summary>
    /// <param name="value">A complex number.</param>
    /// <returns><see langword="true"/> if both the real and imaginary parts are finite; otherwise, <see langword="false"/>.</returns>
    public static bool IsFinite(Complex value)
      => !double.IsInfinity(value.Real) && !double.IsNaN(value.Real) && !double.IsInfinity(value.Imaginary) && !double.IsNaN(value.Imaginary);

    /// <summary>
    /// Returns a value indicating whether the specified complex number evaluates to infinity.
    /// </summary>
    /// <param name="value">A complex number.</param>
    /// <returns><see langword="true"/> if either the real or imaginary part is infinite; otherwise, <see langword="false"/>.</returns>
    public static bool IsInfinity(Complex value) => double.IsInfinity(value.Real) || double.IsInfinity(value.Imaginary);

    /// <summary>
    /// Returns a value that indicates whether the specified complex instance is not a number (NaN).
    /// </summary>
    /// <param name="value">A complex number.</param>
    /// <returns><see langword="true"/> if neither part is infinite and either is NaN; otherwise, <see langword="false"/>.</returns>
    public static bool IsNaN(Complex value) => !IsInfinity(value) && !IsFinite(value);

  }

}

#endif
