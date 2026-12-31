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

#if !SUPPORTS_ZIPARCHIVE

namespace System.IO.Compression.Internal;

/// <summary>
/// Writes deflate data that stores its content instead of compressing it (RFC 1951, section 3.2.4), which
/// the <see cref="DeflateStream"/> of .NET Framework before 4.5 cannot. Leaves the target open.
/// </summary>
internal sealed class StoredBlockStream(Stream target) : Stream {

  private const int _HEADER_SIZE = 5;
  private const int _MAX_BLOCK_SIZE = ushort.MaxValue;

  private readonly byte[] _block = new byte[_HEADER_SIZE + _MAX_BLOCK_SIZE];
  private int _length;
  private bool _isDisposed;

  public override bool CanRead => false;
  public override bool CanSeek => false;
  public override bool CanWrite => !this._isDisposed;
  public override long Length => throw new NotSupportedException();

  public override long Position {
    get => throw new NotSupportedException();
    set => throw new NotSupportedException();
  }

  public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
  public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
  public override void SetLength(long value) => throw new NotSupportedException();

  public override void Write(byte[] buffer, int offset, int count) {
    while (count > 0) {
      if (this._length == _MAX_BLOCK_SIZE)
        this._WriteBlock(false);

      var size = Math.Min(count, _MAX_BLOCK_SIZE - this._length);
      Buffer.BlockCopy(buffer, offset, this._block, _HEADER_SIZE + this._length, size);
      this._length += size;
      offset += size;
      count -= size;
    }
  }

  public override void Flush() {
    if (this._length > 0)
      this._WriteBlock(false);
  }

  protected override void Dispose(bool disposing) {
    if (disposing && !this._isDisposed) {
      this._isDisposed = true;
      this._WriteBlock(true);
    }

    base.Dispose(disposing);
  }

  private void _WriteBlock(bool isLast) {
    var block = this._block;
    var length = this._length;
    block[0] = (byte)(isLast ? 1 : 0);
    block[1] = (byte)length;
    block[2] = (byte)(length >> 8);
    block[3] = (byte)~length;
    block[4] = (byte)(~length >> 8);
    target.Write(block, 0, _HEADER_SIZE + length);
    this._length = 0;
  }

}

#endif
