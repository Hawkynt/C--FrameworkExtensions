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

using System.Diagnostics;
using System.Runtime.CompilerServices;
using Guard;
using Utilities;
using MethodImplOptions = Utilities.MethodImplOptions;

#if !SUPPORTS_VECTOR64STATIC_WAVE1
namespace System.Runtime.Intrinsics {

/// <summary>
/// Provides a set of static methods for creating and working with 64-bit vectors.
/// </summary>
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
public static partial class Vector64 {
  internal const int Size = 8;

  internal const int Alignment = 8;

  private static void SkipInit<T>(out T result) => result = default!;

  /// <summary>Gets a value that indicates whether 64-bit vector operations are subject to hardware acceleration through JIT intrinsic support.</summary>
  /// <value><see langword="true" /> if 64-bit vector operations are subject to hardware acceleration; otherwise, <see langword="false" />.</value>
  /// <remarks>64-bit vector operations are subject to hardware acceleration on systems that support Single Instruction, Multiple Data (SIMD) instructions for 64-bit vectors and the RyuJIT just-in-time compiler is used to compile managed code.</remarks>
  public static bool IsHardwareAccelerated => false;

  /// <summary>Computes the absolute value of each element in a vector.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="vector">The vector that will have its absolute value computed.</param>
  /// <returns>A vector whose elements are the absolute value of the elements in <paramref name="vector" />.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="vector" /> (<typeparamref name="T" />) is not supported.</exception>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> Abs<T>(Vector64<T> vector) {
    if (Scalar<T>.IsUnsigned)
      return vector;

    SkipInit(out Vector64<T> result);
    for (var index = 0; index < Vector64<T>.Count; ++index) {
      var value = Scalar<T>.Abs(vector.GetElementUnsafe(index));
      result.SetElementUnsafe(index, value);
    }

    return result;
  }

  /// <summary>Adds two vectors to compute their sum.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="left">The vector to add with <paramref name="right" />.</param>
  /// <param name="right">The vector to add with <paramref name="left" />.</param>
  /// <returns>The sum of <paramref name="left" /> and <paramref name="right" />.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="left" /> and <paramref name="right" /> (<typeparamref name="T" />) is not supported.</exception>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> Add<T>(Vector64<T> left, Vector64<T> right) => left + right;

  /// <summary>Computes the bitwise-and of a given vector and the ones complement of another vector.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="left">The vector to bitwise-and with <paramref name="right" />.</param>
  /// <param name="right">The vector to that is ones-complemented before being bitwise-and with <paramref name="left" />.</param>
  /// <returns>The bitwise-and of <paramref name="left" /> and the ones-complement of <paramref name="right" />.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="left" /> and <paramref name="right" /> (<typeparamref name="T" />) is not supported.</exception>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> AndNot<T>(Vector64<T> left, Vector64<T> right) {
    Vector64<T>.ThrowIfNotSupported();

    SkipInit(out Vector64<T> result);
    Unsafe.AsRef(in result._value) = left._value & ~right._value;

