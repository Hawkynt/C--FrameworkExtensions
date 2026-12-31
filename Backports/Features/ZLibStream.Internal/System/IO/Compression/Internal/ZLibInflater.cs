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

// The decoder below is an altered version of puff.c 2.3 from zlib (https://github.com/madler/zlib/tree/master/contrib/puff):
// rewritten in C#, able to stop wherever the input or the room for output ends, with lookup tables and the zlib frame.
//
// Copyright (C) 2002-2013 Mark Adler, all rights reserved
// version 2.3, 21 Jan 2013
//
// This software is provided 'as-is', without any express or implied warranty. In no event will the author be held
// liable for any damages arising from the use of this software.
//
// Permission is granted to anyone to use this software for any purpose, including commercial applications, and to
// alter it and redistribute it freely, subject to the following restrictions:
//
// 1. The origin of this software must not be misrepresented; you must not claim that you wrote the original software.
//    If you use this software in a product, an acknowledgment in the product documentation would be appreciated but
//    is not required.
// 2. Altered source versions must be plainly marked as such, and must not be misrepresented as being the original
//    software.
// 3. This notice may not be removed or altered from any source distribution.
//
// Mark Adler    madler@alumni.caltech.edu

#if !SUPPORTS_ZLIB_STREAM

using System.Diagnostics.CodeAnalysis;

namespace System.IO.Compression.Internal;

/// <summary>
/// Decodes zlib data (RFC 1950 around RFC 1951) piece by piece and compares its checksum.
/// </summary>
/// <remarks>
/// The <see cref="DeflateStream"/> of the framework reads ahead without telling how far, so nobody can find the
/// checksum behind its data.
/// </remarks>
internal sealed class ZLibInflater {

  private const int _WINDOW_SIZE = 1 << 15;
  private const int _WINDOW_MASK = _WINDOW_SIZE - 1;
  private const int _MAX_LITERAL_CODES = 286;
  private const int _MAX_DISTANCE_CODES = 30;
  private const int _END_OF_BLOCK = 256;
  private const int _NEEDS_INPUT = -1;

  private static readonly short[] _LENGTH_BASES = [3, 4, 5, 6, 7, 8, 9, 10, 11, 13, 15, 17, 19, 23, 27, 31, 35, 43, 51, 59, 67, 83, 99, 115, 131, 163, 195, 227, 258];
  private static readonly byte[] _LENGTH_EXTRA_BITS = [0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 2, 2, 2, 2, 3, 3, 3, 3, 4, 4, 4, 4, 5, 5, 5, 5, 0];
  private static readonly short[] _DISTANCE_BASES = [1, 2, 3, 4, 5, 7, 9, 13, 17, 25, 33, 49, 65, 97, 129, 193, 257, 385, 513, 769, 1025, 1537, 2049, 3073, 4097, 6145, 8193, 12289, 16385, 24577];
  private static readonly byte[] _DISTANCE_EXTRA_BITS = [0, 0, 0, 0, 1, 1, 2, 2, 3, 3, 4, 4, 5, 5, 6, 6, 7, 7, 8, 8, 9, 9, 10, 10, 11, 11, 12, 12, 13, 13];
  private static readonly byte[] _CODE_LENGTH_ORDER = [16, 17, 18, 0, 8, 7, 9, 6, 10, 5, 11, 4, 12, 3, 13, 2, 14, 1, 15];

  private static readonly HuffmanTable _FIXED_LITERALS = _CreateFixedLiterals();
  private static readonly HuffmanTable _FIXED_DISTANCES = _CreateFixedDistances();

  private enum State {
    Header,
    BlockHeader,
    StoredLength,
    StoredData,
    TableSizes,
    CodeLengthLengths,
    CodeLengths,
    Symbol,
    Literal,
    LengthExtraBits,
    Distance,
    DistanceExtraBits,
    Match,
    Checksum,
    Finished,
    Damaged
  }

  private readonly byte[] _window = new byte[_WINDOW_SIZE];
  private int _windowPosition;
  private int _windowFilled;
  private uint _checksum = Adler32.Initial;

