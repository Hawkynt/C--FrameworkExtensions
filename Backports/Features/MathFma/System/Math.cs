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

#if !SUPPORTS_FMADD

using System.Numerics;
using System.Runtime.CompilerServices;
using MethodImplOptions = Utilities.MethodImplOptions;

namespace System;

/// <remarks>
/// The functions follow fma.c and fmaf.c of musl:
/// <code>
/// Copyright © 2005-2020 Rich Felker, et al.
///
/// Permission is hereby granted, free of charge, to any person obtaining
/// a copy of this software and associated documentation files (the
/// "Software"), to deal in the Software without restriction, including
/// without limitation the rights to use, copy, modify, merge, publish,
/// distribute, sublicense, and/or sell copies of the Software, and to
/// permit persons to whom the Software is furnished to do so, subject to
/// the following conditions:
///
/// The above copyright notice and this permission notice shall be
/// included in all copies or substantial portions of the Software.
///
/// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND,
/// EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF
/// MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT.
/// IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY
/// CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT,
/// TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE
/// SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
/// </code>
/// The result is put together from integers, so it does not depend on the precision the processor calculates with.
/// </remarks>
public static partial class MathPolyfills {

  private const ulong _FMA_MAGNITUDE_MASK = long.MaxValue;
  private const ulong _FMA_INFINITY_BITS = 0x7FF0000000000000UL;
  private const ulong _FMA_IMPLICIT_BIT = 1UL << 52;

  extension(Math) {
    /// <summary>
    /// Returns (x * y) + z, rounded as one ternary operation.
    /// </summary>
    /// <param name="x">The first value to multiply.</param>
    /// <param name="y">The second value to multiply.</param>
    /// <param name="z">The value to add to the product.</param>
    /// <returns>The <see cref="double"/> nearest to the exact (x * y) + z.</returns>
    public static double FusedMultiplyAdd(double x, double y, double z) {
      var xBits = (ulong)BitConverter.DoubleToInt64Bits(x);
      var yBits = (ulong)BitConverter.DoubleToInt64Bits(y);
      var zBits = (ulong)BitConverter.DoubleToInt64Bits(z);
      var xMagnitude = xBits & _FMA_MAGNITUDE_MASK;
      var yMagnitude = yBits & _FMA_MAGNITUDE_MASK;
      var zMagnitude = zBits & _FMA_MAGNITUDE_MASK;

      // nothing to round, or not a finite number
      if (xMagnitude - 1 >= _FMA_INFINITY_BITS - 1 || yMagnitude - 1 >= _FMA_INFINITY_BITS - 1)
        return x * y + z;
      if (zMagnitude >= _FMA_INFINITY_BITS)
        return z;

      var sign = (xBits ^ yBits) >> 63;
      var exponent = _SplitForFma(xMagnitude, out var xMantissa) + _SplitForFma(yMagnitude, out var yMantissa);

      // the exact product, its upper 20 and its lower 2 bits are 0
      ulong high, low;
      {
        ulong xLow = (uint)xMantissa, xHigh = xMantissa >> 32;
        ulong yLow = (uint)yMantissa, yHigh = yMantissa >> 32;
        var lower = xLow * yLow;
        var middle = xLow * yHigh + xHigh * yLow;
        low = lower + (middle << 32);
        high = xHigh * yHigh + (middle >> 32) + (low < lower ? 1UL : 0UL);
      }

      if (zMagnitude != 0) {

        // bring both to one exponent; bits that get lost leave a 1 in the lowest place
        var distance = _SplitForFma(zMagnitude, out var addendLow) - exponent;
        var addendHigh = 0UL;
        switch (distance) {
          case >= 128:
            addendHigh = addendLow;
            addendLow = 0;
            exponent += distance - 64;
            high = 0;
            low = 1;
            break;
          case > 64:
            addendHigh = addendLow;
            addendLow = 0;
            exponent += distance - 64;
            distance -= 64;
            low = high << (64 - distance) | low >> distance | (low << (64 - distance) != 0 ? 1UL : 0UL);
            high >>= distance;
            break;
          case 64:
            addendHigh = addendLow;
            addendLow = 0;
            break;
          case > 0:
            addendHigh = addendLow >> (64 - distance);
            addendLow <<= distance;
            break;
          case 0:
            break;
          case > -64:
            addendLow = addendLow >> -distance | (addendLow << (64 + distance) != 0 ? 1UL : 0UL);
            break;
          default:
            addendLow = 1;
            break;
        }

        if (sign == zBits >> 63) {
          low += addendLow;
          high += addendHigh + (low < addendLow ? 1UL : 0UL);
        } else {
          var borrow = low < addendLow ? 1UL : 0UL;
          low -= addendLow;
          high -= addendHigh + borrow;
          if (high >> 63 != 0) {
            low = 0 - low;
            high = 0 - high - (low != 0 ? 1UL : 0UL);
            sign ^= 1;
          }
        }
      }

      // 63 significant bits, the lowest stands for everything below it
      int shift;
      if (high != 0) {
        exponent += 64;
        shift = BitOperations.LeadingZeroCount(high) - 1;
        high = high << shift | low >> (64 - shift) | (low << shift != 0 ? 1UL : 0UL);
      } else if (low != 0) {
        shift = BitOperations.LeadingZeroCount(low) - 1;
        high = shift < 0 ? low >> 1 | (low & 1) : low << shift;
      } else
        return 0d;

      exponent -= shift;

      // 2^62 <= high < 2^63, so this is the exponent field of the result
      var field = exponent + 62 + 1023;
      if (field >= 0x7FF)
        return BitConverter.Int64BitsToDouble((long)(sign << 63 | _FMA_INFINITY_BITS));

      // a subnormal result has fewer bits
      var dropped = field > 0 ? 10 : 11 - field;
      if (dropped > 63)
        return BitConverter.Int64BitsToDouble((long)(sign << 63));

      var result = high >> dropped;
      var rest = high << (64 - dropped);
      const ulong HALF = 1UL << 63;
      if (rest > HALF || (rest == HALF && (result & 1) != 0))
        ++result;

      // the implicit bit and a carry out of the mantissa both count the exponent up
      if (field > 0)
        result += (ulong)(field - 1) << 52;

      return BitConverter.Int64BitsToDouble((long)(sign << 63 | result));
    }
  }