    return result;
  }

  /// <param name="vector">The vector to reinterpret.</param>
  /// <typeparam name="TFrom">The type of the elements in the input vector.</typeparam>
  extension<TFrom>(Vector64<TFrom> vector)
  {
    /// <summary>Reinterprets a <see cref="Vector64{TFrom}" /> as a new <see cref="Vector64{TTo}" />.</summary>
    /// <typeparam name="TTo">The type of the elements in the output vector.</typeparam>
    /// <returns><paramref name="vector" /> reinterpreted as a new <see cref="Vector64{TTo}" />.</returns>
    /// <exception cref="NotSupportedException">The type of <paramref name="vector" /> (<typeparamref name="TFrom" />) or the type of the target (<typeparamref name="TTo" />) is not supported.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector64<TTo> As<TTo>() {
      Vector64<TFrom>.ThrowIfNotSupported();
      Vector64<TTo>.ThrowIfNotSupported();

      return Unsafe.As<Vector64<TFrom>, Vector64<TTo>>(ref vector);
    }

    /// <summary>Reinterprets a <see cref="Vector64{T}" /> as a new <see cref="Vector64{Byte}" />.</summary>
    /// <returns><paramref name="vector" /> reinterpreted as a new <see cref="Vector64{Byte}" />.</returns>
    /// <exception cref="NotSupportedException">The type of <paramref name="vector" /> (<typeparamref name="TFrom" />) is not supported.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector64<byte> AsByte() => vector.As<TFrom, byte>();

    /// <summary>Reinterprets a <see cref="Vector64{T}" /> as a new <see cref="Vector64{Double}" />.</summary>
    /// <returns><paramref name="vector" /> reinterpreted as a new <see cref="Vector64{Double}" />.</returns>
    /// <exception cref="NotSupportedException">The type of <paramref name="vector" /> (<typeparamref name="TFrom" />) is not supported.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector64<double> AsDouble() => vector.As<TFrom, double>();

    /// <summary>Reinterprets a <see cref="Vector64{T}" /> as a new <see cref="Vector64{Int16}" />.</summary>
    /// <returns><paramref name="vector" /> reinterpreted as a new <see cref="Vector64{Int16}" />.</returns>
    /// <exception cref="NotSupportedException">The type of <paramref name="vector" /> (<typeparamref name="TFrom" />) is not supported.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector64<short> AsInt16() => vector.As<TFrom, short>();

    /// <summary>Reinterprets a <see cref="Vector64{T}" /> as a new <see cref="Vector64{Int32}" />.</summary>
    /// <returns><paramref name="vector" /> reinterpreted as a new <see cref="Vector64{Int32}" />.</returns>
    /// <exception cref="NotSupportedException">The type of <paramref name="vector" /> (<typeparamref name="TFrom" />) is not supported.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector64<int> AsInt32() => vector.As<TFrom, int>();

    /// <summary>Reinterprets a <see cref="Vector64{T}" /> as a new <see cref="Vector64{Int64}" />.</summary>
    /// <returns><paramref name="vector" /> reinterpreted as a new <see cref="Vector64{Int64}" />.</returns>
    /// <exception cref="NotSupportedException">The type of <paramref name="vector" /> (<typeparamref name="TFrom" />) is not supported.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector64<long> AsInt64() => vector.As<TFrom, long>();

    /// <summary>Reinterprets a <see cref="Vector64{T}" /> as a new <see cref="Vector64{IntPtr}" />.</summary>
    /// <returns><paramref name="vector" /> reinterpreted as a new <see cref="Vector64{IntPtr}" />.</returns>
    /// <exception cref="NotSupportedException">The type of <paramref name="vector" /> (<typeparamref name="TFrom" />) is not supported.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector64<nint> AsNInt() => vector.As<TFrom, nint>();

    /// <summary>Reinterprets a <see cref="Vector64{T}" /> as a new <see cref="Vector64{UIntPtr}" />.</summary>
    /// <returns><paramref name="vector" /> reinterpreted as a new <see cref="Vector64{UIntPtr}" />.</returns>
    /// <exception cref="NotSupportedException">The type of <paramref name="vector" /> (<typeparamref name="TFrom" />) is not supported.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector64<nuint> AsNUInt() => vector.As<TFrom, nuint>();

    /// <summary>Reinterprets a <see cref="Vector64{T}" /> as a new <see cref="Vector64{SByte}" />.</summary>
    /// <returns><paramref name="vector" /> reinterpreted as a new <see cref="Vector64{SByte}" />.</returns>
    /// <exception cref="NotSupportedException">The type of <paramref name="vector" /> (<typeparamref name="TFrom" />) is not supported.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector64<sbyte> AsSByte() => vector.As<TFrom, sbyte>();

    /// <summary>Reinterprets a <see cref="Vector64{T}" /> as a new <see cref="Vector64{Single}" />.</summary>
    /// <returns><paramref name="vector" /> reinterpreted as a new <see cref="Vector64{Single}" />.</returns>
    /// <exception cref="NotSupportedException">The type of <paramref name="vector" /> (<typeparamref name="TFrom" />) is not supported.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector64<float> AsSingle() => vector.As<TFrom, float>();

    /// <summary>Reinterprets a <see cref="Vector64{T}" /> as a new <see cref="Vector64{UInt16}" />.</summary>
    /// <returns><paramref name="vector" /> reinterpreted as a new <see cref="Vector64{UInt16}" />.</returns>
    /// <exception cref="NotSupportedException">The type of <paramref name="vector" /> (<typeparamref name="TFrom" />) is not supported.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector64<ushort> AsUInt16() => vector.As<TFrom, ushort>();

    /// <summary>Reinterprets a <see cref="Vector64{T}" /> as a new <see cref="Vector64{UInt32}" />.</summary>
    /// <returns><paramref name="vector" /> reinterpreted as a new <see cref="Vector64{UInt32}" />.</returns>
    /// <exception cref="NotSupportedException">The type of <paramref name="vector" /> (<typeparamref name="TFrom" />) is not supported.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector64<uint> AsUInt32() => vector.As<TFrom, uint>();

    /// <summary>Reinterprets a <see cref="Vector64{T}" /> as a new <see cref="Vector64{UInt64}" />.</summary>
    /// <returns><paramref name="vector" /> reinterpreted as a new <see cref="Vector64{UInt64}" />.</returns>
    /// <exception cref="NotSupportedException">The type of <paramref name="vector" /> (<typeparamref name="TFrom" />) is not supported.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector64<ulong> AsUInt64() => vector.As<TFrom, ulong>();
  }

  /// <summary>Computes the bitwise-and of two vectors.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="left">The vector to bitwise-and with <paramref name="right" />.</param>
  /// <param name="right">The vector to bitwise-and with <paramref name="left" />.</param>
  /// <returns>The bitwise-and of <paramref name="left" /> and <paramref name="right"/>.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="left" /> and <paramref name="right" /> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> BitwiseAnd<T>(Vector64<T> left, Vector64<T> right) => left & right;

  /// <summary>Computes the bitwise-or of two vectors.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="left">The vector to bitwise-or with <paramref name="right" />.</param>
  /// <param name="right">The vector to bitwise-or with <paramref name="left" />.</param>
  /// <returns>The bitwise-or of <paramref name="left" /> and <paramref name="right"/>.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="left" /> and <paramref name="right" /> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> BitwiseOr<T>(Vector64<T> left, Vector64<T> right) => left | right;

  /// <summary>Computes the ceiling of each element in a vector.</summary>
  /// <param name="vector">The vector that will have its ceiling computed.</param>
  /// <returns>A vector whose elements are the ceiling of the elements in <paramref name="vector" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  internal static Vector64<T> Ceiling<T>(Vector64<T> vector) {
    if (typeof(T) == typeof(byte)
        || typeof(T) == typeof(short)
        || typeof(T) == typeof(int)
        || typeof(T) == typeof(long)
        || typeof(T) == typeof(nint)
        || typeof(T) == typeof(nuint)
        || typeof(T) == typeof(sbyte)
        || typeof(T) == typeof(ushort)
        || typeof(T) == typeof(uint)
        || typeof(T) == typeof(ulong))
      return vector;

    SkipInit(out Vector64<T> result);

    for (var index = 0; index < Vector64<T>.Count; ++index) {
      var value = Scalar<T>.Ceiling(vector.GetElementUnsafe(index));
      result.SetElementUnsafe(index, value);
    }

    return result;
  }

  /// <summary>Computes the ceiling of each element in a vector.</summary>
  /// <param name="vector">The vector that will have its ceiling computed.</param>
  /// <returns>A vector whose elements are the ceiling of the elements in <paramref name="vector" />.</returns>
  /// <seealso cref="MathF.Ceiling(float)" />

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<float> Ceiling(Vector64<float> vector) => Ceiling<float>(vector);

  /// <summary>Computes the ceiling of each element in a vector.</summary>
  /// <param name="vector">The vector that will have its ceiling computed.</param>
  /// <returns>A vector whose elements are the ceiling of the elements in <paramref name="vector" />.</returns>
  /// <seealso cref="Math.Ceiling(double)" />

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<double> Ceiling(Vector64<double> vector) => Ceiling<double>(vector);

  /// <summary>Conditionally selects a value from two vectors on a bitwise basis.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="condition">The mask that is used to select a value from <paramref name="left" /> or <paramref name="right" />.</param>
  /// <param name="left">The vector that is selected when the corresponding bit in <paramref name="condition" /> is one.</param>
  /// <param name="right">The vector that is selected when the corresponding bit in <paramref name="condition" /> is zero.</param>
  /// <returns>A vector whose bits come from <paramref name="left" /> or <paramref name="right" /> based on the value of <paramref name="condition" />.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="condition" />, <paramref name="left" />, and <paramref name="right" /> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> ConditionalSelect<T>(Vector64<T> condition, Vector64<T> left, Vector64<T> right) {
    Vector64<T>.ThrowIfNotSupported();

    SkipInit(out Vector64<T> result);
    Unsafe.AsRef(in result._value) = (left._value & condition._value) | (right._value & ~condition._value);

    return result;
  }

  /// <summary>Converts a <see cref="Vector64{Int64}" /> to a <see cref="Vector64{Double}" />.</summary>
  /// <param name="vector">The vector to convert.</param>
  /// <returns>The converted vector.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<double> ConvertToDouble(Vector64<long> vector) {
    SkipInit(out Vector64<double> result);

    for (var i = 0; i < Vector64<double>.Count; ++i) {
      double value = vector.GetElementUnsafe(i);
      result.SetElementUnsafe(i, value);
    }

    return result;
  }

  /// <summary>Converts a <see cref="Vector64{UInt64}" /> to a <see cref="Vector64{Double}" />.</summary>
  /// <param name="vector">The vector to convert.</param>
  /// <returns>The converted vector.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<double> ConvertToDouble(Vector64<ulong> vector) {
    SkipInit(out Vector64<double> result);

    for (var i = 0; i < Vector64<double>.Count; ++i) {
      double value = vector.GetElementUnsafe(i);
      result.SetElementUnsafe(i, value);
    }

    return result;
  }

  /// <summary>Converts a <see cref="Vector64{Single}" /> to a <see cref="Vector64{Int32}" />.</summary>
  /// <param name="vector">The vector to convert.</param>
  /// <returns>The converted vector.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<int> ConvertToInt32(Vector64<float> vector) {
    SkipInit(out Vector64<int> result);

    for (var i = 0; i < Vector64<int>.Count; ++i) {
      var value = (int)vector.GetElementUnsafe(i);
      result.SetElementUnsafe(i, value);
    }

    return result;
  }

  /// <summary>Converts a <see cref="Vector64{Double}" /> to a <see cref="Vector64{Int64}" />.</summary>
  /// <param name="vector">The vector to convert.</param>
  /// <returns>The converted vector.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<long> ConvertToInt64(Vector64<double> vector) {
    SkipInit(out Vector64<long> result);

    for (var i = 0; i < Vector64<long>.Count; ++i) {
      var value = (long)vector.GetElementUnsafe(i);
      result.SetElementUnsafe(i, value);
    }

    return result;
  }

  /// <summary>Converts a <see cref="Vector64{Int32}" /> to a <see cref="Vector64{Single}" />.</summary>
  /// <param name="vector">The vector to convert.</param>
  /// <returns>The converted vector.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<float> ConvertToSingle(Vector64<int> vector) {
    SkipInit(out Vector64<float> result);

    for (var i = 0; i < Vector64<float>.Count; ++i) {
      float value = vector.GetElementUnsafe(i);
      result.SetElementUnsafe(i, value);
    }

    return result;
  }

  /// <summary>Converts a <see cref="Vector64{UInt32}" /> to a <see cref="Vector64{Single}" />.</summary>
  /// <param name="vector">The vector to convert.</param>
  /// <returns>The converted vector.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<float> ConvertToSingle(Vector64<uint> vector) {
    SkipInit(out Vector64<float> result);

    for (var i = 0; i < Vector64<float>.Count; ++i) {
      float value = vector.GetElementUnsafe(i);
      result.SetElementUnsafe(i, value);
    }

    return result;
  }

  /// <summary>Converts a <see cref="Vector64{Single}" /> to a <see cref="Vector64{UInt32}" />.</summary>
  /// <param name="vector">The vector to convert.</param>
  /// <returns>The converted vector.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<uint> ConvertToUInt32(Vector64<float> vector) {
    SkipInit(out Vector64<uint> result);

    for (var i = 0; i < Vector64<uint>.Count; ++i) {
      var value = (uint)vector.GetElementUnsafe(i);
      result.SetElementUnsafe(i, value);
    }

    return result;
  }

  /// <summary>Converts a <see cref="Vector64{Double}" /> to a <see cref="Vector64{UInt64}" />.</summary>
  /// <param name="vector">The vector to convert.</param>
  /// <returns>The converted vector.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<ulong> ConvertToUInt64(Vector64<double> vector) {
    SkipInit(out Vector64<ulong> result);

    for (var i = 0; i < Vector64<ulong>.Count; ++i) {
      var value = (ulong)vector.GetElementUnsafe(i);
      result.SetElementUnsafe(i, value);
    }

    return result;
  }

  /// <param name="vector">The vector to be copied.</param>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  extension<T>(Vector64<T> vector)
  {
    /// <summary>Copies a <see cref="Vector64{T}" /> to a given array.</summary>
    /// <param name="destination">The array to which <paramref name="vector" /> is copied.</param>
    /// <exception cref="ArgumentException">The length of <paramref name="destination" /> is less than <see cref="Vector64{T}.Count" />.</exception>
    /// <exception cref="NotSupportedException">The type of <paramref name="vector" /> and <paramref name="destination" /> (<typeparamref name="T" />) is not supported.</exception>
    /// <exception cref="NullReferenceException"><paramref name="destination" /> is <c>null</c>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CopyTo(T[] destination) {
      // We explicitly don't check for `null` because historically this has thrown `NullReferenceException` for perf reasons

      if (destination.Length < Vector64<T>.Count)
        AlwaysThrow.ArgumentException(nameof(destination), "Destination too short");

      Unsafe.WriteUnaligned(ref Unsafe.As<T, byte>(ref destination[0]), vector);
    }

    /// <summary>Copies a <see cref="Vector64{T}" /> to a given array starting at the specified index.</summary>
    /// <param name="destination">The array to which <paramref name="vector" /> is copied.</param>
    /// <param name="startIndex">The starting index of <paramref name="destination" /> which <paramref name="vector" /> will be copied to.</param>
    /// <exception cref="ArgumentException">The length of <paramref name="destination" /> is less than <see cref="Vector64{T}.Count" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="startIndex" /> is negative or greater than the length of <paramref name="destination" />.</exception>
    /// <exception cref="NotSupportedException">The type of <paramref name="vector" /> and <paramref name="destination" /> (<typeparamref name="T" />) is not supported.</exception>
    /// <exception cref="NullReferenceException"><paramref name="destination" /> is <c>null</c>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CopyTo(T[] destination, int startIndex) {
      // We explicitly don't check for `null` because historically this has thrown `NullReferenceException` for perf reasons

      if ((uint)startIndex >= (uint)destination.Length)
        AlwaysThrow.ArgumentOutOfRangeException(nameof(startIndex));

      if (destination.Length - startIndex < Vector64<T>.Count)
        AlwaysThrow.ArgumentException(nameof(destination), "Destination too short");

      Unsafe.WriteUnaligned(ref Unsafe.As<T, byte>(ref destination[startIndex]), vector);
    }

    /// <summary>Copies a <see cref="Vector64{T}" /> to a given span.</summary>
    /// <param name="destination">The span to which <paramref name="vector" /> is copied.</param>
    /// <exception cref="ArgumentException">The length of <paramref name="destination" /> is less than <see cref="Vector64{T}.Count" />.</exception>
    /// <exception cref="NotSupportedException">The type of <paramref name="vector" /> and <paramref name="destination" /> (<typeparamref name="T" />) is not supported.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CopyTo(Span<T> destination) {
      if (destination.Length < Vector64<T>.Count)
        AlwaysThrow.ArgumentException(nameof(destination), "Destination too short");

      for (var i = 0; i < Vector64<T>.Count; ++i)
        destination[i] = vector[i];
    }
  }

  /// <summary>Creates a new <see cref="Vector64{T}" /> instance with all elements initialized to the specified value.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="value">The value that all elements will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{T}" /> with all elements initialized to <paramref name="value" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> Create<T>(T value) {
    SkipInit(out Vector64<T> result);

    for (var index = 0; index < Vector64<T>.Count; ++index)
      result.SetElementUnsafe(index, value);

    return result;
  }

  /// <summary>Creates a new <see cref="Vector64{Byte}" /> instance with all elements initialized to the specified value.</summary>
  /// <param name="value">The value that all elements will be initialized to.</param>
  /// <remarks>On x86, this method corresponds to __m64 _mm_set1_pi8</remarks>
  /// <returns>A new <see cref="Vector64{Byte}" /> with all elements initialized to <paramref name="value" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<byte> Create(byte value) => Create<byte>(value);

  /// <summary>Creates a new <see cref="Vector64{Double}" /> instance with all elements initialized to the specified value.</summary>
  /// <param name="value">The value that all elements will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{Double}" /> with all elements initialized to <paramref name="value" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<double> Create(double value) => Create<double>(value);

  /// <summary>Creates a new <see cref="Vector64{Int16}" /> instance with all elements initialized to the specified value.</summary>
  /// <param name="value">The value that all elements will be initialized to.</param>
  /// <remarks>On x86, this method corresponds to __m64 _mm_set1_pi16</remarks>
  /// <returns>A new <see cref="Vector64{Int16}" /> with all elements initialized to <paramref name="value" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<short> Create(short value) => Create<short>(value);

  /// <summary>Creates a new <see cref="Vector64{Int32}" /> instance with all elements initialized to the specified value.</summary>
  /// <param name="value">The value that all elements will be initialized to.</param>
  /// <remarks>On x86, this method corresponds to __m64 _mm_set1_pi32</remarks>
  /// <returns>A new <see cref="Vector64{Int32}" /> with all elements initialized to <paramref name="value" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<int> Create(int value) => Create<int>(value);

  /// <summary>Creates a new <see cref="Vector64{Int64}" /> instance with all elements initialized to the specified value.</summary>
  /// <param name="value">The value that all elements will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{Int64}" /> with all elements initialized to <paramref name="value" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<long> Create(long value) => Create<long>(value);

  /// <summary>Creates a new <see cref="Vector64{IntPtr}" /> instance with all elements initialized to the specified value.</summary>
  /// <param name="value">The value that all elements will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{IntPtr}" /> with all elements initialized to <paramref name="value" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<nint> Create(nint value) => Create<nint>(value);

  /// <summary>Creates a new <see cref="Vector64{UIntPtr}" /> instance with all elements initialized to the specified value.</summary>
  /// <param name="value">The value that all elements will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{UIntPtr}" /> with all elements initialized to <paramref name="value" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<nuint> Create(nuint value) => Create<nuint>(value);

  /// <summary>Creates a new <see cref="Vector64{SByte}" /> instance with all elements initialized to the specified value.</summary>
  /// <param name="value">The value that all elements will be initialized to.</param>
  /// <remarks>On x86, this method corresponds to __m64 _mm_set1_pi8</remarks>
  /// <returns>A new <see cref="Vector64{SByte}" /> with all elements initialized to <paramref name="value" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<sbyte> Create(sbyte value) => Create<sbyte>(value);

  /// <summary>Creates a new <see cref="Vector64{Single}" /> instance with all elements initialized to the specified value.</summary>
  /// <param name="value">The value that all elements will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{Single}" /> with all elements initialized to <paramref name="value" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<float> Create(float value) => Create<float>(value);

  /// <summary>Creates a new <see cref="Vector64{UInt16}" /> instance with all elements initialized to the specified value.</summary>
  /// <param name="value">The value that all elements will be initialized to.</param>
  /// <remarks>On x86, this method corresponds to __m64 _mm_set1_pi16</remarks>
  /// <returns>A new <see cref="Vector64{UInt16}" /> with all elements initialized to <paramref name="value" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<ushort> Create(ushort value) => Create<ushort>(value);

  /// <summary>Creates a new <see cref="Vector64{UInt32}" /> instance with all elements initialized to the specified value.</summary>
  /// <param name="value">The value that all elements will be initialized to.</param>
  /// <remarks>On x86, this method corresponds to __m64 _mm_set1_pi32</remarks>
  /// <returns>A new <see cref="Vector64{UInt32}" /> with all elements initialized to <paramref name="value" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<uint> Create(uint value) => Create<uint>(value);

  /// <summary>Creates a new <see cref="Vector64{UInt64}" /> instance with all elements initialized to the specified value.</summary>
  /// <param name="value">The value that all elements will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{UInt64}" /> with all elements initialized to <paramref name="value" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<ulong> Create(ulong value) => Create<ulong>(value);

  /// <summary>Creates a new <see cref="Vector64{T}" /> from a given array.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="values">The array from which the vector is created.</param>
  /// <returns>A new <see cref="Vector64{T}" /> with its elements set to the first <see cref="Vector64{T}.Count" /> elements from <paramref name="values" />.</returns>
  /// <exception cref="ArgumentOutOfRangeException">The length of <paramref name="values" /> is less than <see cref="Vector64{T}.Count" />.</exception>
  /// <exception cref="NotSupportedException">The type of <paramref name="values" /> (<typeparamref name="T" />) is not supported.</exception>
  /// <exception cref="NullReferenceException"><paramref name="values" /> is <c>null</c>.</exception>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> Create<T>(T[] values) {
    // We explicitly don't check for `null` because historically this has thrown `NullReferenceException` for perf reasons

    if (values.Length < Vector64<T>.Count)
      AlwaysThrow.ArgumentOutOfRangeException(nameof(values));

    return Unsafe.ReadUnaligned<Vector64<T>>(ref Unsafe.As<T, byte>(ref values[0]));
  }

  /// <summary>Creates a new <see cref="Vector64{T}" /> from a given array.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="values">The array from which the vector is created.</param>
  /// <param name="index">The index in <paramref name="values" /> at which to being reading elements.</param>
  /// <returns>A new <see cref="Vector64{T}" /> with its elements set to the first <see cref="Vector128{T}.Count" /> elements from <paramref name="values" />.</returns>
  /// <exception cref="ArgumentOutOfRangeException">The length of <paramref name="values" />, starting from <paramref name="index" />, is less than <see cref="Vector64{T}.Count" />.</exception>
  /// <exception cref="NotSupportedException">The type of <paramref name="values" /> (<typeparamref name="T" />) is not supported.</exception>
  /// <exception cref="NullReferenceException"><paramref name="values" /> is <c>null</c>.</exception>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> Create<T>(T[] values, int index) {
    // We explicitly don't check for `null` because historically this has thrown `NullReferenceException` for perf reasons

    if (index < 0 || values.Length - index < Vector64<T>.Count)
      AlwaysThrow.ArgumentOutOfRangeException(nameof(index));

    return Unsafe.ReadUnaligned<Vector64<T>>(ref Unsafe.As<T, byte>(ref values[index]));
  }

  /// <summary>Creates a new <see cref="Vector64{T}" /> from a given readonly span.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="values">The readonly span from which the vector is created.</param>
  /// <returns>A new <see cref="Vector64{T}" /> with its elements set to the first <see cref="Vector64{T}.Count" /> elements from <paramref name="values" />.</returns>
  /// <exception cref="ArgumentOutOfRangeException">The length of <paramref name="values" /> is less than <see cref="Vector64{T}.Count" />.</exception>
  /// <exception cref="NotSupportedException">The type of <paramref name="values" /> (<typeparamref name="T" />) is not supported.</exception>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> Create<T>(ReadOnlySpan<T> values) {
    if (values.Length < Vector64<T>.Count)
      AlwaysThrow.ArgumentOutOfRangeException(nameof(values));

    SkipInit(out Vector64<T> result);
    for (var i = 0; i < Vector64<T>.Count; ++i)
      result.SetElementUnsafe(i, values[i]);

    return result;
  }

  /// <summary>Creates a new <see cref="Vector64{Byte}" /> instance with each element initialized to the corresponding specified value.</summary>
  /// <param name="e0">The value that element 0 will be initialized to.</param>
  /// <param name="e1">The value that element 1 will be initialized to.</param>
  /// <param name="e2">The value that element 2 will be initialized to.</param>
  /// <param name="e3">The value that element 3 will be initialized to.</param>
  /// <param name="e4">The value that element 4 will be initialized to.</param>
  /// <param name="e5">The value that element 5 will be initialized to.</param>
  /// <param name="e6">The value that element 6 will be initialized to.</param>
  /// <param name="e7">The value that element 7 will be initialized to.</param>
  /// <remarks>On x86, this method corresponds to __m64 _mm_setr_pi8</remarks>
  /// <returns>A new <see cref="Vector64{Byte}" /> with each element initialized to corresponding specified value.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static unsafe Vector64<byte> Create(byte e0, byte e1, byte e2, byte e3, byte e4, byte e5, byte e6, byte e7) {
    var pResult = stackalloc byte[8] {
      e0, e1, e2, e3, e4, e5, e6, e7,
    };
    return Unsafe.AsRef<Vector64<byte>>(pResult);
  }

  /// <summary>Creates a new <see cref="Vector64{Int16}" /> instance with each element initialized to the corresponding specified value.</summary>
  /// <param name="e0">The value that element 0 will be initialized to.</param>
  /// <param name="e1">The value that element 1 will be initialized to.</param>
  /// <param name="e2">The value that element 2 will be initialized to.</param>
  /// <param name="e3">The value that element 3 will be initialized to.</param>
  /// <remarks>On x86, this method corresponds to __m64 _mm_setr_pi16</remarks>
  /// <returns>A new <see cref="Vector64{Int16}" /> with each element initialized to corresponding specified value.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static unsafe Vector64<short> Create(short e0, short e1, short e2, short e3) {
    var pResult = stackalloc short[4] { e0, e1, e2, e3, };
    return Unsafe.AsRef<Vector64<short>>(pResult);
  }

  /// <summary>Creates a new <see cref="Vector64{Int32}" /> instance with each element initialized to the corresponding specified value.</summary>
  /// <param name="e0">The value that element 0 will be initialized to.</param>
  /// <param name="e1">The value that element 1 will be initialized to.</param>
  /// <remarks>On x86, this method corresponds to __m64 _mm_setr_pi32</remarks>
  /// <returns>A new <see cref="Vector64{Int32}" /> with each element initialized to corresponding specified value.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static unsafe Vector64<int> Create(int e0, int e1) {
    var pResult = stackalloc int[2] { e0, e1, };
    return Unsafe.AsRef<Vector64<int>>(pResult);
  }

  /// <summary>Creates a new <see cref="Vector64{SByte}" /> instance with each element initialized to the corresponding specified value.</summary>
  /// <param name="e0">The value that element 0 will be initialized to.</param>
  /// <param name="e1">The value that element 1 will be initialized to.</param>
  /// <param name="e2">The value that element 2 will be initialized to.</param>
  /// <param name="e3">The value that element 3 will be initialized to.</param>
  /// <param name="e4">The value that element 4 will be initialized to.</param>
  /// <param name="e5">The value that element 5 will be initialized to.</param>
  /// <param name="e6">The value that element 6 will be initialized to.</param>
  /// <param name="e7">The value that element 7 will be initialized to.</param>
  /// <remarks>On x86, this method corresponds to __m64 _mm_setr_pi8</remarks>
  /// <returns>A new <see cref="Vector64{SByte}" /> with each element initialized to corresponding specified value.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static unsafe Vector64<sbyte> Create(sbyte e0, sbyte e1, sbyte e2, sbyte e3, sbyte e4, sbyte e5, sbyte e6, sbyte e7) {
    var pResult = stackalloc sbyte[8] {
      e0, e1, e2, e3, e4, e5, e6, e7,
    };
    return Unsafe.AsRef<Vector64<sbyte>>(pResult);
  }

  /// <summary>Creates a new <see cref="Vector64{Single}" /> instance with each element initialized to the corresponding specified value.</summary>
  /// <param name="e0">The value that element 0 will be initialized to.</param>
  /// <param name="e1">The value that element 1 will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{Single}" /> with each element initialized to corresponding specified value.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static unsafe Vector64<float> Create(float e0, float e1) {
    var pResult = stackalloc float[2] { e0, e1, };
    return Unsafe.AsRef<Vector64<float>>(pResult);
  }

  /// <summary>Creates a new <see cref="Vector64{UInt16}" /> instance with each element initialized to the corresponding specified value.</summary>
  /// <param name="e0">The value that element 0 will be initialized to.</param>
  /// <param name="e1">The value that element 1 will be initialized to.</param>
  /// <param name="e2">The value that element 2 will be initialized to.</param>
  /// <param name="e3">The value that element 3 will be initialized to.</param>
  /// <remarks>On x86, this method corresponds to __m64 _mm_setr_pi16</remarks>
  /// <returns>A new <see cref="Vector64{UInt16}" /> with each element initialized to corresponding specified value.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static unsafe Vector64<ushort> Create(ushort e0, ushort e1, ushort e2, ushort e3) {
    var pResult = stackalloc ushort[4] { e0, e1, e2, e3, };
    return Unsafe.AsRef<Vector64<ushort>>(pResult);
  }

  /// <summary>Creates a new <see cref="Vector64{UInt32}" /> instance with each element initialized to the corresponding specified value.</summary>
  /// <param name="e0">The value that element 0 will be initialized to.</param>
  /// <param name="e1">The value that element 1 will be initialized to.</param>
  /// <remarks>On x86, this method corresponds to __m64 _mm_setr_pi32</remarks>
  /// <returns>A new <see cref="Vector64{UInt32}" /> with each element initialized to corresponding specified value.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static unsafe Vector64<uint> Create(uint e0, uint e1) {
    var pResult = stackalloc uint[2] { e0, e1, };
    return Unsafe.AsRef<Vector64<uint>>(pResult);
  }

  /// <summary>Creates a new <see cref="Vector64{T}" /> instance with the first element initialized to the specified value and the remaining elements initialized to zero.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="value">The value that element 0 will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{Byte}" /> instance with the first element initialized to <paramref name="value"/> and the remaining elements initialized to zero.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="value" /> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> CreateScalar<T>(T value) {
    var result = Vector64<T>.Zero;
    result.SetElementUnsafe(0, value);
    return result;
  }

  /// <summary>Creates a new <see cref="Vector64{Byte}" /> instance with the first element initialized to the specified value and the remaining elements initialized to zero.</summary>
  /// <param name="value">The value that element 0 will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{Byte}" /> instance with the first element initialized to <paramref name="value"/> and the remaining elements initialized to zero.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<byte> CreateScalar(byte value) => CreateScalar<byte>(value);

  /// <summary>Creates a new <see cref="Vector64{Double}" /> instance with the first element initialized to the specified value and the remaining elements initialized to zero.</summary>
  /// <param name="value">The value that element 0 will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{Double}" /> instance with the first element initialized to <paramref name="value"/> and the remaining elements initialized to zero.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<double> CreateScalar(double value) => CreateScalar<double>(value);

  /// <summary>Creates a new <see cref="Vector64{Int16}" /> instance with the first element initialized to the specified value and the remaining elements initialized to zero.</summary>
  /// <param name="value">The value that element 0 will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{Int16}" /> instance with the first element initialized to <paramref name="value"/> and the remaining elements initialized to zero.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<short> CreateScalar(short value) => CreateScalar<short>(value);

  /// <summary>Creates a new <see cref="Vector64{Int32}" /> instance with the first element initialized to the specified value and the remaining elements initialized to zero.</summary>
  /// <param name="value">The value that element 0 will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{Int32}" /> instance with the first element initialized to <paramref name="value"/> and the remaining elements initialized to zero.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<int> CreateScalar(int value) => CreateScalar<int>(value);

  /// <summary>Creates a new <see cref="Vector64{Int64}" /> instance with the first element initialized to the specified value and the remaining elements initialized to zero.</summary>
  /// <param name="value">The value that element 0 will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{Int64}" /> instance with the first element initialized to <paramref name="value"/> and the remaining elements initialized to zero.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<long> CreateScalar(long value) => CreateScalar<long>(value);

  /// <summary>Creates a new <see cref="Vector64{IntPtr}" /> instance with the first element initialized to the specified value and the remaining elements initialized to zero.</summary>
  /// <param name="value">The value that element 0 will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{IntPtr}" /> instance with the first element initialized to <paramref name="value"/> and the remaining elements initialized to zero.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<nint> CreateScalar(nint value) => CreateScalar<nint>(value);

  /// <summary>Creates a new <see cref="Vector64{UIntPtr}" /> instance with the first element initialized to the specified value and the remaining elements initialized to zero.</summary>
  /// <param name="value">The value that element 0 will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{UIntPtr}" /> instance with the first element initialized to <paramref name="value"/> and the remaining elements initialized to zero.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<nuint> CreateScalar(nuint value) => CreateScalar<nuint>(value);

  /// <summary>Creates a new <see cref="Vector64{SByte}" /> instance with the first element initialized to the specified value and the remaining elements initialized to zero.</summary>
  /// <param name="value">The value that element 0 will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{SByte}" /> instance with the first element initialized to <paramref name="value"/> and the remaining elements initialized to zero.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<sbyte> CreateScalar(sbyte value) => CreateScalar<sbyte>(value);

  /// <summary>Creates a new <see cref="Vector64{Single}" /> instance with the first element initialized to the specified value and the remaining elements initialized to zero.</summary>
  /// <param name="value">The value that element 0 will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{Single}" /> instance with the first element initialized to <paramref name="value"/> and the remaining elements initialized to zero.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<float> CreateScalar(float value) => CreateScalar<float>(value);

  /// <summary>Creates a new <see cref="Vector64{UInt16}" /> instance with the first element initialized to the specified value and the remaining elements initialized to zero.</summary>
  /// <param name="value">The value that element 0 will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{UInt16}" /> instance with the first element initialized to <paramref name="value"/> and the remaining elements initialized to zero.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<ushort> CreateScalar(ushort value) => CreateScalar<ushort>(value);

  /// <summary>Creates a new <see cref="Vector64{UInt32}" /> instance with the first element initialized to the specified value and the remaining elements initialized to zero.</summary>
  /// <param name="value">The value that element 0 will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{UInt32}" /> instance with the first element initialized to <paramref name="value"/> and the remaining elements initialized to zero.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<uint> CreateScalar(uint value) => CreateScalar<uint>(value);

  /// <summary>Creates a new <see cref="Vector64{UInt64}" /> instance with the first element initialized to the specified value and the remaining elements initialized to zero.</summary>
  /// <param name="value">The value that element 0 will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{UInt64}" /> instance with the first element initialized to <paramref name="value"/> and the remaining elements initialized to zero.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<ulong> CreateScalar(ulong value) => CreateScalar<ulong>(value);

  /// <summary>Creates a new <see cref="Vector64{T}" /> instance with the first element initialized to the specified value and the remaining elements left uninitialized.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="value">The value that element 0 will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{T}" /> instance with the first element initialized to <paramref name="value" /> and the remaining elements left uninitialized.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="value" /> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> CreateScalarUnsafe<T>(T value) {
    // This relies on us stripping the "init" flag from the ".locals"
    // declaration to let the upper bits be uninitialized.

    Vector64<T>.ThrowIfNotSupported();
    SkipInit(out Vector64<T> result);

    result.SetElementUnsafe(0, value);
    return result;
  }

  /// <summary>Creates a new <see cref="Vector64{Byte}" /> instance with the first element initialized to the specified value and the remaining elements left uninitialized.</summary>
  /// <param name="value">The value that element 0 will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{Byte}" /> instance with the first element initialized to <paramref name="value"/> and the remaining elements left uninitialized.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<byte> CreateScalarUnsafe(byte value) => CreateScalarUnsafe<byte>(value);

  /// <summary>Creates a new <see cref="Vector64{Double}" /> instance with the first element initialized to the specified value and the remaining elements left uninitialized.</summary>
  /// <param name="value">The value that element 0 will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{Double}" /> instance with the first element initialized to <paramref name="value"/> and the remaining elements left uninitialized.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<double> CreateScalarUnsafe(double value) => CreateScalarUnsafe<double>(value);

  /// <summary>Creates a new <see cref="Vector64{Int16}" /> instance with the first element initialized to the specified value and the remaining elements left uninitialized.</summary>
  /// <param name="value">The value that element 0 will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{Int16}" /> instance with the first element initialized to <paramref name="value"/> and the remaining elements left uninitialized.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<short> CreateScalarUnsafe(short value) => CreateScalarUnsafe<short>(value);

  /// <summary>Creates a new <see cref="Vector64{Int32}" /> instance with the first element initialized to the specified value and the remaining elements left uninitialized.</summary>
  /// <param name="value">The value that element 0 will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{Int32}" /> instance with the first element initialized to <paramref name="value"/> and the remaining elements left uninitialized.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<int> CreateScalarUnsafe(int value) => CreateScalarUnsafe<int>(value);

  /// <summary>Creates a new <see cref="Vector64{Int64}" /> instance with the first element initialized to the specified value and the remaining elements left uninitialized.</summary>
  /// <param name="value">The value that element 0 will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{Int64}" /> instance with the first element initialized to <paramref name="value"/> and the remaining elements left uninitialized.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<long> CreateScalarUnsafe(long value) => CreateScalarUnsafe<long>(value);

  /// <summary>Creates a new <see cref="Vector64{IntPtr}" /> instance with the first element initialized to the specified value and the remaining elements left uninitialized.</summary>
  /// <param name="value">The value that element 0 will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{IntPtr}" /> instance with the first element initialized to <paramref name="value"/> and the remaining elements left uninitialized.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<nint> CreateScalarUnsafe(nint value) => CreateScalarUnsafe<nint>(value);

  /// <summary>Creates a new <see cref="Vector64{UIntPtr}" /> instance with the first element initialized to the specified value and the remaining elements left uninitialized.</summary>
  /// <param name="value">The value that element 0 will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{UIntPtr}" /> instance with the first element initialized to <paramref name="value"/> and the remaining elements left uninitialized.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<nuint> CreateScalarUnsafe(nuint value) => CreateScalarUnsafe<nuint>(value);

  /// <summary>Creates a new <see cref="Vector64{SByte}" /> instance with the first element initialized to the specified value and the remaining elements left uninitialized.</summary>
  /// <param name="value">The value that element 0 will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{SByte}" /> instance with the first element initialized to <paramref name="value"/> and the remaining elements left uninitialized.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<sbyte> CreateScalarUnsafe(sbyte value) => CreateScalarUnsafe<sbyte>(value);

  /// <summary>Creates a new <see cref="Vector64{Single}" /> instance with the first element initialized to the specified value and the remaining elements left uninitialized.</summary>
  /// <param name="value">The value that element 0 will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{Single}" /> instance with the first element initialized to <paramref name="value"/> and the remaining elements left uninitialized.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<float> CreateScalarUnsafe(float value) => CreateScalarUnsafe<float>(value);

  /// <summary>Creates a new <see cref="Vector64{UInt16}" /> instance with the first element initialized to the specified value and the remaining elements left uninitialized.</summary>
  /// <param name="value">The value that element 0 will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{UInt16}" /> instance with the first element initialized to <paramref name="value"/> and the remaining elements left uninitialized.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<ushort> CreateScalarUnsafe(ushort value) => CreateScalarUnsafe<ushort>(value);

  /// <summary>Creates a new <see cref="Vector64{UInt32}" /> instance with the first element initialized to the specified value and the remaining elements left uninitialized.</summary>
  /// <param name="value">The value that element 0 will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{UInt32}" /> instance with the first element initialized to <paramref name="value"/> and the remaining elements left uninitialized.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<uint> CreateScalarUnsafe(uint value) => CreateScalarUnsafe<uint>(value);

  /// <summary>Creates a new <see cref="Vector64{UInt64}" /> instance with the first element initialized to the specified value and the remaining elements left uninitialized.</summary>
  /// <param name="value">The value that element 0 will be initialized to.</param>
  /// <returns>A new <see cref="Vector64{UInt64}" /> instance with the first element initialized to <paramref name="value"/> and the remaining elements left uninitialized.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<ulong> CreateScalarUnsafe(ulong value) => CreateScalarUnsafe<ulong>(value);

  /// <summary>Divides two vectors to compute their quotient.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="left">The vector that will be divided by <paramref name="right" />.</param>
  /// <param name="right">The vector that will divide <paramref name="left" />.</param>
  /// <returns>The quotient of <paramref name="left" /> divided by <paramref name="right" />.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="left" /> and <paramref name="right" /> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> Divide<T>(Vector64<T> left, Vector64<T> right) => left / right;

  /// <summary>Divides a vector by a scalar to compute the per-element quotient.</summary>
  /// <param name="left">The vector that will be divided by <paramref name="right" />.</param>
  /// <param name="right">The scalar that will divide <paramref name="left" />.</param>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <returns>The quotient of <paramref name="left" /> divided by <paramref name="right" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> Divide<T>(Vector64<T> left, T right) => Divide(left, Create(right));

  /// <summary>Computes the dot product of two vectors.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="left">The vector that will be dotted with <paramref name="right" />.</param>
  /// <param name="right">The vector that will be dotted with <paramref name="left" />.</param>
  /// <returns>The dot product of <paramref name="left" /> and <paramref name="right" />.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="left" /> and <paramref name="right" /> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static T Dot<T>(Vector64<T> left, Vector64<T> right) {
    T result = default!;

    // Doing this as pairs is important for floating-point determinism
    // This is because the underlying dpps instruction on x86/x64 will do this equivalently
    // and otherwise the software vs accelerated implementations may differ in returned result.

    if (Vector64<T>.Count != 1)
      for (var index = 0; index < Vector64<T>.Count; index += 2) {
        var value = Scalar<T>.Add(
          Scalar<T>.Multiply(left.GetElementUnsafe(index + 0), right.GetElementUnsafe(index + 0)),
          Scalar<T>.Multiply(left.GetElementUnsafe(index + 1), right.GetElementUnsafe(index + 1))
        );

        result = Scalar<T>.Add(result, value);
      }
    else
      result = Scalar<T>.Multiply(left.GetElementUnsafe(0), right.GetElementUnsafe(0));

    return result;
  }

  /// <summary>Compares two vectors to determine if they are equal on a per-element basis.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="left">The vector to compare with <paramref name="right" />.</param>
  /// <param name="right">The vector to compare with <paramref name="left" />.</param>
  /// <returns>A vector whose elements are all-bits-set or zero, depending on if the corresponding elements in <paramref name="left" /> and <paramref name="right" /> were equal.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="left" /> and <paramref name="right" /> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  [OverloadResolutionPriority(1)]
  public static Vector64<T> Equals<T>(Vector64<T> left, Vector64<T> right) {
    SkipInit(out Vector64<T> result);

    for (var index = 0; index < Vector64<T>.Count; ++index) {
      var value = Scalar<T>.Equals(left.GetElementUnsafe(index), right.GetElementUnsafe(index)) ? Scalar<T>.AllBitsSet : default!;
      result.SetElementUnsafe(index, value);
    }

    return result;
  }

  /// <summary>Compares two vectors to determine if all elements are equal.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="left">The vector to compare with <paramref name="right" />.</param>
  /// <param name="right">The vector to compare with <paramref name="left" />.</param>
  /// <returns><c>true</c> if all elements in <paramref name="left" /> were equal to the corresponding element in <paramref name="right" />.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="left" /> and <paramref name="right" /> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool EqualsAll<T>(Vector64<T> left, Vector64<T> right) => left == right;

  /// <summary>Compares two vectors to determine if any elements are equal.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="left">The vector to compare with <paramref name="right" />.</param>
  /// <param name="right">The vector to compare with <paramref name="left" />.</param>
  /// <returns><c>true</c> if any elements in <paramref name="left" /> was equal to the corresponding element in <paramref name="right" />.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="left" /> and <paramref name="right" /> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool EqualsAny<T>(Vector64<T> left, Vector64<T> right) {
    for (var index = 0; index < Vector64<T>.Count; ++index)
      if (Scalar<T>.Equals(left.GetElementUnsafe(index), right.GetElementUnsafe(index)))
        return true;

    return false;
  }

  internal static Vector64<T> Exp<T>(Vector64<T> vector) {
    SkipInit(out Vector64<T> result);

    for (var index = 0; index < Vector64<T>.Count; ++index) {
      var value = Scalar<T>.Exp(vector.GetElement(index));
      result.SetElementUnsafe(index, value);
    }

    return result;
  }

  /// <summary>Computes the exp of each element in a vector.</summary>
  /// <param name="vector">The vector that will have its Exp computed.</param>
  /// <returns>A vector whose elements are the exp of the elements in <paramref name="vector" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<double> Exp(Vector64<double> vector) => Exp<double>(vector);

  /// <summary>Computes the exp of each element in a vector.</summary>
  /// <param name="vector">The vector that will have its exp computed.</param>
  /// <returns>A vector whose elements are the exp of the elements in <paramref name="vector" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<float> Exp(Vector64<float> vector) => Exp<float>(vector);

  /// <param name="vector">The vector whose elements should have their most significant bit extracted.</param>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  extension<T>(Vector64<T> vector)
  {
    /// <summary>Extracts the most significant bit from each element in a vector.</summary>
    /// <returns>The packed most significant bits extracted from the elements in <paramref name="vector" />.</returns>
    /// <exception cref="NotSupportedException">The type of <paramref name="vector" /> (<typeparamref name="T" />) is not supported.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public uint ExtractMostSignificantBits() {
      uint result = 0;
      for (var i = 0; i < Vector64<T>.Count; ++i)
        if (Scalar<T>.ExtractMostSignificantBit(vector.GetElement(i)))
          result |= 1u << i;

      return result;
    }
  }

  /// <summary>Computes the floor of each element in a vector.</summary>
  /// <param name="vector">The vector that will have its floor computed.</param>
  /// <returns>A vector whose elements are the floor of the elements in <paramref name="vector" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  internal static Vector64<T> Floor<T>(Vector64<T> vector) {
    if (typeof(T) == typeof(byte)
        || typeof(T) == typeof(short)
        || typeof(T) == typeof(int)
        || typeof(T) == typeof(long)
        || typeof(T) == typeof(nint)
        || typeof(T) == typeof(nuint)
        || typeof(T) == typeof(sbyte)
        || typeof(T) == typeof(ushort)
        || typeof(T) == typeof(uint)
        || typeof(T) == typeof(ulong))
      return vector;
    SkipInit(out Vector64<T> result);

    for (var index = 0; index < Vector64<T>.Count; ++index) {
      var value = Scalar<T>.Floor(vector.GetElementUnsafe(index));
      result.SetElementUnsafe(index, value);
    }

    return result;
  }

  /// <summary>Computes the floor of each element in a vector.</summary>
  /// <param name="vector">The vector that will have its floor computed.</param>
  /// <returns>A vector whose elements are the floor of the elements in <paramref name="vector" />.</returns>
  /// <seealso cref="MathF.Floor(float)" />

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<float> Floor(Vector64<float> vector) => Floor<float>(vector);

  /// <summary>Computes the floor of each element in a vector.</summary>
  /// <param name="vector">The vector that will have its floor computed.</param>
  /// <returns>A vector whose elements are the floor of the elements in <paramref name="vector" />.</returns>
  /// <seealso cref="Math.Floor(double)" />

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<double> Floor(Vector64<double> vector) => Floor<double>(vector);

  /// <param name="vector">The vector to get the element from.</param>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  extension<T>(Vector64<T> vector)
  {
    /// <summary>Gets the element at the specified index.</summary>
    /// <param name="index">The index of the element to get.</param>
    /// <returns>The value of the element at <paramref name="index" />.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index" /> was less than zero or greater than the number of elements.</exception>
    /// <exception cref="NotSupportedException">The type of <paramref name="vector" /> (<typeparamref name="T" />) is not supported.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T GetElement(int index) {
      if ((uint)index >= (uint)Vector64<T>.Count)
        AlwaysThrow.ArgumentOutOfRangeException(nameof(index));

      return vector.GetElementUnsafe(index);
    }
  }

  /// <summary>Compares two vectors to determine which is greater on a per-element basis.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="left">The vector to compare with <paramref name="left" />.</param>
  /// <param name="right">The vector to compare with <paramref name="right" />.</param>
  /// <returns>A vector whose elements are all-bits-set or zero, depending on if which of the corresponding elements in <paramref name="left" /> and <paramref name="right" /> were greater.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="left" /> and <paramref name="right" /> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> GreaterThan<T>(Vector64<T> left, Vector64<T> right) {
    SkipInit(out Vector64<T> result);

    for (var index = 0; index < Vector64<T>.Count; ++index) {
      var value = Scalar<T>.GreaterThan(left.GetElementUnsafe(index), right.GetElementUnsafe(index)) ? Scalar<T>.AllBitsSet : default!;
      result.SetElementUnsafe(index, value);
    }

    return result;
  }

  /// <summary>Compares two vectors to determine if all elements are greater.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="left">The vector to compare with <paramref name="right" />.</param>
  /// <param name="right">The vector to compare with <paramref name="left" />.</param>
  /// <returns><c>true</c> if all elements in <paramref name="left" /> were greater than the corresponding element in <paramref name="right" />.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="left" /> and <paramref name="right" /> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool GreaterThanAll<T>(Vector64<T> left, Vector64<T> right) {
    for (var index = 0; index < Vector64<T>.Count; ++index)
      if (!Scalar<T>.GreaterThan(left.GetElementUnsafe(index), right.GetElementUnsafe(index)))
        return false;

    return true;
  }

  /// <summary>Compares two vectors to determine if any elements are greater.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="left">The vector to compare with <paramref name="right" />.</param>
  /// <param name="right">The vector to compare with <paramref name="left" />.</param>
  /// <returns><c>true</c> if any elements in <paramref name="left" /> was greater than the corresponding element in <paramref name="right" />.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="left" /> and <paramref name="right" /> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool GreaterThanAny<T>(Vector64<T> left, Vector64<T> right) {
    for (var index = 0; index < Vector64<T>.Count; ++index)
      if (Scalar<T>.GreaterThan(left.GetElementUnsafe(index), right.GetElementUnsafe(index)))
        return true;

    return false;
  }

  /// <summary>Compares two vectors to determine which is greater or equal on a per-element basis.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="left">The vector to compare with <paramref name="left" />.</param>
  /// <param name="right">The vector to compare with <paramref name="right" />.</param>
  /// <returns>A vector whose elements are all-bits-set or zero, depending on if which of the corresponding elements in <paramref name="left" /> and <paramref name="right" /> were greater or equal.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="left" /> and <paramref name="right" /> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> GreaterThanOrEqual<T>(Vector64<T> left, Vector64<T> right) {
    SkipInit(out Vector64<T> result);

    for (var index = 0; index < Vector64<T>.Count; ++index) {
      var value = Scalar<T>.GreaterThanOrEqual(left.GetElementUnsafe(index), right.GetElementUnsafe(index)) ? Scalar<T>.AllBitsSet : default!;
      result.SetElementUnsafe(index, value);
    }

    return result;
  }

  /// <summary>Compares two vectors to determine if all elements are greater or equal.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="left">The vector to compare with <paramref name="right" />.</param>
  /// <param name="right">The vector to compare with <paramref name="left" />.</param>
  /// <returns><c>true</c> if all elements in <paramref name="left" /> were greater than or equal to the corresponding element in <paramref name="right" />.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="left" /> and <paramref name="right" /> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool GreaterThanOrEqualAll<T>(Vector64<T> left, Vector64<T> right) {
    for (var index = 0; index < Vector64<T>.Count; ++index)
      if (!Scalar<T>.GreaterThanOrEqual(left.GetElementUnsafe(index), right.GetElementUnsafe(index)))
        return false;

    return true;
  }

  /// <summary>Compares two vectors to determine if any elements are greater or equal.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="left">The vector to compare with <paramref name="right" />.</param>
  /// <param name="right">The vector to compare with <paramref name="left" />.</param>
  /// <returns><c>true</c> if any elements in <paramref name="left" /> was greater than or equal to the corresponding element in <paramref name="right" />.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="left" /> and <paramref name="right" /> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool GreaterThanOrEqualAny<T>(Vector64<T> left, Vector64<T> right) {
    for (var index = 0; index < Vector64<T>.Count; ++index)
      if (Scalar<T>.GreaterThanOrEqual(left.GetElementUnsafe(index), right.GetElementUnsafe(index)))
        return true;

    return false;
  }

  /// <summary>Compares two vectors to determine which is less on a per-element basis.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="left">The vector to compare with <paramref name="left" />.</param>
  /// <param name="right">The vector to compare with <paramref name="right" />.</param>
  /// <returns>A vector whose elements are all-bits-set or zero, depending on if which of the corresponding elements in <paramref name="left" /> and <paramref name="right" /> were less.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="left" /> and <paramref name="right" /> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> LessThan<T>(Vector64<T> left, Vector64<T> right) {
    SkipInit(out Vector64<T> result);

    for (var index = 0; index < Vector64<T>.Count; ++index) {
      var value = Scalar<T>.LessThan(left.GetElementUnsafe(index), right.GetElementUnsafe(index)) ? Scalar<T>.AllBitsSet : default!;
      result.SetElementUnsafe(index, value);
    }

    return result;
  }

  /// <summary>Compares two vectors to determine if all elements are less.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="left">The vector to compare with <paramref name="right" />.</param>
  /// <param name="right">The vector to compare with <paramref name="left" />.</param>
  /// <returns><c>true</c> if all elements in <paramref name="left" /> were less than the corresponding element in <paramref name="right" />.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="left" /> and <paramref name="right" /> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool LessThanAll<T>(Vector64<T> left, Vector64<T> right) {
    for (var index = 0; index < Vector64<T>.Count; ++index)
      if (!Scalar<T>.LessThan(left.GetElementUnsafe(index), right.GetElementUnsafe(index)))
        return false;

    return true;
  }

  /// <summary>Compares two vectors to determine if any elements are less.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="left">The vector to compare with <paramref name="right" />.</param>
  /// <param name="right">The vector to compare with <paramref name="left" />.</param>
  /// <returns><c>true</c> if any elements in <paramref name="left" /> was less than the corresponding element in <paramref name="right" />.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="left" /> and <paramref name="right" /> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool LessThanAny<T>(Vector64<T> left, Vector64<T> right) {
    for (var index = 0; index < Vector64<T>.Count; ++index)
      if (Scalar<T>.LessThan(left.GetElementUnsafe(index), right.GetElementUnsafe(index)))
        return true;

    return false;
  }

  /// <summary>Compares two vectors to determine which is less or equal on a per-element basis.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="left">The vector to compare with <paramref name="left" />.</param>
  /// <param name="right">The vector to compare with <paramref name="right" />.</param>
  /// <returns>A vector whose elements are all-bits-set or zero, depending on if which of the corresponding elements in <paramref name="left" /> and <paramref name="right" /> were less or equal.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="left" /> and <paramref name="right" /> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> LessThanOrEqual<T>(Vector64<T> left, Vector64<T> right) {
    SkipInit(out Vector64<T> result);

    for (var index = 0; index < Vector64<T>.Count; ++index) {
      var value = Scalar<T>.LessThanOrEqual(left.GetElementUnsafe(index), right.GetElementUnsafe(index)) ? Scalar<T>.AllBitsSet : default!;
      result.SetElementUnsafe(index, value);
    }

    return result;
  }

  /// <summary>Compares two vectors to determine if all elements are less or equal.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="left">The vector to compare with <paramref name="right" />.</param>
  /// <param name="right">The vector to compare with <paramref name="left" />.</param>
  /// <returns><c>true</c> if all elements in <paramref name="left" /> were less than or equal to the corresponding element in <paramref name="right" />.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="left" /> and <paramref name="right" /> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool LessThanOrEqualAll<T>(Vector64<T> left, Vector64<T> right) {
    for (var index = 0; index < Vector64<T>.Count; ++index)
      if (!Scalar<T>.LessThanOrEqual(left.GetElementUnsafe(index), right.GetElementUnsafe(index)))
        return false;

    return true;
  }

  /// <summary>Compares two vectors to determine if any elements are less or equal.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="left">The vector to compare with <paramref name="right" />.</param>
  /// <param name="right">The vector to compare with <paramref name="left" />.</param>
  /// <returns><c>true</c> if any elements in <paramref name="left" /> was less than or equal to the corresponding element in <paramref name="right" />.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="left" /> and <paramref name="right" /> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static bool LessThanOrEqualAny<T>(Vector64<T> left, Vector64<T> right) {
    for (var index = 0; index < Vector64<T>.Count; ++index)
      if (Scalar<T>.LessThanOrEqual(left.GetElementUnsafe(index), right.GetElementUnsafe(index)))
        return true;

    return false;
  }

