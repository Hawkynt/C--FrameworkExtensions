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

// The Vector64 and Vector64<T> members .NET 7 added, for the frameworks whose own Vector64 lacks them.
#if SUPPORTS_VECTOR64STATIC_WAVE1 && !SUPPORTS_VECTOR64STATIC_WAVE3

public static partial class Vector64Polyfills {

  extension<T>(Vector64<T>) where T : struct {

    /// <summary>Gets <see langword="true"/> if <typeparamref name="T"/> is supported; otherwise, <see langword="false"/>.</summary>
    public static bool IsSupported {
      [MethodImpl(MethodImplOptions.AggressiveInlining)]
      get => VectorElements.IsSupported<T>();
    }

    /// <summary>Multiplies a vector by a scalar to compute their product.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> operator *(Vector64<T> left, T right) => Vector64.Multiply(left, Vector64.Create(right));

    /// <summary>Multiplies a vector by a scalar to compute their product.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> operator *(T left, Vector64<T> right) => Vector64.Multiply(Vector64.Create(left), right);

    /// <summary>Returns a given vector unchanged.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> operator +(Vector64<T> value) => value;

    /// <summary>Compares two vectors to determine if all elements are equal.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Vector64<T> left, Vector64<T> right) => VectorElements.EqualsAll(ref Unsafe.As<Vector64<T>, T>(ref left), ref Unsafe.As<Vector64<T>, T>(ref right), 8 / Unsafe.SizeOf<T>());

    /// <summary>Compares two vectors to determine if any elements are not equal.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Vector64<T> left, Vector64<T> right) => !VectorElements.EqualsAll(ref Unsafe.As<Vector64<T>, T>(ref left), ref Unsafe.As<Vector64<T>, T>(ref right), 8 / Unsafe.SizeOf<T>());
  }

  extension<T>(Vector64<T> vector) where T : struct {

    /// <summary>Gets the element at the specified index.</summary>
    /// <param name="index">The index of the element to get.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> was less than zero or greater than the number of elements.</exception>
    /// <exception cref="NotSupportedException">The type of the vector (<typeparamref name="T"/>) is not supported.</exception>
    public T this[int index] {
      [MethodImpl(MethodImplOptions.AggressiveInlining)]
      get {
        var copy = vector;
        return VectorElements.GetElement(ref Unsafe.As<Vector64<T>, T>(ref copy), 8 / Unsafe.SizeOf<T>(), index);
      }
    }

    /// <summary>Copies the vector to a given array.</summary>
    /// <param name="destination">The array to which the vector is copied.</param>
    /// <exception cref="ArgumentException">The length of <paramref name="destination"/> is less than the number of elements.</exception>
    /// <exception cref="NullReferenceException"><paramref name="destination"/> is <see langword="null"/>.</exception>
    public void CopyTo(T[] destination) {
      var copy = vector;
      VectorElements.CopyTo(ref Unsafe.As<Vector64<T>, T>(ref copy), 8 / Unsafe.SizeOf<T>(), destination);
    }

    /// <summary>Copies the vector to a given array, starting at the specified index.</summary>
    /// <param name="destination">The array to which the vector is copied.</param>
    /// <param name="startIndex">The starting index of <paramref name="destination"/> at which the vector is copied.</param>
    /// <exception cref="ArgumentException">The length of <paramref name="destination"/> from <paramref name="startIndex"/> on is less than the number of elements.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="startIndex"/> is negative or not less than the length of <paramref name="destination"/>.</exception>
    /// <exception cref="NullReferenceException"><paramref name="destination"/> is <see langword="null"/>.</exception>
    public void CopyTo(T[] destination, int startIndex) {
      var copy = vector;
      VectorElements.CopyTo(ref Unsafe.As<Vector64<T>, T>(ref copy), 8 / Unsafe.SizeOf<T>(), destination, startIndex);
    }

    /// <summary>Copies the vector to a given span.</summary>
    /// <param name="destination">The span to which the vector is copied.</param>
    /// <exception cref="ArgumentException">The length of <paramref name="destination"/> is less than the number of elements.</exception>
    public void CopyTo(Span<T> destination) {
      var copy = vector;
      VectorElements.CopyTo(ref Unsafe.As<Vector64<T>, T>(ref copy), 8 / Unsafe.SizeOf<T>(), destination);
    }

    /// <summary>Tries to copy the vector to a given span.</summary>
    /// <param name="destination">The span to which the vector is copied.</param>
    /// <returns><see langword="true"/> if the vector was copied; <see langword="false"/> if <paramref name="destination"/> is too short.</returns>
    public bool TryCopyTo(Span<T> destination) {
      var copy = vector;
      return VectorElements.TryCopyTo(ref Unsafe.As<Vector64<T>, T>(ref copy), 8 / Unsafe.SizeOf<T>(), destination);
    }

    /// <summary>Reinterprets the vector as a vector of native-sized integers.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector64<nint> AsNInt() {
      VectorElements.ThrowIfNotSupported<T>();
      var copy = vector;
      return Unsafe.As<Vector64<T>, Vector64<nint>>(ref copy);
    }

