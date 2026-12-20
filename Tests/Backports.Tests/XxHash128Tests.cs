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
using System.IO.Hashing;
using System.Text;
using NUnit.Framework;

namespace Backports.Tests;

[TestFixture]
[Category("Unit")]
[Category("Backports")]
[Category("XxHash128")]
public class XxHash128Tests {

  #region Static Hash Methods - Array

  [Test]
  [Category("HappyPath")]
  public void Hash_EmptyArray_ReturnsConsistentHash() {
    var data = Array.Empty<byte>();
    var hash1 = XxHash128.Hash(data);
    var hash2 = XxHash128.Hash(data);

    Assert.That(hash1, Is.EqualTo(hash2));
    Assert.That(hash1, Has.Length.EqualTo(16));
  }

  [Test]
  [Category("HappyPath")]
  public void Hash_SimpleData_ReturnsExpectedLength() {
    var data = Encoding.UTF8.GetBytes("Hello, World!");
    var hash = XxHash128.Hash(data);

    Assert.That(hash, Has.Length.EqualTo(16));
  }

  [Test]
  [Category("HappyPath")]
  public void Hash_SameDataSameSeed_ReturnsSameHash() {
    var data = Encoding.UTF8.GetBytes("Test data for hashing");
    var hash1 = XxHash128.Hash(data, 42);
    var hash2 = XxHash128.Hash(data, 42);

    Assert.That(hash1, Is.EqualTo(hash2));
  }

  [Test]
  [Category("HappyPath")]
  public void Hash_DifferentSeeds_ReturnsDifferentHashes() {
    var data = Encoding.UTF8.GetBytes("Test data for hashing");
    var hash1 = XxHash128.Hash(data, 0);
    var hash2 = XxHash128.Hash(data, 1);

    Assert.That(hash1, Is.Not.EqualTo(hash2));
  }

  [Test]
  [Category("HappyPath")]
  public void Hash_DifferentData_ReturnsDifferentHashes() {
    var data1 = Encoding.UTF8.GetBytes("Hello");
    var data2 = Encoding.UTF8.GetBytes("World");
    var hash1 = XxHash128.Hash(data1);
    var hash2 = XxHash128.Hash(data2);

    Assert.That(hash1, Is.Not.EqualTo(hash2));
  }

  #endregion

  #region Static Hash Methods - Span

  [Test]
  [Category("HappyPath")]
  public void Hash_Span_EmptyData_ReturnsConsistentHash() {
    ReadOnlySpan<byte> data = Array.Empty<byte>();
    var hash1 = XxHash128.Hash(data);
    var hash2 = XxHash128.Hash(data);

    Assert.That(hash1, Is.EqualTo(hash2));
    Assert.That(hash1, Has.Length.EqualTo(16));
  }

  [Test]
  [Category("HappyPath")]
  public void Hash_Span_SimpleData_ReturnsExpectedLength() {
    ReadOnlySpan<byte> data = Encoding.UTF8.GetBytes("Hello, World!");
    var hash = XxHash128.Hash(data);

    Assert.That(hash, Has.Length.EqualTo(16));
  }

  [Test]
  [Category("HappyPath")]
  public void Hash_Span_SameDataSameSeed_ReturnsSameHash() {
    ReadOnlySpan<byte> data = Encoding.UTF8.GetBytes("Test data for hashing");
    var hash1 = XxHash128.Hash(data, 42);
    var hash2 = XxHash128.Hash(data, 42);

    Assert.That(hash1, Is.EqualTo(hash2));
  }

  [Test]
  [Category("HappyPath")]
  public void Hash_Span_DifferentSeeds_ReturnsDifferentHashes() {
    ReadOnlySpan<byte> data = Encoding.UTF8.GetBytes("Test data for hashing");
    var hash1 = XxHash128.Hash(data, 0);
    var hash2 = XxHash128.Hash(data, 1);

    Assert.That(hash1, Is.Not.EqualTo(hash2));
  }

  #endregion

  #region Instance Methods

  [Test]
  [Category("HappyPath")]
  public void Append_MultipleChunks_ProducesConsistentHash() {
    var data = Encoding.UTF8.GetBytes("Hello, World! This is a longer test string for XXH128 hash algorithm testing.");

    var hasher1 = new XxHash128();
    hasher1.Append(data);
    var hash1 = hasher1.GetCurrentHash();

    var hasher2 = new XxHash128();
    var chunk1 = new byte[20];
    var chunk2 = new byte[20];
    var chunk3 = new byte[data.Length - 40];
    Array.Copy(data, 0, chunk1, 0, 20);
    Array.Copy(data, 20, chunk2, 0, 20);
    Array.Copy(data, 40, chunk3, 0, data.Length - 40);
    hasher2.Append(chunk1);
    hasher2.Append(chunk2);
    hasher2.Append(chunk3);
    var hash2 = hasher2.GetCurrentHash();

    Assert.That(hash1, Is.EqualTo(hash2));
  }

