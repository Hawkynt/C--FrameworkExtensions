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

#if !SUPPORTS_VECTOR_SPAN

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using MethodImplOptions = Utilities.MethodImplOptions;

namespace System.Numerics;

/// <summary>The members of <see cref="Vector{T}"/> that take a span, which .NET Core 3.0 brought; the official package and .NET Standard 2.1 lack them.</summary>
public static partial class VectorPolyfills {

  extension<T>(Vector<T> @this) where T : struct {

    /// <summary>Copies the elements to the start of a span.</summary>
    /// <param name="destination">The span.</param>
    /// <exception cref="ArgumentException">The span has fewer elements than the vector.</exception>
    public void CopyTo(Span<T> destination) {
      if (!@this.TryCopyTo(destination))
        _ThrowTooShort();
    }

    /// <summary>Copies the bytes of the elements to the start of a span.</summary>
    /// <param name="destination">The span.</param>
    /// <exception cref="ArgumentException">The span has fewer bytes than the vector.</exception>
    public void CopyTo(Span<byte> destination) {
      if (!@this.TryCopyTo(destination))
        _ThrowTooShort();
    }

    /// <summary>Copies the elements to the start of a span, if there is enough room.</summary>
    /// <param name="destination">The span; it stays as it is when it has fewer elements than the vector.</param>
    /// <returns><see langword="true"/> if the elements were copied; otherwise, <see langword="false"/>.</returns>
    public bool TryCopyTo(Span<T> destination) {
      if (destination.Length < Vector<T>.Count)
        return false;

      Unsafe.WriteUnaligned(ref Unsafe.As<T, byte>(ref MemoryMarshal.GetReference(destination)), @this);
      return true;
    }

    /// <summary>Copies the bytes of the elements to the start of a span, if there is enough room.</summary>
    /// <param name="destination">The span; it stays as it is when it has fewer bytes than the vector.</param>
    /// <returns><see langword="true"/> if the bytes were copied; otherwise, <see langword="false"/>.</returns>
    public bool TryCopyTo(Span<byte> destination) {
      if (destination.Length < Vector<byte>.Count)
        return false;

      Unsafe.WriteUnaligned(ref MemoryMarshal.GetReference(destination), @this);
      return true;
    }

  }

  [MethodImpl(MethodImplOptions.NoInlining)]
  private static void _ThrowTooShort() => throw new ArgumentException("Destination is too short.", "destination");

}

#endif