    /// <summary>Reinterprets the vector as a vector of native-sized unsigned integers.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector64<nuint> AsNUInt() {
      VectorElements.ThrowIfNotSupported<T>();
      var copy = vector;
      return Unsafe.As<Vector64<T>, Vector64<nuint>>(ref copy);
    }

  }

  extension(Vector64) {

    /// <summary>Gets a value that indicates whether 64-bit vector operations are subject to hardware acceleration.</summary>
    public static bool IsHardwareAccelerated => false;

    /// <summary>Computes the ceiling of each element in a vector.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<float> Ceiling(Vector64<float> vector) {
      var result = default(Vector64<float>);
      for (var i = 0; i < 2; ++i)
        _Set(ref result, i, MathF.Ceiling(_Get(vector, i)));
      return result;
    }

    /// <summary>Computes the ceiling of each element in a vector.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<double> Ceiling(Vector64<double> vector) {
      var result = default(Vector64<double>);
      for (var i = 0; i < 1; ++i)
        _Set(ref result, i, Math.Ceiling(_Get(vector, i)));
      return result;
    }

    /// <summary>Computes the floor of each element in a vector.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<float> Floor(Vector64<float> vector) {
      var result = default(Vector64<float>);
      for (var i = 0; i < 2; ++i)
        _Set(ref result, i, MathF.Floor(_Get(vector, i)));
      return result;
    }

    /// <summary>Computes the floor of each element in a vector.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<double> Floor(Vector64<double> vector) {
      var result = default(Vector64<double>);
      for (var i = 0; i < 1; ++i)
        _Set(ref result, i, Math.Floor(_Get(vector, i)));
      return result;
    }

    /// <summary>Conditionally selects a value from two vectors on a bitwise basis.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> ConditionalSelect<T>(Vector64<T> condition, Vector64<T> left, Vector64<T> right) where T : struct {
      VectorElements.ThrowIfNotSupported<T>();
      var bits = (Unsafe.As<Vector64<T>, ulong>(ref left) & Unsafe.As<Vector64<T>, ulong>(ref condition)) | (Unsafe.As<Vector64<T>, ulong>(ref right) & ~Unsafe.As<Vector64<T>, ulong>(ref condition));
      return Unsafe.As<ulong, Vector64<T>>(ref bits);
    }

    /// <summary>Converts a <see cref="Vector64{Int64}"/> to a <see cref="Vector64{Double}"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<double> ConvertToDouble(Vector64<long> vector) {
      var result = default(Vector64<double>);
      for (var i = 0; i < 1; ++i)
        _Set(ref result, i, (double)_Get(vector, i));
      return result;
    }

    /// <summary>Converts a <see cref="Vector64{UInt64}"/> to a <see cref="Vector64{Double}"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<double> ConvertToDouble(Vector64<ulong> vector) {
      var result = default(Vector64<double>);
      for (var i = 0; i < 1; ++i)
        _Set(ref result, i, (double)_Get(vector, i));
      return result;
    }

    /// <summary>Converts a <see cref="Vector64{Single}"/> to a <see cref="Vector64{Int32}"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<int> ConvertToInt32(Vector64<float> vector) {
      var result = default(Vector64<int>);
      for (var i = 0; i < 2; ++i)
        _Set(ref result, i, (int)_Get(vector, i));
      return result;
    }

    /// <summary>Converts a <see cref="Vector64{Double}"/> to a <see cref="Vector64{Int64}"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<long> ConvertToInt64(Vector64<double> vector) {
      var result = default(Vector64<long>);
      for (var i = 0; i < 1; ++i)
        _Set(ref result, i, (long)_Get(vector, i));
      return result;
    }

    /// <summary>Converts a <see cref="Vector64{Int32}"/> to a <see cref="Vector64{Single}"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<float> ConvertToSingle(Vector64<int> vector) {
      var result = default(Vector64<float>);
      for (var i = 0; i < 2; ++i)
        _Set(ref result, i, (float)_Get(vector, i));
      return result;
    }

    /// <summary>Converts a <see cref="Vector64{UInt32}"/> to a <see cref="Vector64{Single}"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<float> ConvertToSingle(Vector64<uint> vector) {
      var result = default(Vector64<float>);
      for (var i = 0; i < 2; ++i)
        _Set(ref result, i, (float)_Get(vector, i));
      return result;
    }

    /// <summary>Converts a <see cref="Vector64{Single}"/> to a <see cref="Vector64{UInt32}"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<uint> ConvertToUInt32(Vector64<float> vector) {
      var result = default(Vector64<uint>);
      for (var i = 0; i < 2; ++i)
        _Set(ref result, i, (uint)_Get(vector, i));
      return result;
    }

    /// <summary>Converts a <see cref="Vector64{Double}"/> to a <see cref="Vector64{UInt64}"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<ulong> ConvertToUInt64(Vector64<double> vector) {
      var result = default(Vector64<ulong>);
      for (var i = 0; i < 1; ++i)
        _Set(ref result, i, (ulong)_Get(vector, i));
      return result;
    }

    /// <summary>Creates a new <see cref="Vector64{T}"/> instance with all elements initialized to the specified value.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<nint> Create(nint value) {
      var result = default(Vector64<nint>);
      for (var i = 0; i < 8 / Unsafe.SizeOf<nint>(); ++i)
        _Set(ref result, i, value);
      return result;
    }

    /// <summary>Creates a new <see cref="Vector64{T}"/> instance with all elements initialized to the specified value.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<nuint> Create(nuint value) {
      var result = default(Vector64<nuint>);
      for (var i = 0; i < 8 / Unsafe.SizeOf<nuint>(); ++i)
        _Set(ref result, i, value);
      return result;
    }

    /// <summary>Creates a new <see cref="Vector64{T}"/> from a given array.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> Create<T>(T[] values) where T : struct {
      VectorElements.ThrowIfNotSupported<T>();
      if (values.Length < 8 / Unsafe.SizeOf<T>())
        throw new ArgumentOutOfRangeException(nameof(values));

      return Unsafe.ReadUnaligned<Vector64<T>>(ref Unsafe.As<T, byte>(ref values[0]));
    }

    /// <summary>Creates a new <see cref="Vector64{T}"/> from a given array, starting at the specified index.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> Create<T>(T[] values, int index) where T : struct {
      VectorElements.ThrowIfNotSupported<T>();
      if (index < 0 || values.Length - index < 8 / Unsafe.SizeOf<T>())
        throw new ArgumentOutOfRangeException(nameof(index));

      return Unsafe.ReadUnaligned<Vector64<T>>(ref Unsafe.As<T, byte>(ref values[index]));
    }

    /// <summary>Creates a new <see cref="Vector64{T}"/> from a given readonly span.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> Create<T>(ReadOnlySpan<T> values) where T : struct {
      VectorElements.ThrowIfNotSupported<T>();
      if (values.Length < 8 / Unsafe.SizeOf<T>())
        throw new ArgumentOutOfRangeException(nameof(values));

      return Unsafe.ReadUnaligned<Vector64<T>>(ref Unsafe.As<T, byte>(ref Runtime.InteropServices.MemoryMarshal.GetReference(values)));
    }

    /// <summary>Creates a new <see cref="Vector64{T}"/> instance with the first element initialized to the specified value and the remaining elements initialized to zero.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> CreateScalar<T>(T value) where T : struct {
      VectorElements.ThrowIfNotSupported<T>();
      var result = default(Vector64<T>);
      Unsafe.As<Vector64<T>, T>(ref result) = value;
      return result;
    }

    /// <summary>Creates a new <see cref="Vector64{T}"/> instance with the first element initialized to the specified value and the remaining elements initialized to zero.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<double> CreateScalar(double value) {
      var result = default(Vector64<double>);
      _Set(ref result, 0, value);
      return result;
    }

    /// <summary>Creates a new <see cref="Vector64{T}"/> instance with the first element initialized to the specified value and the remaining elements initialized to zero.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<long> CreateScalar(long value) {
      var result = default(Vector64<long>);
      _Set(ref result, 0, value);
      return result;
    }

    /// <summary>Creates a new <see cref="Vector64{T}"/> instance with the first element initialized to the specified value and the remaining elements initialized to zero.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<ulong> CreateScalar(ulong value) {
      var result = default(Vector64<ulong>);
      _Set(ref result, 0, value);
      return result;
    }

    /// <summary>Creates a new <see cref="Vector64{T}"/> instance with the first element initialized to the specified value and the remaining elements initialized to zero.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<nint> CreateScalar(nint value) {
      var result = default(Vector64<nint>);
      _Set(ref result, 0, value);
      return result;
    }

    /// <summary>Creates a new <see cref="Vector64{T}"/> instance with the first element initialized to the specified value and the remaining elements initialized to zero.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<nuint> CreateScalar(nuint value) {
      var result = default(Vector64<nuint>);
      _Set(ref result, 0, value);
      return result;
    }

    /// <summary>Creates a new <see cref="Vector64{T}"/> instance with the first element initialized to the specified value and the remaining elements left uninitialized.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> CreateScalarUnsafe<T>(T value) where T : struct {
      VectorElements.ThrowIfNotSupported<T>();
      var result = default(Vector64<T>);
      Unsafe.As<Vector64<T>, T>(ref result) = value;
      return result;
    }

    /// <summary>Creates a new <see cref="Vector64{T}"/> instance with the first element initialized to the specified value and the remaining elements left uninitialized.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<double> CreateScalarUnsafe(double value) {
      var result = default(Vector64<double>);
      _Set(ref result, 0, value);
      return result;
    }

    /// <summary>Creates a new <see cref="Vector64{T}"/> instance with the first element initialized to the specified value and the remaining elements left uninitialized.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<long> CreateScalarUnsafe(long value) {
      var result = default(Vector64<long>);
      _Set(ref result, 0, value);
      return result;
    }

    /// <summary>Creates a new <see cref="Vector64{T}"/> instance with the first element initialized to the specified value and the remaining elements left uninitialized.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<ulong> CreateScalarUnsafe(ulong value) {
      var result = default(Vector64<ulong>);
      _Set(ref result, 0, value);
      return result;
    }

    /// <summary>Creates a new <see cref="Vector64{T}"/> instance with the first element initialized to the specified value and the remaining elements left uninitialized.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<nint> CreateScalarUnsafe(nint value) {
      var result = default(Vector64<nint>);
      _Set(ref result, 0, value);
      return result;
    }

    /// <summary>Creates a new <see cref="Vector64{T}"/> instance with the first element initialized to the specified value and the remaining elements left uninitialized.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<nuint> CreateScalarUnsafe(nuint value) {
      var result = default(Vector64<nuint>);
      _Set(ref result, 0, value);
      return result;
    }

    /// <summary>Divides a vector by a scalar to compute the per-element quotient.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> Divide<T>(Vector64<T> left, T right) where T : struct => Vector64.Divide(left, Vector64.Create(right));

    /// <summary>Multiplies a vector by a scalar to compute their product.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> Multiply<T>(Vector64<T> left, T right) where T : struct => Vector64.Multiply(left, Vector64.Create(right));

    /// <summary>Multiplies a vector by a scalar to compute their product.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> Multiply<T>(T left, Vector64<T> right) where T : struct => Vector64.Multiply(Vector64.Create(left), right);

    /// <summary>Compares two vectors to determine if all elements are equal.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool EqualsAll<T>(Vector64<T> left, Vector64<T> right) where T : struct => VectorElements.EqualsAll(ref Unsafe.As<Vector64<T>, T>(ref left), ref Unsafe.As<Vector64<T>, T>(ref right), 8 / Unsafe.SizeOf<T>());

    /// <summary>Compares two vectors to determine if any elements are equal.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool EqualsAny<T>(Vector64<T> left, Vector64<T> right) where T : struct {
      VectorElements.ThrowIfNotSupported<T>();
      for (var i = 0; i < 8 / Unsafe.SizeOf<T>(); ++i)
        if (VectorElements.AreEqual(_Get(left, i), _Get(right, i)))
          return true;

      return false;
    }

    /// <summary>Compares two vectors to determine if all elements are greater than the corresponding elements.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool GreaterThanAll<T>(Vector64<T> left, Vector64<T> right) where T : struct {
      VectorElements.ThrowIfNotSupported<T>();
      for (var i = 0; i < 8 / Unsafe.SizeOf<T>(); ++i)
        if (!Scalar<T>.GreaterThan(_Get(left, i), _Get(right, i)))
          return false;

      return true;
    }

    /// <summary>Compares two vectors to determine if any elements are greater than the corresponding elements.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool GreaterThanAny<T>(Vector64<T> left, Vector64<T> right) where T : struct {
      VectorElements.ThrowIfNotSupported<T>();
      for (var i = 0; i < 8 / Unsafe.SizeOf<T>(); ++i)
        if (Scalar<T>.GreaterThan(_Get(left, i), _Get(right, i)))
          return true;

      return false;
    }

    /// <summary>Compares two vectors to determine if all elements are greater than or equal to the corresponding elements.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool GreaterThanOrEqualAll<T>(Vector64<T> left, Vector64<T> right) where T : struct {
      VectorElements.ThrowIfNotSupported<T>();
      for (var i = 0; i < 8 / Unsafe.SizeOf<T>(); ++i)
        if (!Scalar<T>.GreaterThanOrEqual(_Get(left, i), _Get(right, i)))
          return false;

      return true;
    }

    /// <summary>Compares two vectors to determine if any elements are greater than or equal to the corresponding elements.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool GreaterThanOrEqualAny<T>(Vector64<T> left, Vector64<T> right) where T : struct {
      VectorElements.ThrowIfNotSupported<T>();
      for (var i = 0; i < 8 / Unsafe.SizeOf<T>(); ++i)
        if (Scalar<T>.GreaterThanOrEqual(_Get(left, i), _Get(right, i)))
          return true;

      return false;
    }

    /// <summary>Compares two vectors to determine if all elements are less than the corresponding elements.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool LessThanAll<T>(Vector64<T> left, Vector64<T> right) where T : struct {
      VectorElements.ThrowIfNotSupported<T>();
      for (var i = 0; i < 8 / Unsafe.SizeOf<T>(); ++i)
        if (!Scalar<T>.LessThan(_Get(left, i), _Get(right, i)))
          return false;

      return true;
    }

    /// <summary>Compares two vectors to determine if any elements are less than the corresponding elements.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool LessThanAny<T>(Vector64<T> left, Vector64<T> right) where T : struct {
      VectorElements.ThrowIfNotSupported<T>();
      for (var i = 0; i < 8 / Unsafe.SizeOf<T>(); ++i)
        if (Scalar<T>.LessThan(_Get(left, i), _Get(right, i)))
          return true;

      return false;
    }

    /// <summary>Compares two vectors to determine if all elements are less than or equal to the corresponding elements.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool LessThanOrEqualAll<T>(Vector64<T> left, Vector64<T> right) where T : struct {
      VectorElements.ThrowIfNotSupported<T>();
      for (var i = 0; i < 8 / Unsafe.SizeOf<T>(); ++i)
        if (!Scalar<T>.LessThanOrEqual(_Get(left, i), _Get(right, i)))
          return false;

      return true;
    }

    /// <summary>Compares two vectors to determine if any elements are less than or equal to the corresponding elements.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool LessThanOrEqualAny<T>(Vector64<T> left, Vector64<T> right) where T : struct {
      VectorElements.ThrowIfNotSupported<T>();
      for (var i = 0; i < 8 / Unsafe.SizeOf<T>(); ++i)
        if (Scalar<T>.LessThanOrEqual(_Get(left, i), _Get(right, i)))
          return true;

      return false;
    }

    /// <summary>Compares two vectors to determine which elements are greater than or equal to the corresponding elements.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> GreaterThanOrEqual<T>(Vector64<T> left, Vector64<T> right) where T : struct {
      VectorElements.ThrowIfNotSupported<T>();
      var result = default(Vector64<T>);
      for (var i = 0; i < 8 / Unsafe.SizeOf<T>(); ++i)
        _Set(ref result, i, Scalar<T>.GreaterThanOrEqual(_Get(left, i), _Get(right, i)) ? Scalar<T>.AllBitsSet : default);
      return result;
    }

    /// <summary>Compares two vectors to determine which elements are less than or equal to the corresponding elements.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> LessThanOrEqual<T>(Vector64<T> left, Vector64<T> right) where T : struct {
      VectorElements.ThrowIfNotSupported<T>();
      var result = default(Vector64<T>);
      for (var i = 0; i < 8 / Unsafe.SizeOf<T>(); ++i)
        _Set(ref result, i, Scalar<T>.LessThanOrEqual(_Get(left, i), _Get(right, i)) ? Scalar<T>.AllBitsSet : default);
      return result;
    }

    /// <summary>Loads a vector from the given aligned source.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe Vector64<T> LoadAligned<T>(T* source) where T : unmanaged {
      VectorElements.ThrowIfNotSupported<T>();
      if ((nuint)source % 8 != 0)
        throw new AccessViolationException();

      return *(Vector64<T>*)source;
    }

    /// <summary>Loads a vector from the given aligned source.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe Vector64<T> LoadAlignedNonTemporal<T>(T* source) where T : unmanaged => Vector64.LoadAligned(source);

    /// <summary>Loads a vector from the given source and element offset.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> LoadUnsafe<T>(ref T source, nuint elementOffset) where T : struct {
      VectorElements.ThrowIfNotSupported<T>();
      return Unsafe.ReadUnaligned<Vector64<T>>(ref Unsafe.As<T, byte>(ref Unsafe.Add(ref source, (nint)elementOffset)));
    }

    /// <summary>Stores a vector at the given destination and element offset.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void StoreUnsafe<T>(Vector64<T> source, ref T destination, nuint elementOffset) where T : struct {
      VectorElements.ThrowIfNotSupported<T>();
      Unsafe.WriteUnaligned(ref Unsafe.As<T, byte>(ref Unsafe.Add(ref destination, (nint)elementOffset)), source);
    }

    /// <summary>Narrows two <see cref="Vector64{Double}"/> instances into one <see cref="Vector64{Single}"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<float> Narrow(Vector64<double> lower, Vector64<double> upper) {
      var result = default(Vector64<float>);
      for (var i = 0; i < 1; ++i) {
        _Set(ref result, i, unchecked((float)_Get(lower, i)));
        _Set(ref result, i + 1, unchecked((float)_Get(upper, i)));
      }

      return result;
    }

    /// <summary>Narrows two <see cref="Vector64{Int16}"/> instances into one <see cref="Vector64{SByte}"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<sbyte> Narrow(Vector64<short> lower, Vector64<short> upper) {
      var result = default(Vector64<sbyte>);
      for (var i = 0; i < 4; ++i) {
        _Set(ref result, i, unchecked((sbyte)_Get(lower, i)));
        _Set(ref result, i + 4, unchecked((sbyte)_Get(upper, i)));
      }

      return result;
    }

    /// <summary>Narrows two <see cref="Vector64{Int32}"/> instances into one <see cref="Vector64{Int16}"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<short> Narrow(Vector64<int> lower, Vector64<int> upper) {
      var result = default(Vector64<short>);
      for (var i = 0; i < 2; ++i) {
        _Set(ref result, i, unchecked((short)_Get(lower, i)));
        _Set(ref result, i + 2, unchecked((short)_Get(upper, i)));
      }

      return result;
    }

    /// <summary>Narrows two <see cref="Vector64{Int64}"/> instances into one <see cref="Vector64{Int32}"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<int> Narrow(Vector64<long> lower, Vector64<long> upper) {
      var result = default(Vector64<int>);
      for (var i = 0; i < 1; ++i) {
        _Set(ref result, i, unchecked((int)_Get(lower, i)));
        _Set(ref result, i + 1, unchecked((int)_Get(upper, i)));
      }

      return result;
    }

    /// <summary>Narrows two <see cref="Vector64{UInt16}"/> instances into one <see cref="Vector64{Byte}"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<byte> Narrow(Vector64<ushort> lower, Vector64<ushort> upper) {
      var result = default(Vector64<byte>);
      for (var i = 0; i < 4; ++i) {
        _Set(ref result, i, unchecked((byte)_Get(lower, i)));
        _Set(ref result, i + 4, unchecked((byte)_Get(upper, i)));
      }

      return result;
    }

    /// <summary>Narrows two <see cref="Vector64{UInt32}"/> instances into one <see cref="Vector64{UInt16}"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<ushort> Narrow(Vector64<uint> lower, Vector64<uint> upper) {
      var result = default(Vector64<ushort>);
      for (var i = 0; i < 2; ++i) {
        _Set(ref result, i, unchecked((ushort)_Get(lower, i)));
        _Set(ref result, i + 2, unchecked((ushort)_Get(upper, i)));
      }

      return result;
    }

    /// <summary>Narrows two <see cref="Vector64{UInt64}"/> instances into one <see cref="Vector64{UInt32}"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<uint> Narrow(Vector64<ulong> lower, Vector64<ulong> upper) {
      var result = default(Vector64<uint>);
      for (var i = 0; i < 1; ++i) {
        _Set(ref result, i, unchecked((uint)_Get(lower, i)));
        _Set(ref result, i + 1, unchecked((uint)_Get(upper, i)));
      }

      return result;
    }

    /// <summary>Shifts each element of a vector left by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<byte> ShiftLeft(Vector64<byte> vector, int shiftCount) => vector << shiftCount;

    /// <summary>Shifts each element of a vector left by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<short> ShiftLeft(Vector64<short> vector, int shiftCount) => vector << shiftCount;

    /// <summary>Shifts each element of a vector left by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<int> ShiftLeft(Vector64<int> vector, int shiftCount) => vector << shiftCount;

    /// <summary>Shifts each element of a vector left by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<long> ShiftLeft(Vector64<long> vector, int shiftCount) => vector << shiftCount;

    /// <summary>Shifts each element of a vector left by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<nint> ShiftLeft(Vector64<nint> vector, int shiftCount) => vector << shiftCount;

    /// <summary>Shifts each element of a vector left by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<sbyte> ShiftLeft(Vector64<sbyte> vector, int shiftCount) => vector << shiftCount;

    /// <summary>Shifts each element of a vector left by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<ushort> ShiftLeft(Vector64<ushort> vector, int shiftCount) => vector << shiftCount;

    /// <summary>Shifts each element of a vector left by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<uint> ShiftLeft(Vector64<uint> vector, int shiftCount) => vector << shiftCount;

    /// <summary>Shifts each element of a vector left by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<ulong> ShiftLeft(Vector64<ulong> vector, int shiftCount) => vector << shiftCount;

    /// <summary>Shifts each element of a vector left by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<nuint> ShiftLeft(Vector64<nuint> vector, int shiftCount) => vector << shiftCount;

    /// <summary>Shifts (signed) each element of a vector right by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<short> ShiftRightArithmetic(Vector64<short> vector, int shiftCount) => vector >> shiftCount;

    /// <summary>Shifts (signed) each element of a vector right by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<int> ShiftRightArithmetic(Vector64<int> vector, int shiftCount) => vector >> shiftCount;

    /// <summary>Shifts (signed) each element of a vector right by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<long> ShiftRightArithmetic(Vector64<long> vector, int shiftCount) => vector >> shiftCount;

    /// <summary>Shifts (signed) each element of a vector right by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<nint> ShiftRightArithmetic(Vector64<nint> vector, int shiftCount) => vector >> shiftCount;

    /// <summary>Shifts (signed) each element of a vector right by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<sbyte> ShiftRightArithmetic(Vector64<sbyte> vector, int shiftCount) => vector >> shiftCount;

    /// <summary>Shifts (unsigned) each element of a vector right by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<byte> ShiftRightLogical(Vector64<byte> vector, int shiftCount) => vector >>> shiftCount;

    /// <summary>Shifts (unsigned) each element of a vector right by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<short> ShiftRightLogical(Vector64<short> vector, int shiftCount) => vector >>> shiftCount;

    /// <summary>Shifts (unsigned) each element of a vector right by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<int> ShiftRightLogical(Vector64<int> vector, int shiftCount) => vector >>> shiftCount;

    /// <summary>Shifts (unsigned) each element of a vector right by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<long> ShiftRightLogical(Vector64<long> vector, int shiftCount) => vector >>> shiftCount;

    /// <summary>Shifts (unsigned) each element of a vector right by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<nint> ShiftRightLogical(Vector64<nint> vector, int shiftCount) => vector >>> shiftCount;

    /// <summary>Shifts (unsigned) each element of a vector right by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<sbyte> ShiftRightLogical(Vector64<sbyte> vector, int shiftCount) => vector >>> shiftCount;

    /// <summary>Shifts (unsigned) each element of a vector right by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<ushort> ShiftRightLogical(Vector64<ushort> vector, int shiftCount) => vector >>> shiftCount;

    /// <summary>Shifts (unsigned) each element of a vector right by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<uint> ShiftRightLogical(Vector64<uint> vector, int shiftCount) => vector >>> shiftCount;

    /// <summary>Shifts (unsigned) each element of a vector right by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<ulong> ShiftRightLogical(Vector64<ulong> vector, int shiftCount) => vector >>> shiftCount;

    /// <summary>Shifts (unsigned) each element of a vector right by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<nuint> ShiftRightLogical(Vector64<nuint> vector, int shiftCount) => vector >>> shiftCount;

    /// <summary>Widens a <see cref="Vector64{Byte}"/> into two <see cref="Vector64{UInt16}"/> instances.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static (Vector64<ushort> Lower, Vector64<ushort> Upper) Widen(Vector64<byte> source) => (Vector64.WidenLower(source), Vector64.WidenUpper(source));

    /// <summary>Widens a <see cref="Vector64{Int16}"/> into two <see cref="Vector64{Int32}"/> instances.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static (Vector64<int> Lower, Vector64<int> Upper) Widen(Vector64<short> source) => (Vector64.WidenLower(source), Vector64.WidenUpper(source));

    /// <summary>Widens a <see cref="Vector64{Int32}"/> into two <see cref="Vector64{Int64}"/> instances.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static (Vector64<long> Lower, Vector64<long> Upper) Widen(Vector64<int> source) => (Vector64.WidenLower(source), Vector64.WidenUpper(source));

    /// <summary>Widens a <see cref="Vector64{SByte}"/> into two <see cref="Vector64{Int16}"/> instances.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static (Vector64<short> Lower, Vector64<short> Upper) Widen(Vector64<sbyte> source) => (Vector64.WidenLower(source), Vector64.WidenUpper(source));

    /// <summary>Widens a <see cref="Vector64{Single}"/> into two <see cref="Vector64{Double}"/> instances.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static (Vector64<double> Lower, Vector64<double> Upper) Widen(Vector64<float> source) => (Vector64.WidenLower(source), Vector64.WidenUpper(source));

    /// <summary>Widens a <see cref="Vector64{UInt16}"/> into two <see cref="Vector64{UInt32}"/> instances.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static (Vector64<uint> Lower, Vector64<uint> Upper) Widen(Vector64<ushort> source) => (Vector64.WidenLower(source), Vector64.WidenUpper(source));

    /// <summary>Widens a <see cref="Vector64{UInt32}"/> into two <see cref="Vector64{UInt64}"/> instances.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static (Vector64<ulong> Lower, Vector64<ulong> Upper) Widen(Vector64<uint> source) => (Vector64.WidenLower(source), Vector64.WidenUpper(source));
  }

}