#pragma warning disable CS8500 // This takes the address of, gets the size of, or declares a pointer to a managed type ('T')
  /// <summary>Loads a vector from the given source.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="source">The source from which the vector will be loaded.</param>
  /// <returns>The vector loaded from <paramref name="source" />.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="source" /> (<typeparamref name="T" />) is not supported.</exception>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static unsafe Vector64<T> Load<T>(T* source) where T : unmanaged => LoadUnsafe(ref *source);

  /// <summary>Loads a vector from the given aligned source.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="source">The aligned source from which the vector will be loaded.</param>
  /// <returns>The vector loaded from <paramref name="source" />.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="source" /> (<typeparamref name="T" />) is not supported.</exception>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static unsafe Vector64<T> LoadAligned<T>(T* source) where T : unmanaged {
    Vector64<T>.ThrowIfNotSupported();

    if ((nuint)source % Alignment != 0)
      throw new AccessViolationException();

    return *(Vector64<T>*)source;
  }

  /// <summary>Loads a vector from the given aligned source.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="source">The aligned source from which the vector will be loaded.</param>
  /// <returns>The vector loaded from <paramref name="source" />.</returns>
  /// <remarks>This method may bypass the cache on certain platforms.</remarks>
  /// <exception cref="NotSupportedException">The type of <paramref name="source" /> (<typeparamref name="T" />) is not supported.</exception>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static unsafe Vector64<T> LoadAlignedNonTemporal<T>(T* source) where T : unmanaged => LoadAligned(source);