  private byte[] _input = [];
  private int _inputPosition;
  private int _inputEnd;
  private ulong _bits;
  private int _bitCount;

  private State _state;
  private bool _isLastBlock;
  private int _symbol;
  private int _length;
  private int _distance;

  private readonly byte[] _codeLengths = new byte[_MAX_LITERAL_CODES + _MAX_DISTANCE_CODES];
  private int _literalCodeCount;
  private int _distanceCodeCount;
  private int _codeLengthCodeCount;
  private int _index;
  private HuffmanTable? _ownLiterals;
  private HuffmanTable? _ownDistances;
  private HuffmanTable _literals = _FIXED_LITERALS;
  private HuffmanTable _distances = _FIXED_DISTANCES;

  /// <summary>Whether the end of the data was reached and its checksum was right.</summary>
  public bool IsFinished => this._state == State.Finished;

  /// <summary>Whether everything <see cref="SetInput"/> brought was used.</summary>
  public bool NeedsInput => this._inputPosition >= this._inputEnd;

  /// <summary>Sets the next piece of data; it must stay unchanged until <see cref="NeedsInput"/>.</summary>
  public void SetInput(byte[] buffer, int count) {
    this._input = buffer;
    this._inputPosition = 0;
    this._inputEnd = count;
  }

  /// <summary>Decodes until the output is full, the input is used up or the data ends.</summary>
  /// <returns>The number of bytes written to the output.</returns>
  /// <exception cref="InvalidDataException">The data is damaged.</exception>
  public int Inflate(byte[] output, int offset, int count) {
    var start = offset; // everything before it is in the window and the checksum already
    var position = offset;
    var end = offset + count;

    for (;;)
      switch (this._state) {
        case State.Header: {
          if (!this._TryFill(16))
            return 0;

          var method = this._TakeBits(8);
          var flags = this._TakeBits(8);
          if ((method << 8 | flags) % 31 != 0 || (method & 0x0F) != 8 || method >> 4 > 7 || (flags & 0x20) != 0)
            this._ThrowDamaged();

          this._state = State.BlockHeader;
          break;
        }
        case State.BlockHeader: {
          if (this._isLastBlock) {
            this._TakeBits(this._bitCount & 7);
            this._state = State.Checksum;
            break;
          }

          if (!this._TryFill(3))
            goto Suspend;

          this._isLastBlock = this._TakeBits(1) != 0;
          switch (this._TakeBits(2)) {
            case 0:
              this._TakeBits(this._bitCount & 7);
              this._state = State.StoredLength;
              break;
            case 1:
              this._literals = _FIXED_LITERALS;
              this._distances = _FIXED_DISTANCES;
              this._state = State.Symbol;
              break;
            case 2:
              this._state = State.TableSizes;
              break;
            default:
              this._ThrowDamaged();
              break;
          }

          break;
        }
        case State.StoredLength: {
          if (!this._TryFill(32))
            goto Suspend;

          this._length = this._TakeBits(16);
          if (this._length != (this._TakeBits(16) ^ 0xFFFF))
            this._ThrowDamaged();

          this._state = State.StoredData;
          break;
        }
        case State.StoredData: {
          if (this._length == 0) {
            this._state = State.BlockHeader;
            break;
          }

          if (position >= end)
            goto Suspend;

          // the bit buffer may hold the first bytes
          if (this._bitCount > 0) {
            output[position++] = (byte)this._TakeBits(8);
            --this._length;
            break;
          }

          var size = Math.Min(this._length, Math.Min(end - position, this._inputEnd - this._inputPosition));
          if (size <= 0)
            goto Suspend;

          Buffer.BlockCopy(this._input, this._inputPosition, output, position, size);
          this._inputPosition += size;
          position += size;
          this._length -= size;
          break;
        }
        case State.TableSizes: {
          if (!this._TryFill(14))
            goto Suspend;

          this._literalCodeCount = this._TakeBits(5) + 257;
          this._distanceCodeCount = this._TakeBits(5) + 1;
          this._codeLengthCodeCount = this._TakeBits(4) + 4;
          if (this._literalCodeCount > _MAX_LITERAL_CODES || this._distanceCodeCount > _MAX_DISTANCE_CODES)
            this._ThrowDamaged();

          Array.Clear(this._codeLengths, 0, _CODE_LENGTH_ORDER.Length);
          this._index = 0;
          this._state = State.CodeLengthLengths;
          break;
        }
        case State.CodeLengthLengths: {
          for (; this._index < this._codeLengthCodeCount; ++this._index) {
            if (!this._TryFill(3))
              goto Suspend;

            this._codeLengths[_CODE_LENGTH_ORDER[this._index]] = (byte)this._TakeBits(3);
          }

          // the table for the literals is free until their code lengths are read
          this._literals = this._ownLiterals ??= new(_MAX_LITERAL_CODES);
          if (!this._literals.TryBuild(this._codeLengths, 0, _CODE_LENGTH_ORDER.Length, false))
            this._ThrowDamaged();

          this._index = 0;
          this._symbol = _NEEDS_INPUT;
          this._state = State.CodeLengths;
          break;
        }
        case State.CodeLengths: {
          if (!this._TryReadCodeLengths())
            goto Suspend;

          this._distances = this._ownDistances ??= new(_MAX_DISTANCE_CODES);
          if (
            this._codeLengths[_END_OF_BLOCK] == 0
            || !this._literals.TryBuild(this._codeLengths, 0, this._literalCodeCount, true)
            || !this._distances.TryBuild(this._codeLengths, this._literalCodeCount, this._distanceCodeCount, true)
          )
            this._ThrowDamaged();

          this._state = State.Symbol;
          break;
        }
        case State.Symbol: {
          var symbol = this._ReadSymbol(this._literals);
          if (symbol < 0)
            goto Suspend;

          if (symbol < _END_OF_BLOCK) {
            if (position < end) {
              output[position++] = (byte)symbol;
              break;
            }

            this._symbol = symbol;
            this._state = State.Literal;
            goto Suspend;
          }

          if (symbol == _END_OF_BLOCK) {
            this._state = State.BlockHeader;
            break;
          }

          this._symbol = symbol - (_END_OF_BLOCK + 1);
          if (this._symbol >= _LENGTH_BASES.Length)
            this._ThrowDamaged();

          this._state = State.LengthExtraBits;
          goto case State.LengthExtraBits;
        }
        case State.Literal: {
          if (position >= end)
            goto Suspend;

          output[position++] = (byte)this._symbol;
          this._state = State.Symbol;
          break;
        }
        case State.LengthExtraBits: {
          var extraBits = _LENGTH_EXTRA_BITS[this._symbol];
          if (!this._TryFill(extraBits))
            goto Suspend;

          this._length = _LENGTH_BASES[this._symbol] + this._TakeBits(extraBits);
          this._state = State.Distance;
          goto case State.Distance;
        }
        case State.Distance: {
          this._symbol = this._ReadSymbol(this._distances);
          if (this._symbol < 0)
            goto Suspend;

          this._state = State.DistanceExtraBits;
          goto case State.DistanceExtraBits;
        }
        case State.DistanceExtraBits: {
          var extraBits = _DISTANCE_EXTRA_BITS[this._symbol];
          if (!this._TryFill(extraBits))
            goto Suspend;

          this._distance = _DISTANCE_BASES[this._symbol] + this._TakeBits(extraBits);
          this._state = State.Match;
          goto case State.Match;
        }
        case State.Match: {
          if (position >= end)
            goto Suspend;

          if (this._distance > this._windowFilled + (position - start))
            this._ThrowDamaged();

          var size = Math.Min(this._length, end - position);
          this._length -= size;

          // what this call has not written itself is in the window
          var source = position - this._distance;
          for (; size > 0 && source < start; --size)
            output[position++] = this._window[(this._windowPosition - start + source++) & _WINDOW_MASK];

          for (; size > 0; --size)
            output[position++] = output[source++];

          if (this._length > 0)
            goto Suspend;

          this._state = State.Symbol;
          break;
        }
        case State.Checksum: {
          if (!this._TryFill(32))
            goto Suspend;

          this._Keep(output, start, position - start);
          start = position;
          var expected = 0u;
          for (var i = 0; i < 4; ++i)
            expected = expected << 8 | (uint)this._TakeBits(8);

          if (expected != this._checksum)
            this._ThrowDamaged();

          this._state = State.Finished;
          goto Suspend;
        }
        case State.Damaged:
          this._ThrowDamaged();
          break;
        default:
          goto Suspend;
      }

    Suspend:
    this._Keep(output, start, position - start);
    return position - offset;
  }