#endif

// The shift operators and the WidenLower/WidenUpper methods .NET 8 added to Vector64, for the frameworks whose own Vector64 lacks them.
#if SUPPORTS_VECTOR64STATIC_WAVE1 && !SUPPORTS_VECTOR64STATIC_WAVE4

public static partial class Vector64Polyfills {

  extension<T>(Vector64<T>) where T : struct {

    /// <summary>Shifts each element of a vector left by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> operator <<(Vector64<T> value, int shiftCount) {
      VectorElements.ShiftLeft(ref Unsafe.As<Vector64<T>, T>(ref value), 8 / Unsafe.SizeOf<T>(), shiftCount);
      return value;
    }

    /// <summary>Shifts (signed) each element of a vector right by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> operator >>(Vector64<T> value, int shiftCount) {
      VectorElements.ShiftRightArithmetic(ref Unsafe.As<Vector64<T>, T>(ref value), 8 / Unsafe.SizeOf<T>(), shiftCount);
      return value;
    }

    /// <summary>Shifts (unsigned) each element of a vector right by the specified amount.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> operator >>>(Vector64<T> value, int shiftCount) {
      VectorElements.ShiftRightLogical(ref Unsafe.As<Vector64<T>, T>(ref value), 8 / Unsafe.SizeOf<T>(), shiftCount);
      return value;
    }

  }

  extension(Vector64) {

    /// <summary>Widens the lower half of a <see cref="Vector64{Byte}"/> into a <see cref="Vector64{UInt16}"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<ushort> WidenLower(Vector64<byte> source) {
      var result = default(Vector64<ushort>);
      for (var i = 0; i < 4; ++i)
        _Set(ref result, i, _Get(source, i));
      return result;
    }

    /// <summary>Widens the upper half of a <see cref="Vector64{Byte}"/> into a <see cref="Vector64{UInt16}"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<ushort> WidenUpper(Vector64<byte> source) {
      var result = default(Vector64<ushort>);
      for (var i = 0; i < 4; ++i)
        _Set(ref result, i, _Get(source, i + 4));
      return result;
    }

    /// <summary>Widens the lower half of a <see cref="Vector64{Int16}"/> into a <see cref="Vector64{Int32}"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<int> WidenLower(Vector64<short> source) {
      var result = default(Vector64<int>);
      for (var i = 0; i < 2; ++i)
        _Set(ref result, i, _Get(source, i));
      return result;
    }

    /// <summary>Widens the upper half of a <see cref="Vector64{Int16}"/> into a <see cref="Vector64{Int32}"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<int> WidenUpper(Vector64<short> source) {
      var result = default(Vector64<int>);
      for (var i = 0; i < 2; ++i)
        _Set(ref result, i, _Get(source, i + 2));
      return result;
    }

    /// <summary>Widens the lower half of a <see cref="Vector64{Int32}"/> into a <see cref="Vector64{Int64}"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<long> WidenLower(Vector64<int> source) {
      var result = default(Vector64<long>);
      for (var i = 0; i < 1; ++i)
        _Set(ref result, i, _Get(source, i));
      return result;
    }

    /// <summary>Widens the upper half of a <see cref="Vector64{Int32}"/> into a <see cref="Vector64{Int64}"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<long> WidenUpper(Vector64<int> source) {
      var result = default(Vector64<long>);
      for (var i = 0; i < 1; ++i)
        _Set(ref result, i, _Get(source, i + 1));
      return result;
    }

    /// <summary>Widens the lower half of a <see cref="Vector64{SByte}"/> into a <see cref="Vector64{Int16}"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<short> WidenLower(Vector64<sbyte> source) {
      var result = default(Vector64<short>);
      for (var i = 0; i < 4; ++i)
        _Set(ref result, i, _Get(source, i));
      return result;
    }

    /// <summary>Widens the upper half of a <see cref="Vector64{SByte}"/> into a <see cref="Vector64{Int16}"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<short> WidenUpper(Vector64<sbyte> source) {
      var result = default(Vector64<short>);
      for (var i = 0; i < 4; ++i)
        _Set(ref result, i, _Get(source, i + 4));
      return result;
    }

    /// <summary>Widens the lower half of a <see cref="Vector64{Single}"/> into a <see cref="Vector64{Double}"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<double> WidenLower(Vector64<float> source) {
      var result = default(Vector64<double>);
      for (var i = 0; i < 1; ++i)
        _Set(ref result, i, _Get(source, i));
      return result;
    }

    /// <summary>Widens the upper half of a <see cref="Vector64{Single}"/> into a <see cref="Vector64{Double}"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<double> WidenUpper(Vector64<float> source) {
      var result = default(Vector64<double>);
      for (var i = 0; i < 1; ++i)
        _Set(ref result, i, _Get(source, i + 1));
      return result;
    }

    /// <summary>Widens the lower half of a <see cref="Vector64{UInt16}"/> into a <see cref="Vector64{UInt32}"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<uint> WidenLower(Vector64<ushort> source) {
      var result = default(Vector64<uint>);
      for (var i = 0; i < 2; ++i)
        _Set(ref result, i, _Get(source, i));
      return result;
    }

    /// <summary>Widens the upper half of a <see cref="Vector64{UInt16}"/> into a <see cref="Vector64{UInt32}"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<uint> WidenUpper(Vector64<ushort> source) {
      var result = default(Vector64<uint>);
      for (var i = 0; i < 2; ++i)
        _Set(ref result, i, _Get(source, i + 2));
      return result;
    }

    /// <summary>Widens the lower half of a <see cref="Vector64{UInt32}"/> into a <see cref="Vector64{UInt64}"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<ulong> WidenLower(Vector64<uint> source) {
      var result = default(Vector64<ulong>);
      for (var i = 0; i < 1; ++i)
        _Set(ref result, i, _Get(source, i));
      return result;
    }

    /// <summary>Widens the upper half of a <see cref="Vector64{UInt32}"/> into a <see cref="Vector64{UInt64}"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<ulong> WidenUpper(Vector64<uint> source) {
      var result = default(Vector64<ulong>);
      for (var i = 0; i < 1; ++i)
        _Set(ref result, i, _Get(source, i + 1));
      return result;
    }
  }

}

