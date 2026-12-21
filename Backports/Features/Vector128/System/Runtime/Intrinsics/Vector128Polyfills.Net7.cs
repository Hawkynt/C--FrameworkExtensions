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

using System.Runtime.CompilerServices;
using MethodImplOptions = Utilities.MethodImplOptions;

namespace System.Runtime.Intrinsics;

// The Vector128 and Vector128<T> members .NET 7 added, for the frameworks whose own Vector128 lacks them.
#if SUPPORTS_VECTOR128STATIC_WAVE1 && !SUPPORTS_VECTOR128STATIC_WAVE3

public static partial class Vector128Polyfills {

  extension<T>(Vector128<T>) where T : struct {

    /// <summary>Gets <see langword="true"/> if <typeparamref name="T"/> is supported; otherwise, <see langword="false"/>.</summary>
    public static bool IsSupported {
      [MethodImpl(MethodImplOptions.AggressiveInlining)]
      get => VectorElements.IsSupported<T>();
    }

    /// <summary>Multiplies a vector by a scalar to compute their product.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector128<T> operator *(Vector128<T> left, T right) => Vector128.Multiply(left, Vector128.Create(right));

    /// <summary>Multiplies a vector by a scalar to compute their product.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector128<T> operator *(T left, Vector128<T> right) => Vector128.Multiply(Vector128.Create(left), right);

    /// <summary>Returns a given vector unchanged.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector128<T> operator +(Vector128<T> value) => value;

    /// <summary>Compares two vectors to determine if all elements are equal.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Vector128<T> left, Vector128<T> right) => VectorElements.EqualsAll(ref Unsafe.As<Vector128<T>, T>(ref left), ref Unsafe.As<Vector128<T>, T>(ref right), 16 / Unsafe.SizeOf<T>());

    /// <summary>Compares two vectors to determine if any elements are not equal.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Vector128<T> left, Vector128<T> right) => !VectorElements.EqualsAll(ref Unsafe.As<Vector128<T>, T>(ref left), ref Unsafe.As<Vector128<T>, T>(ref right), 16 / Unsafe.SizeOf<T>());
  }

  extension<T>(Vector128<T> vector) where T : struct {

    /// <summary>Gets the element at the specified index.</summary>
    /// <param name="index">The index of the element to get.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> was less than zero or greater than the number of elements.</exception>
    /// <exception cref="NotSupportedException">The type of the vector (<typeparamref name="T"/>) is not supported.</exception>
    public T this[int index] {
      [MethodImpl(MethodImplOptions.AggressiveInlining)]
      get {
        var copy = vector;
        return VectorElements.GetElement(ref Unsafe.As<Vector128<T>, T>(ref copy), 16 / Unsafe.SizeOf<T>(), index);
      }
    }

    /// <summary>Copies the vector to a given array.</summary>
    /// <param name="destination">The array to which the vector is copied.</param>
    /// <exception cref="ArgumentException">The length of <paramref name="destination"/> is less than the number of elements.</exception>
    /// <exception cref="NullReferenceException"><paramref name="destination"/> is <see langword="null"/>.</exception>
    public void CopyTo(T[] destination) {
      var copy = vector;
      VectorElements.CopyTo(ref Unsafe.As<Vector128<T>, T>(ref copy), 16 / Unsafe.SizeOf<T>(), destination);
    }

    /// <summary>Copies the vector to a given array, starting at the specified index.</summary>
    /// <param name="destination">The array to which the vector is copied.</param>
    /// <param name="startIndex">The starting index of <paramref name="destination"/> at which the vector is copied.</param>
    /// <exception cref="ArgumentException">The length of <paramref name="destination"/> from <paramref name="startIndex"/> on is less than the number of elements.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="startIndex"/> is negative or not less than the length of <paramref name="destination"/>.</exception>
    /// <exception cref="NullReferenceException"><paramref name="destination"/> is <see langword="null"/>.</exception>
    public void CopyTo(T[] destination, int startIndex) {
      var copy = vector;
      VectorElements.CopyTo(ref Unsafe.As<Vector128<T>, T>(ref copy), 16 / Unsafe.SizeOf<T>(), destination, startIndex);
    }