  /// <summary>Reads the code lengths of both tables, which are compressed themselves.</summary>
  private bool _TryReadCodeLengths() {
    var lengths = this._codeLengths;
    var total = this._literalCodeCount + this._distanceCodeCount;
    while (this._index < total) {
      if (this._symbol < 0 && (this._symbol = this._ReadSymbol(this._literals)) < 0)
        return false;

      if (this._symbol < 16) {
        lengths[this._index++] = (byte)this._symbol;
        this._symbol = _NEEDS_INPUT;
        continue;
      }

      var extraBits = this._symbol switch { 16 => 2, 17 => 3, _ => 7 };
      if (!this._TryFill(extraBits))
        return false;

      if (this._symbol == 16 && this._index == 0)
        this._ThrowDamaged();

      var value = this._symbol == 16 ? lengths[this._index - 1] : (byte)0;
      var repeats = (this._symbol == 18 ? 11 : 3) + this._TakeBits(extraBits);
      if (this._index + repeats > total)
        this._ThrowDamaged();

      while (repeats-- > 0)
        lengths[this._index++] = value;

      this._symbol = _NEEDS_INPUT;
    }

    return true;
  }

  /// <summary>Adds decoded bytes to the checksum and to the window later matches refer to.</summary>
  private void _Keep(byte[] output, int offset, int count) {
    if (count <= 0)
      return;

    this._checksum = Adler32.Append(this._checksum, output, offset, count);
    if (count > _WINDOW_SIZE) {
      offset += count - _WINDOW_SIZE;
      count = _WINDOW_SIZE;
    }

    var first = Math.Min(count, _WINDOW_SIZE - this._windowPosition);
    Buffer.BlockCopy(output, offset, this._window, this._windowPosition, first);
    Buffer.BlockCopy(output, offset + first, this._window, 0, count - first);
    this._windowPosition = (this._windowPosition + count) & _WINDOW_MASK;
    this._windowFilled = Math.Min(this._windowFilled + count, _WINDOW_SIZE);
  }

