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

// The Vector256<T> members .NET 7 added, for the frameworks whose own Vector256<T> lacks them.
#if SUPPORTS_VECTOR256STATIC_WAVE1 && !SUPPORTS_VECTOR256STATIC_WAVE3

public static partial class Vector256Polyfills {

  extension<T>(Vector256<T>) where T : struct {

    /// <summary>Gets <see langword="true"/> if <typeparamref name="T"/> is supported; otherwise, <see langword="false"/>.</summary>
    public static bool IsSupported {
      [MethodImpl(MethodImplOptions.AggressiveInlining)]
      get => VectorElements.IsSupported<T>();
    }

    /// <summary>Adds two vectors to compute their sum.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector256<T> operator +(Vector256<T> left, Vector256<T> right) => Vector256.Add(left, right);

    /// <summary>Subtracts two vectors to compute their difference.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector256<T> operator -(Vector256<T> left, Vector256<T> right) => Vector256.Subtract(left, right);

    /// <summary>Multiplies two vectors to compute their element-wise product.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector256<T> operator *(Vector256<T> left, Vector256<T> right) => Vector256.Multiply(left, right);

    /// <summary>Divides two vectors to compute their quotient.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector256<T> operator /(Vector256<T> left, Vector256<T> right) => Vector256.Divide(left, right);

    /// <summary>Computes the bitwise-and of two vectors.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector256<T> operator &(Vector256<T> left, Vector256<T> right) => Vector256.BitwiseAnd(left, right);

    /// <summary>Computes the bitwise-or of two vectors.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector256<T> operator |(Vector256<T> left, Vector256<T> right) => Vector256.BitwiseOr(left, right);

    /// <summary>Computes the exclusive-or of two vectors.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector256<T> operator ^(Vector256<T> left, Vector256<T> right) => Vector256.Xor(left, right);

    /// <summary>Computes the unary negation of a vector.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector256<T> operator -(Vector256<T> vector) => Vector256.Negate(vector);

    /// <summary>Computes the ones-complement of a vector.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector256<T> operator ~(Vector256<T> vector) => Vector256.OnesComplement(vector);

    /// <summary>Multiplies a vector by a scalar to compute their product.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector256<T> operator *(Vector256<T> left, T right) => Vector256.Multiply(left, Vector256.Create(right));

    /// <summary>Multiplies a vector by a scalar to compute their product.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector256<T> operator *(T left, Vector256<T> right) => Vector256.Multiply(Vector256.Create(left), right);

    /// <summary>Returns a given vector unchanged.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector256<T> operator +(Vector256<T> value) => value;

    /// <summary>Compares two vectors to determine if all elements are equal.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Vector256<T> left, Vector256<T> right) => VectorElements.EqualsAll(ref Unsafe.As<Vector256<T>, T>(ref left), ref Unsafe.As<Vector256<T>, T>(ref right), 32 / Unsafe.SizeOf<T>());

    /// <summary>Compares two vectors to determine if any elements are not equal.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Vector256<T> left, Vector256<T> right) => !VectorElements.EqualsAll(ref Unsafe.As<Vector256<T>, T>(ref left), ref Unsafe.As<Vector256<T>, T>(ref right), 32 / Unsafe.SizeOf<T>());
  }

  extension<T>(Vector256<T> vector) where T : struct {

    /// <summary>Gets the element at the specified index.</summary>
    /// <param name="index">The index of the element to get.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> was less than zero or greater than the number of elements.</exception>
    /// <exception cref="NotSupportedException">The type of the vector (<typeparamref name="T"/>) is not supported.</exception>
    public T this[int index] {
      [MethodImpl(MethodImplOptions.AggressiveInlining)]
      get {
        var copy = vector;
        return VectorElements.GetElement(ref Unsafe.As<Vector256<T>, T>(ref copy), 32 / Unsafe.SizeOf<T>(), index);
      }
    }

