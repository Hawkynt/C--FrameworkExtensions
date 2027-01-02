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

#if !SUPPORTS_MATH_ASINH

namespace System;

/// <remarks>
/// The functions follow s_asinh.c, e_acosh.c, e_atanh.c and s_log1p.c of FreeBSD's msun:
/// <code>
/// Copyright (C) 1993 by Sun Microsystems, Inc. All rights reserved.
///
/// Developed at SunPro/SunSoft, a Sun Microsystems, Inc. business.
/// Permission to use, copy, modify, and distribute this
/// software is freely granted, provided that this notice
/// is preserved.
/// </code>
/// </remarks>
public static partial class MathPolyfills {

  private const double _LN2 = 6.93147180559945286227e-01;

  /// <summary>Above this number the square root of x^2 +/- 1 is x itself.</summary>
  private const double _INVERSE_HYPERBOLIC_LARGE = 1L << 28;

  /// <summary>Below this number the inverse hyperbolic sine and tangent are the number itself.</summary>
  private const double _INVERSE_HYPERBOLIC_TINY = 1d / (1L << 28);

  extension(Math) {

    /// <summary>
    /// Returns the inverse hyperbolic sine of the specified number.
    /// </summary>
    /// <param name="x">The number whose inverse hyperbolic sine is to be found.</param>
    /// <returns>
    /// The inverse hyperbolic sine of <paramref name="x"/>, such that <c>sinh(result) = x</c>;
    /// zeros (with their sign), infinities and NaN are returned as they are.
    /// </returns>
    /// <remarks>.NET asks the C library of the platform, whose result may be a few steps beside this one.</remarks>
    public static double Asinh(double x) {
      var magnitude = Math.Abs(x);
      if (!(magnitude >= _INVERSE_HYPERBOLIC_TINY))
        return x; // zero and NaN too

      double result;
      if (magnitude > _INVERSE_HYPERBOLIC_LARGE)
        result = Math.Log(magnitude) + _LN2;
      else if (magnitude > 2d)
        result = Math.Log(2d * magnitude + 1d / (Math.Sqrt(magnitude * magnitude + 1d) + magnitude));
      else {
        var square = magnitude * magnitude;
        result = _Log1P(magnitude + square / (1d + Math.Sqrt(1d + square)));
      }

      return x < 0 ? -result : result;
    }

    /// <summary>
    /// Returns the inverse hyperbolic cosine of the specified number.
    /// </summary>
    /// <param name="x">The number whose inverse hyperbolic cosine is to be found. Must be >= 1.</param>
    /// <returns>
    /// The inverse hyperbolic cosine of <paramref name="x"/>, such that <c>cosh(result) = x</c>;
    /// <see cref="double.NaN"/> for numbers below one and NaN,
    /// <see cref="double.PositiveInfinity"/> for positive infinity.
    /// </returns>
    /// <remarks>.NET asks the C library of the platform, whose result may be a few steps beside this one.</remarks>
    public static double Acosh(double x) {
      if (!(x >= 1d))
        return double.NaN;
      if (x > _INVERSE_HYPERBOLIC_LARGE)
        return Math.Log(x) + _LN2;
      if (x > 2d)
        return Math.Log(2d * x - 1d / (x + Math.Sqrt(x * x - 1d)));

      var aboveOne = x - 1d;
      return _Log1P(aboveOne + Math.Sqrt(2d * aboveOne + aboveOne * aboveOne));
    }

    /// <summary>
    /// Returns the inverse hyperbolic tangent of the specified number.
    /// </summary>
    /// <param name="x">The number whose inverse hyperbolic tangent is to be found. Must be in the range [-1, 1].</param>
    /// <returns>
    /// The inverse hyperbolic tangent of <paramref name="x"/>, such that <c>tanh(result) = x</c>;
    /// zeros (with their sign) are returned as they are, one and minus one give the infinity of their sign,
    /// numbers beyond them and NaN give <see cref="double.NaN"/>.
    /// </returns>
    /// <remarks>.NET asks the C library of the platform, whose result may be a few steps beside this one.</remarks>
    public static double Atanh(double x) {
      var magnitude = Math.Abs(x);
      if (!(magnitude >= _INVERSE_HYPERBOLIC_TINY))
        return x; // zero and NaN too
      if (magnitude > 1d)
        return double.NaN;
      if (magnitude == 1d)
        return x < 0 ? double.NegativeInfinity : double.PositiveInfinity;

      var twice = magnitude + magnitude;
      var result = 0.5 * _Log1P(magnitude < 0.5 ? twice + twice * magnitude / (1d - magnitude) : twice / (1d - magnitude));
      return x < 0 ? -result : result;
    }

  }

  /// <summary>Calculates ln(1 + x) for x from zero to 2^54, without losing the digits of a small x.</summary>
  private static double _Log1P(double x) {
    const long SMALLEST_NORMAL_BITS = 0x0010000000000000L;
    const long ONE_BITS = 0x3FF0000000000000L;
    const long SIGNIFICAND_MASK = SMALLEST_NORMAL_BITS - 1;

    // what has to be added to a significand so that those above sqrt(2) reach the exponent
    const long ROUND_TO_SQRT2 = 0x95F64L << 32;

    // ln(2), the upper part has enough zero bits to be multiplied by an exponent without rounding
    const double LN2_HIGH = 6.93147180369123816490e-01;
    const double LN2_LOW = 1.90821492927058770002e-10;

    if (x < 0.41421356237309503) {
      var halfOfSquare = 0.5 * x * x;
      return x - (halfOfSquare - _Log1PRest(x, halfOfSquare));
    }

    // the cast drops the additional bits an x87 register keeps, the correction gives back what the sum rounded away
    var sum = (double)(1d + x);
    var correction = (1d - (sum - x)) / sum;

    // sum = 2^exponent * (1 + f) with sqrt(2) / 2 < 1 + f < sqrt(2)
    var bits = BitConverter.DoubleToInt64Bits(sum);
    var exponent = (int)(bits >> 52) - 1023;
    bits &= SIGNIFICAND_MASK;
    var isAboveSqrt2 = (bits + ROUND_TO_SQRT2) & SMALLEST_NORMAL_BITS;
    exponent += (int)(isAboveSqrt2 >> 52);
    var f = BitConverter.Int64BitsToDouble(bits | (ONE_BITS ^ isAboveSqrt2)) - 1d;

    var halfSquare = 0.5 * f * f;
    return exponent * LN2_HIGH - (halfSquare - (_Log1PRest(f, halfSquare) + (exponent * LN2_LOW + correction)) - f);
  }

}

#endif