  private bool _TryFill(int count) {
    if (this._bitCount >= count)
      return true;

    while (this._bitCount <= 56 && this._inputPosition < this._inputEnd) {
      this._bits |= (ulong)this._input[this._inputPosition++] << this._bitCount;
      this._bitCount += 8;
    }

    return this._bitCount >= count;
  }

  private int _TakeBits(int count) {
    var result = (int)(this._bits & ((1UL << count) - 1));
    this._bits >>= count;
    this._bitCount -= count;
    return result;
  }

  private int _ReadSymbol(HuffmanTable table) {
    this._TryFill(HuffmanTable.MAX_BITS);
    var entry = table.Find((uint)this._bits, this._bitCount);
    if (entry <= 0) {
      if (entry < 0)
        this._ThrowDamaged();

      return _NEEDS_INPUT;
    }

    this._TakeBits(entry & HuffmanTable.LENGTH_MASK);
    return entry >> HuffmanTable.LENGTH_BITS;
  }

  [DoesNotReturn]
  private void _ThrowDamaged() {
    this._state = State.Damaged;
    throw new InvalidDataException("The data is damaged or was compressed using an unsupported compression method.");
  }

  private static HuffmanTable _CreateFixedLiterals() {
    var lengths = new byte[288];
    for (var i = 0; i < lengths.Length; ++i)
      lengths[i] = (byte)(i < 144 ? 8 : i < 256 ? 9 : i < 280 ? 7 : 8);

    var result = new HuffmanTable(lengths.Length);
    result.TryBuild(lengths, 0, lengths.Length, false);
    return result;
  }