#pragma warning restore CS8500 // This takes the address of, gets the size of, or declares a pointer to a managed type ('T')

  /// <summary>Loads a vector from the given source.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="source">The source from which the vector will be loaded.</param>
  /// <returns>The vector loaded from <paramref name="source" />.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="source" /> (<typeparamref name="T" />) is not supported.</exception>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> LoadUnsafe<T>(ref readonly T source) => LoadUnsafe(in source, 0);

  /// <summary>Loads a vector from the given source and element offset.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="source">The source to which <paramref name="elementOffset" /> will be added before loading the vector.</param>
  /// <param name="elementOffset">The element offset from <paramref name="source" /> from which the vector will be loaded.</param>
  /// <returns>The vector loaded from <paramref name="source" /> plus <paramref name="elementOffset" />.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="source" /> (<typeparamref name="T" />) is not supported.</exception>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> LoadUnsafe<T>(ref readonly T source, nuint elementOffset) {
    Vector64<T>.ThrowIfNotSupported();
    ref readonly var address = ref Unsafe.As<T, byte>(ref Unsafe.Add(ref Unsafe.AsRef(in source), (nint)elementOffset));
    unsafe {
      return Unsafe.ReadUnaligned<Vector64<T>>(Unsafe.AsPointer(ref Unsafe.AsRef(in address)));
    }
  }

  internal static Vector64<T> Log<T>(Vector64<T> vector) {
    SkipInit(out Vector64<T> result);

    for (var index = 0; index < Vector64<T>.Count; ++index) {
      var value = Scalar<T>.Log(vector.GetElement(index));
      result.SetElementUnsafe(index, value);
    }

    return result;
  }

  /// <summary>Computes the log of each element in a vector.</summary>
  /// <param name="vector">The vector that will have its log computed.</param>
  /// <returns>A vector whose elements are the log of the elements in <paramref name="vector" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<double> Log(Vector64<double> vector) => Log<double>(vector);

  /// <summary>Computes the log of each element in a vector.</summary>
  /// <param name="vector">The vector that will have its log computed.</param>
  /// <returns>A vector whose elements are the log of the elements in <paramref name="vector" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<float> Log(Vector64<float> vector) => Log<float>(vector);

  internal static Vector64<T> Log2<T>(Vector64<T> vector) {
    SkipInit(out Vector64<T> result);

    for (var index = 0; index < Vector64<T>.Count; ++index) {
      var value = Scalar<T>.Log2(vector.GetElement(index));
      result.SetElementUnsafe(index, value);
    }

    return result;
  }

  /// <summary>Computes the log2 of each element in a vector.</summary>
  /// <param name="vector">The vector that will have its log2 computed.</param>
  /// <returns>A vector whose elements are the log2 of the elements in <paramref name="vector" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<double> Log2(Vector64<double> vector) => Log2<double>(vector);

  /// <summary>Computes the log2 of each element in a vector.</summary>
  /// <param name="vector">The vector that will have its log2 computed.</param>
  /// <returns>A vector whose elements are the log2 of the elements in <paramref name="vector" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<float> Log2(Vector64<float> vector) => Log2<float>(vector);

  /// <summary>Computes the maximum of two vectors on a per-element basis.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="left">The vector to compare with <paramref name="right" />.</param>
  /// <param name="right">The vector to compare with <paramref name="left" />.</param>
  /// <returns>A vector whose elements are the maximum of the corresponding elements in <paramref name="left" /> and <paramref name="right" />.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="left" /> and <paramref name="right"/> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> Max<T>(Vector64<T> left, Vector64<T> right) {
    SkipInit(out Vector64<T> result);

    for (var index = 0; index < Vector64<T>.Count; ++index) {
      var value = Scalar<T>.GreaterThan(left.GetElementUnsafe(index), right.GetElementUnsafe(index)) ? left.GetElementUnsafe(index) : right.GetElementUnsafe(index);
      result.SetElementUnsafe(index, value);
    }

    return result;
  }

  /// <summary>Computes the minimum of two vectors on a per-element basis.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="left">The vector to compare with <paramref name="right" />.</param>
  /// <param name="right">The vector to compare with <paramref name="left" />.</param>
  /// <returns>A vector whose elements are the minimum of the corresponding elements in <paramref name="left" /> and <paramref name="right" />.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="left" /> and <paramref name="right"/> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> Min<T>(Vector64<T> left, Vector64<T> right) {
    SkipInit(out Vector64<T> result);

    for (var index = 0; index < Vector64<T>.Count; ++index) {
      var value = Scalar<T>.LessThan(left.GetElementUnsafe(index), right.GetElementUnsafe(index)) ? left.GetElementUnsafe(index) : right.GetElementUnsafe(index);
      result.SetElementUnsafe(index, value);
    }

    return result;
  }

  /// <summary>Multiplies two vectors to compute their element-wise product.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="left">The vector to multiply with <paramref name="right" />.</param>
  /// <param name="right">The vector to multiply with <paramref name="left" />.</param>
  /// <returns>The element-wise product of <paramref name="left" /> and <paramref name="right" />.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="left" /> and <paramref name="right"/> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> Multiply<T>(Vector64<T> left, Vector64<T> right) => left * right;

  /// <summary>Multiplies a vector by a scalar to compute their product.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="left">The vector to multiply with <paramref name="right" />.</param>
  /// <param name="right">The scalar to multiply with <paramref name="left" />.</param>
  /// <returns>The product of <paramref name="left" /> and <paramref name="right" />.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="left" /> and <paramref name="right"/> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> Multiply<T>(Vector64<T> left, T right) => left * right;

  /// <summary>Multiplies a vector by a scalar to compute their product.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="left">The scalar to multiply with <paramref name="right" />.</param>
  /// <param name="right">The vector to multiply with <paramref name="left" />.</param>
  /// <returns>The product of <paramref name="left" /> and <paramref name="right" />.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="left" /> and <paramref name="right"/> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> Multiply<T>(T left, Vector64<T> right) => left * right;

  /// <summary>Narrows two <see cref="Vector64{Double}"/> instances into one <see cref="Vector64{Single}" />.</summary>
  /// <param name="lower">The vector that will be narrowed to the lower half of the result vector.</param>
  /// <param name="upper">The vector that will be narrowed to the upper half of the result vector.</param>
  /// <returns>A <see cref="Vector64{Single}"/> containing elements narrowed from <paramref name="lower" /> and <paramref name="upper" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<float> Narrow(Vector64<double> lower, Vector64<double> upper) {
    SkipInit(out Vector64<float> result);

    for (var i = 0; i < Vector64<double>.Count; ++i) {
      var value = (float)lower.GetElementUnsafe(i);
      result.SetElementUnsafe(i, value);
    }

    for (var i = Vector64<double>.Count; i < Vector64<float>.Count; ++i) {
      var value = (float)upper.GetElementUnsafe(i - Vector64<double>.Count);
      result.SetElementUnsafe(i, value);
    }

    return result;
  }

  /// <summary>Narrows two <see cref="Vector64{Int16}"/> instances into one <see cref="Vector64{SByte}" />.</summary>
  /// <param name="lower">The vector that will be narrowed to the lower half of the result vector.</param>
  /// <param name="upper">The vector that will be narrowed to the upper half of the result vector.</param>
  /// <returns>A <see cref="Vector64{SByte}"/> containing elements narrowed from <paramref name="lower" /> and <paramref name="upper" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<sbyte> Narrow(Vector64<short> lower, Vector64<short> upper) {
    SkipInit(out Vector64<sbyte> result);

    for (var i = 0; i < Vector64<short>.Count; ++i) {
      var value = (sbyte)lower.GetElementUnsafe(i);
      result.SetElementUnsafe(i, value);
    }

    for (var i = Vector64<short>.Count; i < Vector64<sbyte>.Count; ++i) {
      var value = (sbyte)upper.GetElementUnsafe(i - Vector64<short>.Count);
      result.SetElementUnsafe(i, value);
    }

    return result;
  }

  /// <summary>Narrows two <see cref="Vector64{Int32}"/> instances into one <see cref="Vector64{Int16}" />.</summary>
  /// <param name="lower">The vector that will be narrowed to the lower half of the result vector.</param>
  /// <param name="upper">The vector that will be narrowed to the upper half of the result vector.</param>
  /// <returns>A <see cref="Vector64{Int16}"/> containing elements narrowed from <paramref name="lower" /> and <paramref name="upper" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<short> Narrow(Vector64<int> lower, Vector64<int> upper) {
    SkipInit(out Vector64<short> result);

    for (var i = 0; i < Vector64<int>.Count; ++i) {
      var value = (short)lower.GetElementUnsafe(i);
      result.SetElementUnsafe(i, value);
    }

    for (var i = Vector64<int>.Count; i < Vector64<short>.Count; ++i) {
      var value = (short)upper.GetElementUnsafe(i - Vector64<int>.Count);
      result.SetElementUnsafe(i, value);
    }

    return result;
  }

  /// <summary>Narrows two <see cref="Vector64{Int64}"/> instances into one <see cref="Vector64{Int32}" />.</summary>
  /// <param name="lower">The vector that will be narrowed to the lower half of the result vector.</param>
  /// <param name="upper">The vector that will be narrowed to the upper half of the result vector.</param>
  /// <returns>A <see cref="Vector64{Int32}"/> containing elements narrowed from <paramref name="lower" /> and <paramref name="upper" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<int> Narrow(Vector64<long> lower, Vector64<long> upper) {
    SkipInit(out Vector64<int> result);

    for (var i = 0; i < Vector64<long>.Count; ++i) {
      var value = (int)lower.GetElementUnsafe(i);
      result.SetElementUnsafe(i, value);
    }

    for (var i = Vector64<long>.Count; i < Vector64<int>.Count; ++i) {
      var value = (int)upper.GetElementUnsafe(i - Vector64<long>.Count);
      result.SetElementUnsafe(i, value);
    }

    return result;
  }

  /// <summary>Narrows two <see cref="Vector64{UInt16}"/> instances into one <see cref="Vector64{Byte}" />.</summary>
  /// <param name="lower">The vector that will be narrowed to the lower half of the result vector.</param>
  /// <param name="upper">The vector that will be narrowed to the upper half of the result vector.</param>
  /// <returns>A <see cref="Vector64{Byte}"/> containing elements narrowed from <paramref name="lower" /> and <paramref name="upper" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<byte> Narrow(Vector64<ushort> lower, Vector64<ushort> upper) {
    SkipInit(out Vector64<byte> result);

    for (var i = 0; i < Vector64<ushort>.Count; ++i) {
      var value = (byte)lower.GetElementUnsafe(i);
      result.SetElementUnsafe(i, value);
    }

    for (var i = Vector64<ushort>.Count; i < Vector64<byte>.Count; ++i) {
      var value = (byte)upper.GetElementUnsafe(i - Vector64<ushort>.Count);
      result.SetElementUnsafe(i, value);
    }

    return result;
  }

  /// <summary>Narrows two <see cref="Vector64{UInt32}"/> instances into one <see cref="Vector64{UInt16}" />.</summary>
  /// <param name="lower">The vector that will be narrowed to the lower half of the result vector.</param>
  /// <param name="upper">The vector that will be narrowed to the upper half of the result vector.</param>
  /// <returns>A <see cref="Vector64{UInt16}"/> containing elements narrowed from <paramref name="lower" /> and <paramref name="upper" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<ushort> Narrow(Vector64<uint> lower, Vector64<uint> upper) {
    SkipInit(out Vector64<ushort> result);

    for (var i = 0; i < Vector64<uint>.Count; ++i) {
      var value = (ushort)lower.GetElementUnsafe(i);
      result.SetElementUnsafe(i, value);
    }

    for (var i = Vector64<uint>.Count; i < Vector64<ushort>.Count; ++i) {
      var value = (ushort)upper.GetElementUnsafe(i - Vector64<uint>.Count);
      result.SetElementUnsafe(i, value);
    }

    return result;
  }

  /// <summary>Narrows two <see cref="Vector64{UInt64}"/> instances into one <see cref="Vector64{UInt32}" />.</summary>
  /// <param name="lower">The vector that will be narrowed to the lower half of the result vector.</param>
  /// <param name="upper">The vector that will be narrowed to the upper half of the result vector.</param>
  /// <returns>A <see cref="Vector64{UInt32}"/> containing elements narrowed from <paramref name="lower" /> and <paramref name="upper" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<uint> Narrow(Vector64<ulong> lower, Vector64<ulong> upper) {
    SkipInit(out Vector64<uint> result);

    for (var i = 0; i < Vector64<ulong>.Count; ++i) {
      var value = (uint)lower.GetElementUnsafe(i);
      result.SetElementUnsafe(i, value);
    }

    for (var i = Vector64<ulong>.Count; i < Vector64<uint>.Count; ++i) {
      var value = (uint)upper.GetElementUnsafe(i - Vector64<ulong>.Count);
      result.SetElementUnsafe(i, value);
    }

    return result;
  }

  /// <summary>Negates a vector.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="vector">The vector to negate.</param>
  /// <returns>A vector whose elements are the negation of the corresponding elements in <paramref name="vector" />.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="vector" /> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> Negate<T>(Vector64<T> vector) => -vector;

  /// <summary>Computes the ones-complement of a vector.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="vector">The vector whose ones-complement is to be computed.</param>
  /// <returns>A vector whose elements are the ones-complement of the corresponding elements in <paramref name="vector" />.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="vector" /> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> OnesComplement<T>(Vector64<T> vector) => ~vector;

  /// <summary>Shifts each element of a vector left by the specified amount.</summary>
  /// <param name="vector">The vector whose elements are to be shifted.</param>
  /// <param name="shiftCount">The number of bits by which to shift each element.</param>
  /// <returns>A vector whose elements where shifted left by <paramref name="shiftCount" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  internal static Vector64<T> ShiftLeft<T>(Vector64<T> vector, int shiftCount) => vector << shiftCount;

  /// <summary>Shifts each element of a vector left by the specified amount.</summary>
  /// <param name="vector">The vector whose elements are to be shifted.</param>
  /// <param name="shiftCount">The number of bits by which to shift each element.</param>
  /// <returns>A vector whose elements where shifted left by <paramref name="shiftCount" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<byte> ShiftLeft(Vector64<byte> vector, int shiftCount) => vector << shiftCount;

  /// <summary>Shifts each element of a vector left by the specified amount.</summary>
  /// <param name="vector">The vector whose elements are to be shifted.</param>
  /// <param name="shiftCount">The number of bits by which to shift each element.</param>
  /// <returns>A vector whose elements where shifted left by <paramref name="shiftCount" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<short> ShiftLeft(Vector64<short> vector, int shiftCount) => vector << shiftCount;

  /// <summary>Shifts each element of a vector left by the specified amount.</summary>
  /// <param name="vector">The vector whose elements are to be shifted.</param>
  /// <param name="shiftCount">The number of bits by which to shift each element.</param>
  /// <returns>A vector whose elements where shifted left by <paramref name="shiftCount" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<int> ShiftLeft(Vector64<int> vector, int shiftCount) => vector << shiftCount;

  /// <summary>Shifts each element of a vector left by the specified amount.</summary>
  /// <param name="vector">The vector whose elements are to be shifted.</param>
  /// <param name="shiftCount">The number of bits by which to shift each element.</param>
  /// <returns>A vector whose elements where shifted left by <paramref name="shiftCount" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<long> ShiftLeft(Vector64<long> vector, int shiftCount) => vector << shiftCount;

  /// <summary>Shifts each element of a vector left by the specified amount.</summary>
  /// <param name="vector">The vector whose elements are to be shifted.</param>
  /// <param name="shiftCount">The number of bits by which to shift each element.</param>
  /// <returns>A vector whose elements where shifted left by <paramref name="shiftCount" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<nint> ShiftLeft(Vector64<nint> vector, int shiftCount) => vector << shiftCount;

  /// <summary>Shifts each element of a vector left by the specified amount.</summary>
  /// <param name="vector">The vector whose elements are to be shifted.</param>
  /// <param name="shiftCount">The number of bits by which to shift each element.</param>
  /// <returns>A vector whose elements where shifted left by <paramref name="shiftCount" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<nuint> ShiftLeft(Vector64<nuint> vector, int shiftCount) => vector << shiftCount;

  /// <summary>Shifts each element of a vector left by the specified amount.</summary>
  /// <param name="vector">The vector whose elements are to be shifted.</param>
  /// <param name="shiftCount">The number of bits by which to shift each element.</param>
  /// <returns>A vector whose elements where shifted left by <paramref name="shiftCount" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<sbyte> ShiftLeft(Vector64<sbyte> vector, int shiftCount) => vector << shiftCount;

  /// <summary>Shifts each element of a vector left by the specified amount.</summary>
  /// <param name="vector">The vector whose elements are to be shifted.</param>
  /// <param name="shiftCount">The number of bits by which to shift each element.</param>
  /// <returns>A vector whose elements where shifted left by <paramref name="shiftCount" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<ushort> ShiftLeft(Vector64<ushort> vector, int shiftCount) => vector << shiftCount;

  /// <summary>Shifts each element of a vector left by the specified amount.</summary>
  /// <param name="vector">The vector whose elements are to be shifted.</param>
  /// <param name="shiftCount">The number of bits by which to shift each element.</param>
  /// <returns>A vector whose elements where shifted left by <paramref name="shiftCount" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<uint> ShiftLeft(Vector64<uint> vector, int shiftCount) => vector << shiftCount;

  /// <summary>Shifts each element of a vector left by the specified amount.</summary>
  /// <param name="vector">The vector whose elements are to be shifted.</param>
  /// <param name="shiftCount">The number of bits by which to shift each element.</param>
  /// <returns>A vector whose elements where shifted left by <paramref name="shiftCount" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<ulong> ShiftLeft(Vector64<ulong> vector, int shiftCount) => vector << shiftCount;

  /// <summary>Shifts (signed) each element of a vector right by the specified amount.</summary>
  /// <param name="vector">The vector whose elements are to be shifted.</param>
  /// <param name="shiftCount">The number of bits by which to shift each element.</param>
  /// <returns>A vector whose elements where shifted right by <paramref name="shiftCount" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  internal static Vector64<T> ShiftRightArithmetic<T>(Vector64<T> vector, int shiftCount) => vector >> shiftCount;

  /// <summary>Shifts (signed) each element of a vector right by the specified amount.</summary>
  /// <param name="vector">The vector whose elements are to be shifted.</param>
  /// <param name="shiftCount">The number of bits by which to shift each element.</param>
  /// <returns>A vector whose elements where shifted right by <paramref name="shiftCount" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<short> ShiftRightArithmetic(Vector64<short> vector, int shiftCount) => vector >> shiftCount;

  /// <summary>Shifts (signed) each element of a vector right by the specified amount.</summary>
  /// <param name="vector">The vector whose elements are to be shifted.</param>
  /// <param name="shiftCount">The number of bits by which to shift each element.</param>
  /// <returns>A vector whose elements where shifted right by <paramref name="shiftCount" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<int> ShiftRightArithmetic(Vector64<int> vector, int shiftCount) => vector >> shiftCount;

  /// <summary>Shifts (signed) each element of a vector right by the specified amount.</summary>
  /// <param name="vector">The vector whose elements are to be shifted.</param>
  /// <param name="shiftCount">The number of bits by which to shift each element.</param>
  /// <returns>A vector whose elements where shifted right by <paramref name="shiftCount" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<long> ShiftRightArithmetic(Vector64<long> vector, int shiftCount) => vector >> shiftCount;

  /// <summary>Shifts (signed) each element of a vector right by the specified amount.</summary>
  /// <param name="vector">The vector whose elements are to be shifted.</param>
  /// <param name="shiftCount">The number of bits by which to shift each element.</param>
  /// <returns>A vector whose elements where shifted right by <paramref name="shiftCount" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<nint> ShiftRightArithmetic(Vector64<nint> vector, int shiftCount) => vector >> shiftCount;

  /// <summary>Shifts (signed) each element of a vector right by the specified amount.</summary>
  /// <param name="vector">The vector whose elements are to be shifted.</param>
  /// <param name="shiftCount">The number of bits by which to shift each element.</param>
  /// <returns>A vector whose elements where shifted right by <paramref name="shiftCount" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<sbyte> ShiftRightArithmetic(Vector64<sbyte> vector, int shiftCount) => vector >> shiftCount;

  /// <summary>Shifts (unsigned) each element of a vector right by the specified amount.</summary>
  /// <param name="vector">The vector whose elements are to be shifted.</param>
  /// <param name="shiftCount">The number of bits by which to shift each element.</param>
  /// <returns>A vector whose elements where shifted right by <paramref name="shiftCount" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  internal static Vector64<T> ShiftRightLogical<T>(Vector64<T> vector, int shiftCount) => vector >>> shiftCount;

  /// <summary>Shifts (unsigned) each element of a vector right by the specified amount.</summary>
  /// <param name="vector">The vector whose elements are to be shifted.</param>
  /// <param name="shiftCount">The number of bits by which to shift each element.</param>
  /// <returns>A vector whose elements where shifted right by <paramref name="shiftCount" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<byte> ShiftRightLogical(Vector64<byte> vector, int shiftCount) => vector >>> shiftCount;

  /// <summary>Shifts (unsigned) each element of a vector right by the specified amount.</summary>
  /// <param name="vector">The vector whose elements are to be shifted.</param>
  /// <param name="shiftCount">The number of bits by which to shift each element.</param>
  /// <returns>A vector whose elements where shifted right by <paramref name="shiftCount" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<short> ShiftRightLogical(Vector64<short> vector, int shiftCount) => vector >>> shiftCount;

  /// <summary>Shifts (unsigned) each element of a vector right by the specified amount.</summary>
  /// <param name="vector">The vector whose elements are to be shifted.</param>
  /// <param name="shiftCount">The number of bits by which to shift each element.</param>
  /// <returns>A vector whose elements where shifted right by <paramref name="shiftCount" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<int> ShiftRightLogical(Vector64<int> vector, int shiftCount) => vector >>> shiftCount;

  /// <summary>Shifts (unsigned) each element of a vector right by the specified amount.</summary>
  /// <param name="vector">The vector whose elements are to be shifted.</param>
  /// <param name="shiftCount">The number of bits by which to shift each element.</param>
  /// <returns>A vector whose elements where shifted right by <paramref name="shiftCount" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<long> ShiftRightLogical(Vector64<long> vector, int shiftCount) => vector >>> shiftCount;

  /// <summary>Shifts (unsigned) each element of a vector right by the specified amount.</summary>
  /// <param name="vector">The vector whose elements are to be shifted.</param>
  /// <param name="shiftCount">The number of bits by which to shift each element.</param>
  /// <returns>A vector whose elements where shifted right by <paramref name="shiftCount" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<nint> ShiftRightLogical(Vector64<nint> vector, int shiftCount) => vector >>> shiftCount;

  /// <summary>Shifts (unsigned) each element of a vector right by the specified amount.</summary>
  /// <param name="vector">The vector whose elements are to be shifted.</param>
  /// <param name="shiftCount">The number of bits by which to shift each element.</param>
  /// <returns>A vector whose elements where shifted right by <paramref name="shiftCount" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<nuint> ShiftRightLogical(Vector64<nuint> vector, int shiftCount) => vector >>> shiftCount;

  /// <summary>Shifts (unsigned) each element of a vector right by the specified amount.</summary>
  /// <param name="vector">The vector whose elements are to be shifted.</param>
  /// <param name="shiftCount">The number of bits by which to shift each element.</param>
  /// <returns>A vector whose elements where shifted right by <paramref name="shiftCount" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<sbyte> ShiftRightLogical(Vector64<sbyte> vector, int shiftCount) => vector >>> shiftCount;

  /// <summary>Shifts (unsigned) each element of a vector right by the specified amount.</summary>
  /// <param name="vector">The vector whose elements are to be shifted.</param>
  /// <param name="shiftCount">The number of bits by which to shift each element.</param>
  /// <returns>A vector whose elements where shifted right by <paramref name="shiftCount" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<ushort> ShiftRightLogical(Vector64<ushort> vector, int shiftCount) => vector >>> shiftCount;

  /// <summary>Shifts (unsigned) each element of a vector right by the specified amount.</summary>
  /// <param name="vector">The vector whose elements are to be shifted.</param>
  /// <param name="shiftCount">The number of bits by which to shift each element.</param>
  /// <returns>A vector whose elements where shifted right by <paramref name="shiftCount" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<uint> ShiftRightLogical(Vector64<uint> vector, int shiftCount) => vector >>> shiftCount;

  /// <summary>Shifts (unsigned) each element of a vector right by the specified amount.</summary>
  /// <param name="vector">The vector whose elements are to be shifted.</param>
  /// <param name="shiftCount">The number of bits by which to shift each element.</param>
  /// <returns>A vector whose elements where shifted right by <paramref name="shiftCount" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<ulong> ShiftRightLogical(Vector64<ulong> vector, int shiftCount) => vector >>> shiftCount;

  /// <summary>Creates a new vector by selecting values from an input vector using a set of indices.</summary>
  /// <param name="vector">The input vector from which values are selected.</param>
  /// <param name="indices">The per-element indices used to select a value from <paramref name="vector" />.</param>
  /// <returns>A new vector containing the values from <paramref name="vector" /> selected by the given <paramref name="indices" />.</returns>

  public static Vector64<byte> Shuffle(Vector64<byte> vector, Vector64<byte> indices) {
    SkipInit(out Vector64<byte> result);

    for (var index = 0; index < Vector64<byte>.Count; ++index) {
      var selectedIndex = indices.GetElementUnsafe(index);
      byte selectedValue = 0;

      if (selectedIndex < Vector64<byte>.Count)
        selectedValue = vector.GetElementUnsafe(selectedIndex);
      result.SetElementUnsafe(index, selectedValue);
    }

    return result;
  }

  /// <summary>Creates a new vector by selecting values from an input vector using a set of indices.</summary>
  /// <param name="vector">The input vector from which values are selected.</param>
  /// <param name="indices">The per-element indices used to select a value from <paramref name="vector" />.</param>
  /// <returns>A new vector containing the values from <paramref name="vector" /> selected by the given <paramref name="indices" />.</returns>
  public static Vector64<sbyte> Shuffle(Vector64<sbyte> vector, Vector64<sbyte> indices) {
    SkipInit(out Vector64<sbyte> result);

    for (var index = 0; index < Vector64<sbyte>.Count; ++index) {
      var selectedIndex = (byte)indices.GetElementUnsafe(index);
      sbyte selectedValue = 0;

      if (selectedIndex < Vector64<sbyte>.Count)
        selectedValue = vector.GetElementUnsafe(selectedIndex);
      result.SetElementUnsafe(index, selectedValue);
    }

    return result;
  }

  /// <summary>Creates a new vector by selecting values from an input vector using a set of indices.</summary>
  /// <param name="vector">The input vector from which values are selected.</param>
  /// <param name="indices">The per-element indices used to select a value from <paramref name="vector" />.</param>
  /// <returns>A new vector containing the values from <paramref name="vector" /> selected by the given <paramref name="indices" />.</returns>

  public static Vector64<short> Shuffle(Vector64<short> vector, Vector64<short> indices) {
    SkipInit(out Vector64<short> result);

    for (var index = 0; index < Vector64<short>.Count; ++index) {
      var selectedIndex = (ushort)indices.GetElementUnsafe(index);
      short selectedValue = 0;

      if (selectedIndex < Vector64<short>.Count)
        selectedValue = vector.GetElementUnsafe(selectedIndex);
      result.SetElementUnsafe(index, selectedValue);
    }

    return result;
  }

  /// <summary>Creates a new vector by selecting values from an input vector using a set of indices.</summary>
  /// <param name="vector">The input vector from which values are selected.</param>
  /// <param name="indices">The per-element indices used to select a value from <paramref name="vector" />.</param>
  /// <returns>A new vector containing the values from <paramref name="vector" /> selected by the given <paramref name="indices" />.</returns>
  public static Vector64<ushort> Shuffle(Vector64<ushort> vector, Vector64<ushort> indices) {
    SkipInit(out Vector64<ushort> result);

    for (var index = 0; index < Vector64<ushort>.Count; ++index) {
      var selectedIndex = indices.GetElementUnsafe(index);
      ushort selectedValue = 0;

      if (selectedIndex < Vector64<ushort>.Count)
        selectedValue = vector.GetElementUnsafe(selectedIndex);
      result.SetElementUnsafe(index, selectedValue);
    }

    return result;
  }

  /// <summary>Creates a new vector by selecting values from an input vector using a set of indices.</summary>
  /// <param name="vector">The input vector from which values are selected.</param>
  /// <param name="indices">The per-element indices used to select a value from <paramref name="vector" />.</param>
  /// <returns>A new vector containing the values from <paramref name="vector" /> selected by the given <paramref name="indices" />.</returns>

  public static Vector64<int> Shuffle(Vector64<int> vector, Vector64<int> indices) {
    SkipInit(out Vector64<int> result);

    for (var index = 0; index < Vector64<int>.Count; ++index) {
      var selectedIndex = (uint)indices.GetElementUnsafe(index);
      var selectedValue = 0;

      if (selectedIndex < Vector64<int>.Count)
        selectedValue = vector.GetElementUnsafe((int)selectedIndex);
      result.SetElementUnsafe(index, selectedValue);
    }

    return result;
  }

  /// <summary>Creates a new vector by selecting values from an input vector using a set of indices.</summary>
  /// <param name="vector">The input vector from which values are selected.</param>
  /// <param name="indices">The per-element indices used to select a value from <paramref name="vector" />.</param>
  /// <returns>A new vector containing the values from <paramref name="vector" /> selected by the given <paramref name="indices" />.</returns>
  public static Vector64<uint> Shuffle(Vector64<uint> vector, Vector64<uint> indices) {
    SkipInit(out Vector64<uint> result);

    for (var index = 0; index < Vector64<uint>.Count; ++index) {
      var selectedIndex = indices.GetElementUnsafe(index);
      uint selectedValue = 0;

      if (selectedIndex < Vector64<uint>.Count)
        selectedValue = vector.GetElementUnsafe((int)selectedIndex);
      result.SetElementUnsafe(index, selectedValue);
    }

    return result;
  }

  /// <summary>Creates a new vector by selecting values from an input vector using a set of indices.</summary>
  /// <param name="vector">The input vector from which values are selected.</param>
  /// <param name="indices">The per-element indices used to select a value from <paramref name="vector" />.</param>
  /// <returns>A new vector containing the values from <paramref name="vector" /> selected by the given <paramref name="indices" />.</returns>

  public static Vector64<float> Shuffle(Vector64<float> vector, Vector64<int> indices) {
    SkipInit(out Vector64<float> result);

    for (var index = 0; index < Vector64<float>.Count; ++index) {
      var selectedIndex = (uint)indices.GetElementUnsafe(index);
      float selectedValue = 0;

      if (selectedIndex < Vector64<float>.Count)
        selectedValue = vector.GetElementUnsafe((int)selectedIndex);
      result.SetElementUnsafe(index, selectedValue);
    }

    return result;
  }

  /// <summary>Creates a new vector by selecting values from an input vector using a set of indices.</summary>
  /// <param name="vector">The input vector from which values are selected.</param>
  /// <param name="indices">The per-element indices used to select a value from <paramref name="vector" />.</param>
  /// <returns>A new vector containing the values from <paramref name="vector" /> selected by the given <paramref name="indices" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<byte> ShuffleNative(Vector64<byte> vector, Vector64<byte> indices) => Shuffle(vector, indices);

  /// <summary>Creates a new vector by selecting values from an input vector using a set of indices.</summary>
  /// <param name="vector">The input vector from which values are selected.</param>
  /// <param name="indices">The per-element indices used to select a value from <paramref name="vector" />.</param>
  /// <returns>A new vector containing the values from <paramref name="vector" /> selected by the given <paramref name="indices" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<sbyte> ShuffleNative(Vector64<sbyte> vector, Vector64<sbyte> indices) => Shuffle(vector, indices);

  /// <summary>Creates a new vector by selecting values from an input vector using a set of indices.</summary>
  /// <param name="vector">The input vector from which values are selected.</param>
  /// <param name="indices">The per-element indices used to select a value from <paramref name="vector" />.</param>
  /// <returns>A new vector containing the values from <paramref name="vector" /> selected by the given <paramref name="indices" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<short> ShuffleNative(Vector64<short> vector, Vector64<short> indices) => Shuffle(vector, indices);

  /// <summary>Creates a new vector by selecting values from an input vector using a set of indices.</summary>
  /// <param name="vector">The input vector from which values are selected.</param>
  /// <param name="indices">The per-element indices used to select a value from <paramref name="vector" />.</param>
  /// <returns>A new vector containing the values from <paramref name="vector" /> selected by the given <paramref name="indices" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<ushort> ShuffleNative(Vector64<ushort> vector, Vector64<ushort> indices) => Shuffle(vector, indices);

  /// <summary>Creates a new vector by selecting values from an input vector using a set of indices.</summary>
  /// <param name="vector">The input vector from which values are selected.</param>
  /// <param name="indices">The per-element indices used to select a value from <paramref name="vector" />.</param>
  /// <returns>A new vector containing the values from <paramref name="vector" /> selected by the given <paramref name="indices" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<int> ShuffleNative(Vector64<int> vector, Vector64<int> indices) => Shuffle(vector, indices);

  /// <summary>Creates a new vector by selecting values from an input vector using a set of indices.</summary>
  /// <param name="vector">The input vector from which values are selected.</param>
  /// <param name="indices">The per-element indices used to select a value from <paramref name="vector" />.</param>
  /// <returns>A new vector containing the values from <paramref name="vector" /> selected by the given <paramref name="indices" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<uint> ShuffleNative(Vector64<uint> vector, Vector64<uint> indices) => Shuffle(vector, indices);

  /// <summary>Creates a new vector by selecting values from an input vector using a set of indices.</summary>
  /// <param name="vector">The input vector from which values are selected.</param>
  /// <param name="indices">The per-element indices used to select a value from <paramref name="vector" />.</param>
  /// <returns>A new vector containing the values from <paramref name="vector" /> selected by the given <paramref name="indices" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<float> ShuffleNative(Vector64<float> vector, Vector64<int> indices) => Shuffle(vector, indices);

  /// <summary>Computes the square root of a vector on a per-element basis.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="vector">The vector whose square root is to be computed.</param>
  /// <returns>A vector whose elements are the square root of the corresponding elements in <paramref name="vector" />.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="vector" /> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> Sqrt<T>(Vector64<T> vector) {
    SkipInit(out Vector64<T> result);

    for (var index = 0; index < Vector64<T>.Count; ++index) {
      var value = Scalar<T>.Sqrt(vector.GetElementUnsafe(index));
      result.SetElementUnsafe(index, value);
    }

    return result;
  }

