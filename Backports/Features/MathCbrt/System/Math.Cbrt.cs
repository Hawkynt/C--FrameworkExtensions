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

#if !SUPPORTS_MATH_CBRT

namespace System;

/// <remarks>
/// The approximation follows s_cbrt.c of FreeBSD's msun:
/// <code>
/// Copyright (C) 1993 by Sun Microsystems, Inc. All rights reserved.
///
/// Developed at SunPro, a Sun Microsystems, Inc. business.
/// Permission to use, copy, modify, and distribute this
/// software is freely granted, provided that this notice
/// is preserved.
///
/// Optimized by Bruce D. Evans.
/// </code>
/// </remarks>
public static partial class MathPolyfills {

  extension(Math) {

    /// <summary>
    /// Returns the cube root of a specified number.
    /// </summary>
    /// <param name="x">The number whose cube root is to be found.</param>
    /// <returns>The <see cref="double"/> nearest to the cube root of <paramref name="x"/>, with the sign of <paramref name="x"/>; zeros, infinities and NaN are returned as they are.</returns>
    /// <remarks>.NET asks the C library of the platform, whose result may be a few steps beside the nearest one.</remarks>
    public static double Cbrt(double x) {
      const long SIGN_MASK = long.MinValue;
      const long INFINITY_BITS = 0x7FF0000000000000L;
      const long SMALLEST_NORMAL_BITS = 0x0010000000000000L;

      var bits = BitConverter.DoubleToInt64Bits(x);
      var sign = bits & SIGN_MASK;
      bits ^= sign;
      if (bits == 0 || bits >= INFINITY_BITS)
        return x;

      if (bits >= SMALLEST_NORMAL_BITS)
        return BitConverter.Int64BitsToDouble(_CbrtOfNormal(bits) | sign);

      // 2^54 makes a subnormal number normal, its cube root is 2^18
      const double SCALE = 1L << 54;
      const double ROOT_OF_SCALE = 1L << 18;
      var scaled = BitConverter.DoubleToInt64Bits(BitConverter.Int64BitsToDouble(bits) * SCALE);
      var result = BitConverter.Int64BitsToDouble(_CbrtOfNormal(scaled)) / ROOT_OF_SCALE;
      return sign == 0 ? result : -result;
    }

  }

  /// <summary>Calculates the bits of the cube root, rounded to nearest, from those of a positive normal number.</summary>
  private static long _CbrtOfNormal(long bits) {

    // (1023 - 1023 / 3 - 0.03306235651) * 2^20
    const int EXPONENT_BIAS = 715094163;

    // |1 / cbrt(r) - p(r)| < 2^-23.5 for |r - 1| < 1/10
    const double P0 = 1.87595182427177009643;
    const double P1 = -1.88497979543377169875;
    const double P2 = 1.621429720105354466140;
    const double P3 = -0.758397934778766047437;
    const double P4 = 0.145996192886612446982;

    var x = BitConverter.Int64BitsToDouble(bits);

    // 5 bits: a third of the exponent
    var t = BitConverter.Int64BitsToDouble((long)((int)(bits >> 32) / 3 + EXPONENT_BIAS) << 32);

    // 23 bits: cbrt(x) = t * cbrt(x / t^3)
    var r = t * t * (t / x);
    t *= P0 + r * (P1 + r * P2) + r * r * r * (P3 + r * P4);

    // rounded to 23 bits, so that its square is exact
    t = BitConverter.Int64BitsToDouble((BitConverter.DoubleToInt64Bits(t) + 0x80000000L) & unchecked((long)0xFFFFFFFFC0000000UL));

    // 53 bits: one step of Halley's method, less than 0.667 steps off
    r = x / (t * t);
    var correction = t * ((r - t) / (t + t + r));
    var root = BitConverter.DoubleToInt64Bits(t + correction);

    // what the addition rounded away tells on which side a nearer number could be (1 or -1); the cube of the middle decides
    // whether it is nearer; both are as good as random, so without branches
    var direction = (BitConverter.DoubleToInt64Bits(correction - (BitConverter.Int64BitsToDouble(root) - t)) >> 63) | 1L;
    return root + (direction & ((_CompareCubeOfMiddle(root, direction, bits) ^ direction) >> 63));
  }

  /// <summary>
  /// Compares the cube of the middle between a number and its neighbour with another number, without rounding.
  /// </summary>
  /// <param name="root">The bits of the number.</param>
  /// <param name="direction">1 for the neighbour above, -1 for the one below.</param>
  /// <param name="bits">The bits of the number to compare with; has to be near the cube of <paramref name="root"/>.</param>
  /// <returns>Less than or greater than zero, as the cube of the middle is to the number; they are never equal.</returns>
  /// <remarks>
  /// With the significands m and n the question is whether (2m ± 1)^3 is more than 8n * 2^shift. Both have about 160 bits,
  /// but their difference has less than 112, so it is enough to calculate modulo 2^128. There the lower half of the right
  /// side is zero, and the upper half of the difference has its sign.
  /// </remarks>
  private static long _CompareCubeOfMiddle(long root, long direction, long bits) {
    const long HIDDEN_BIT = 1L << 52;
    const int EXPONENT_OFFSET = 1075;

    var middle = (ulong)((((root & (HIDDEN_BIT - 1)) | HIDDEN_BIT) << 1) + direction);
    var number = (ulong)((bits & (HIDDEN_BIT - 1)) | HIDDEN_BIT);
    var shift = (int)(bits >> 52) - EXPONENT_OFFSET - 3 * ((int)(root >> 52) - EXPONENT_OFFSET);

    unchecked {
      var squareHigh = Math.BigMul(middle, middle, out var squareLow);
      var cubeHigh = Math.BigMul(squareLow, middle, out _) + squareHigh * middle;
      var difference = (long)(cubeHigh - (number << (shift + 3 - 64)));

      // the cube is odd, so its lower half is never zero
      return difference | 1;
    }
  }

}

public static partial class MathFPolyfills {

  extension(MathF) {

    /// <summary>
    /// Returns the cube root of a specified number.
    /// </summary>
    /// <param name="x">The number whose cube root is to be found.</param>
    /// <returns>The <see cref="float"/> nearest to the cube root of <paramref name="x"/>, with the sign of <paramref name="x"/>; zeros, infinities and NaN are returned as they are.</returns>
    public static float Cbrt(float x) => (float)Math.Cbrt((double)x);

  }

}

#endif
