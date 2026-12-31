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
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;

namespace Backports.Tests;

[TestFixture]
[Category("Unit")]
[Category("Backports")]
[Category("ZLibStream")]
public class ZLibStreamTests {

  /// <summary>"Wikipedia" as zlib 1.3 writes it: one block with the fixed codes.</summary>
  private const string _FIXED_BLOCK = "78da0bcfccce2c484dc94c040011e60398";

  /// <summary>"Wikipedia" as zlib 1.3 writes it at level 0: one stored block.</summary>
  private const string _STORED_BLOCK = "7801010900f6ff57696b69706564696111e60398";

  /// <summary>The numbers of <see cref="_Squares"/> as zlib 1.3 writes them: one block with codes of its own.</summary>
  private const string _DYNAMIC_BLOCK =
    "eNodlNmRw0AIRBPiQ8NN/on5tat2S7KGgT6Az56lnb02L4u2POu0ffa+z57zzOSUiCOEGC+eexaexHObuEyem1Z+VtPWxDXP4ffwfTk/4k7xY++5vTnzXItH" +
    "qnPLHitKtYfNl1wb23G7IgUo2qkMwlI1hVKF5/B7+X6cX5p/hLy1jLDiqAE+R+EXRu23KjhkWCs4DrS3wl7xB607jqBxHCWJeQLL3S2AW7HWhCy1yO0kim3q" +
    "ACOoQe3Hv0M4GwEosuDIMA8IuiBQ7z0w8AkiPDuQJxAdOQbgKDsfXEj+SByoWIcUDpkFYSEy6kCZPI4KuQgGwmvqoHcOx/h2A0TI5EklGCAgfIrXFd8vSE5S" +
    "at8j9FMqeBckPwscawrdBy4sqm8Rki7gahI+H7rgXChD2CGNg68GqIjsXC0yL6q+4zspNnEdLwpqC3CnIYq7K15ODFIfZRwCTfx1kx80SIKciQIzUgU0vC+8" +
    "fSQgnqLlB3ZuPnqmaOIjY8B5xBXp68lPED/1F6iEUDK5yCKZ+nJQd0GJanTwipS6+eiQ4Egtwgnwi94nyQSXOG2Kwbo4ulb34SkNE6nuUxJwaHTQvBH3oUTz" +
    "DrEikzpOqNCfLsLZVEOTIwFwYEyXR/hDmUOZDJ3DmS68lOU4oEZhbrhWdBxC1WmA0S9RgGkaaUu5ETKXNyB9GhuoCRl/dN5D9pHrslIzztyfJg4RHyI311zD" +
    "wXuQ9kqCc4/Ko/Hj+wImNf9Uxy7HvtXgwh0pWp0KiB11J5ZBbTRM4D5NJtdcdol6qQLHNDDYD4eaz864LMCKcAf0okjKJoZ5tE3UdwzF0FMpkyA0rYnj+5MG" +
    "Si1bIakFhnuPsvtfLZpOylKzVZd4Vsp82nWaAEp/MpuBkkG0cJeGCVN0hBx44611p2HWBuCa5IRsgyBWzmj1IKdkFJJPU8FE0C+BxE8t3hpChEGBh4YHkgZp" +
    "sqEdyUWQka3WXmS7aZQ/9SshiOCEsp9WxmqA/itGbY3y2ibIhIShZaz1RaEfRE4w/w==";

  private static byte[] _Hex(string text) => Convert.FromHexString(text);

  private static byte[] _Wikipedia => Encoding.ASCII.GetBytes("Wikipedia");

  private static byte[] _Squares {
    get {
      var result = new StringBuilder();
      for (var i = 0; i < 400; ++i)
        result.Append(i * i % 977).Append(',');

      return Encoding.ASCII.GetBytes(result.ToString());
    }
  }

  private static byte[] _Data(int length, bool isRandom) {
    var result = new byte[length];
    if (isRandom)
      new Random(4711).NextBytes(result);
    else
      for (var i = 0; i < length; ++i)
        result[i] = (byte)(i * (i >> 8) % 61);

    return result;
  }

  private static byte[] _Compress(byte[] data, CompressionLevel level) {
    using var target = new MemoryStream();
    using (var stream = new ZLibStream(target, level, true))
      stream.Write(data, 0, data.Length);

    return target.ToArray();
  }

  private static byte[] _Decompress(Stream source, int bufferSize = 4096) {
    using var stream = new ZLibStream(source, CompressionMode.Decompress);
    using var result = new MemoryStream();
    var buffer = new byte[bufferSize];
    int count;
    while ((count = stream.Read(buffer, 0, buffer.Length)) > 0)
      result.Write(buffer, 0, count);

    return result.ToArray();
  }

  private static byte[] _Decompress(byte[] data) => _Decompress(new MemoryStream(data));

