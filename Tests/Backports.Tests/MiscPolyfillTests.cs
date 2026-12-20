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
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;

namespace Backports.Tests;

/// <summary>Single-member polyfills too small for a fixture of their own.</summary>
[TestFixture]
[Category("Unit")]
[Category("Backports")]
public class MiscPolyfillTests {

  private enum Shade { Light = 1, Dark = 2 }

  [Test]
  [Category("HappyPath")]
  public void EnumParse_Generic_ParsesNamesAndIgnoresCaseOnRequest() {
    Assert.That(Enum.Parse<Shade>("Dark"), Is.EqualTo(Shade.Dark));
    Assert.That(Enum.Parse<Shade>("light", true), Is.EqualTo(Shade.Light));
    Assert.Throws<ArgumentException>(() => Enum.Parse<Shade>("light"));
  }

  [Test]
  [Category("HappyPath")]
  public void ConvertToBase64String_Span_MatchesTheArrayOverload() {
    var bytes = new byte[] { 1, 2, 3, 250, 251 };
    Assert.That(Convert.ToBase64String(new ReadOnlySpan<byte>(bytes)), Is.EqualTo(Convert.ToBase64String(bytes)));
    Assert.That(Convert.ToBase64String(ReadOnlySpan<byte>.Empty), Is.EqualTo(string.Empty));
  }

  [Test]
  [Category("HappyPath")]
  public void TaskIsCompletedSuccessfully_OnlyForRanToCompletion() {
    Assert.That(Task.FromResult(1).IsCompletedSuccessfully, Is.True);
    var failed = new TaskCompletionSource<int>();
    failed.SetException(new InvalidOperationException());
    Assert.That(failed.Task.IsCompletedSuccessfully, Is.False);
    Assert.That(new TaskCompletionSource<int>().Task.IsCompletedSuccessfully, Is.False);
  }

  [Test]
  [Category("HappyPath")]
  public void ValueTaskFactories_CarryTheirOutcome() {
    Assert.That(ValueTask.FromResult(5).Result, Is.EqualTo(5));
    Assert.That(ValueTask.CompletedTask.IsCompleted, Is.True);
    Assert.That(ValueTask.FromException(new InvalidOperationException()).IsFaulted, Is.True);
    Assert.That(ValueTask.FromException<int>(new InvalidOperationException()).IsFaulted, Is.True);
    using var cancelled = new CancellationTokenSource();
    cancelled.Cancel();
    Assert.That(ValueTask.FromCanceled(cancelled.Token).IsCanceled, Is.True);
  }

  [Test]
  [Category("HappyPath")]
  public void CancellationTokenRegister_WithToken_HandsTheTokenToTheCallback() {
    using var source = new CancellationTokenSource();
    object? seenState = null;
    var seenToken = CancellationToken.None;
    using (source.Token.Register((state, token) => { seenState = state; seenToken = token; }, "state")) {
      source.Cancel();
    }

    Assert.That(seenState, Is.EqualTo("state"));
    Assert.That(seenToken, Is.EqualTo(source.Token));
  }

  [TestCase("abc", 0, 1)]
  [TestCase("e\u0301x", 0, 2)]
  [TestCase("", 0, 0)]
  [Category("HappyPath")]
  public void StringInfoGetNextTextElementLength_CountsOneGrapheme(string text, int index, int expected)
    => Assert.That(StringInfo.GetNextTextElementLength(text, index), Is.EqualTo(expected));

  [Test]
  [Category("HappyPath")]
  public void ConditionalWeakTableAddOrUpdate_ReplacesAnExistingValue() {
    var table = new ConditionalWeakTable<object, string>();
    var key = new object();
    table.AddOrUpdate(key, "one");
    table.AddOrUpdate(key, "two");
    Assert.That(table.TryGetValue(key, out var value) && value == "two");
  }

  [Test]
  [Category("HappyPath")]
  public void FileMove_Overwrite_ReplacesTheDestination() {
    var source = Path.GetTempFileName();
    var target = Path.GetTempFileName();
    try {
      File.WriteAllText(source, "new");
      File.WriteAllText(target, "old");
      File.Move(source, target, true);
      Assert.That(File.Exists(source), Is.False);
      Assert.That(File.ReadAllText(target), Is.EqualTo("new"));
    } finally {
      File.Delete(source);
      File.Delete(target);
    }
  }