#pragma warning disable CS8500 // This takes the address of, gets the size of, or declares a pointer to a managed type ('T')
  /// <param name="source">The vector that will be stored.</param>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  extension<T>(Vector64<T> source) where T : unmanaged
  {
    /// <summary>Stores a vector at the given destination.</summary>
    /// <param name="destination">The destination at which <paramref name="source" /> will be stored.</param>
    /// <exception cref="NotSupportedException">The type of <paramref name="source" /> (<typeparamref name="T" />) is not supported.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public unsafe void Store(T* destination) => source.StoreUnsafe(ref *destination);

    /// <summary>Stores a vector at the given aligned destination.</summary>
    /// <param name="destination">The aligned destination at which <paramref name="source" /> will be stored.</param>
    /// <exception cref="NotSupportedException">The type of <paramref name="source" /> (<typeparamref name="T" />) is not supported.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public unsafe void StoreAligned(T* destination) {
      Vector64<T>.ThrowIfNotSupported();

      if ((nuint)destination % Alignment != 0)
        throw new AccessViolationException();

      *(Vector64<T>*)destination = source;
    }

    /// <summary>Stores a vector at the given aligned destination.</summary>
    /// <param name="destination">The aligned destination at which <paramref name="source" /> will be stored.</param>
    /// <remarks>This method may bypass the cache on certain platforms.</remarks>
    /// <exception cref="NotSupportedException">The type of <paramref name="source" /> (<typeparamref name="T" />) is not supported.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public unsafe void StoreAlignedNonTemporal(T* destination) => source.StoreAligned(destination);

    /// <summary>Stores a vector at the given destination.</summary>
    /// <param name="destination">The destination at which <paramref name="source" /> will be stored.</param>
    /// <exception cref="NotSupportedException">The type of <paramref name="source" /> (<typeparamref name="T" />) is not supported.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void StoreUnsafe(ref T destination) {
      Vector64<T>.ThrowIfNotSupported();

      ref var address = ref Unsafe.As<T, byte>(ref destination);
      Unsafe.WriteUnaligned(ref address, source);
    }

    /// <summary>Stores a vector at the given destination.</summary>
    /// <param name="destination">The destination to which <paramref name="elementOffset" /> will be added before the vector will be stored.</param>
    /// <param name="elementOffset">The element offset from <paramref name="destination" /> from which the vector will be stored.</param>
    /// <exception cref="NotSupportedException">The type of <paramref name="source" /> (<typeparamref name="T" />) is not supported.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void StoreUnsafe(ref T destination, nuint elementOffset) {
      Vector64<T>.ThrowIfNotSupported();

      destination = ref Unsafe.Add(ref destination, (nint)elementOffset);
      Unsafe.WriteUnaligned(ref Unsafe.As<T, byte>(ref destination), source);
    }
  }

