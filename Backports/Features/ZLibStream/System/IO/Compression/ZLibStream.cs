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

#if !SUPPORTS_ZLIB_STREAM

using System.IO.Compression.Internal;
using System.Threading;
using System.Threading.Tasks;
using Guard;

namespace System.IO.Compression;

/// <summary>
/// Provides methods and properties used to compress and decompress streams by using the zlib data format specification.
/// </summary>
/// <remarks>
/// Compresses with the <see cref="DeflateStream"/> of the framework. .NET Framework before 4.5 has one way to
/// compress, whatever the level (except <see cref="CompressionLevel.NoCompression"/>), and on every .NET Framework
/// <see cref="Flush"/> cannot force out what its <see cref="DeflateStream"/> still holds back.
/// </remarks>
public sealed class ZLibStream : Stream {

  private const int _BUFFER_SIZE = 8192;
  private const string _CANNOT_READ = "Reading from the compression stream is not supported.";
  private const string _CANNOT_WRITE = "Writing to the compression stream is not supported.";

  private Stream? _stream;
  private readonly bool _leaveOpen;
  private byte[]? _singleByte;

  // decompressing
  private readonly ZLibInflater? _inflater;
  private readonly byte[]? _input;

  // compressing
  private readonly CompressionLevel _level;
  private Stream? _deflater;
  private uint _checksum = Adler32.Initial;

  /// <summary>Initializes a new instance of the <see cref="ZLibStream"/> class by using the specified stream and compression mode.</summary>
  /// <param name="stream">The stream to which compressed data is written or from which data to decompress is read.</param>
  /// <param name="mode">One of the enumeration values that indicates whether to compress data to the stream or decompress data from the stream.</param>
  public ZLibStream(Stream stream, CompressionMode mode) : this(stream, mode, false) { }

  /// <summary>Initializes a new instance of the <see cref="ZLibStream"/> class by using the specified stream, compression mode, and whether to leave the <paramref name="stream"/> open.</summary>
  /// <param name="stream">The stream to which compressed data is written or from which data to decompress is read.</param>
  /// <param name="mode">One of the enumeration values that indicates whether to compress data to the stream or decompress data from the stream.</param>
  /// <param name="leaveOpen"><see langword="true"/> to leave the stream object open after disposing the <see cref="ZLibStream"/> object; otherwise, <see langword="false"/>.</param>
  public ZLibStream(Stream stream, CompressionMode mode, bool leaveOpen) {
    if (stream == null)
      AlwaysThrow.ArgumentNullException(nameof(stream));

    switch (mode) {
      case CompressionMode.Compress:
        if (!stream.CanWrite)
          AlwaysThrow.ArgumentException(nameof(stream), "Stream does not support writing.");

        break;
      case CompressionMode.Decompress:
        if (!stream.CanRead)
          AlwaysThrow.ArgumentException(nameof(stream), "Stream does not support reading.");

        this._inflater = new();
        this._input = new byte[_BUFFER_SIZE];
        break;
      default:
        AlwaysThrow.ArgumentException(nameof(mode), "Enum value was out of legal range.");
        break;
    }

    this._stream = stream;
    this._leaveOpen = leaveOpen;
  }

  /// <summary>Initializes a new instance of the <see cref="ZLibStream"/> class by using the specified stream and compression level.</summary>
  /// <param name="stream">The stream to which compressed data is written.</param>
  /// <param name="compressionLevel">One of the enumeration values that indicates whether to emphasize speed or compression efficiency when compressing data to the stream.</param>
  public ZLibStream(Stream stream, CompressionLevel compressionLevel) : this(stream, compressionLevel, false) { }

  /// <summary>Initializes a new instance of the <see cref="ZLibStream"/> class by using the specified stream, compression level, and whether to leave the <paramref name="stream"/> open.</summary>
  /// <param name="stream">The stream to which compressed data is written.</param>
  /// <param name="compressionLevel">One of the enumeration values that indicates whether to emphasize speed or compression efficiency when compressing data to the stream.</param>
  /// <param name="leaveOpen"><see langword="true"/> to leave the stream object open after disposing the <see cref="ZLibStream"/> object; otherwise, <see langword="false"/>.</param>
  public ZLibStream(Stream stream, CompressionLevel compressionLevel, bool leaveOpen) {
    if (stream == null)
      AlwaysThrow.ArgumentNullException(nameof(stream));
    if (compressionLevel is < CompressionLevel.Optimal or > _SMALLEST_SIZE)
      AlwaysThrow.ArgumentOutOfRangeException(nameof(compressionLevel));
    if (!stream.CanWrite)
      AlwaysThrow.ArgumentException(nameof(stream), "Stream does not support writing.");

    this._stream = stream;
    this._level = compressionLevel;
    this._leaveOpen = leaveOpen;
  }