#endif

// The Vector64 members .NET 9 added, for the frameworks whose own Vector64 lacks them.
#if SUPPORTS_VECTOR64STATIC_WAVE1 && !SUPPORTS_VECTOR64STATIC_WAVE5

public static partial class Vector64Polyfills {

  extension<T>(Vector64<T>) where T : struct {

    /// <summary>Gets a new <see cref="Vector64{T}"/> with the elements set to their index.</summary>
    public static Vector64<T> Indices {
      [MethodImpl(MethodImplOptions.AggressiveInlining)]
      get {
        var result = default(Vector64<T>);
        VectorElements.FillIndices(ref Unsafe.As<Vector64<T>, T>(ref result), 8 / Unsafe.SizeOf<T>());
        return result;
      }
    }

  }

  extension(Vector64) {

    /// <summary>Computes the exp of each element in a vector.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<double> Exp(Vector64<double> vector) {
      var result = default(Vector64<double>);
      for (var i = 0; i < 1; ++i)
        _Set(ref result, i, Math.Exp(_Get(vector, i)));
      return result;
    }

    /// <summary>Computes the exp of each element in a vector.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<float> Exp(Vector64<float> vector) {
      var result = default(Vector64<float>);
      for (var i = 0; i < 2; ++i)
        _Set(ref result, i, MathF.Exp(_Get(vector, i)));
      return result;
    }

    /// <summary>Computes the log of each element in a vector.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<double> Log(Vector64<double> vector) {
      var result = default(Vector64<double>);
      for (var i = 0; i < 1; ++i)
        _Set(ref result, i, Math.Log(_Get(vector, i)));
      return result;
    }

    /// <summary>Computes the log of each element in a vector.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<float> Log(Vector64<float> vector) {
      var result = default(Vector64<float>);
      for (var i = 0; i < 2; ++i)
        _Set(ref result, i, MathF.Log(_Get(vector, i)));
      return result;
    }

    /// <summary>Computes the log2 of each element in a vector.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<double> Log2(Vector64<double> vector) {
      var result = default(Vector64<double>);
      for (var i = 0; i < 1; ++i)
        _Set(ref result, i, Math.Log2(_Get(vector, i)));
      return result;
    }

    /// <summary>Computes the log2 of each element in a vector.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<float> Log2(Vector64<float> vector) {
      var result = default(Vector64<float>);
      for (var i = 0; i < 2; ++i)
        _Set(ref result, i, MathF.Log2(_Get(vector, i)));
      return result;
    }
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static T _Get<T>(Vector64<T> vector, int index) where T : struct => Unsafe.Add(ref Unsafe.As<Vector64<T>, T>(ref vector), index);

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static void _Set<T>(ref Vector64<T> vector, int index, T value) where T : struct => Unsafe.Add(ref Unsafe.As<Vector64<T>, T>(ref vector), index) = value;

}