  /// <summary>Two of the 32 codes stand for nothing, so the table is incomplete.</summary>
  private static HuffmanTable _CreateFixedDistances() {
    var lengths = new byte[_MAX_DISTANCE_CODES];
    for (var i = 0; i < lengths.Length; ++i)
      lengths[i] = 5;

    var result = new HuffmanTable(lengths.Length);
    result.TryBuild(lengths, 0, lengths.Length, false);
    return result;
  }

  /// <summary>A canonical Huffman code: short codes are looked up, long ones are counted down length by length.</summary>
  private sealed class HuffmanTable(int maxSymbols) {

    public const int MAX_BITS = 15;
    public const int LENGTH_BITS = 4;
    public const int LENGTH_MASK = (1 << LENGTH_BITS) - 1;
    private const int _LOOKUP_BITS = 9;
    private const int _LOOKUP_MASK = (1 << _LOOKUP_BITS) - 1;

    private readonly short[] _counts = new short[MAX_BITS + 1];
    private readonly short[] _offsets = new short[MAX_BITS + 2];
    private readonly short[] _symbols = new short[maxSymbols];
    private readonly short[] _lookup = new short[1 << _LOOKUP_BITS];
    private int _longest;

    /// <summary>Builds the code from the length each symbol has.</summary>
    /// <returns><see langword="false"/> if the lengths make no complete code; a single code of one bit may pass.</returns>
    public bool TryBuild(byte[] lengths, int offset, int count, bool allowSingleCode) {
      var counts = this._counts;
      Array.Clear(counts, 0, counts.Length);
      for (var i = 0; i < count; ++i)
        ++counts[lengths[offset + i]];

      this._longest = 1;
      var unused = 1;
      for (var length = 1; length <= MAX_BITS; ++length) {
        unused = (unused << 1) - counts[length];
        if (unused < 0)
          return false;

        if (counts[length] > 0)
          this._longest = length;
      }

      var offsets = this._offsets;
      offsets[1] = 0;
      for (var length = 1; length <= MAX_BITS; ++length)
        offsets[length + 1] = (short)(offsets[length] + counts[length]);

      for (var symbol = 0; symbol < count; ++symbol)
        if (lengths[offset + symbol] != 0)
          this._symbols[offsets[lengths[offset + symbol]]++] = (short)symbol;

      this._BuildLookup();

      // no codes at all are fine as long as none is read
      return unused == 0 || counts[0] == count || (allowSingleCode && this._longest == 1);
    }

    private void _BuildLookup() {
      var lookup = this._lookup;
      Array.Clear(lookup, 0, lookup.Length);
      var code = 0;
      var index = 0;
      for (var length = 1; length <= _LOOKUP_BITS; ++length) {
        for (var i = 0; i < this._counts[length]; ++i, ++code) {
          var reversed = 0;
          for (var bit = 0; bit < length; ++bit)
            reversed |= (code >> bit & 1) << (length - 1 - bit);

          var entry = (short)(this._symbols[index++] << LENGTH_BITS | length);
          for (; reversed < lookup.Length; reversed += 1 << length)
            lookup[reversed] = entry;
        }

        code <<= 1;
      }
    }

    /// <summary>Finds the code the bits start with.</summary>
    /// <returns>Symbol and code length; 0 if more bits are needed, a negative number if no code starts like that.</returns>
    public int Find(uint bits, int bitCount) {
      int entry = this._lookup[bits & _LOOKUP_MASK];
      if (entry != 0)
        return (entry & LENGTH_MASK) <= bitCount ? entry : 0;

      var code = 0;
      var first = 0;
      var index = 0;
      for (var length = 1; length <= this._longest; ++length, bits >>= 1) {
        if (length > bitCount)
          return 0;

        code |= (int)(bits & 1);
        int count = this._counts[length];
        if (code - count < first)
          return this._symbols[index + (code - first)] << LENGTH_BITS | length;

        index += count;
        first = (first + count) << 1;
        code <<= 1;
      }

      return -1;
    }

  }

}

#endif