  /// <summary>The value .NET 6 gave <c>CompressionLevel.SmallestSize</c>.</summary>
  private const CompressionLevel _SMALLEST_SIZE = (CompressionLevel)3;

  /// <summary>Gets a reference to the underlying stream.</summary>
  /// <value>The underlying stream, or <see langword="null"/> after the <see cref="ZLibStream"/> was disposed.</value>
  public Stream BaseStream => this._stream!;

  /// <inheritdoc />
  public override bool CanRead => this._inflater != null && this._stream is { CanRead: true };

  /// <inheritdoc />
  public override bool CanWrite => this._inflater == null && this._stream is { CanWrite: true };

  /// <inheritdoc />
  public override bool CanSeek => false;

  /// <summary>This property is not supported and always throws a <see cref="NotSupportedException"/>.</summary>
  public override long Length => AlwaysThrow.NotSupportedException<long>();

  /// <summary>This property is not supported and always throws a <see cref="NotSupportedException"/>.</summary>
  public override long Position {
    get => AlwaysThrow.NotSupportedException<long>();
    set => AlwaysThrow.NotSupportedException();
  }

  /// <summary>This method is not supported and always throws a <see cref="NotSupportedException"/>.</summary>
  public override long Seek(long offset, SeekOrigin origin) => AlwaysThrow.NotSupportedException<long>();

  /// <summary>This method is not supported and always throws a <see cref="NotSupportedException"/>.</summary>
  public override void SetLength(long value) => AlwaysThrow.NotSupportedException();

  /// <inheritdoc />
  public override int Read(byte[] buffer, int offset, int count) {
    var stream = this._CheckTransfer(buffer, offset, count, true);
    if (count == 0)
      return 0;

    int result;
    while (!this._TryInflate(buffer, offset, count, out result))
      if (!this._AcceptInput(stream.Read(this._input!, 0, _BUFFER_SIZE)))
        break;

    return result;
  }

  /// <inheritdoc />
  public override int ReadByte() {
    var buffer = this._singleByte ??= new byte[1];
    return this.Read(buffer, 0, 1) == 0 ? -1 : buffer[0];
  }

  /// <inheritdoc />
  public override void Write(byte[] buffer, int offset, int count) {
    var stream = this._CheckTransfer(buffer, offset, count, false);
    if (count == 0)
      return;

    if (this._deflater == null) {
      stream.Write(this._GetHeader(), 0, 2);
      this._deflater = this._CreateDeflater(stream);
    }

    this._checksum = Adler32.Append(this._checksum, buffer, offset, count);
    this._deflater.Write(buffer, offset, count);
  }

  /// <inheritdoc />
  public override void WriteByte(byte value) {
    var buffer = this._singleByte ??= new byte[1];
    buffer[0] = value;
    this.Write(buffer, 0, 1);
  }

  /// <inheritdoc />
  public override void Flush() {
    var stream = this._GetStream();
    if (this._inflater != null)
      return;

    this._deflater?.Flush();
    stream.Flush();
  }

  /// <inheritdoc />
  public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback? callback, object? state) {
    this._CheckTransfer(buffer, offset, count, true);
    return base.BeginRead(buffer, offset, count, callback!, state!);
  }

  /// <inheritdoc />
  public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback? callback, object? state) {
    this._CheckTransfer(buffer, offset, count, false);
    return base.BeginWrite(buffer, offset, count, callback!, state!);
  }

#if SUPPORTS_STREAM_ASYNC

  /// <inheritdoc />
  public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) {
    var stream = this._CheckTransfer(buffer, offset, count, true);
    return Invoke();

    async Task<int> Invoke() {
      cancellationToken.ThrowIfCancellationRequested();
      if (count == 0)
        return 0;

      int result;
      while (!this._TryInflate(buffer, offset, count, out result))
        if (!this._AcceptInput(await stream.ReadAsync(this._input!, 0, _BUFFER_SIZE, cancellationToken).ConfigureAwait(false)))
          break;

      return result;
    }
  }

  /// <inheritdoc />
  public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) {
    var stream = this._CheckTransfer(buffer, offset, count, false);
    return Invoke();

    async Task Invoke() {
      cancellationToken.ThrowIfCancellationRequested();
      if (count == 0)
        return;

      if (this._deflater == null) {
        await stream.WriteAsync(this._GetHeader(), 0, 2, cancellationToken).ConfigureAwait(false);
        this._deflater = this._CreateDeflater(stream);
      }

      this._checksum = Adler32.Append(this._checksum, buffer, offset, count);
      await this._deflater.WriteAsync(buffer, offset, count, cancellationToken).ConfigureAwait(false);
    }
  }

  /// <inheritdoc />
  public override Task FlushAsync(CancellationToken cancellationToken) {
    var stream = this._GetStream();
    return Invoke();

    async Task Invoke() {
      cancellationToken.ThrowIfCancellationRequested();
      if (this._inflater != null)
        return;

      if (this._deflater != null)
        await this._deflater.FlushAsync(cancellationToken).ConfigureAwait(false);

      await stream.FlushAsync(cancellationToken).ConfigureAwait(false);
    }
  }