#endif

// The ShuffleNative methods .NET 10 added to Vector64, for the frameworks whose own Vector64 lacks them.
#if SUPPORTS_VECTOR64STATIC_WAVE1 && !SUPPORTS_VECTOR64STATIC_WAVE6

public static partial class Vector64Polyfills {

  extension(Vector64) {

    /// <summary>Creates a new vector by selecting values from an input vector using a set of indices; indices outside the vector give an unspecified element.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<byte> ShuffleNative(Vector64<byte> vector, Vector64<byte> indices) => Vector64.Shuffle(vector, indices);

    /// <summary>Creates a new vector by selecting values from an input vector using a set of indices; indices outside the vector give an unspecified element.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<sbyte> ShuffleNative(Vector64<sbyte> vector, Vector64<sbyte> indices) => Vector64.Shuffle(vector, indices);

    /// <summary>Creates a new vector by selecting values from an input vector using a set of indices; indices outside the vector give an unspecified element.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<short> ShuffleNative(Vector64<short> vector, Vector64<short> indices) => Vector64.Shuffle(vector, indices);

    /// <summary>Creates a new vector by selecting values from an input vector using a set of indices; indices outside the vector give an unspecified element.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<ushort> ShuffleNative(Vector64<ushort> vector, Vector64<ushort> indices) => Vector64.Shuffle(vector, indices);

    /// <summary>Creates a new vector by selecting values from an input vector using a set of indices; indices outside the vector give an unspecified element.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<int> ShuffleNative(Vector64<int> vector, Vector64<int> indices) => Vector64.Shuffle(vector, indices);

    /// <summary>Creates a new vector by selecting values from an input vector using a set of indices; indices outside the vector give an unspecified element.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<uint> ShuffleNative(Vector64<uint> vector, Vector64<uint> indices) => Vector64.Shuffle(vector, indices);

    /// <summary>Creates a new vector by selecting values from an input vector using a set of indices; indices outside the vector give an unspecified element.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<float> ShuffleNative(Vector64<float> vector, Vector64<int> indices) => Vector64.Shuffle(vector, indices);
  }

}

#endif
