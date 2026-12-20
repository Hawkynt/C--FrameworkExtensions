using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading.Tasks;
using A = MixLib.A.Probe;
using B = MixLib.B.Probe;

/// <summary>
/// One check per lambda, so a type or method that fails to load is reported for the check that
/// needed it, rather than taking every other check down with the method being compiled.
/// </summary>
internal static class Program {

  private static int _failures;

  private static int Main() {
    Check("library A's own polyfills", () => A.Internals() ?? "");
    Check("library B's own polyfills", () => B.Internals() ?? "");
    Check("the host's own polyfills", () => {
      ArgumentNullException.ThrowIfNull("value");
      return "host".Contains('o') ? "" : "string.Contains(char)";
    });

    var values = new[] { 10, 20, 30, 40 };
    Check("an Index made by A, used by B", () => B.At(values, A.Last) == 40);
    Check("an Index made by the host, used by A", () => A.At(values, ^2) == 30);
    Check("a Range made by A, used by B", () => B.Slice(values, A.Middle).Length == 2);
    Check("a Range made by B, used by the host", () => values[B.Middle].Length == 2);
    Check("a ValueTuple made by A, used by B", () => B.Describe(A.Pair()) == "1:one");
    Check("a ValueTuple made by A, read by the host", () => A.Pair().Name == "one");
    Check("an array passed as A's ReadOnlySpan", () => A.Sum(values) == 100);
    Check("the host's ReadOnlySpan passed to B", () => B.Sum(new ReadOnlySpan<int>(values, 1, 2)) == 50);
    Check("an ImmutableArray made by A, used by B", () => B.Total(A.Numbers()) == 6);
    Check("the host's ImmutableArray used by A", () => A.Total(ImmutableArray.Create(4, 5)) == 9);
    Check("a ValueTask made by B, awaited by the host", () => B.Answer().Result == 42);
    Check("an IAsyncEnumerable made by A, enumerated by B", () => B.Sum(A.Count(5)) == 10);
    Check("the host's HashCode used by A and B", () => {
      var hash = new HashCode();
      hash.Add(7);
      return A.Hash(hash) == B.Hash(hash);
    });
    Check("A, B and the host bind the same runtime types", () => {
      Type[] host = [
        typeof(Index), typeof(Range), typeof((int, string)), typeof(ReadOnlySpan<int>), typeof(ValueTask<int>),
        typeof(ImmutableArray<int>), typeof(IAsyncEnumerable<int>), typeof(HashCode),
      ];
      var mismatches = "";
      foreach (var (side, types) in new[] { ("A", A.PolyfilledTypes), ("B", B.PolyfilledTypes) })
        for (var i = 0; i < host.Length; ++i)
          if (types[i] != host[i])
            mismatches += $" {side}:{types[i]}@{types[i].Assembly.GetName().Name}!=host@{host[i].Assembly.GetName().Name}";

      return mismatches;
    });

    Console.WriteLine(_failures == 0 ? "ok" : $"{_failures} failed");
    return _failures == 0 ? 0 : 1;
  }

  private static void Check(string what, Func<bool> check) => Check(what, () => check() ? "" : "wrong result");

  private static void Check(string what, Func<string> check) {
    string problem;
    try {
      problem = check();
    } catch (Exception exception) {
      problem = exception.GetType().Name + ": " + exception.Message;
    }

    if (problem.Length == 0)
      return;

    ++_failures;
    Console.WriteLine($"FAIL {what}: {problem}");
  }
}