#pragma warning restore CS8500 // This takes the address of, gets the size of, or declares a pointer to a managed type ('T')

  /// <summary>Subtracts two vectors to compute their difference.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="left">The vector from which <paramref name="right" /> will be subtracted.</param>
  /// <param name="right">The vector to subtract from <paramref name="left" />.</param>
  /// <returns>The difference of <paramref name="left" /> and <paramref name="right" />.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="left" /> and <paramref name="right" /> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> Subtract<T>(Vector64<T> left, Vector64<T> right) => left - right;

  /// <summary>Computes the sum of all elements in a vector.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="vector">The vector whose elements will be summed.</param>
  /// <returns>The sum of all elements in <paramref name="vector" />.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="vector" /> (<typeparamref name="T" />) is not supported.</exception>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static T Sum<T>(Vector64<T> vector) {
    T sum = default!;

    for (var index = 0; index < Vector64<T>.Count; ++index)
      sum = Scalar<T>.Add(sum, vector.GetElementUnsafe(index));

    return sum;
  }

  /// <param name="vector">The vector to get the first element from.</param>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  extension<T>(Vector64<T> vector)
  {
    /// <summary>Converts the given vector to a scalar containing the value of the first element.</summary>
    /// <returns>A scalar <typeparamref name="T" /> containing the value of the first element.</returns>
    /// <exception cref="NotSupportedException">The type of <paramref name="vector" /> (<typeparamref name="T" />) is not supported.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T ToScalar() {
      Vector64<T>.ThrowIfNotSupported();

      return vector.GetElementUnsafe(0);
    }
  }

  /// <param name="vector">The vector to extend.</param>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  extension<T>(Vector64<T> vector) where T : struct
  {
    /// <summary>Converts the given vector to a new <see cref="Vector128{T}" /> with the lower 64-bits set to the value of the given vector and the upper 64-bits initialized to zero.</summary>
    /// <returns>A new <see cref="Vector128{T}" /> with the lower 64-bits set to the value of <paramref name="vector" /> and the upper 64-bits initialized to zero.</returns>
    /// <exception cref="NotSupportedException">The type of <paramref name="vector" /> (<typeparamref name="T" />) is not supported.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector128<T> ToVector128() {
      Vector64<T>.ThrowIfNotSupported();
      var result = Vector128<T>.Zero;
      Unsafe.As<Vector128<T>, Vector64<T>>(ref result) = vector;
      return result;
    }

    /// <summary>Converts the given vector to a new <see cref="Vector128{T}" /> with the lower 64-bits set to the value of the given vector and the upper 64-bits left uninitialized.</summary>
    /// <returns>A new <see cref="Vector128{T}" /> with the lower 64-bits set to the value of <paramref name="vector" /> and the upper 64-bits left uninitialized.</returns>
    /// <exception cref="NotSupportedException">The type of <paramref name="vector" /> (<typeparamref name="T" />) is not supported.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector128<T> ToVector128Unsafe() {
      Vector64<T>.ThrowIfNotSupported();

      // This relies on us stripping the "init" flag from the ".locals"
      // declaration to let the upper bits be uninitialized.

      SkipInit(out Vector128<T> result);
      Unsafe.As<Vector128<T>, Vector64<T>>(ref result) = vector;
      return result;
    }
  }

  /// <param name="vector">The vector to copy.</param>
  /// <typeparam name="T">The type of the input vector.</typeparam>
  extension<T>(Vector64<T> vector)
  {
    /// <summary>Tries to copy a <see cref="Vector{T}" /> to a given span.</summary>
    /// <param name="destination">The span to which <paramref name="destination" /> is copied.</param>
    /// <returns><c>true</c> if <paramref name="vector" /> was successfully copied to <paramref name="destination" />; otherwise, <c>false</c> if the length of <paramref name="destination" /> is less than <see cref="Vector64{T}.Count" />.</returns>
    /// <exception cref="NotSupportedException">The type of <paramref name="vector" /> and <paramref name="destination" /> (<typeparamref name="T" />) is not supported.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryCopyTo(Span<T> destination) {
      if (destination.Length < Vector64<T>.Count)
        return false;

      for (var i = 0; i < Vector64<T>.Count; ++i)
        destination[i] = vector[i];

      return true;
    }
  }

  /// <summary>Widens a <see cref="Vector64{Byte}" /> into two <see cref="Vector64{UInt16} " />.</summary>
  /// <param name="source">The vector whose elements are to be widened.</param>
  /// <returns>A pair of vectors that contain the widened lower and upper halves of <paramref name="source" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static (Vector64<ushort> Lower, Vector64<ushort> Upper) Widen(Vector64<byte> source) => (WidenLower(source), WidenUpper(source));

  /// <summary>Widens a <see cref="Vector64{Int16}" /> into two <see cref="Vector64{Int32} " />.</summary>
  /// <param name="source">The vector whose elements are to be widened.</param>
  /// <returns>A pair of vectors that contain the widened lower and upper halves of <paramref name="source" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static (Vector64<int> Lower, Vector64<int> Upper) Widen(Vector64<short> source) => (WidenLower(source), WidenUpper(source));

  /// <summary>Widens a <see cref="Vector64{Int32}" /> into two <see cref="Vector64{Int64} " />.</summary>
  /// <param name="source">The vector whose elements are to be widened.</param>
  /// <returns>A pair of vectors that contain the widened lower and upper halves of <paramref name="source" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static (Vector64<long> Lower, Vector64<long> Upper) Widen(Vector64<int> source) => (WidenLower(source), WidenUpper(source));

  /// <summary>Widens a <see cref="Vector64{SByte}" /> into two <see cref="Vector64{Int16} " />.</summary>
  /// <param name="source">The vector whose elements are to be widened.</param>
  /// <returns>A pair of vectors that contain the widened lower and upper halves of <paramref name="source" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static (Vector64<short> Lower, Vector64<short> Upper) Widen(Vector64<sbyte> source) => (WidenLower(source), WidenUpper(source));

  /// <summary>Widens a <see cref="Vector64{Single}" /> into two <see cref="Vector64{Double} " />.</summary>
  /// <param name="source">The vector whose elements are to be widened.</param>
  /// <returns>A pair of vectors that contain the widened lower and upper halves of <paramref name="source" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static (Vector64<double> Lower, Vector64<double> Upper) Widen(Vector64<float> source) => (WidenLower(source), WidenUpper(source));

  /// <summary>Widens a <see cref="Vector64{UInt16}" /> into two <see cref="Vector64{UInt32} " />.</summary>
  /// <param name="source">The vector whose elements are to be widened.</param>
  /// <returns>A pair of vectors that contain the widened lower and upper halves of <paramref name="source" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static (Vector64<uint> Lower, Vector64<uint> Upper) Widen(Vector64<ushort> source) => (WidenLower(source), WidenUpper(source));

  /// <summary>Widens a <see cref="Vector64{UInt32}" /> into two <see cref="Vector64{UInt64} " />.</summary>
  /// <param name="source">The vector whose elements are to be widened.</param>
  /// <returns>A pair of vectors that contain the widened lower and upper halves of <paramref name="source" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static (Vector64<ulong> Lower, Vector64<ulong> Upper) Widen(Vector64<uint> source) => (WidenLower(source), WidenUpper(source));

  /// <summary>Widens the lower half of a <see cref="Vector64{Byte}" /> into a <see cref="Vector64{UInt16} " />.</summary>
  /// <param name="source">The vector whose elements are to be widened.</param>
  /// <returns>A vector that contain the widened lower half of <paramref name="source" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<ushort> WidenLower(Vector64<byte> source) {
    SkipInit(out Vector64<ushort> lower);

    for (var i = 0; i < Vector64<ushort>.Count; ++i) {
      ushort value = source.GetElementUnsafe(i);
      lower.SetElementUnsafe(i, value);
    }

    return lower;
  }

  /// <summary>Widens the lower half of a <see cref="Vector64{Int16}" /> into a <see cref="Vector64{Int32} " />.</summary>
  /// <param name="source">The vector whose elements are to be widened.</param>
  /// <returns>A vector that contain the widened lower half of <paramref name="source" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<int> WidenLower(Vector64<short> source) {
    SkipInit(out Vector64<int> lower);

    for (var i = 0; i < Vector64<int>.Count; ++i) {
      int value = source.GetElementUnsafe(i);
      lower.SetElementUnsafe(i, value);
    }

    return lower;
  }

  /// <summary>Widens the lower half of a <see cref="Vector64{Int32}" /> into a <see cref="Vector64{Int64} " />.</summary>
  /// <param name="source">The vector whose elements are to be widened.</param>
  /// <returns>A vector that contain the widened lower half of <paramref name="source" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<long> WidenLower(Vector64<int> source) {
    SkipInit(out Vector64<long> lower);

    for (var i = 0; i < Vector64<long>.Count; ++i) {
      long value = source.GetElementUnsafe(i);
      lower.SetElementUnsafe(i, value);
    }

    return lower;
  }

  /// <summary>Widens the lower half of a <see cref="Vector64{SByte}" /> into a <see cref="Vector64{Int16} " />.</summary>
  /// <param name="source">The vector whose elements are to be widened.</param>
  /// <returns>A vector that contain the widened lower half of <paramref name="source" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<short> WidenLower(Vector64<sbyte> source) {
    SkipInit(out Vector64<short> lower);

    for (var i = 0; i < Vector64<short>.Count; ++i) {
      short value = source.GetElementUnsafe(i);
      lower.SetElementUnsafe(i, value);
    }

    return lower;
  }

  /// <summary>Widens the lower half of a <see cref="Vector64{Single}" /> into a <see cref="Vector64{Double} " />.</summary>
  /// <param name="source">The vector whose elements are to be widened.</param>
  /// <returns>A vector that contain the widened lower half of <paramref name="source" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<double> WidenLower(Vector64<float> source) {
    SkipInit(out Vector64<double> lower);

    for (var i = 0; i < Vector64<double>.Count; ++i) {
      double value = source.GetElementUnsafe(i);
      lower.SetElementUnsafe(i, value);
    }

    return lower;
  }

  /// <summary>Widens the lower half of a <see cref="Vector64{UInt16}" /> into a <see cref="Vector64{UInt32} " />.</summary>
  /// <param name="source">The vector whose elements are to be widened.</param>
  /// <returns>A vector that contain the widened lower half of <paramref name="source" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<uint> WidenLower(Vector64<ushort> source) {
    SkipInit(out Vector64<uint> lower);

    for (var i = 0; i < Vector64<uint>.Count; ++i) {
      uint value = source.GetElementUnsafe(i);
      lower.SetElementUnsafe(i, value);
    }

    return lower;
  }

  /// <summary>Widens the lower half of a <see cref="Vector64{UInt32}" /> into a <see cref="Vector64{UInt64} " />.</summary>
  /// <param name="source">The vector whose elements are to be widened.</param>
  /// <returns>A vector that contain the widened lower half of <paramref name="source" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<ulong> WidenLower(Vector64<uint> source) {
    SkipInit(out Vector64<ulong> lower);

    for (var i = 0; i < Vector64<ulong>.Count; ++i) {
      ulong value = source.GetElementUnsafe(i);
      lower.SetElementUnsafe(i, value);
    }

    return lower;
  }

  /// <summary>Widens the upper half of a <see cref="Vector64{Byte}" /> into a <see cref="Vector64{UInt16} " />.</summary>
  /// <param name="source">The vector whose elements are to be widened.</param>
  /// <returns>A vector that contain the widened upper half of <paramref name="source" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<ushort> WidenUpper(Vector64<byte> source) {
    SkipInit(out Vector64<ushort> upper);

    for (var i = Vector64<ushort>.Count; i < Vector64<byte>.Count; ++i) {
      ushort value = source.GetElementUnsafe(i);
      upper.SetElementUnsafe(i - Vector64<ushort>.Count, value);
    }

    return upper;
  }

  /// <summary>Widens the upper half of a <see cref="Vector64{Int16}" /> into a <see cref="Vector64{Int32} " />.</summary>
  /// <param name="source">The vector whose elements are to be widened.</param>
  /// <returns>A vector that contain the widened upper half of <paramref name="source" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<int> WidenUpper(Vector64<short> source) {
    SkipInit(out Vector64<int> upper);

    for (var i = Vector64<int>.Count; i < Vector64<short>.Count; ++i) {
      int value = source.GetElementUnsafe(i);
      upper.SetElementUnsafe(i - Vector64<int>.Count, value);
    }

    return upper;
  }

  /// <summary>Widens the upper half of a <see cref="Vector64{Int32}" /> into a <see cref="Vector64{Int64} " />.</summary>
  /// <param name="source">The vector whose elements are to be widened.</param>
  /// <returns>A vector that contain the widened upper half of <paramref name="source" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<long> WidenUpper(Vector64<int> source) {
    SkipInit(out Vector64<long> upper);

    for (var i = Vector64<long>.Count; i < Vector64<int>.Count; ++i) {
      long value = source.GetElementUnsafe(i);
      upper.SetElementUnsafe(i - Vector64<long>.Count, value);
    }

    return upper;
  }

  /// <summary>Widens the upper half of a <see cref="Vector64{SByte}" /> into a <see cref="Vector64{Int16} " />.</summary>
  /// <param name="source">The vector whose elements are to be widened.</param>
  /// <returns>A vector that contain the widened upper half of <paramref name="source" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<short> WidenUpper(Vector64<sbyte> source) {
    SkipInit(out Vector64<short> upper);

    for (var i = Vector64<short>.Count; i < Vector64<sbyte>.Count; ++i) {
      short value = source.GetElementUnsafe(i);
      upper.SetElementUnsafe(i - Vector64<short>.Count, value);
    }

    return upper;
  }

  /// <summary>Widens the upper half of a <see cref="Vector64{Single}" /> into a <see cref="Vector64{Double} " />.</summary>
  /// <param name="source">The vector whose elements are to be widened.</param>
  /// <returns>A vector that contain the widened upper half of <paramref name="source" />.</returns>

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<double> WidenUpper(Vector64<float> source) {
    SkipInit(out Vector64<double> upper);

    for (var i = Vector64<double>.Count; i < Vector64<float>.Count; ++i) {
      double value = source.GetElementUnsafe(i);
      upper.SetElementUnsafe(i - Vector64<double>.Count, value);
    }

    return upper;
  }

  /// <summary>Widens the upper half of a <see cref="Vector64{UInt16}" /> into a <see cref="Vector64{UInt32} " />.</summary>
  /// <param name="source">The vector whose elements are to be widened.</param>
  /// <returns>A vector that contain the widened upper half of <paramref name="source" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<uint> WidenUpper(Vector64<ushort> source) {
    SkipInit(out Vector64<uint> upper);

    for (var i = Vector64<uint>.Count; i < Vector64<ushort>.Count; ++i) {
      uint value = source.GetElementUnsafe(i);
      upper.SetElementUnsafe(i - Vector64<uint>.Count, value);
    }

    return upper;
  }

  /// <summary>Widens the upper half of a <see cref="Vector64{UInt32}" /> into a <see cref="Vector64{UInt64} " />.</summary>
  /// <param name="source">The vector whose elements are to be widened.</param>
  /// <returns>A vector that contain the widened upper half of <paramref name="source" />.</returns>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<ulong> WidenUpper(Vector64<uint> source) {
    SkipInit(out Vector64<ulong> upper);

    for (var i = Vector64<ulong>.Count; i < Vector64<uint>.Count; ++i) {
      ulong value = source.GetElementUnsafe(i);
      upper.SetElementUnsafe(i - Vector64<ulong>.Count, value);
    }

    return upper;
  }

  /// <param name="vector">The vector to get the remaining elements from.</param>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  extension<T>(Vector64<T> vector)
  {
    /// <summary>Creates a new <see cref="Vector64{T}" /> with the element at the specified index set to the specified value and the remaining elements set to the same value as that in the given vector.</summary>
    /// <param name="index">The index of the element to set.</param>
    /// <param name="value">The value to set the element to.</param>
    /// <returns>A <see cref="Vector64{T}" /> with the value of the element at <paramref name="index" /> set to <paramref name="value" /> and the remaining elements set to the same value as that in <paramref name="vector" />.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index" /> was less than zero or greater than the number of elements.</exception>
    /// <exception cref="NotSupportedException">The type of <paramref name="vector" /> (<typeparamref name="T" />) is not supported.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector64<T> WithElement(int index, T value) {
      if ((uint)index >= (uint)Vector64<T>.Count)
        AlwaysThrow.ArgumentOutOfRangeException(nameof(index));

      var result = vector;
      result.SetElementUnsafe(index, value);
      return result;
    }
  }

  /// <summary>Computes the exclusive-or of two vectors.</summary>
  /// <typeparam name="T">The type of the elements in the vector.</typeparam>
  /// <param name="left">The vector to exclusive-or with <paramref name="right" />.</param>
  /// <param name="right">The vector to exclusive-or with <paramref name="left" />.</param>
  /// <returns>The exclusive-or of <paramref name="left" /> and <paramref name="right" />.</returns>
  /// <exception cref="NotSupportedException">The type of <paramref name="left" /> and <paramref name="right" /> (<typeparamref name="T" />) is not supported.</exception>
  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  public static Vector64<T> Xor<T>(Vector64<T> left, Vector64<T> right) => left ^ right;

  extension<T>(in Vector64<T> vector)
  {
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal T GetElementUnsafe(int index) {
      Debug.Assert(index >= 0 && index < Vector64<T>.Count);
      ref var address = ref Unsafe.As<Vector64<T>, T>(ref Unsafe.AsRef(in vector));
      return Unsafe.Add(ref address, index);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void SetElementUnsafe(int index, T value) {
      Debug.Assert(index >= 0 && index < Vector64<T>.Count);
      ref var address = ref Unsafe.As<Vector64<T>, T>(ref Unsafe.AsRef(in vector));
      Unsafe.Add(ref address, index) = value;
    }
  }
}
}
#endif

#if !SUPPORTS_VECTOR64STATIC_WAVE3

namespace System.Runtime.Intrinsics {

/// <summary>
/// Polyfill for Vector64 full API (operators, advanced methods) added in .NET 7.0.
/// </summary>
#if !SUPPORTS_VECTOR64STATIC_WAVE1
public static partial class Vector64 {
#else
public static partial class Vector64Polyfills {
  extension(Vector64) {
#endif

#if SUPPORTS_VECTOR64STATIC_WAVE1
    // These methods are already in Wave 1 polyfill for !WAVE1 frameworks
    // Only needed as extensions for WAVE1 frameworks

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe Vector64<T> Load<T>(T* source) where T : unmanaged
      => Unsafe.ReadUnaligned<Vector64<T>>(source);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe Vector64<T> LoadUnsafe<T>(ref T source) where T : struct
      => Unsafe.ReadUnaligned<Vector64<T>>(ref Unsafe.As<T, byte>(ref source));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void Store<T>(Vector64<T> source, T* destination) where T : unmanaged
      => Unsafe.WriteUnaligned(destination, source);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void StoreUnsafe<T>(Vector64<T> source, ref T destination) where T : struct
      => Unsafe.WriteUnaligned(ref Unsafe.As<T, byte>(ref destination), source);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void StoreAligned<T>(Vector64<T> source, T* destination) where T : unmanaged
      => Unsafe.WriteUnaligned(destination, source);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe void StoreAlignedNonTemporal<T>(Vector64<T> source, T* destination) where T : unmanaged
      => Unsafe.WriteUnaligned(destination, source);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> Create<T>(T value) where T : struct {
      var count = 8 / Unsafe.SizeOf<T>();
      unsafe {
        var buffer = stackalloc byte[8];
        var ptr = (T*)buffer;
        for (var i = 0; i < count; ++i)
          ptr[i] = value;
        return Unsafe.ReadUnaligned<Vector64<T>>(buffer);
      }
    }
#endif

#if SUPPORTS_VECTOR64STATIC_WAVE1
  }

