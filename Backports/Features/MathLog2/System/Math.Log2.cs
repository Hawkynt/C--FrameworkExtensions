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

#if !SUPPORTS_MATH_LOG2

using System.Runtime.CompilerServices;
using MethodImplOptions = Utilities.MethodImplOptions;

namespace System;

/// <remarks>
/// The logarithm follows e_log2.c and k_log.h of FreeBSD's msun:
/// <code>
/// Copyright (C) 1993 by Sun Microsystems, Inc. All rights reserved.
///
/// Developed at SunSoft, a Sun Microsystems, Inc. business.
/// Permission to use, copy, modify, and distribute this
/// software is freely granted, provided that this notice
/// is preserved.
/// </code>
/// </remarks>
public static partial class MathPolyfills {

  extension(Math) {

    /// <summary>
    /// Returns the base 2 logarithm of a specified number.
    /// </summary>
    /// <param name="x">The number whose logarithm is to be found.</param>
    /// <returns>
    /// The base 2 logarithm of <paramref name="x"/>, exact for powers of two;
    /// <see cref="double.NegativeInfinity"/> for zero, <see cref="double.NaN"/> for negative numbers and NaN,
    /// <see cref="double.PositiveInfinity"/> for positive infinity.
    /// </returns>
    /// <remarks>.NET asks the C library of the platform, whose result may be one step beside this one.</remarks>
    public static double Log2(double x) {
      const long INFINITY_BITS = 0x7FF0000000000000L;
      const long SMALLEST_NORMAL_BITS = 0x0010000000000000L;
      const long ONE_BITS = 0x3FF0000000000000L;
      const long SIGNIFICAND_MASK = SMALLEST_NORMAL_BITS - 1;
      const long HIGH_WORD_MASK = unchecked((long)0xFFFFFFFF00000000UL);

      // what has to be added to a significand so that those above sqrt(2) reach the exponent
      const long ROUND_TO_SQRT2 = 0x95F64L << 32;

      // 1 / ln(2), the upper part has enough zero bits to be multiplied without rounding
      const double INVERSE_LN2_HIGH = 1.44269504072144627571e+00;
      const double INVERSE_LN2_LOW = 1.67517131648865118353e-10;

      var bits = BitConverter.DoubleToInt64Bits(x);
      var exponent = -1023;
      if (bits is < SMALLEST_NORMAL_BITS or >= INFINITY_BITS) {
        if (x == 0)
          return double.NegativeInfinity;
        if (x < 0)
          return double.NaN;
        if (bits >= INFINITY_BITS || bits < 0)
          return x; // positive infinity and NaN

        // 2^54 makes a subnormal number normal
        bits = BitConverter.DoubleToInt64Bits(x * (1L << 54));
        exponent -= 54;
      }

      // x = 2^exponent * (1 + f) with sqrt(2) / 2 < 1 + f < sqrt(2)
      exponent += (int)(bits >> 52);
      bits &= SIGNIFICAND_MASK;
      var isAboveSqrt2 = (bits + ROUND_TO_SQRT2) & SMALLEST_NORMAL_BITS;
      exponent += (int)(isAboveSqrt2 >> 52);
      var f = BitConverter.Int64BitsToDouble(bits | (ONE_BITS ^ isAboveSqrt2)) - 1d;

      // ln(1 + f) = f - f^2 / 2 + rest, the difference in two parts because most of it may cancel out
      var halfSquare = 0.5 * f * f;
      var rest = _Log1PRest(f, halfSquare);
      var high = BitConverter.Int64BitsToDouble(BitConverter.DoubleToInt64Bits(f - halfSquare) & HIGH_WORD_MASK);
      var low = f - high - halfSquare + rest;

      var resultHigh = high * INVERSE_LN2_HIGH;
      var resultLow = (low + high) * INVERSE_LN2_LOW + low * INVERSE_LN2_HIGH;

      // what the addition rounds away goes to the lower part
      double whole = exponent;
      var sum = whole + resultHigh;
      return resultLow + (whole - sum + resultHigh) + sum;
    }

  }

  /// <summary>Calculates ln(1 + f) - f + f^2 / 2 for 1 + f between sqrt(2) / 2 and sqrt(2).</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static double _Log1PRest(double f, double halfSquare) {
    // |L1 * s^2 + ... + L7 * s^14 - R(s)| < 2^-58.45
    const double L1 = 6.666666666666735130e-01;
    const double L2 = 3.999999999940941908e-01;
    const double L3 = 2.857142874366239149e-01;
    const double L4 = 2.222219843214978396e-01;
    const double L5 = 1.818357216161805012e-01;
    const double L6 = 1.531383769920937332e-01;
    const double L7 = 1.479819860511658591e-01;

    var s = f / (2d + f);
    var z = s * s;
    var w = z * z;
    var even = w * (L2 + w * (L4 + w * L6));
    var odd = z * (L1 + w * (L3 + w * (L5 + w * L7)));
    return s * (halfSquare + (odd + even));
  }

}

public static partial class MathFPolyfills {

  extension(MathF) {

    /// <summary>
    /// Returns the base 2 logarithm of a specified number.
    /// </summary>
    /// <param name="x">The number whose logarithm is to be found.</param>
    /// <returns>
    /// The base 2 logarithm of <paramref name="x"/>, exact for powers of two;
    /// <see cref="float.NegativeInfinity"/> for zero, <see cref="float.NaN"/> for negative numbers and NaN,
    /// <see cref="float.PositiveInfinity"/> for positive infinity.
    /// </returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float Log2(float x) => (float)Math.Log2((double)x);

  }

}

#endif
