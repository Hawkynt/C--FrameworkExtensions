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

using System.Diagnostics;
using Hawkynt.ColorProcessing.Dithering;
using NUnit.Framework;

namespace System.Drawing.Tests.ColorProcessing;

[TestFixture]
[Category("Unit")]
[Category("ColorProcessing")]
[Category("Dithering")]
public class VoidAndClusterRankingTests {

  [TestCase(4)]
  [TestCase(8)]
  [TestCase(16)]
  [TestCase(64)]
  [TestCase(128)]
  public void Ranking_IsAPermutation(int size) {
    var ranks = VoidAndClusterRanking.For(size);

    Assert.That(ranks, Has.Length.EqualTo(size * size));
    Assert.That(ranks, Is.EquivalentTo(Enumerable(size * size)));
  }

  [Test]
  public void Ranking_IsMadeOncePerSize() => Assert.That(VoidAndClusterRanking.For(32), Is.SameAs(VoidAndClusterRanking.For(32)));

  [Test]
  public void Ranking_FirstHalfOfTheCheckerboardIsSpreadEvenly() {
    // Every threshold level of a blue-noise matrix is itself an even scatter: at 50% the ones are
    // exactly the starting checkerboard, so no two of them touch along a row or column.
    const int size = 16;
    var ranks = VoidAndClusterRanking.For(size);
    for (var y = 0; y < size; ++y)
    for (var x = 0; x < size; ++x) {
      var on = ranks[y * size + x] < size * size / 2;
      Assert.That(on, Is.EqualTo((x + y) % 2 == 0), $"({x}, {y})");
    }
  }

  [Test]
  [Category("Performance")]
  public void Ranking_Of128_TakesSecondsNotHours() {
    // The old generator recomputed every candidate's energy on every step, O(n^6): 64 x 64 took
    // minutes and 128 x 128 hours. The incremental one is O(n^4).
    var watch = Stopwatch.StartNew();
    _ = VoidAndClusterRanking.For(127);
    Assert.That(watch.Elapsed, Is.LessThan(TimeSpan.FromSeconds(60)));
  }

  private static int[] Enumerable(int count) {
    var result = new int[count];
    for (var i = 0; i < count; ++i)
      result[i] = i;
    return result;
  }
}