  [Test]
  [Category("HappyPath")]
  public void Reset_AfterAppend_ClearsState() {
    var hasher = new XxHash128();
    hasher.Append(Encoding.UTF8.GetBytes("Some data"));
    hasher.Reset();
    var hash = hasher.GetCurrentHash();

    var freshHasher = new XxHash128();
    var freshHash = freshHasher.GetCurrentHash();

    Assert.That(hash, Is.EqualTo(freshHash));
  }

  [Test]
  [Category("HappyPath")]
  public void GetCurrentHash_ReturnsCorrectLength() {
    var hasher = new XxHash128();
    hasher.Append(Encoding.UTF8.GetBytes("Test"));
    var hash = hasher.GetCurrentHash();

    Assert.That(hash, Has.Length.EqualTo(16));
  }

  [Test]
  [Category("HappyPath")]
  public void Constructor_WithSeed_ProducesDifferentHash() {
    var data = Encoding.UTF8.GetBytes("Test data");

    var hasher1 = new XxHash128(0);
    hasher1.Append(data);
    var hash1 = hasher1.GetCurrentHash();

    var hasher2 = new XxHash128(12345);
    hasher2.Append(data);
    var hash2 = hasher2.GetCurrentHash();

    Assert.That(hash1, Is.Not.EqualTo(hash2));
  }

  #endregion

  #region Instance Methods - Span

  [Test]
  [Category("HappyPath")]
  public void Append_Span_MultipleChunks_ProducesConsistentHash() {
    var data = Encoding.UTF8.GetBytes("Hello, World! This is a longer test string for XXH128 hash algorithm testing.");

    var hasher1 = new XxHash128();
    hasher1.Append((ReadOnlySpan<byte>)data);
    var hash1 = hasher1.GetCurrentHash();

    var hasher2 = new XxHash128();
    var spanChunk1 = new byte[20];
    var spanChunk2 = new byte[20];
    var spanChunk3 = new byte[data.Length - 40];
    Array.Copy(data, 0, spanChunk1, 0, 20);
    Array.Copy(data, 20, spanChunk2, 0, 20);
    Array.Copy(data, 40, spanChunk3, 0, data.Length - 40);
    hasher2.Append((ReadOnlySpan<byte>)spanChunk1);
    hasher2.Append((ReadOnlySpan<byte>)spanChunk2);
    hasher2.Append((ReadOnlySpan<byte>)spanChunk3);
    var hash2 = hasher2.GetCurrentHash();

    Assert.That(hash1, Is.EqualTo(hash2));
  }

  #endregion

  #region Edge Cases

  [Test]
  [Category("EdgeCase")]
  public void Hash_NullArray_ThrowsArgumentNullException() {
    Assert.Throws<ArgumentNullException>(() => XxHash128.Hash(null!));
  }

  [Test]
  [Category("EdgeCase")]
  public void Append_NullArray_ThrowsArgumentNullException() {
    var hasher = new XxHash128();
    Assert.Throws<ArgumentNullException>(() => hasher.Append((byte[])null!));
  }

  [Test]
  [Category("EdgeCase")]
  public void Hash_SingleByte_ReturnsValidHash() {
    var data = new byte[] { 0x42 };
    var hash = XxHash128.Hash(data);

    Assert.That(hash, Has.Length.EqualTo(16));
  }

  [Test]
  [Category("EdgeCase")]
  public void Hash_ExactlyOneStripe_ReturnsValidHash() {
    var data = new byte[64];
    new Random(42).NextBytes(data);
    var hash = XxHash128.Hash(data);

    Assert.That(hash, Has.Length.EqualTo(16));
  }

  [Test]
  [Category("EdgeCase")]
  public void Hash_MultipleStripes_ReturnsValidHash() {
    var data = new byte[256];
    new Random(42).NextBytes(data);
    var hash = XxHash128.Hash(data);

    Assert.That(hash, Has.Length.EqualTo(16));
  }

  [Test]
  [Category("EdgeCase")]
  public void Hash_VeryLargeData_ReturnsValidHash() {
    var data = new byte[10000];
    new Random(42).NextBytes(data);
    var hash = XxHash128.Hash(data);

    Assert.That(hash, Has.Length.EqualTo(16));
  }