  [Test]
  [Category("HappyPath")]
  public void SpanSort_SortsInPlace() {
    var values = new[] { 3, 1, 2 };
    new Span<int>(values).Sort();
    Assert.That(values, Is.EqualTo(new[] { 1, 2, 3 }));
    new Span<int>(values).Sort((a, b) => b.CompareTo(a));
    Assert.That(values, Is.EqualTo(new[] { 3, 2, 1 }));
  }

  [Test]
  [Category("HappyPath")]
  public void DictionaryRemove_WithValue_ReturnsTheRemovedValueOnlyWhenPresent() {
    var map = new Dictionary<string, int> { ["a"] = 1, ["b"] = 2 };

    Assert.That(map.Remove("a", out var removed), Is.True);
    Assert.That(removed, Is.EqualTo(1));
    Assert.That(map.ContainsKey("a"), Is.False);
    Assert.That(map.Remove("missing", out var none), Is.False);
    Assert.That(none, Is.EqualTo(0));
    Assert.That(map.Count, Is.EqualTo(1));
  }

  [Test]
  [Category("HappyPath")]
  public unsafe void NativeMemory_AllocZeroed_ByElements_ZeroesEveryElement() {
    var block = (long*)NativeMemory.AllocZeroed((nuint)5, (nuint)sizeof(long));
    try {
      for (var i = 0; i < 5; ++i)
        Assert.That(block[i], Is.EqualTo(0L));
    } finally {
      NativeMemory.Free(block);
    }
  }

  [Test]
  [Category("Exception")]
  public unsafe void NativeMemory_Alloc_ByElements_ThrowsOnOverflow()
    => Assert.Throws<OutOfMemoryException>(() => NativeMemory.Alloc(~(nuint)0, (nuint)2));

  [Test]
  [Category("HappyPath")]
  public void EncodingLatin1_MapsEveryByteToTheSameCodePoint() {
    var bytes = new byte[256];
    for (var i = 0; i < bytes.Length; ++i)
      bytes[i] = (byte)i;

    var text = Encoding.Latin1.GetString(bytes);
    Assert.That(text.Length, Is.EqualTo(256));
    for (var i = 0; i < text.Length; ++i)
      Assert.That((int)text[i], Is.EqualTo(i));
    Assert.That(Encoding.Latin1.GetBytes(text), Is.EqualTo(bytes));
  }

  [StructLayout(LayoutKind.Sequential)]
  private struct Pair { public int A; public long B; }

  [Test]
  [Category("HappyPath")]
  public void MarshalSizeOf_Generic_MatchesTheTypeOverload() {
    Assert.That(Marshal.SizeOf<int>(), Is.EqualTo(4));
    Assert.That(Marshal.SizeOf<Pair>(), Is.EqualTo(Marshal.SizeOf(typeof(Pair))));
    Assert.That(Marshal.SizeOf(new Pair()), Is.EqualTo(16));
  }

  private static int[] _SpanToArray(ReadOnlySpan<int> values) => values.ToArray();

  private int[] _InstanceSpanToArray(ReadOnlySpan<int> values) => values.ToArray();

  [Test]
  [Category("HappyPath")]
  public void RuntimeHelpers_InitializeArray_ConstantInitializersKeepTheirValues() {
    // Array initializers and spans of constants wider than a byte are filled from the module's data.
    int[] array = [1, -2, 3, int.MaxValue, int.MinValue, 6, 7, 8];
    Assert.That(array, Is.EqualTo(new[] { 1, -2, 3, int.MaxValue, int.MinValue, 6, 7, 8 }));
    Assert.That(_SpanToArray([10, 20, 30, 40]), Is.EqualTo(new[] { 10, 20, 30, 40 }));
    Assert.That(this._InstanceSpanToArray([5, 6, 7]), Is.EqualTo(new[] { 5, 6, 7 }));
    var doubles = new[] { 0.5, 1.5, 2.5, 3.5 };
    Assert.That(doubles[3], Is.EqualTo(3.5));
  }

}
