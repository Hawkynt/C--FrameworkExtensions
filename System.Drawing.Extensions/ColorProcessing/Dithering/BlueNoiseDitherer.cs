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
/// Blue noise dithering using precomputed noise textures for high-quality spatial distribution.
/// </summary>
/// <remarks>
/// <para>
/// Blue noise dithering produces visually pleasing results by distributing error using
/// a precomputed noise pattern that has most of its energy at high frequencies.
/// This eliminates low-frequency patterns that are more noticeable to the human eye.
/// </para>
/// <para>
/// The blue noise pattern is tiled across the image, providing consistent high-quality
/// results without the directional artifacts common in ordered dithering.
/// </para>
/// <para>
/// Reference: Various authors - Blue noise patterns can be generated using void-and-cluster
/// or other methods. The patterns used here are precomputed for optimal performance.
/// </para>
/// </remarks>
[Ditherer("Blue Noise", Description = "High-quality dithering with blue noise distribution", Type = DitheringType.Noise)]
public readonly struct BlueNoiseDitherer : IDitherer {

  private const int _DEFAULT_MATRIX_SIZE = 8; // Small size for quick initialization; use Size64x64/Size128x128 for higher quality


  private readonly int _matrixSize;
  private readonly float[] _noiseMatrix;

  /// <summary>Pre-configured instance with 8x8 noise matrix (default size).</summary>
  public static BlueNoiseDitherer Size8x8 => new(_DEFAULT_MATRIX_SIZE, _MatrixFor(_DEFAULT_MATRIX_SIZE));

  /// <summary>Pre-configured instance with 64x64 noise matrix.</summary>
  public static BlueNoiseDitherer Size64x64 => new(64, _MatrixFor(64));

  /// <summary>Pre-configured instance with 128x128 noise matrix (higher quality).</summary>
  public static BlueNoiseDitherer Size128x128 => new(128, _MatrixFor(128));

  /// <summary>
  /// Creates a blue noise ditherer with the specified matrix size.
  /// </summary>
  /// <param name="matrixSize">Size of the noise matrix (e.g., 64, 128).</param>
  public BlueNoiseDitherer(int matrixSize = _DEFAULT_MATRIX_SIZE) {
    this._matrixSize = matrixSize;
    this._noiseMatrix = _MatrixFor(matrixSize);
  }

  /// <summary>
  /// Private constructor for lazy-initialized static instances.
  /// </summary>
  private BlueNoiseDitherer(int matrixSize, float[] precomputedMatrix) {
    this._matrixSize = matrixSize;
    this._noiseMatrix = precomputedMatrix;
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

    // Handle default struct initialization (matrixSize = 0, noiseMatrix = null)
    var matrixSize = this._matrixSize > 0 ? this._matrixSize : _DEFAULT_MATRIX_SIZE;
    var noiseMatrix = this._noiseMatrix ?? _MatrixFor(_DEFAULT_MATRIX_SIZE);

#if SUPPORTS_INTRINSICS
    // float-domain SIMD across 4 pixels of B/G/R add+clamp; scalar quantize per
    // channel preserves bit-exact output. Stackalloc'd once outside loops to avoid CA2014.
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
        var matrixRowOffset = (y % matrixSize) * matrixSize;
        var rowSource = source + y * sourceStride;
        var x = 0;

        var srcBase = (byte*)rowSource;
        for (; x < simdEnd; x += 4) {
          ThresholdDithererSimd.DecodeBgra4Pixels(srcBase + x * 4, bChannels, gChannels, rChannels, alphaBytes);

          // Compute 4 per-pixel thresholds.
          for (var lane = 0; lane < 4; ++lane)
            thresholds4[lane] = noiseMatrix[matrixRowOffset + ((x + lane) % matrixSize)];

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

            // Bgra8888 component convention: (C1, C2, C3, A) = (R, G, B, A).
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

          var threshold = noiseMatrix[matrixRowOffset + (x % matrixSize)];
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
        var matrixRowOffset = (y % matrixSize) * matrixSize;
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

          // Get threshold from blue noise matrix (range: -0.5 to +0.5)
          var threshold = noiseMatrix[matrixRowOffset + (x % matrixSize)];

          // Apply threshold to each color channel (scaled appropriately for normalized values)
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

  /// <summary>The thresholds made so far, by matrix size.</summary>
  private static readonly Dictionary<int, float[]> _Matrices = new();

  /// <summary>The blue-noise thresholds (-0.5 to +0.5) of the given size, made on first use and kept.</summary>
  private static float[] _MatrixFor(int size) {
    lock (_Matrices) {
      if (_Matrices.TryGetValue(size, out var matrix))
        return matrix;

      var ranks = VoidAndClusterRanking.For(size);
      var totalPixels = ranks.Length;
      matrix = new float[totalPixels];
      for (var i = 0; i < totalPixels; ++i)
        matrix[i] = (ranks[i] + 0.5f) / totalPixels - 0.5f;

      return _Matrices[size] = matrix;
    }
  }
}
