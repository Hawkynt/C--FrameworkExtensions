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

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MethodImplOptions = Utilities.MethodImplOptions;

namespace Hawkynt.ColorProcessing.Dithering;

/// <summary>
/// The void-and-cluster ranking behind <see cref="BlueNoiseDitherer"/> and
/// <see cref="VoidAndClusterDitherer"/>, made once per size and kept.
/// </summary>
/// <remarks>
/// Reference: R.A. Ulichney 1993, "The Void-and-Cluster Method for Dither Array Generation".
/// Both ditherers carried their own copy of the same O(n^6) generator and made a fresh matrix in
/// every constructor call that was not one of their cached sizes; a 64 x 64 blue-noise picture took
/// minutes before its first pixel, and 128 x 128 hours.
/// </remarks>
internal static class VoidAndClusterRanking {

  private static readonly Dictionary<int, int[]> _Ranks = new();

  /// <summary>The rank of every pixel of a size x size matrix, row by row, made on first use and kept.</summary>
  /// <remarks>The array is shared: callers must not change it.</remarks>
  public static int[] For(int size) {
    lock (_Ranks) {
      if (!_Ranks.TryGetValue(size, out var ranks))
        _Ranks[size] = ranks = _Generate(size);

      return ranks;
    }
  }

  /// <summary>
  /// Ranks every pixel of a size x size torus by a simplified void-and-cluster approach.
  /// </summary>
  /// <returns>The rank of each pixel, row by row; a permutation of 0 .. size*size-1.</returns>
  /// <remarks>
  /// <para>
  /// Each step picks the tightest cluster (or largest void) by its Gaussian-weighted neighbourhood
  /// energy. Computing that energy afresh for every candidate on every step made the whole thing
  /// O(n^6) for an n x n matrix, which is minutes for 64 and hours for 128. Toggling one pixel only
  /// changes every pixel's energy by the kernel weight at their offset, so the energies are kept in
  /// a table and updated by one O(n^2) pass per step instead, making the matrix O(n^4).
  /// </para>
  /// <para>
  /// The energies are held in fixed point so that equal neighbourhoods have bit-identical energies
  /// whatever order their terms were added in: the checkerboard start is full of exact ties, and
  /// those are broken by raster order exactly as before.
  /// </para>
  /// </remarks>
  private static int[] _Generate(int size) {
    var totalPixels = size * size;
    var initialOnes = totalPixels / 2;
    var kernel = _WrappedKernel(size);
    var binary = new bool[totalPixels];
    var rank = new int[totalPixels];
    var energy = new long[totalPixels];

    // Phase 1: remove the tightest clusters from the initial pattern, ranking downward.
    var count = _SeedCheckerboard(binary, size, initialOnes);
    for (var i = 0; i < totalPixels; ++i)
      if (binary[i])
        _Splat(energy, kernel, size, i, 1);

    for (var currentRank = initialOnes - 1; count > 0; --count, --currentRank) {
      var cluster = _ArgMax(energy, binary, true);
      binary[cluster] = false;
      rank[cluster] = currentRank;
      _Splat(energy, kernel, size, cluster, -1);
    }

    // Phase 2: restore the initial pattern and fill the largest voids, ranking upward.
    count = _SeedCheckerboard(binary, size, initialOnes);
    Array.Clear(energy, 0, energy.Length);
    for (var i = 0; i < totalPixels; ++i)
      if (!binary[i])
        _Splat(energy, kernel, size, i, 1);

    for (var currentRank = initialOnes; count < totalPixels; ++count, ++currentRank) {
      var voidIndex = _ArgMax(energy, binary, false);
      binary[voidIndex] = true;
      rank[voidIndex] = currentRank;
      _Splat(energy, kernel, size, voidIndex, -1);
    }

    return rank;
  }

