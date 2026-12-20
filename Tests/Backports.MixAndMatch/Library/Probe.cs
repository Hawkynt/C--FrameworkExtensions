using System;
using System.Buffers;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading.Tasks;

#if SIDE_A
namespace MixLib.A;
#else
namespace MixLib.B;
#endif

/// <summary>
/// Calls polyfills inside, and hands polyfilled types across its public surface. Each one Backports
/// either declares itself or takes from an official package, depending on the framework, so each is
/// a place where an asset of one framework can disagree with that of another.
/// </summary>
public static class Probe {

  /// <summary>Runs the polyfills this library calls itself; the name of the first that misbehaves, or <see langword="null"/>.</summary>
  public static string Internals() {
    ArgumentNullException.ThrowIfNull("value");
    if (!"abc".Contains('b'))
      return "string.Contains(char)";

    var chunks = new[] { 1, 2, 3, 4, 5 }.Chunk(2).ToArray();
    if (chunks.Length != 3 || chunks[2][0] != 5)
      return "Enumerable.Chunk";

    var values = new[] { 1, 2, 3, 4 };
    if (values[^1] != 4)
      return "Index on an array";

    var middle = values[1..^1];
    if (middle.Length != 2 || middle[0] != 2)
      return "Range on an array";

    if (Math.Clamp(7, 0, 5) != 5)
      return "Math.Clamp";

    if (HashCode.Combine(1, 2) != HashCode.Combine(1, 2))
      return "HashCode.Combine";

    ReadOnlySpan<int> span = values;
    if (span.Slice(1).Length != 3 || span[3] != 4)
      return "ReadOnlySpan";

    var (number, name) = Pair();
    if (number != 1 || name != "one")
      return "ValueTuple";

    var rented = ArrayPool<int>.Shared.Rent(4);
    ArrayPool<int>.Shared.Return(rented);
    if (rented.Length < 4)
      return "ArrayPool";

    if (Unsafe.SizeOf<long>() != 8)
      return "Unsafe.SizeOf";

    if (string.IsNullOrEmpty(RuntimeInformation.FrameworkDescription))
      return "RuntimeInformation";

    if (Answer().Result != 42)
      return "ValueTask";

    if (Sum(Count(4)) != 6)
      return "IAsyncEnumerable";

    if (Numbers().Length != 3 || Numbers()[2] != 3)
      return "ImmutableArray";

    var frozen = new Dictionary<int, string> { [1] = "one", [2] = "two" }.ToFrozenDictionary();
    if (frozen[2] != "two")
      return "FrozenDictionary";

    if (JsonSerializer.Serialize(new[] { 1, 2 }) != "[1,2]")
      return "JsonSerializer";

    return null;
  }

  public static Index Last => ^1;

  public static Range Middle => 1..^1;

  public static (int Number, string Name) Pair() => (1, "one");

  public static int At(int[] values, Index index) => values[index];

  public static int[] Slice(int[] values, Range range) => values[range];

  public static string Describe((int Number, string Name) pair) => pair.Number + ":" + pair.Name;

  public static int Sum(ReadOnlySpan<int> values) {
    var sum = 0;
    foreach (var value in values)
      sum += value;

    return sum;
  }

  public static ValueTask<int> Answer() => new(42);

  public static ImmutableArray<int> Numbers() => ImmutableArray.Create(1, 2, 3);

  public static int Total(ImmutableArray<int> numbers) => numbers.Sum();

  public static IAsyncEnumerable<int> Count(int below) => new Counter(below);

  // By hand rather than as an async iterator, which net20-net40 cannot compile.
  private sealed class Counter(int below) : IAsyncEnumerable<int>, IAsyncEnumerator<int> {
    public int Current { get; private set; } = -1;
    public IAsyncEnumerator<int> GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken = default) => this;
    public ValueTask<bool> MoveNextAsync() => new(++this.Current < below);
    public ValueTask DisposeAsync() => default;
  }

  public static int Sum(IAsyncEnumerable<int> source) {
    var sum = 0;
    var e = source.GetAsyncEnumerator();
    try {
      while (e.MoveNextAsync().AsTask().Result)
        sum += e.Current;
    } finally {
      e.DisposeAsync().AsTask().Wait();
    }

    return sum;
  }

  public static int Hash(HashCode hash) => hash.ToHashCode();

  /// <summary>The runtime types this library's polyfilled signatures bound to.</summary>
  public static Type[] PolyfilledTypes => [
    typeof(Index), typeof(Range), typeof((int, string)), typeof(ReadOnlySpan<int>), typeof(ValueTask<int>),
    typeof(ImmutableArray<int>), typeof(IAsyncEnumerable<int>), typeof(HashCode),
  ];
}