  [Test]
  [Category("EdgeCase")]
  public void Array_And_Span_ProduceSameHash() {
    var data = Encoding.UTF8.GetBytes("Test data for comparison");
    var arrayHash = XxHash128.Hash(data);
    var spanHash = XxHash128.Hash((ReadOnlySpan<byte>)data);

    Assert.That(arrayHash, Is.EqualTo(spanHash));
  }

  #endregion

  #region Length classes

  // System.IO.Hashing 10.0's results for every XXH3-128 length class (0, 1-3, 4-8, 9-16, 17-128,
  // 129-240 and long inputs with one and two blocks), with and without a seed.

  /// <summary>The bytes (i * 31 + 7) for i below <paramref name="length"/>.</summary>
  private static byte[] _Pattern(int length) {
    var result = new byte[length];
    for (var i = 0; i < length; ++i)
      result[i] = (byte)(i * 31 + 7);

    return result;
  }

  private static byte[] _BigEndian(params ulong[] words) {
    var result = new byte[words.Length * 8];
    for (var w = 0; w < words.Length; ++w)
      for (var i = 0; i < 8; ++i)
        result[w * 8 + i] = (byte)(words[w] >> (56 - 8 * i));

    return result;
  }

  /// <summary>Appends <paramref name="data"/> in pieces of 1, 2, 3, ... bytes so every buffer boundary is crossed.</summary>
  private static void _AppendInGrowingPieces(Action<byte[], int, int> append, byte[] data) {
    for (int offset = 0, piece = 1; offset < data.Length; offset += piece, ++piece)
      append(data, offset, Math.Min(piece, data.Length - offset));
  }

  [TestCase(0, 0L, 0x99AA06D3014798D8uL, 0x6001C324468D497FuL)]
  [TestCase(3, 0L, 0x46F66CB935381565uL, 0x15F7093B173D005CuL)]
  [TestCase(8, 0L, 0x803C675A846CC6C2uL, 0x56BB836CEB6D4BAAuL)]
  [TestCase(16, 0L, 0x650FE308C566747DuL, 0xF853DD94614DFA07uL)]
  [TestCase(100, 0L, 0x7F5A1F03462E52B4uL, 0xD61D8DBFF22D515FuL)]
  [TestCase(200, 0L, 0x8D8629A1AEF9EF90uL, 0x60EA018811F9A437uL)]
  [TestCase(1000, 0L, 0xF534F51E82A81D29uL, 0x989765D0EA7A5ECDuL)]
  [TestCase(2049, 0L, 0x11999F258BAADB53uL, 0x5045460F5D85C275uL)]
  [TestCase(0, 555L, 0x14CB2BEAE8C3C785uL, 0xFD423BA6DB939144uL)]
  [TestCase(3, 555L, 0x6D19BCEEE4446E95uL, 0x20382C0A3AEB56DCuL)]
  [TestCase(8, 555L, 0xC63495970502F92DuL, 0x0DE0EB9F0B7451BFuL)]
  [TestCase(16, 555L, 0xB31E6EA693F25ED0uL, 0xB808C98D11E8D542uL)]
  [TestCase(100, 555L, 0xE689EAFAB57BD3ABuL, 0x2F13852388B09B39uL)]
  [TestCase(200, 555L, 0x1509B8FEB7686AD7uL, 0x3D9D7EFE0562FAD5uL)]
  [TestCase(1000, 555L, 0x39005AF53F42726DuL, 0xFD31037895E19196uL)]
  [TestCase(2049, 555L, 0x77F833A2F5A3DF6DuL, 0x4619154F77FBE278uL)]
  [Category("HappyPath")]
  public void Hash_EveryLengthClass_MatchesTheFramework(int length, long seed, ulong high, ulong low)
    => Assert.That(XxHash128.Hash(_Pattern(length), seed), Is.EqualTo(_BigEndian(high, low)));