    /// <summary>Copies the vector to a given span.</summary>
    /// <param name="destination">The span to which the vector is copied.</param>
    /// <exception cref="ArgumentException">The length of <paramref name="destination"/> is less than the number of elements.</exception>
    public void CopyTo(Span<T> destination) {
      var copy = vector;
      VectorElements.CopyTo(ref Unsafe.As<Vector128<T>, T>(ref copy), 16 / Unsafe.SizeOf<T>(), destination);
    }

    /// <summary>Tries to copy the vector to a given span.</summary>
    /// <param name="destination">The span to which the vector is copied.</param>
    /// <returns><see langword="true"/> if the vector was copied; <see langword="false"/> if <paramref name="destination"/> is too short.</returns>
    public bool TryCopyTo(Span<T> destination) {
      var copy = vector;
      return VectorElements.TryCopyTo(ref Unsafe.As<Vector128<T>, T>(ref copy), 16 / Unsafe.SizeOf<T>(), destination);
    }

    /// <summary>Reinterprets the vector as a vector of native-sized integers.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector128<nint> AsNInt() {
      VectorElements.ThrowIfNotSupported<T>();
      var copy = vector;
      return Unsafe.As<Vector128<T>, Vector128<nint>>(ref copy);
    }

    /// <summary>Reinterprets the vector as a vector of native-sized unsigned integers.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector128<nuint> AsNUInt() {
      VectorElements.ThrowIfNotSupported<T>();
      var copy = vector;
      return Unsafe.As<Vector128<T>, Vector128<nuint>>(ref copy);
    }

  }

  extension(Vector128) {

    /// <summary>Creates a new <see cref="Vector128{T}"/> instance with the first element initialized to the specified value and the remaining elements left uninitialized.</summary>
    /// <param name="value">The value that element 0 will be initialized to.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector128<nint> CreateScalarUnsafe(nint value) {
      var result = default(Vector128<nint>);
      Unsafe.As<Vector128<nint>, nint>(ref result) = value;
      return result;
    }

    /// <summary>Creates a new <see cref="Vector128{T}"/> instance with the first element initialized to the specified value and the remaining elements left uninitialized.</summary>
    /// <param name="value">The value that element 0 will be initialized to.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector128<nuint> CreateScalarUnsafe(nuint value) {
      var result = default(Vector128<nuint>);
      Unsafe.As<Vector128<nuint>, nuint>(ref result) = value;
      return result;
    }

  }

}

#endif

// The shift operators .NET 8 added to Vector128<T>, for the frameworks whose own Vector128<T> lacks them.
#if SUPPORTS_VECTOR128STATIC_WAVE1 && !SUPPORTS_VECTOR128STATIC_WAVE4

public static partial class Vector128Polyfills {

  extension<T>(Vector128<T>) where T : struct {

    /// <summary>Shifts each element of a vector left by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector128<T> operator <<(Vector128<T> value, int shiftCount) {
      VectorElements.ShiftLeft(ref Unsafe.As<Vector128<T>, T>(ref value), 16 / Unsafe.SizeOf<T>(), shiftCount);
      return value;
    }

    /// <summary>Shifts (signed) each element of a vector right by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector128<T> operator >>(Vector128<T> value, int shiftCount) {
      VectorElements.ShiftRightArithmetic(ref Unsafe.As<Vector128<T>, T>(ref value), 16 / Unsafe.SizeOf<T>(), shiftCount);
      return value;
    }

    /// <summary>Shifts (unsigned) each element of a vector right by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector128<T> operator >>>(Vector128<T> value, int shiftCount) {
      VectorElements.ShiftRightLogical(ref Unsafe.As<Vector128<T>, T>(ref value), 16 / Unsafe.SizeOf<T>(), shiftCount);
      return value;
    }

  }

}

#endif