  /// <summary>Hands out its data byte by byte, as a slow connection does.</summary>
  private sealed class TricklingStream(byte[] data) : MemoryStream(data) {
    public override int Read(byte[] buffer, int offset, int count) => base.Read(buffer, offset, Math.Min(count, 1));
  }

  /// <summary>Can be written, but not read.</summary>
  private sealed class WriteOnlyStream : MemoryStream {
    public override bool CanRead => false;
  }

  #region Round trips

  [Test]
  [Category("HappyPath")]
  [TestCase(CompressionLevel.Optimal)]
  [TestCase(CompressionLevel.Fastest)]
  [TestCase(CompressionLevel.NoCompression)]
  public void ZLibStream_RoundTrip_ReturnsTheData(CompressionLevel level) {
    foreach (var length in new[] { 0, 1, 65535, 65536, 200000 })
    foreach (var isRandom in new[] { false, true }) {
      var data = _Data(length, isRandom);
      Assert.That(_Decompress(_Compress(data, level)), Is.EqualTo(data), $"{length} bytes, random: {isRandom}");
    }
  }

  [Test]
  [Category("HappyPath")]
  public void ZLibStream_SmallestSize_CompressesAsGoodAsOptimal() {
    var data = _Data(200000, false);
    var compressed = _Compress(data, CompressionLevel.SmallestSize);

    Assert.That(compressed.Length, Is.LessThanOrEqualTo(_Compress(data, CompressionLevel.Optimal).Length));
    Assert.That(_Decompress(compressed), Is.EqualTo(data));
  }

  [Test]
  [Category("HappyPath")]
  public void ZLibStream_ByteByByte_RoundTrips() {
    var data = _Squares;
    using var target = new MemoryStream();
    using (var stream = new ZLibStream(target, CompressionMode.Compress, true))
      foreach (var value in data)
        stream.WriteByte(value);

    Assert.That(target.Length, Is.LessThan(data.Length));

    target.Position = 0;
    using var source = new ZLibStream(target, CompressionMode.Decompress);
    foreach (var value in data)
      Assert.That(source.ReadByte(), Is.EqualTo(value));

    Assert.That(source.ReadByte(), Is.EqualTo(-1));
  }

  [Test]
  [Category("EdgeCase")]
  [TestCase(10)]
  [TestCase(8191)]
  [TestCase(8193)]
  public void ZLibStream_WritesInPieces_StillCompresses(int size) {
    var data = _Data(200000, false);
    using var target = new MemoryStream();
    using (var stream = new ZLibStream(target, CompressionMode.Compress, true))
      for (var i = 0; i < data.Length; i += size)
        stream.Write(data, i, Math.Min(size, data.Length - i));

    Assert.That(target.Length, Is.LessThan(data.Length / 2));
    Assert.That(_Decompress(target.ToArray()), Is.EqualTo(data));
  }

  [Test]
  [Category("HappyPath")]
  [TestCase(CompressionLevel.Optimal)]
  [TestCase(CompressionLevel.NoCompression)]
  public void ZLibStream_WriteAfterFlush_Continues(CompressionLevel level) {
    var data = _Squares;
    using var target = new MemoryStream();
    using (var stream = new ZLibStream(target, level, true)) {
      stream.Write(data, 0, 700);
      stream.Flush();
      stream.Flush();
      stream.Write(data, 700, data.Length - 700);
    }

    Assert.That(_Decompress(target.ToArray()), Is.EqualTo(data));
  }

  [Test]
  [Category("HappyPath")]
  public void ZLibStream_Async_RoundTrips() {
    var data = _Data(100000, false);
    using var target = new MemoryStream();
    using (var stream = new ZLibStream(target, CompressionLevel.Optimal, true)) {
      stream.WriteAsync(data, 0, 60000).GetAwaiter().GetResult();
      stream.WriteAsync(data, 60000, 40000, CancellationToken.None).GetAwaiter().GetResult();
    }

    target.Position = 0;
    using var source = new ZLibStream(target, CompressionMode.Decompress);
    var result = new byte[data.Length + 1];
    var total = 0;
    int count;
    while ((count = source.ReadAsync(result, total, result.Length - total).GetAwaiter().GetResult()) > 0)
      total += count;

    Assert.That(total, Is.EqualTo(data.Length));
    Array.Resize(ref result, total);
    Assert.That(result, Is.EqualTo(data));
  }

  #endregion

  #region Format

  [Test]
  [Category("HappyPath")]
  [TestCase(CompressionLevel.Optimal, 0x789C)]
  [TestCase(CompressionLevel.Fastest, 0x7801)]
  [TestCase(CompressionLevel.NoCompression, 0x7801)]
  public void ZLibStream_Write_FramesTheData(CompressionLevel level, int header) {
    var compressed = _Compress(_Wikipedia, level);

    Assert.That(compressed[0] << 8 | compressed[1], Is.EqualTo(header));
    Assert.That(Convert.ToHexString(compressed, compressed.Length - 4, 4), Is.EqualTo("11E60398"));
  }