  /// <summary>Splits a finite positive number into mantissa * 2^exponent, with 2^53 &lt;= mantissa &lt; 2^54.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static int _SplitForFma(ulong magnitude, out ulong mantissa) {
    const int EXPONENT_OF_LOWEST_BIT = -(1023 + 52 + 1);

    if (magnitude >= _FMA_IMPLICIT_BIT) {
      mantissa = (magnitude & (_FMA_IMPLICIT_BIT - 1) | _FMA_IMPLICIT_BIT) << 1;
      return (int)(magnitude >> 52) + EXPONENT_OF_LOWEST_BIT;
    }

    var shift = BitOperations.LeadingZeroCount(magnitude) - 11;
    mantissa = magnitude << (shift + 1);
    return 1 - shift + EXPONENT_OF_LOWEST_BIT;
  }

  extension(MathF) {
    /// <summary>
    /// Returns (x * y) + z, rounded as one ternary operation.
    /// </summary>
    /// <param name="x">The first value to multiply.</param>
    /// <param name="y">The second value to multiply.</param>
    /// <param name="z">The value to add to the product.</param>
    /// <returns>The <see cref="float"/> nearest to the exact (x * y) + z.</returns>
    public static float FusedMultiplyAdd(float x, float y, float z) {
      const int SMALLEST_NORMAL_EXPONENT = 1023 - 126;
      const int SMALLEST_SUBNORMAL_EXPONENT = 1023 - 149;

      // the product is exact, only the sum is rounded
      var product = (double)((double)x * y);
      var sum = (double)(product + z);
      var bits = BitConverter.DoubleToInt64Bits(sum);
      var exponent = (int)(bits >> 52) & 0x7FF;

      // rounding the sum again matters only half way between two numbers, which are wider apart below the normal ones
      if ((bits & 0x1FFFFFFF) != 0x10000000 && exponent is < SMALLEST_SUBNORMAL_EXPONENT or > SMALLEST_NORMAL_EXPONENT)
        return (float)sum;

      if (exponent == 0x7FF)
        return (float)sum;

      // what the sum lost goes into its lowest bit, so the second rounding sees on which side of the middle it is
      var isNegative = bits < 0;
      var lost = isNegative == product < z
        ? (double)((double)(product - sum) + z)
        : (double)((double)(z - sum) + product);

      if (lost == 0)
        return (float)sum;

      if (isNegative != lost < 0)
        --bits;

      return (float)BitConverter.Int64BitsToDouble(bits | 1);
    }
  }
}

#endif