  // Extension operators for Vector64<T> - only needed on newer frameworks
  // (older frameworks have operators in the struct polyfill)
  extension<T>(Vector64<T>) where T : struct {
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> operator +(Vector64<T> left, Vector64<T> right) => _PerformBinaryOp(left, right, Scalar<T>.Add);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> operator -(Vector64<T> left, Vector64<T> right) => _PerformBinaryOp(left, right, Scalar<T>.Subtract);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> operator *(Vector64<T> left, Vector64<T> right) => _PerformBinaryOp(left, right, Scalar<T>.Multiply);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> operator /(Vector64<T> left, Vector64<T> right) => _PerformBinaryOp(left, right, Scalar<T>.Divide);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> operator -(Vector64<T> vector) => _PerformUnaryOp(vector, Scalar<T>.Negate);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> operator &(Vector64<T> left, Vector64<T> right) {
      var l = Unsafe.As<Vector64<T>, ulong>(ref left);
      var r = Unsafe.As<Vector64<T>, ulong>(ref right);
      var result = l & r;
      return Unsafe.As<ulong, Vector64<T>>(ref result);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> operator |(Vector64<T> left, Vector64<T> right) {
      var l = Unsafe.As<Vector64<T>, ulong>(ref left);
      var r = Unsafe.As<Vector64<T>, ulong>(ref right);
      var result = l | r;
      return Unsafe.As<ulong, Vector64<T>>(ref result);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> operator ^(Vector64<T> left, Vector64<T> right) {
      var l = Unsafe.As<Vector64<T>, ulong>(ref left);
      var r = Unsafe.As<Vector64<T>, ulong>(ref right);
      var result = l ^ r;
      return Unsafe.As<ulong, Vector64<T>>(ref result);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> operator ~(Vector64<T> vector) {
      var v = Unsafe.As<Vector64<T>, ulong>(ref vector);
      var result = ~v;
      return Unsafe.As<ulong, Vector64<T>>(ref result);
    }

    private static Vector64<T> _PerformBinaryOp(Vector64<T> left, Vector64<T> right, Func<T, T, T> op) {
      var count = 8 / Unsafe.SizeOf<T>();
      var result = default(Vector64<T>);
      ref var rLeft = ref Unsafe.As<Vector64<T>, T>(ref Unsafe.AsRef(in left));
      ref var rRight = ref Unsafe.As<Vector64<T>, T>(ref Unsafe.AsRef(in right));
      ref var rRes = ref Unsafe.As<Vector64<T>, T>(ref result);
      for (var i = 0; i < count; ++i)
        Unsafe.Add(ref rRes, i) = op(Unsafe.Add(ref rLeft, i), Unsafe.Add(ref rRight, i));
      return result;
    }

    private static Vector64<T> _PerformUnaryOp(Vector64<T> vector, Func<T, T> op) {
      var count = 8 / Unsafe.SizeOf<T>();
      var result = default(Vector64<T>);
      ref var rVec = ref Unsafe.As<Vector64<T>, T>(ref Unsafe.AsRef(in vector));
      ref var rRes = ref Unsafe.As<Vector64<T>, T>(ref result);
      for (var i = 0; i < count; ++i)
        Unsafe.Add(ref rRes, i) = op(Unsafe.Add(ref rVec, i));
      return result;
    }
  }

  // Wave 3 extension methods: Shuffle, ExtractMostSignificantBits
  extension(Vector64) {
#endif

#if SUPPORTS_VECTOR64STATIC_WAVE1
    // These methods are already in Wave 1 polyfill for !WAVE1 frameworks
    // Only needed as extensions for WAVE1 frameworks

    private static void _SkipInit<T>(out T result) => result = default!;

    /// <summary>Computes the absolute value of each element in a vector.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> Abs<T>(Vector64<T> vector) where T : struct {
      if (Scalar<T>.IsUnsigned)
        return vector;
      _SkipInit(out Vector64<T> result);
      ref var rVec = ref Unsafe.As<Vector64<T>, T>(ref Unsafe.AsRef(in vector));
      ref var rRes = ref Unsafe.As<Vector64<T>, T>(ref result);
      var count = 8 / Unsafe.SizeOf<T>();
      for (var i = 0; i < count; ++i)
        Unsafe.Add(ref rRes, i) = Scalar<T>.Abs(Unsafe.Add(ref rVec, i));
      return result;
    }

    /// <summary>Computes the square root of each element in a vector.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> Sqrt<T>(Vector64<T> vector) where T : struct {
      _SkipInit(out Vector64<T> result);
      ref var rVec = ref Unsafe.As<Vector64<T>, T>(ref Unsafe.AsRef(in vector));
      ref var rRes = ref Unsafe.As<Vector64<T>, T>(ref result);
      var count = 8 / Unsafe.SizeOf<T>();
      for (var i = 0; i < count; ++i)
        Unsafe.Add(ref rRes, i) = Scalar<T>.Sqrt(Unsafe.Add(ref rVec, i));
      return result;
    }

    /// <summary>Computes the sum of all elements in a vector.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T Sum<T>(Vector64<T> vector) where T : struct {
      var result = default(T)!;
      ref var rVec = ref Unsafe.As<Vector64<T>, T>(ref Unsafe.AsRef(in vector));
      var count = 8 / Unsafe.SizeOf<T>();
      for (var i = 0; i < count; ++i)
        result = Scalar<T>.Add(result, Unsafe.Add(ref rVec, i));
      return result;
    }

    /// <summary>Computes the dot product of two vectors.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T Dot<T>(Vector64<T> left, Vector64<T> right) where T : struct {
      var result = default(T)!;
      ref var rLeft = ref Unsafe.As<Vector64<T>, T>(ref Unsafe.AsRef(in left));
      ref var rRight = ref Unsafe.As<Vector64<T>, T>(ref Unsafe.AsRef(in right));
      var count = 8 / Unsafe.SizeOf<T>();
      for (var i = 0; i < count; ++i)
        result = Scalar<T>.Add(result, Scalar<T>.Multiply(Unsafe.Add(ref rLeft, i), Unsafe.Add(ref rRight, i)));
      return result;
    }

    /// <summary>Computes the bitwise-and of a given vector and the ones complement of another vector.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> AndNot<T>(Vector64<T> left, Vector64<T> right) where T : struct {
      var l = Unsafe.As<Vector64<T>, ulong>(ref left);
      var r = Unsafe.As<Vector64<T>, ulong>(ref right);
      var result = l & ~r;
      return Unsafe.As<ulong, Vector64<T>>(ref result);
    }

    /// <summary>Compares two vectors to determine which is greater on a per-element basis.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> GreaterThan<T>(Vector64<T> left, Vector64<T> right) where T : struct {
      _SkipInit(out Vector64<T> result);
      ref var rLeft = ref Unsafe.As<Vector64<T>, T>(ref Unsafe.AsRef(in left));
      ref var rRight = ref Unsafe.As<Vector64<T>, T>(ref Unsafe.AsRef(in right));
      ref var rRes = ref Unsafe.As<Vector64<T>, T>(ref result);
      var count = 8 / Unsafe.SizeOf<T>();
      for (var i = 0; i < count; ++i) {
        var l = Unsafe.Add(ref rLeft, i);
        var r = Unsafe.Add(ref rRight, i);
        Unsafe.Add(ref rRes, i) = Scalar<T>.GreaterThan(l, r) ? Scalar<T>.AllBitsSet : default!;
      }
      return result;
    }

    /// <summary>Compares two vectors to determine which is less on a per-element basis.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> LessThan<T>(Vector64<T> left, Vector64<T> right) where T : struct {
      _SkipInit(out Vector64<T> result);
      ref var rLeft = ref Unsafe.As<Vector64<T>, T>(ref Unsafe.AsRef(in left));
      ref var rRight = ref Unsafe.As<Vector64<T>, T>(ref Unsafe.AsRef(in right));
      ref var rRes = ref Unsafe.As<Vector64<T>, T>(ref result);
      var count = 8 / Unsafe.SizeOf<T>();
      for (var i = 0; i < count; ++i) {
        var l = Unsafe.Add(ref rLeft, i);
        var r = Unsafe.Add(ref rRight, i);
        Unsafe.Add(ref rRes, i) = Scalar<T>.LessThan(l, r) ? Scalar<T>.AllBitsSet : default!;
      }
      return result;
    }

    /// <summary>Compares two vectors to determine if they are equal on a per-element basis.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> Equals<T>(Vector64<T> left, Vector64<T> right) where T : struct {
      _SkipInit(out Vector64<T> result);
      ref var rLeft = ref Unsafe.As<Vector64<T>, T>(ref Unsafe.AsRef(in left));
      ref var rRight = ref Unsafe.As<Vector64<T>, T>(ref Unsafe.AsRef(in right));
      ref var rRes = ref Unsafe.As<Vector64<T>, T>(ref result);
      var count = 8 / Unsafe.SizeOf<T>();
      for (var i = 0; i < count; ++i) {
        var l = Unsafe.Add(ref rLeft, i);
        var r = Unsafe.Add(ref rRight, i);
        Unsafe.Add(ref rRes, i) = Scalar<T>.Equals(l, r) ? Scalar<T>.AllBitsSet : default!;
      }
      return result;
    }
#endif

#if SUPPORTS_VECTOR64STATIC_WAVE1
    // These methods are already in Wave 1 polyfill for !WAVE1 frameworks
    // Only needed as extensions for WAVE1 frameworks

    private static void _SkipInit3<T>(out T result) => result = default!;

    /// <summary>Extracts the most significant bit from each element in a vector.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static uint ExtractMostSignificantBits<T>(Vector64<T> vector) where T : struct {
      uint result = 0;
      ref var rVec = ref Unsafe.As<Vector64<T>, T>(ref Unsafe.AsRef(in vector));
      var count = 8 / Unsafe.SizeOf<T>();
      for (var i = 0; i < count; ++i)
        if (Scalar<T>.ExtractMostSignificantBit(Unsafe.Add(ref rVec, i)))
          result |= 1u << i;
      return result;
    }

    /// <summary>Creates a new vector by selecting values from an input vector using a set of indices.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<byte> Shuffle(Vector64<byte> vector, Vector64<byte> indices) {
      _SkipInit3(out Vector64<byte> result);
      for (var i = 0; i < Vector64<byte>.Count; ++i) {
        var idx = Vector64.GetElement(indices, i);
        var val = idx < Vector64<byte>.Count ? Vector64.GetElement(vector, idx) : (byte)0;
        result = Vector64.WithElement(result, i, val);
      }
      return result;
    }

    /// <summary>Creates a new vector by selecting values from an input vector using a set of indices.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<sbyte> Shuffle(Vector64<sbyte> vector, Vector64<sbyte> indices) {
      _SkipInit3(out Vector64<sbyte> result);
      for (var i = 0; i < Vector64<sbyte>.Count; ++i) {
        var idx = (byte)Vector64.GetElement(indices, i);
        var val = idx < Vector64<sbyte>.Count ? Vector64.GetElement(vector, idx) : (sbyte)0;
        result = Vector64.WithElement(result, i, val);
      }
      return result;
    }

    /// <summary>Creates a new vector by selecting values from an input vector using a set of indices.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<short> Shuffle(Vector64<short> vector, Vector64<short> indices) {
      _SkipInit3(out Vector64<short> result);
      for (var i = 0; i < Vector64<short>.Count; ++i) {
        var idx = Vector64.GetElement(indices, i);
        var val = idx >= 0 && idx < Vector64<short>.Count ? Vector64.GetElement(vector, idx) : (short)0;
        result = Vector64.WithElement(result, i, val);
      }
      return result;
    }

    /// <summary>Creates a new vector by selecting values from an input vector using a set of indices.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<ushort> Shuffle(Vector64<ushort> vector, Vector64<ushort> indices) {
      _SkipInit3(out Vector64<ushort> result);
      for (var i = 0; i < Vector64<ushort>.Count; ++i) {
        var idx = Vector64.GetElement(indices, i);
        var val = idx < Vector64<ushort>.Count ? Vector64.GetElement(vector, idx) : (ushort)0;
        result = Vector64.WithElement(result, i, val);
      }
      return result;
    }

    /// <summary>Creates a new vector by selecting values from an input vector using a set of indices.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<int> Shuffle(Vector64<int> vector, Vector64<int> indices) {
      _SkipInit3(out Vector64<int> result);
      for (var i = 0; i < Vector64<int>.Count; ++i) {
        var idx = Vector64.GetElement(indices, i);
        var val = idx >= 0 && idx < Vector64<int>.Count ? Vector64.GetElement(vector, idx) : 0;
        result = Vector64.WithElement(result, i, val);
      }
      return result;
    }

    /// <summary>Creates a new vector by selecting values from an input vector using a set of indices.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<uint> Shuffle(Vector64<uint> vector, Vector64<uint> indices) {
      _SkipInit3(out Vector64<uint> result);
      for (var i = 0; i < Vector64<uint>.Count; ++i) {
        var idx = Vector64.GetElement(indices, i);
        var val = idx < Vector64<uint>.Count ? Vector64.GetElement(vector, (int)idx) : 0u;
        result = Vector64.WithElement(result, i, val);
      }
      return result;
    }

    /// <summary>Creates a new vector by selecting values from an input vector using a set of indices.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<float> Shuffle(Vector64<float> vector, Vector64<int> indices) {
      _SkipInit3(out Vector64<float> result);
      for (var i = 0; i < Vector64<float>.Count; ++i) {
        var idx = Vector64.GetElement(indices, i);
        var val = idx >= 0 && idx < Vector64<float>.Count ? Vector64.GetElement(vector, idx) : 0f;
        result = Vector64.WithElement(result, i, val);
      }
      return result;
    }
#endif

#if SUPPORTS_VECTOR64STATIC_WAVE1
    // These methods are already in Wave 1 polyfill for !WAVE1 frameworks
    // Only needed as extensions for WAVE1 frameworks

    /// <summary>Adds two vectors to compute their sum.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> Add<T>(Vector64<T> left, Vector64<T> right) where T : struct => left + right;

    /// <summary>Subtracts two vectors to compute their difference.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> Subtract<T>(Vector64<T> left, Vector64<T> right) where T : struct => left - right;

    /// <summary>Multiplies two vectors to compute their element-wise product.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> Multiply<T>(Vector64<T> left, Vector64<T> right) where T : struct => left * right;

    /// <summary>Divides two vectors to compute their quotient.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> Divide<T>(Vector64<T> left, Vector64<T> right) where T : struct => left / right;

    /// <summary>Computes the bitwise-and of two vectors.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> BitwiseAnd<T>(Vector64<T> left, Vector64<T> right) where T : struct => left & right;

    /// <summary>Computes the bitwise-or of two vectors.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> BitwiseOr<T>(Vector64<T> left, Vector64<T> right) where T : struct => left | right;

    /// <summary>Computes the exclusive-or of two vectors.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> Xor<T>(Vector64<T> left, Vector64<T> right) where T : struct => left ^ right;

    /// <summary>Computes the ones-complement of a vector.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> OnesComplement<T>(Vector64<T> vector) where T : struct => ~vector;

    /// <summary>Computes the unary negation of a vector.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> Negate<T>(Vector64<T> vector) where T : struct => -vector;

    /// <summary>Computes the minimum of two vectors on a per-element basis.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> Min<T>(Vector64<T> left, Vector64<T> right) where T : struct {
      var count = 8 / Unsafe.SizeOf<T>();
      var result = default(Vector64<T>);
      ref var rLeft = ref Unsafe.As<Vector64<T>, T>(ref Unsafe.AsRef(in left));
      ref var rRight = ref Unsafe.As<Vector64<T>, T>(ref Unsafe.AsRef(in right));
      ref var rRes = ref Unsafe.As<Vector64<T>, T>(ref result);
      for (var i = 0; i < count; ++i)
        Unsafe.Add(ref rRes, i) = Scalar<T>.Min(Unsafe.Add(ref rLeft, i), Unsafe.Add(ref rRight, i));
      return result;
    }

    /// <summary>Computes the maximum of two vectors on a per-element basis.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> Max<T>(Vector64<T> left, Vector64<T> right) where T : struct {
      var count = 8 / Unsafe.SizeOf<T>();
      var result = default(Vector64<T>);
      ref var rLeft = ref Unsafe.As<Vector64<T>, T>(ref Unsafe.AsRef(in left));
      ref var rRight = ref Unsafe.As<Vector64<T>, T>(ref Unsafe.AsRef(in right));
      ref var rRes = ref Unsafe.As<Vector64<T>, T>(ref result);
      for (var i = 0; i < count; ++i)
        Unsafe.Add(ref rRes, i) = Scalar<T>.Max(Unsafe.Add(ref rLeft, i), Unsafe.Add(ref rRight, i));
      return result;
    }
#endif

#if SUPPORTS_VECTOR64STATIC_WAVE1
  }
}
#else
}
#endif

}
#endif

#if !SUPPORTS_VECTOR64STATIC_WAVE5

namespace System.Runtime.Intrinsics {

#if !SUPPORTS_VECTOR64STATIC_WAVE1
public static partial class Vector64 {
#else
public static partial class Vector64Polyfills {
  extension(Vector64) {
#endif

    /// <summary>
    /// Restricts a vector between a minimum and a maximum value.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> Clamp<T>(Vector64<T> value, Vector64<T> min, Vector64<T> max) where T : struct {
      var count = 8 / Unsafe.SizeOf<T>();
      var result = default(Vector64<T>);
      ref var rVal = ref Unsafe.As<Vector64<T>, T>(ref Unsafe.AsRef(in value));
      ref var rMin = ref Unsafe.As<Vector64<T>, T>(ref Unsafe.AsRef(in min));
      ref var rMax = ref Unsafe.As<Vector64<T>, T>(ref Unsafe.AsRef(in max));
      ref var rRes = ref Unsafe.As<Vector64<T>, T>(ref result);
      for (var i = 0; i < count; ++i) {
        var v = Unsafe.Add(ref rVal, i);
        var lo = Unsafe.Add(ref rMin, i);
        var hi = Unsafe.Add(ref rMax, i);
        Unsafe.Add(ref rRes, i) = Scalar<T>.Max(Scalar<T>.Min(v, hi), lo);
      }
      return result;
    }

    /// <summary>
    /// Rounds each element of a vector to the nearest integral value.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe Vector64<float> Round(Vector64<float> vector) {
      const int count = 8 / sizeof(float); // 2 floats in 8 bytes
      Span<float> buffer = stackalloc float[count];
      Unsafe.WriteUnaligned(ref Unsafe.As<float, byte>(ref buffer[0]), vector);

      for (var i = 0; i < count; ++i)
        buffer[i] = MathF.Round(buffer[i]);

      return Unsafe.ReadUnaligned<Vector64<float>>(ref Unsafe.As<float, byte>(ref buffer[0]));
    }

    /// <summary>
    /// Truncates each element of a vector to the integral part.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe Vector64<float> Truncate(Vector64<float> vector) {
      const int count = 8 / sizeof(float); // 2 floats in 8 bytes
      Span<float> buffer = stackalloc float[count];
      Unsafe.WriteUnaligned(ref Unsafe.As<float, byte>(ref buffer[0]), vector);

      for (var i = 0; i < count; ++i)
        buffer[i] = MathF.Truncate(buffer[i]);

      return Unsafe.ReadUnaligned<Vector64<float>>(ref Unsafe.As<float, byte>(ref buffer[0]));
    }

    /// <summary>
    /// Computes (a * b) + c using fused multiply-add for each element.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe Vector64<float> FusedMultiplyAdd(Vector64<float> a, Vector64<float> b, Vector64<float> c) {
      const int count = 8 / sizeof(float); // 2 floats in 8 bytes
      Span<float> bufferA = stackalloc float[count];
      Span<float> bufferB = stackalloc float[count];
      Span<float> bufferC = stackalloc float[count];
      Span<float> result = stackalloc float[count];

      Unsafe.WriteUnaligned(ref Unsafe.As<float, byte>(ref bufferA[0]), a);
      Unsafe.WriteUnaligned(ref Unsafe.As<float, byte>(ref bufferB[0]), b);
      Unsafe.WriteUnaligned(ref Unsafe.As<float, byte>(ref bufferC[0]), c);

      for (var i = 0; i < count; ++i)
        result[i] = MathF.FusedMultiplyAdd(bufferA[i], bufferB[i], bufferC[i]);