  [TestCase(0, 0L, 0x99AA06D3014798D8uL, 0x6001C324468D497FuL)]
  [TestCase(3, 0L, 0x46F66CB935381565uL, 0x15F7093B173D005CuL)]
  [TestCase(8, 0L, 0x803C675A846CC6C2uL, 0x56BB836CEB6D4BAAuL)]
  [TestCase(16, 0L, 0x650FE308C566747DuL, 0xF853DD94614DFA07uL)]
  [TestCase(100, 0L, 0x7F5A1F03462E52B4uL, 0xD61D8DBFF22D515FuL)]
  [TestCase(200, 0L, 0x8D8629A1AEF9EF90uL, 0x60EA018811F9A437uL)]
  [TestCase(1000, 0L, 0xF534F51E82A81D29uL, 0x989765D0EA7A5ECDuL)]
  [TestCase(2049, 0L, 0x11999F258BAADB53uL, 0x5045460F5D85C275uL)]
  [TestCase(0, 555L, 0x14CB2BEAE8C3C785uL, 0xFD423BA6DB939144uL)]
  [TestCase(3, 555L, 0x6D19BCEEE4446E95uL, 0x20382C0A3AEB56DCuL)]
  [TestCase(8, 555L, 0xC63495970502F92DuL, 0x0DE0EB9F0B7451BFuL)]
  [TestCase(16, 555L, 0xB31E6EA693F25ED0uL, 0xB808C98D11E8D542uL)]
  [TestCase(100, 555L, 0xE689EAFAB57BD3ABuL, 0x2F13852388B09B39uL)]
  [TestCase(200, 555L, 0x1509B8FEB7686AD7uL, 0x3D9D7EFE0562FAD5uL)]
  [TestCase(1000, 555L, 0x39005AF53F42726DuL, 0xFD31037895E19196uL)]
  [TestCase(2049, 555L, 0x77F833A2F5A3DF6DuL, 0x4619154F77FBE278uL)]
  [Category("HappyPath")]
  public void HashToUInt128_EveryLengthClass_MatchesTheFramework(int length, long seed, ulong high, ulong low)
    => Assert.That(XxHash128.HashToUInt128(_Pattern(length), seed), Is.EqualTo(new UInt128(high, low)));

  [TestCase(0, 0L, 0x99AA06D3014798D8uL, 0x6001C324468D497FuL)]
  [TestCase(3, 0L, 0x46F66CB935381565uL, 0x15F7093B173D005CuL)]
  [TestCase(8, 0L, 0x803C675A846CC6C2uL, 0x56BB836CEB6D4BAAuL)]
  [TestCase(16, 0L, 0x650FE308C566747DuL, 0xF853DD94614DFA07uL)]
  [TestCase(100, 0L, 0x7F5A1F03462E52B4uL, 0xD61D8DBFF22D515FuL)]
  [TestCase(200, 0L, 0x8D8629A1AEF9EF90uL, 0x60EA018811F9A437uL)]
  [TestCase(1000, 0L, 0xF534F51E82A81D29uL, 0x989765D0EA7A5ECDuL)]
  [TestCase(2049, 0L, 0x11999F258BAADB53uL, 0x5045460F5D85C275uL)]
  [TestCase(0, 555L, 0x14CB2BEAE8C3C785uL, 0xFD423BA6DB939144uL)]
  [TestCase(3, 555L, 0x6D19BCEEE4446E95uL, 0x20382C0A3AEB56DCuL)]
  [TestCase(8, 555L, 0xC63495970502F92DuL, 0x0DE0EB9F0B7451BFuL)]
  [TestCase(16, 555L, 0xB31E6EA693F25ED0uL, 0xB808C98D11E8D542uL)]
  [TestCase(100, 555L, 0xE689EAFAB57BD3ABuL, 0x2F13852388B09B39uL)]
  [TestCase(200, 555L, 0x1509B8FEB7686AD7uL, 0x3D9D7EFE0562FAD5uL)]
  [TestCase(1000, 555L, 0x39005AF53F42726DuL, 0xFD31037895E19196uL)]
  [TestCase(2049, 555L, 0x77F833A2F5A3DF6DuL, 0x4619154F77FBE278uL)]
  [Category("HappyPath")]
  public void Append_InGrowingPieces_MatchesTheFramework(int length, long seed, ulong high, ulong low) {
    var hash = new XxHash128(seed);
    _AppendInGrowingPieces((data, offset, count) => hash.Append(data.AsSpan(offset, count)), _Pattern(length));

    Assert.That(hash.GetCurrentHash(), Is.EqualTo(_BigEndian(high, low)));
    Assert.That(hash.GetCurrentHashAsUInt128(), Is.EqualTo(new UInt128(high, low)));
  }

  [Test]
  [Category("HappyPath")]
  public void GetCurrentHash_ThenAppendingMore_HashesTheWholeInput() {
    var data = _Pattern(2049);
    var hash = new XxHash128(555);
    hash.Append(data.AsSpan(0, 1000));
    hash.GetCurrentHash();
    hash.Append(data.AsSpan(1000));

    Assert.That(hash.GetCurrentHash(), Is.EqualTo(_BigEndian(0x77F833A2F5A3DF6DuL, 0x4619154F77FBE278uL)));
  }

  #endregion

}