  [Test]
  [Category("EdgeCase")]
  [TestCase(false)]
  [TestCase(true)]
  public void ZLibStream_NoCompression_StoresTheData(bool isRandom) {
    var data = _Data(200000, isRandom);
    Assert.That(_Compress(data, CompressionLevel.NoCompression).Length, Is.InRange(data.Length + 11, data.Length + data.Length / 100));
  }

  [Test]
  [Category("HappyPath")]
  [TestCase(1)]
  [TestCase(7)]
  [TestCase(4096)]
  public void ZLibStream_Read_ReadsWhatZlibWrites(int bufferSize) {
    Assert.That(_Decompress(new MemoryStream(_Hex(_FIXED_BLOCK)), bufferSize), Is.EqualTo(_Wikipedia));
    Assert.That(_Decompress(new MemoryStream(_Hex(_STORED_BLOCK)), bufferSize), Is.EqualTo(_Wikipedia));
    Assert.That(_Decompress(new MemoryStream(Convert.FromBase64String(_DYNAMIC_BLOCK)), bufferSize), Is.EqualTo(_Squares));
  }

  [Test]
  [Category("EdgeCase")]
  public void ZLibStream_Read_SourceTrickles_ReturnsTheData() {
    Assert.That(_Decompress(new TricklingStream(_Hex(_STORED_BLOCK))), Is.EqualTo(_Wikipedia));
    Assert.That(_Decompress(new TricklingStream(Convert.FromBase64String(_DYNAMIC_BLOCK))), Is.EqualTo(_Squares));
  }

  [Test]
  [Category("EdgeCase")]
  public void ZLibStream_Read_DataBehindTheEnd_IsIgnored()
    => Assert.That(_Decompress(_Hex(_FIXED_BLOCK + "0102030405")), Is.EqualTo(_Wikipedia));

  [Test]
  [Category("EdgeCase")]
  public void ZLibStream_Read_EmptySource_IsTheEnd() => Assert.That(_Decompress([]), Is.Empty);

  [Test]
  [Category("EdgeCase")]
  public void ZLibStream_Read_TruncatedSource_ReturnsWhatIsThere() {
    Assert.That(_Decompress(_Hex(_STORED_BLOCK.Substring(0, 22))), Is.EqualTo(Encoding.ASCII.GetBytes("Wiki")));
    Assert.That(_Decompress(_Hex(_FIXED_BLOCK.Substring(0, _FIXED_BLOCK.Length - 2))), Is.EqualTo(_Wikipedia));
  }

  [Test]
  [Category("Exception")]
  [TestCase("79da0bcfccce2c484dc94c040011e60398", TestName = "ZLibStream_Read_WrongHeaderCheck_Throws")]
  [TestCase("77090bcfccce2c484dc94c040011e60398", TestName = "ZLibStream_Read_OtherMethod_Throws")]
  [TestCase("881c0bcfccce2c484dc94c040011e60398", TestName = "ZLibStream_Read_WindowTooLarge_Throws")]
  [TestCase("78da0bcfccce2c484dc94c040011e60399", TestName = "ZLibStream_Read_WrongChecksum_Throws")]
  [TestCase("78da07000000000000", TestName = "ZLibStream_Read_ReservedBlockType_Throws")]
  [TestCase("7801010900f6fe57696b69706564696111e60398", TestName = "ZLibStream_Read_StoredLengthMismatch_Throws")]
  [TestCase("78da4b04020000000000", TestName = "ZLibStream_Read_DistanceBeforeTheStart_Throws")]
  public void ZLibStream_Read_DamagedData_Throws(string hex)
    => Assert.Throws<InvalidDataException>(() => _Decompress(_Hex(hex)));

  #endregion

  #region Contract

  [Test]
  [Category("Exception")]
  public void ZLibStream_Constructor_ChecksItsArguments() {
    using var readOnly = new MemoryStream(new byte[1], false);
    using var writeOnly = new WriteOnlyStream();

    Assert.That(Assert.Throws<ArgumentNullException>(() => _ = new ZLibStream(null!, CompressionMode.Compress))!.ParamName, Is.EqualTo("stream"));
    Assert.That(Assert.Throws<ArgumentNullException>(() => _ = new ZLibStream(null!, CompressionLevel.Optimal))!.ParamName, Is.EqualTo("stream"));
    Assert.That(Assert.Throws<ArgumentException>(() => _ = new ZLibStream(readOnly, (CompressionMode)7))!.ParamName, Is.EqualTo("mode"));
    Assert.That(Assert.Throws<ArgumentException>(() => _ = new ZLibStream(readOnly, CompressionMode.Compress))!.ParamName, Is.EqualTo("stream"));
    Assert.That(Assert.Throws<ArgumentException>(() => _ = new ZLibStream(readOnly, CompressionLevel.Fastest))!.ParamName, Is.EqualTo("stream"));
    Assert.That(Assert.Throws<ArgumentException>(() => _ = new ZLibStream(writeOnly, CompressionMode.Decompress))!.ParamName, Is.EqualTo("stream"));
  }