      return Unsafe.ReadUnaligned<Vector64<float>>(ref Unsafe.As<float, byte>(ref result[0]));
    }

    // ===== MIN/MAX MAGNITUDE =====

    /// <summary>
    /// Returns the element-wise minimum magnitude.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<float> MinMagnitude(Vector64<float> x, Vector64<float> y) {
      var result = Vector64<float>.Zero;
      for (var i = 0; i < Vector64<float>.Count; ++i) {
        var xv = Vector64.GetElement(x, i);
        var yv = Vector64.GetElement(y, i);
        result = Vector64.WithElement(result, i, MathF.Abs(xv) < MathF.Abs(yv) ? xv : yv);
      }
      return result;
    }

    /// <summary>
    /// Returns the element-wise minimum magnitude for double.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<double> MinMagnitude(Vector64<double> x, Vector64<double> y) {
      var result = Vector64<double>.Zero;
      for (var i = 0; i < Vector64<double>.Count; ++i) {
        var xv = Vector64.GetElement(x, i);
        var yv = Vector64.GetElement(y, i);
        result = Vector64.WithElement(result, i, Math.Abs(xv) < Math.Abs(yv) ? xv : yv);
      }
      return result;
    }

    /// <summary>
    /// Returns the element-wise maximum magnitude.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<float> MaxMagnitude(Vector64<float> x, Vector64<float> y) {
      var result = Vector64<float>.Zero;
      for (var i = 0; i < Vector64<float>.Count; ++i) {
        var xv = Vector64.GetElement(x, i);
        var yv = Vector64.GetElement(y, i);
        result = Vector64.WithElement(result, i, MathF.Abs(xv) > MathF.Abs(yv) ? xv : yv);
      }
      return result;
    }

    /// <summary>
    /// Returns the element-wise maximum magnitude for double.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<double> MaxMagnitude(Vector64<double> x, Vector64<double> y) {
      var result = Vector64<double>.Zero;
      for (var i = 0; i < Vector64<double>.Count; ++i) {
        var xv = Vector64.GetElement(x, i);
        var yv = Vector64.GetElement(y, i);
        result = Vector64.WithElement(result, i, Math.Abs(xv) > Math.Abs(yv) ? xv : yv);
      }
      return result;
    }

    /// <summary>
    /// Returns the element-wise minimum magnitude number (NaN-propagating).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<float> MinMagnitudeNumber(Vector64<float> x, Vector64<float> y) {
      var result = Vector64<float>.Zero;
      for (var i = 0; i < Vector64<float>.Count; ++i) {
        var xv = Vector64.GetElement(x, i);
        var yv = Vector64.GetElement(y, i);
        if (float.IsNaN(xv) || float.IsNaN(yv))
          result = Vector64.WithElement(result, i, float.NaN);
        else
          result = Vector64.WithElement(result, i, MathF.Abs(xv) < MathF.Abs(yv) ? xv : yv);
      }
      return result;
    }

    /// <summary>
    /// Returns the element-wise minimum magnitude number for double (NaN-propagating).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<double> MinMagnitudeNumber(Vector64<double> x, Vector64<double> y) {
      var result = Vector64<double>.Zero;
      for (var i = 0; i < Vector64<double>.Count; ++i) {
        var xv = Vector64.GetElement(x, i);
        var yv = Vector64.GetElement(y, i);
        if (double.IsNaN(xv) || double.IsNaN(yv))
          result = Vector64.WithElement(result, i, double.NaN);
        else
          result = Vector64.WithElement(result, i, Math.Abs(xv) < Math.Abs(yv) ? xv : yv);
      }
      return result;
    }

    /// <summary>
    /// Returns the element-wise maximum magnitude number (NaN-propagating).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<float> MaxMagnitudeNumber(Vector64<float> x, Vector64<float> y) {
      var result = Vector64<float>.Zero;
      for (var i = 0; i < Vector64<float>.Count; ++i) {
        var xv = Vector64.GetElement(x, i);
        var yv = Vector64.GetElement(y, i);
        if (float.IsNaN(xv) || float.IsNaN(yv))
          result = Vector64.WithElement(result, i, float.NaN);
        else
          result = Vector64.WithElement(result, i, MathF.Abs(xv) > MathF.Abs(yv) ? xv : yv);
      }
      return result;
    }

    /// <summary>
    /// Returns the element-wise maximum magnitude number for double (NaN-propagating).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<double> MaxMagnitudeNumber(Vector64<double> x, Vector64<double> y) {
      var result = Vector64<double>.Zero;
      for (var i = 0; i < Vector64<double>.Count; ++i) {
        var xv = Vector64.GetElement(x, i);
        var yv = Vector64.GetElement(y, i);
        if (double.IsNaN(xv) || double.IsNaN(yv))
          result = Vector64.WithElement(result, i, double.NaN);
        else
          result = Vector64.WithElement(result, i, Math.Abs(xv) > Math.Abs(yv) ? xv : yv);
      }
      return result;
    }

    /// <summary>
    /// Returns the element-wise minimum number (returns the number when one is NaN).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<float> MinNumber(Vector64<float> x, Vector64<float> y) {
      var result = Vector64<float>.Zero;
      for (var i = 0; i < Vector64<float>.Count; ++i) {
        var xv = Vector64.GetElement(x, i);
        var yv = Vector64.GetElement(y, i);
        result = Vector64.WithElement(result, i, float.IsNaN(xv) ? yv : (float.IsNaN(yv) ? xv : MathF.Min(xv, yv)));
      }
      return result;
    }

    /// <summary>
    /// Returns the element-wise minimum number for double (returns the number when one is NaN).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<double> MinNumber(Vector64<double> x, Vector64<double> y) {
      var result = Vector64<double>.Zero;
      for (var i = 0; i < Vector64<double>.Count; ++i) {
        var xv = Vector64.GetElement(x, i);
        var yv = Vector64.GetElement(y, i);
        result = Vector64.WithElement(result, i, double.IsNaN(xv) ? yv : (double.IsNaN(yv) ? xv : Math.Min(xv, yv)));
      }
      return result;
    }

    /// <summary>
    /// Returns the element-wise maximum number (returns the number when one is NaN).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<float> MaxNumber(Vector64<float> x, Vector64<float> y) {
      var result = Vector64<float>.Zero;
      for (var i = 0; i < Vector64<float>.Count; ++i) {
        var xv = Vector64.GetElement(x, i);
        var yv = Vector64.GetElement(y, i);
        result = Vector64.WithElement(result, i, float.IsNaN(xv) ? yv : (float.IsNaN(yv) ? xv : MathF.Max(xv, yv)));
      }
      return result;
    }

    /// <summary>
    /// Returns the element-wise maximum number for double (returns the number when one is NaN).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<double> MaxNumber(Vector64<double> x, Vector64<double> y) {
      var result = Vector64<double>.Zero;
      for (var i = 0; i < Vector64<double>.Count; ++i) {
        var xv = Vector64.GetElement(x, i);
        var yv = Vector64.GetElement(y, i);
        result = Vector64.WithElement(result, i, double.IsNaN(xv) ? yv : (double.IsNaN(yv) ? xv : Math.Max(xv, yv)));
      }
      return result;
    }

    // ===== NATIVE CLAMP/MIN/MAX =====

    /// <summary>
    /// Clamps each element using native Min/Max operations.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> ClampNative<T>(Vector64<T> value, Vector64<T> min, Vector64<T> max) where T : struct
      => Vector64.Min(Vector64.Max(value, min), max);

    /// <summary>
    /// Returns element-wise minimum using native operations.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> MinNative<T>(Vector64<T> x, Vector64<T> y) where T : struct => Vector64.Min(x, y);

    /// <summary>
    /// Returns element-wise maximum using native operations.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> MaxNative<T>(Vector64<T> x, Vector64<T> y) where T : struct => Vector64.Max(x, y);

    // ===== FLOAT PREDICATES =====

    // The signatures of earlier releases; .NET 10 has one generic method for each.

    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<float> IsFinite(Vector64<float> vector) => Vector64.IsFinite<float>(vector);

    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<double> IsFinite(Vector64<double> vector) => Vector64.IsFinite<double>(vector);

    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<float> IsInfinity(Vector64<float> vector) => Vector64.IsInfinity<float>(vector);

    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<double> IsInfinity(Vector64<double> vector) => Vector64.IsInfinity<double>(vector);

    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<float> IsNegativeInfinity(Vector64<float> vector) => Vector64.IsNegativeInfinity<float>(vector);

    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<double> IsNegativeInfinity(Vector64<double> vector) => Vector64.IsNegativeInfinity<double>(vector);

    /// <summary>
    /// Returns a mask indicating which elements are positive infinity.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<float> IsPositiveInfinity(Vector64<float> vector) {
      var result = Vector64<float>.Zero;
      var allBitsSet = BitConverter.Int32BitsToSingle(-1);
      for (var i = 0; i < Vector64<float>.Count; ++i) {
        var v = Vector64.GetElement(vector, i);
        result = Vector64.WithElement(result, i, float.IsPositiveInfinity(v) ? allBitsSet : 0f);
      }
      return result;
    }

    /// <summary>
    /// Returns a mask indicating which elements are positive infinity (double).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<double> IsPositiveInfinity(Vector64<double> vector) {
      var result = Vector64<double>.Zero;
      var allBitsSet = BitConverter.Int64BitsToDouble(-1L);
      for (var i = 0; i < Vector64<double>.Count; ++i) {
        var v = Vector64.GetElement(vector, i);
        result = Vector64.WithElement(result, i, double.IsPositiveInfinity(v) ? allBitsSet : 0d);
      }
      return result;
    }

    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<float> IsNormal(Vector64<float> vector) => Vector64.IsNormal<float>(vector);

    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<double> IsNormal(Vector64<double> vector) => Vector64.IsNormal<double>(vector);

    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<float> IsSubnormal(Vector64<float> vector) => Vector64.IsSubnormal<float>(vector);

    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<double> IsSubnormal(Vector64<double> vector) => Vector64.IsSubnormal<double>(vector);

    // ===== TRANSCENDENTAL FUNCTIONS =====

    /// <summary>
    /// Computes the sine of each element.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<float> Sin(Vector64<float> vector) {
      var result = Vector64<float>.Zero;
      for (var i = 0; i < Vector64<float>.Count; ++i)
        result = Vector64.WithElement(result, i, MathF.Sin(Vector64.GetElement(vector, i)));
      return result;
    }

    /// <summary>
    /// Computes the sine of each element (double).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<double> Sin(Vector64<double> vector) {
      var result = Vector64<double>.Zero;
      for (var i = 0; i < Vector64<double>.Count; ++i)
        result = Vector64.WithElement(result, i, Math.Sin(Vector64.GetElement(vector, i)));
      return result;
    }

    /// <summary>
    /// Computes the cosine of each element.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<float> Cos(Vector64<float> vector) {
      var result = Vector64<float>.Zero;
      for (var i = 0; i < Vector64<float>.Count; ++i)
        result = Vector64.WithElement(result, i, MathF.Cos(Vector64.GetElement(vector, i)));
      return result;
    }

    /// <summary>
    /// Computes the cosine of each element (double).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<double> Cos(Vector64<double> vector) {
      var result = Vector64<double>.Zero;
      for (var i = 0; i < Vector64<double>.Count; ++i)
        result = Vector64.WithElement(result, i, Math.Cos(Vector64.GetElement(vector, i)));
      return result;
    }

    /// <summary>
    /// Computes the sine and cosine of each element.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static (Vector64<float> Sin, Vector64<float> Cos) SinCos(Vector64<float> vector) {
      var sin = Vector64<float>.Zero;
      var cos = Vector64<float>.Zero;
      for (var i = 0; i < Vector64<float>.Count; ++i) {
        var v = Vector64.GetElement(vector, i);
        sin = Vector64.WithElement(sin, i, MathF.Sin(v));
        cos = Vector64.WithElement(cos, i, MathF.Cos(v));
      }
      return (sin, cos);
    }

    /// <summary>
    /// Computes the sine and cosine of each element (double).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static (Vector64<double> Sin, Vector64<double> Cos) SinCos(Vector64<double> vector) {
      var sin = Vector64<double>.Zero;
      var cos = Vector64<double>.Zero;
      for (var i = 0; i < Vector64<double>.Count; ++i) {
        var v = Vector64.GetElement(vector, i);
        sin = Vector64.WithElement(sin, i, Math.Sin(v));
        cos = Vector64.WithElement(cos, i, Math.Cos(v));
      }
      return (sin, cos);
    }

#if SUPPORTS_VECTOR64STATIC_WAVE1
  }
}
#else
}
#endif

// The polyfilled class had no such member from the start; there it would be lost where the framework has the class.
public static partial class Vector64Polyfills {
  extension(Vector64) {

    /// <summary>
    /// Computes (a * b) + c using fused multiply-add for each element.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<double> FusedMultiplyAdd(Vector64<double> a, Vector64<double> b, Vector64<double> c)
      => Vector64.CreateScalar(Math.FusedMultiplyAdd(Vector64.ToScalar(a), Vector64.ToScalar(b), Vector64.ToScalar(c)));

  }
}

}
#endif

// ========== WAVE 6 (.NET 10) ==========

#if !SUPPORTS_VECTOR64STATIC_WAVE6

namespace System.Runtime.Intrinsics {

// These four were part of the polyfilled class already; a new member there would be lost where the framework has the class.
#if !SUPPORTS_VECTOR64STATIC_WAVE1
public static partial class Vector64 {
#else
public static partial class Vector64Polyfills {
  extension(Vector64) {
#endif

    /// <summary>Adds two vectors element by element; a whole number that leaves the range of its type becomes the smallest or largest one.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> AddSaturate<T>(Vector64<T> left, Vector64<T> right) where T : struct
      => VectorElements.AddSaturate(left, right);

    /// <summary>Subtracts two vectors element by element; a whole number that leaves the range of its type becomes the smallest or largest one.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> SubtractSaturate<T>(Vector64<T> left, Vector64<T> right) where T : struct
      => VectorElements.SubtractSaturate(left, right);

    /// <summary>Sets all bits of each element that is an even whole number and clears those of the others.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> IsEvenInteger<T>(Vector64<T> vector) where T : struct
      => VectorElements.Classify<Vector64<T>, T, VectorElements.IsEvenInteger>(vector, Vector64<T>.Count);

    /// <summary>Sets all bits of each element that is an odd whole number and clears those of the others.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> IsOddInteger<T>(Vector64<T> vector) where T : struct
      => VectorElements.Classify<Vector64<T>, T, VectorElements.IsOddInteger>(vector, Vector64<T>.Count);

#if SUPPORTS_VECTOR64STATIC_WAVE1
  }
#endif
}

public static partial class Vector64Polyfills {
  extension(Vector64) {

    // ===== SATURATION ARITHMETIC =====

    /// <summary>Narrows two vectors of <see cref="short"/> to one of <see cref="sbyte"/>; a value that does not fit becomes the smallest or largest one.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<sbyte> NarrowWithSaturation(Vector64<short> lower, Vector64<short> upper)
      => VectorElements.NarrowWithSaturation<Vector64<short>, short, Vector64<sbyte>, sbyte>(lower, upper);

    /// <summary>Narrows two vectors of <see cref="ushort"/> to one of <see cref="byte"/>; a value that does not fit becomes the smallest or largest one.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<byte> NarrowWithSaturation(Vector64<ushort> lower, Vector64<ushort> upper)
      => VectorElements.NarrowWithSaturation<Vector64<ushort>, ushort, Vector64<byte>, byte>(lower, upper);

    /// <summary>Narrows two vectors of <see cref="int"/> to one of <see cref="short"/>; a value that does not fit becomes the smallest or largest one.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<short> NarrowWithSaturation(Vector64<int> lower, Vector64<int> upper)
      => VectorElements.NarrowWithSaturation<Vector64<int>, int, Vector64<short>, short>(lower, upper);

    /// <summary>Narrows two vectors of <see cref="uint"/> to one of <see cref="ushort"/>; a value that does not fit becomes the smallest or largest one.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<ushort> NarrowWithSaturation(Vector64<uint> lower, Vector64<uint> upper)
      => VectorElements.NarrowWithSaturation<Vector64<uint>, uint, Vector64<ushort>, ushort>(lower, upper);

    /// <summary>Narrows two vectors of <see cref="long"/> to one of <see cref="int"/>; a value that does not fit becomes the smallest or largest one.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<int> NarrowWithSaturation(Vector64<long> lower, Vector64<long> upper)
      => VectorElements.NarrowWithSaturation<Vector64<long>, long, Vector64<int>, int>(lower, upper);

    /// <summary>Narrows two vectors of <see cref="ulong"/> to one of <see cref="uint"/>; a value that does not fit becomes the smallest or largest one.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<uint> NarrowWithSaturation(Vector64<ulong> lower, Vector64<ulong> upper)
      => VectorElements.NarrowWithSaturation<Vector64<ulong>, ulong, Vector64<uint>, uint>(lower, upper);

    /// <summary>Narrows two vectors of <see cref="double"/> to one of <see cref="float"/>; a value that does not fit becomes infinity.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<float> NarrowWithSaturation(Vector64<double> lower, Vector64<double> upper)
      => VectorElements.NarrowWithSaturation<Vector64<double>, double, Vector64<float>, float>(lower, upper);

    // ===== SEARCH =====

    /// <summary>Determines whether all elements equal <paramref name="value"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool All<T>(Vector64<T> vector, T value) where T : struct
      => VectorElements.EqualsMask(vector, value) == VectorElements.FullMask(Vector64<T>.Count);

    /// <summary>Determines whether at least one element equals <paramref name="value"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool Any<T>(Vector64<T> vector, T value) where T : struct
      => VectorElements.EqualsMask(vector, value) != 0;

    /// <summary>Determines whether no element equals <paramref name="value"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool None<T>(Vector64<T> vector, T value) where T : struct
      => VectorElements.EqualsMask(vector, value) == 0;

    /// <summary>Counts the elements that equal <paramref name="value"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int Count<T>(Vector64<T> vector, T value) where T : struct
      => Numerics.BitOperations.PopCount(VectorElements.EqualsMask(vector, value));

    /// <summary>Finds the first element that equals <paramref name="value"/>, or returns -1.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int IndexOf<T>(Vector64<T> vector, T value) where T : struct
      => VectorElements.FirstIndex(VectorElements.EqualsMask(vector, value));

    /// <summary>Finds the last element that equals <paramref name="value"/>, or returns -1.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int LastIndexOf<T>(Vector64<T> vector, T value) where T : struct
      => VectorElements.LastIndex(VectorElements.EqualsMask(vector, value));

    /// <summary>Determines whether all elements have all bits set.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool AllWhereAllBitsSet<T>(Vector64<T> vector) where T : struct
      => VectorElements.AllBitsSetMask(vector) == VectorElements.FullMask(Vector64<T>.Count);

    /// <summary>Determines whether at least one element has all bits set.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool AnyWhereAllBitsSet<T>(Vector64<T> vector) where T : struct
      => VectorElements.AllBitsSetMask(vector) != 0;

    /// <summary>Determines whether no element has all bits set.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool NoneWhereAllBitsSet<T>(Vector64<T> vector) where T : struct
      => VectorElements.AllBitsSetMask(vector) == 0;

    /// <summary>Counts the elements that have all bits set.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int CountWhereAllBitsSet<T>(Vector64<T> vector) where T : struct
      => Numerics.BitOperations.PopCount(VectorElements.AllBitsSetMask(vector));

    /// <summary>Finds the first element that has all bits set, or returns -1.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int IndexOfWhereAllBitsSet<T>(Vector64<T> vector) where T : struct
      => VectorElements.FirstIndex(VectorElements.AllBitsSetMask(vector));

    /// <summary>Finds the last element that has all bits set, or returns -1.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int LastIndexOfWhereAllBitsSet<T>(Vector64<T> vector) where T : struct
      => VectorElements.LastIndex(VectorElements.AllBitsSetMask(vector));

    // ===== CLASSIFICATION =====

    /// <summary>Sets all bits of each element that is finite and clears those of the others.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> IsFinite<T>(Vector64<T> vector) where T : struct
      => VectorElements.Classify<Vector64<T>, T, VectorElements.IsFinite>(vector, Vector64<T>.Count);

    /// <summary>Sets all bits of each element that is an infinity and clears those of the others.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> IsInfinity<T>(Vector64<T> vector) where T : struct
      => VectorElements.Classify<Vector64<T>, T, VectorElements.IsInfinity>(vector, Vector64<T>.Count);

    /// <summary>Sets all bits of each element that is negative infinity and clears those of the others.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> IsNegativeInfinity<T>(Vector64<T> vector) where T : struct
      => VectorElements.Classify<Vector64<T>, T, VectorElements.IsNegativeInfinity>(vector, Vector64<T>.Count);

    /// <summary>Sets all bits of each element that is a normal number and clears those of the others.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> IsNormal<T>(Vector64<T> vector) where T : struct
      => VectorElements.Classify<Vector64<T>, T, VectorElements.IsNormal>(vector, Vector64<T>.Count);

    /// <summary>Sets all bits of each element that is a subnormal number and clears those of the others.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> IsSubnormal<T>(Vector64<T> vector) where T : struct
      => VectorElements.Classify<Vector64<T>, T, VectorElements.IsSubnormal>(vector, Vector64<T>.Count);

    /// <summary>Sets all bits of each element that is a whole number and clears those of the others.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector64<T> IsInteger<T>(Vector64<T> vector) where T : struct
      => VectorElements.Classify<Vector64<T>, T, VectorElements.IsInteger>(vector, Vector64<T>.Count);

  }
}

}
#endif