    /// <summary>Copies the vector to a given array.</summary>
    /// <param name="destination">The array to which the vector is copied.</param>
    /// <exception cref="ArgumentException">The length of <paramref name="destination"/> is less than the number of elements.</exception>
    /// <exception cref="NullReferenceException"><paramref name="destination"/> is <see langword="null"/>.</exception>
    public void CopyTo(T[] destination) {
      var copy = vector;
      VectorElements.CopyTo(ref Unsafe.As<Vector256<T>, T>(ref copy), 32 / Unsafe.SizeOf<T>(), destination);
    }

    /// <summary>Copies the vector to a given array, starting at the specified index.</summary>
    /// <param name="destination">The array to which the vector is copied.</param>
    /// <param name="startIndex">The starting index of <paramref name="destination"/> at which the vector is copied.</param>
    /// <exception cref="ArgumentException">The length of <paramref name="destination"/> from <paramref name="startIndex"/> on is less than the number of elements.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="startIndex"/> is negative or not less than the length of <paramref name="destination"/>.</exception>
    /// <exception cref="NullReferenceException"><paramref name="destination"/> is <see langword="null"/>.</exception>
    public void CopyTo(T[] destination, int startIndex) {
      var copy = vector;
      VectorElements.CopyTo(ref Unsafe.As<Vector256<T>, T>(ref copy), 32 / Unsafe.SizeOf<T>(), destination, startIndex);
    }

    /// <summary>Copies the vector to a given span.</summary>
    /// <param name="destination">The span to which the vector is copied.</param>
    /// <exception cref="ArgumentException">The length of <paramref name="destination"/> is less than the number of elements.</exception>
    public void CopyTo(Span<T> destination) {
      var copy = vector;
      VectorElements.CopyTo(ref Unsafe.As<Vector256<T>, T>(ref copy), 32 / Unsafe.SizeOf<T>(), destination);
    }

    /// <summary>Tries to copy the vector to a given span.</summary>
    /// <param name="destination">The span to which the vector is copied.</param>
    /// <returns><see langword="true"/> if the vector was copied; <see langword="false"/> if <paramref name="destination"/> is too short.</returns>
    public bool TryCopyTo(Span<T> destination) {
      var copy = vector;
      return VectorElements.TryCopyTo(ref Unsafe.As<Vector256<T>, T>(ref copy), 32 / Unsafe.SizeOf<T>(), destination);
    }

    /// <summary>Reinterprets the vector as a vector of native-sized integers.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector256<nint> AsNInt() {
      VectorElements.ThrowIfNotSupported<T>();
      var copy = vector;
      return Unsafe.As<Vector256<T>, Vector256<nint>>(ref copy);
    }

    /// <summary>Reinterprets the vector as a vector of native-sized unsigned integers.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector256<nuint> AsNUInt() {
      VectorElements.ThrowIfNotSupported<T>();
      var copy = vector;
      return Unsafe.As<Vector256<T>, Vector256<nuint>>(ref copy);
    }

  }

}

#endif

// The shift operators .NET 8 added to Vector256<T>, for the frameworks whose own Vector256<T> lacks them.
#if SUPPORTS_VECTOR256STATIC_WAVE1 && !SUPPORTS_VECTOR256STATIC_WAVE4

public static partial class Vector256Polyfills {

  extension<T>(Vector256<T>) where T : struct {

    /// <summary>Shifts each element of a vector left by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector256<T> operator <<(Vector256<T> value, int shiftCount) {
      VectorElements.ShiftLeft(ref Unsafe.As<Vector256<T>, T>(ref value), 32 / Unsafe.SizeOf<T>(), shiftCount);
      return value;
    }

    /// <summary>Shifts (signed) each element of a vector right by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector256<T> operator >>(Vector256<T> value, int shiftCount) {
      VectorElements.ShiftRightArithmetic(ref Unsafe.As<Vector256<T>, T>(ref value), 32 / Unsafe.SizeOf<T>(), shiftCount);
      return value;
    }

    /// <summary>Shifts (unsigned) each element of a vector right by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector256<T> operator >>>(Vector256<T> value, int shiftCount) {
      VectorElements.ShiftRightLogical(ref Unsafe.As<Vector256<T>, T>(ref value), 32 / Unsafe.SizeOf<T>(), shiftCount);
      return value;
    }

  }

}

#endif