  [Test]
  [Category("HappyPath")]
  [TestCase(CompressionMode.Compress)]
  [TestCase(CompressionMode.Decompress)]
  public void ZLibStream_Properties_FollowTheMode(CompressionMode mode) {
    using var inner = new MemoryStream();
    using var stream = new ZLibStream(inner, mode);

    Assert.That(stream.BaseStream, Is.SameAs(inner));
    Assert.That(stream.CanRead, Is.EqualTo(mode == CompressionMode.Decompress));
    Assert.That(stream.CanWrite, Is.EqualTo(mode == CompressionMode.Compress));
    Assert.That(stream.CanSeek, Is.False);
    Assert.Throws<NotSupportedException>(() => _ = stream.Length);
    Assert.Throws<NotSupportedException>(() => _ = stream.Position);
    Assert.Throws<NotSupportedException>(() => stream.Position = 0);
    Assert.Throws<NotSupportedException>(() => stream.Seek(0, SeekOrigin.Begin));
    Assert.Throws<NotSupportedException>(() => stream.SetLength(0));
  }

  [Test]
  [Category("Exception")]
  public void ZLibStream_WrongDirection_Throws() {
    using var writer = new ZLibStream(new MemoryStream(), CompressionLevel.Optimal);
    using var reader = new ZLibStream(new MemoryStream(), CompressionMode.Decompress);

    Assert.Throws<InvalidOperationException>(() => writer.Read(new byte[1], 0, 1));
    Assert.Throws<InvalidOperationException>(() => writer.ReadByte());
    Assert.Throws<InvalidOperationException>(() => reader.Write(new byte[1], 0, 1));
    Assert.Throws<InvalidOperationException>(() => reader.WriteByte(1));
  }

  [Test]
  [Category("Exception")]
  public void ZLibStream_ReadAndWrite_CheckTheirArguments() {
    using var writer = new ZLibStream(new MemoryStream(), CompressionLevel.Optimal);
    using var reader = new ZLibStream(new MemoryStream(), CompressionMode.Decompress);

    Assert.That(Assert.Throws<ArgumentNullException>(() => reader.Read(null!, 0, 0))!.ParamName, Is.EqualTo("buffer"));
    Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => reader.Read(new byte[4], -1, 0))!.ParamName, Is.EqualTo("offset"));
    Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => reader.Read(new byte[4], 0, 5))!.ParamName, Is.EqualTo("count"));
    Assert.That(Assert.Throws<ArgumentNullException>(() => writer.Write(null!, 0, 0))!.ParamName, Is.EqualTo("buffer"));
    Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => writer.Write(new byte[4], -1, 0))!.ParamName, Is.EqualTo("offset"));
    Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => writer.Write(new byte[4], 0, 5))!.ParamName, Is.EqualTo("count"));
  }

  [Test]
  [Category("HappyPath")]
  [TestCase(CompressionMode.Compress, false)]
  [TestCase(CompressionMode.Compress, true)]
  [TestCase(CompressionMode.Decompress, false)]
  [TestCase(CompressionMode.Decompress, true)]
  public void ZLibStream_Dispose_ClosesTheBaseStreamUnlessLeftOpen(CompressionMode mode, bool leaveOpen) {
    var inner = new MemoryStream();
    var stream = new ZLibStream(inner, mode, leaveOpen);
    stream.Dispose();
    stream.Dispose();

    Assert.That(inner.CanWrite, Is.EqualTo(leaveOpen));
  }

  [Test]
  [Category("Exception")]
  [TestCase(CompressionMode.Compress)]
  [TestCase(CompressionMode.Decompress)]
  public void ZLibStream_AfterDispose_Throws(CompressionMode mode) {
    var stream = new ZLibStream(new MemoryStream(), mode);
    stream.Dispose();

    Assert.That(stream.CanRead, Is.False);
    Assert.That(stream.CanWrite, Is.False);
    Assert.Throws<ObjectDisposedException>(() => stream.Read(new byte[1], 0, 1));
    Assert.Throws<ObjectDisposedException>(() => stream.Write(new byte[1], 0, 1));
    Assert.Throws<ObjectDisposedException>(() => stream.Flush());
  }

  #endregion

}