  /// <summary>Sets the checkerboard the ranking starts from and returns how many pixels it set.</summary>
  private static int _SeedCheckerboard(bool[] binary, int size, int initialOnes) {
    Array.Clear(binary, 0, binary.Length);
    var count = 0;
    for (var y = 0; y < size; ++y)
    for (var x = 0; x < size; ++x)
      if ((x + y) % 2 == 0 && count < initialOnes) {
        binary[y * size + x] = true;
        ++count;
      }

    return count;
  }

  /// <summary>
  /// The Gaussian weight of every offset, folded onto the torus: the neighbourhood spans offsets
  /// -n/2 to +n/2, so for an even size the two ends land on the same column and both count.
  /// </summary>
  /// <remarks>Weights are scaled to fixed point; see <see cref="_Generate"/>.</remarks>
  private static long[] _WrappedKernel(int size) {
    var sigma = size / 4.0f;
    var sigmaSq2 = 2 * sigma * sigma;
    var weights = new double[size * size];
    for (var dy = -size / 2; dy <= size / 2; ++dy)
    for (var dx = -size / 2; dx <= size / 2; ++dx) {
      if (dx == 0 && dy == 0)
        continue;

      var ox = (dx + size) % size;
      var oy = (dy + size) % size;
      weights[oy * size + ox] += Math.Exp(-(dx * dx + dy * dy) / sigmaSq2);
    }

    var kernel = new long[weights.Length];
    for (var i = 0; i < weights.Length; ++i)
      kernel[i] = (long)Math.Round(weights[i] * _ENERGY_SCALE);

    return kernel;
  }

  /// <summary>Fixed-point scale of the energies: up to a 1024 x 1024 matrix, the largest possible sum stays inside a long.</summary>
  private const double _ENERGY_SCALE = 1L << 40;

  /// <summary>Adds (or removes) one pixel's contribution to the energy of every pixel.</summary>
  /// <remarks>
  /// The pixel at p sees q with the weight at offset q - p, which equals the weight at p - q since
  /// the kernel is symmetric. So row py takes kernel row (py - qy) mod n rotated by qx: two
  /// contiguous runs, which is what lets the update use whole vectors.
  /// </remarks>
  private static void _Splat(long[] energy, long[] kernel, int size, int pixel, int sign) {
    var qy = pixel / size;
    var qx = pixel % size;
    for (var py = 0; py < size; ++py) {
      var ky = py - qy;
      if (ky < 0)
        ky += size;

      // Columns qx.. take kernel columns 0..; columns ..qx-1 take the rest.
      _Accumulate(energy, py * size + qx, kernel, ky * size, size - qx, sign);
      _Accumulate(energy, py * size, kernel, ky * size + size - qx, qx, sign);
    }
  }

  /// <summary>Adds or subtracts <paramref name="count"/> kernel weights onto as many energies.</summary>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static void _Accumulate(long[] energy, int energyStart, long[] kernel, int kernelStart, int count, int sign) {
    var i = 0;
#if SUPPORTS_VECTOR
    var width = System.Numerics.Vector<long>.Count;
    if (System.Numerics.Vector.IsHardwareAccelerated)
      for (; i + width <= count; i += width) {
        var target = new System.Numerics.Vector<long>(energy, energyStart + i);
        var weights = new System.Numerics.Vector<long>(kernel, kernelStart + i);
        (sign > 0 ? target + weights : target - weights).CopyTo(energy, energyStart + i);
      }
#endif
    if (sign > 0)
      for (; i < count; ++i)
        energy[energyStart + i] += kernel[kernelStart + i];
    else
      for (; i < count; ++i)
        energy[energyStart + i] -= kernel[kernelStart + i];
  }

  /// <summary>The first pixel in raster order with the highest energy among those in the given state.</summary>
  private static int _ArgMax(long[] energy, bool[] binary, bool state) {
    var best = -1;
    var bestEnergy = long.MinValue;
    for (var i = 0; i < energy.Length; ++i)
      if (binary[i] == state && energy[i] > bestEnergy) {
        bestEnergy = energy[i];
        best = i;
      }

    return best;
  }
}
