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
#if SUPPORTS_INTRINSICS
using System.Runtime.Intrinsics.X86;
#endif
using Hawkynt.ColorProcessing.Metrics;
using Hawkynt.ColorProcessing.Storage;
using MethodImplOptions = Utilities.MethodImplOptions;

using Hawkynt.ColorProcessing.ColorMath;

namespace Hawkynt.ColorProcessing.Dithering;

/// <summary>
/// Void and Cluster dithering algorithm for generating blue noise patterns.
/// </summary>
/// <remarks>
/// <para>Reference: R.A. Ulichney 1993 "The Void-and-Cluster Method for Dither Array Generation"</para>
/// <para>SPIE/IS&amp;T Symposium on Electronic Imaging Science and Technology</para>
/// <para>This algorithm generates high-quality blue noise patterns for dithering.</para>
/// </remarks>
[Ditherer("Void and Cluster", Description = "Blue noise dithering using void and cluster method", Type = DitheringType.Ordered, Author = "Robert Ulichney", Year = 1993)]
public readonly struct VoidAndClusterDitherer : IDitherer {

  private const int _DEFAULT_MATRIX_SIZE = 4;

  /// <summary>The threshold matrices made so far, by size.</summary>
  private static readonly Dictionary<int, float[,]> _Matrices = new();

  private readonly int _matrixSize;
  private readonly float[,] _ditherMatrix;

  /// <summary>Pre-configured instance with 4x4 matrix (default size).</summary>
  public static VoidAndClusterDitherer Size4x4 => new(_DEFAULT_MATRIX_SIZE, _MatrixFor(_DEFAULT_MATRIX_SIZE));

  /// <summary>Pre-configured instance with 8x8 matrix.</summary>
  public static VoidAndClusterDitherer Size8x8 => new(8, _MatrixFor(8));

  /// <summary>Pre-configured instance with 16x16 matrix.</summary>
  public static VoidAndClusterDitherer Size16x16 => new(16, _MatrixFor(16));

  /// <summary>Pre-configured instance with 32x32 matrix.</summary>
  public static VoidAndClusterDitherer Size32x32 => new(32, _MatrixFor(32));

  /// <summary>
  /// Creates a Void and Cluster ditherer with the specified matrix size.
  /// </summary>
  /// <param name="matrixSize">Size of the dither matrix (must be power of 2).</param>
  public VoidAndClusterDitherer(int matrixSize = _DEFAULT_MATRIX_SIZE) {
    this._matrixSize = matrixSize;
    this._ditherMatrix = _MatrixFor(matrixSize);
  }

  /// <summary>
  /// Private constructor for lazy-initialized static instances.
  /// </summary>
  private VoidAndClusterDitherer(int matrixSize, float[,] precomputedMatrix) {
    this._matrixSize = matrixSize;
    this._ditherMatrix = precomputedMatrix;
  }

  /// <inheritdoc />
  public bool RequiresSequentialProcessing => false;

  /// <inheritdoc />
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public unsafe void Dither<TWork, TMetric>(
    TWork* source,
    byte* indices,
    int width,
    int height,
    int sourceStride,
    int targetStride,
    int startY,
    in TMetric metric,
    TWork[] palette)
    where TWork : unmanaged, IColorSpace4<TWork>
    where TMetric : struct, IColorMetric<TWork> {

    var lookup = new PaletteLookup<TWork, TMetric>(palette, metric);
    var endY = startY + height;

    // Handle default struct initialization (matrixSize = 0, ditherMatrix = null)
    var matrixSize = this._matrixSize > 0 ? this._matrixSize : _DEFAULT_MATRIX_SIZE;
    var ditherMatrix = this._ditherMatrix ?? _MatrixFor(_DEFAULT_MATRIX_SIZE);

#if SUPPORTS_INTRINSICS
    // float-domain SIMD across 4 pixels of B/G/R add+clamp; scalar quantize.
    // Eligibility check is loop-invariant — hoisted out of the y-loop so the JIT sees
    // two distinct hot loops, and so legacy TFMs (net35/40/45/48) don't pay a per-row
    // Sse2.IsSupported field load.
    var simdEligible = Sse2.IsSupported && typeof(TWork) == typeof(Bgra8888) && width >= 4;
    if (simdEligible) {
      var simdEnd = width & ~3;
      var bChannels = stackalloc float[4];
      var gChannels = stackalloc float[4];
      var rChannels = stackalloc float[4];
      var alphaBytes = stackalloc byte[4];
      var thresholds4 = stackalloc float[4];

      for (var y = startY; y < endY; ++y) {
        var matrixY = y % matrixSize;
        var rowSource = source + y * sourceStride;
        var x = 0;

        var srcBase = (byte*)rowSource;
        for (; x < simdEnd; x += 4) {
          ThresholdDithererSimd.DecodeBgra4Pixels(srcBase + x * 4, bChannels, gChannels, rChannels, alphaBytes);

          for (var lane = 0; lane < 4; ++lane)
            thresholds4[lane] = ditherMatrix[(x + lane) % matrixSize, matrixY] - 0.5f;

          ThresholdDithererSimd.AddThresholdAndClamp_4Pixels(bChannels, gChannels, rChannels, thresholds4);

          for (var lane = 0; lane < 4; ++lane) {
            var targetIdx = y * targetStride + x + lane;
            var color = rowSource[x + lane];
            var nearestIdx = lookup.FindNearest(color, out var nearestColor);
            var (c1, c2, c3, a) = color.ToNormalized();
            var (n1, n2, n3, na) = nearestColor.ToNormalized();
            var distToNearest = Math.Abs(c1.ToFloat() - n1.ToFloat()) +
                                Math.Abs(c2.ToFloat() - n2.ToFloat()) +
                                Math.Abs(c3.ToFloat() - n3.ToFloat()) +
                                Math.Abs(a.ToFloat() - na.ToFloat());
            if (distToNearest < 0.02f) {
              indices[targetIdx] = (byte)nearestIdx;
              continue;
            }

            var adjustedColor = ColorFactory.FromNormalized_4<TWork>(
              UNorm32.FromFloatClamped(rChannels[lane]),
              UNorm32.FromFloatClamped(gChannels[lane]),
              UNorm32.FromFloatClamped(bChannels[lane]),
              UNorm32.FromByte(alphaBytes[lane])
            );
            indices[targetIdx] = (byte)lookup.FindNearest(adjustedColor);
          }
        }

        // Tail: width-mod-4 leftover lanes.
        for (; x < width; ++x) {
          var targetIdx = y * targetStride + x;
          var color = rowSource[x];
          var nearestIdx = lookup.FindNearest(color, out var nearestColor);
          var (c1, c2, c3, a) = color.ToNormalized();
          var (n1, n2, n3, na) = nearestColor.ToNormalized();
          var distToNearest = Math.Abs(c1.ToFloat() - n1.ToFloat()) +
                              Math.Abs(c2.ToFloat() - n2.ToFloat()) +
                              Math.Abs(c3.ToFloat() - n3.ToFloat()) +
                              Math.Abs(a.ToFloat() - na.ToFloat());
          if (distToNearest < 0.02f) {
            indices[targetIdx] = (byte)nearestIdx;
            continue;
          }

          var threshold = ditherMatrix[x % matrixSize, matrixY] - 0.5f;
          var adjustedC1 = ColorConverter.Saturate(c1.ToFloat() + threshold);
          var adjustedC2 = ColorConverter.Saturate(c2.ToFloat() + threshold);
          var adjustedC3 = ColorConverter.Saturate(c3.ToFloat() + threshold);

          var adjustedColor = ColorFactory.FromNormalized_4<TWork>(
            UNorm32.FromFloatClamped(adjustedC1),
            UNorm32.FromFloatClamped(adjustedC2),
            UNorm32.FromFloatClamped(adjustedC3),
            a
          );

          indices[targetIdx] = (byte)lookup.FindNearest(adjustedColor);
        }
      }
    } else
#endif
    {
      for (var y = startY; y < endY; ++y) {
        var matrixY = y % matrixSize;
        var rowSource = source + y * sourceStride;

        for (var x = 0; x < width; ++x) {
          var targetIdx = y * targetStride + x;

          // Read pre-decoded source pixel from the working buffer.
          var color = rowSource[x];

          // First check if this color is very close to a palette entry (exact or near-exact match)
          // In that case, skip threshold adjustment to preserve exact matches
          var nearestIdx = lookup.FindNearest(color, out var nearestColor);
          var (c1, c2, c3, a) = color.ToNormalized();
          var (n1, n2, n3, na) = nearestColor.ToNormalized();
          var distToNearest = Math.Abs(c1.ToFloat() - n1.ToFloat()) +
                              Math.Abs(c2.ToFloat() - n2.ToFloat()) +
                              Math.Abs(c3.ToFloat() - n3.ToFloat()) +
                              Math.Abs(a.ToFloat() - na.ToFloat());

          // If the color is very close to the nearest palette entry, use it directly
          if (distToNearest < 0.02f) {
            indices[targetIdx] = (byte)nearestIdx;
            continue;
          }

          // Get threshold from matrix (centered around 0)
          var threshold = ditherMatrix[x % matrixSize, matrixY] - 0.5f;

          // Apply threshold to each channel
          var adjustedC1 = ColorConverter.Saturate(c1.ToFloat() + threshold);
          var adjustedC2 = ColorConverter.Saturate(c2.ToFloat() + threshold);
          var adjustedC3 = ColorConverter.Saturate(c3.ToFloat() + threshold);

          // Create adjusted color
          var adjustedColor = ColorFactory.FromNormalized_4<TWork>(
            UNorm32.FromFloatClamped(adjustedC1),
            UNorm32.FromFloatClamped(adjustedC2),
            UNorm32.FromFloatClamped(adjustedC3),
            a
          );

          // Find nearest palette color
          indices[targetIdx] = (byte)lookup.FindNearest(adjustedColor);
        }
      }
    }
  }

  /// <summary>The thresholds (0 to 1) of the given size, indexed [x, y], made on first use and kept.</summary>
  private static float[,] _MatrixFor(int size) {
    lock (_Matrices) {
      if (_Matrices.TryGetValue(size, out var matrix))
        return matrix;

      var ranks = VoidAndClusterRanking.For(size);
      var totalPixels = ranks.Length;
      matrix = new float[size, size];
      for (var y = 0; y < size; ++y)
      for (var x = 0; x < size; ++x)
        matrix[x, y] = (ranks[y * size + x] + 0.5f) / totalPixels;

      return _Matrices[size] = matrix;
    }
  }
}