#endif

#if SUPPORTS_ASYNC_DISPOSABLE

  /// <inheritdoc />
  public override async ValueTask DisposeAsync() {
    var stream = this._stream;
    if (stream == null)
      return;

    this._stream = null;
    try {
      if (this._deflater != null) {
        await this._deflater.DisposeAsync().ConfigureAwait(false);
        await stream.WriteAsync(this._GetTrailer(), 0, 4).ConfigureAwait(false);
      }
    } finally {
      if (!this._leaveOpen)
        await stream.DisposeAsync().ConfigureAwait(false);
    }

    GC.SuppressFinalize(this);
  }

#endif

  /// <inheritdoc />
  protected override void Dispose(bool disposing) {
    var stream = this._stream;
    this._stream = null;
    try {
      if (!disposing || stream == null)
        return;

      try {
        if (this._deflater != null) {
          this._deflater.Dispose();
          stream.Write(this._GetTrailer(), 0, 4);
        }
      } finally {
        if (!this._leaveOpen)
          stream.Dispose();
      }
    } finally {
      base.Dispose(disposing);
    }
  }

  private Stream _GetStream() => this._stream ?? AlwaysThrow.ObjectDisposedException<Stream>(typeof(ZLibStream).FullName!);

  private Stream _CheckTransfer(byte[] buffer, int offset, int count, bool isReading) {
    var result = this._GetStream();
    if (buffer == null)
      AlwaysThrow.ArgumentNullException(nameof(buffer));
    if (offset < 0)
      AlwaysThrow.ArgumentOutOfRangeException(nameof(offset));
    if (count < 0 || count > buffer.Length - offset)
      AlwaysThrow.ArgumentOutOfRangeException(nameof(count));
    if (isReading != (this._inflater != null))
      AlwaysThrow.InvalidOperationException(isReading ? _CANNOT_READ : _CANNOT_WRITE);

    return result;
  }

  /// <summary>Decompresses what is there.</summary>
  /// <returns><see langword="false"/> if the source has to bring more before there is anything to return.</returns>
  private bool _TryInflate(byte[] buffer, int offset, int count, out int result) {
    result = this._inflater!.Inflate(buffer, offset, count);
    return result > 0 || this._inflater.IsFinished;
  }

  /// <returns><see langword="false"/> if the source has ended.</returns>
  private bool _AcceptInput(int count) {
    if (count <= 0)
      return false;
    if (count > _BUFFER_SIZE)
      throw new InvalidDataException("Found invalid data while decoding.");

    this._inflater!.SetInput(this._input!, count);
    return true;
  }

  /// <summary>Method and window size, then the level and what makes both bytes a multiple of 31.</summary>
  private byte[] _GetHeader() => [
    0x78,
    this._level switch {
      CompressionLevel.Optimal => 0x9C,
      _SMALLEST_SIZE => 0xDA,
      _ => 0x01
    }
  ];

  private byte[] _GetTrailer() => [
    (byte)(this._checksum >> 24),
    (byte)(this._checksum >> 16),
    (byte)(this._checksum >> 8),
    (byte)this._checksum
  ];

#if SUPPORTS_ZIPARCHIVE

  private Stream _CreateDeflater(Stream stream)
    => new DeflateStream(stream, this._level == _SMALLEST_SIZE ? CompressionLevel.Optimal : this._level, true);

#else

  // Before .NET Framework 4.5 no repetition reaches beyond the bytes of one Write, so single bytes would only make the data larger
  private Stream _CreateDeflater(Stream stream) => this._level == CompressionLevel.NoCompression
    ? new StoredBlockStream(stream)
    : new BufferedStream(new DeflateStream(stream, CompressionMode.Compress, true), _BUFFER_SIZE);

#endif

}

#endif
