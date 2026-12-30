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

// Enum.TryParse arrived with .NET Framework 4.0.
#if !SUPPORTS_ENUM_TRYPARSE

using System.Globalization;

namespace System;

public static partial class EnumPolyfills {

  extension(Enum) {

    /// <summary>Converts the name or numeric value of one or more enumerated constants to an equivalent enumerated object, without throwing when that fails.</summary>
    /// <typeparam name="TEnum">An enumeration type.</typeparam>
    /// <param name="value">The names (separated by commas) or the numeric value to convert.</param>
    /// <param name="result">The converted value, or the default of <typeparamref name="TEnum"/>.</param>
    /// <returns><see langword="true"/> if <paramref name="value"/> was converted.</returns>
    /// <exception cref="ArgumentException"><typeparamref name="TEnum"/> is not an enumeration type.</exception>
    public static bool TryParse<TEnum>(string? value, out TEnum result) where TEnum : struct => _TryParse(value, false, out result);

    /// <summary>Converts the name or numeric value of one or more enumerated constants to an equivalent enumerated object, without throwing when that fails; a parameter specifies whether the operation is case-insensitive.</summary>
    /// <typeparam name="TEnum">An enumeration type.</typeparam>
    /// <param name="value">The names (separated by commas) or the numeric value to convert.</param>
    /// <param name="ignoreCase"><see langword="true"/> to ignore case.</param>
    /// <param name="result">The converted value, or the default of <typeparamref name="TEnum"/>.</param>
    /// <returns><see langword="true"/> if <paramref name="value"/> was converted.</returns>
    /// <exception cref="ArgumentException"><typeparamref name="TEnum"/> is not an enumeration type.</exception>
    public static bool TryParse<TEnum>(string? value, bool ignoreCase, out TEnum result) where TEnum : struct => _TryParse(value, ignoreCase, out result);

  }

  private static bool _TryParse<TEnum>(string? value, bool ignoreCase, out TEnum result) where TEnum : struct {
    var type = typeof(TEnum);
    if (!type.IsEnum)
      throw new ArgumentException("Type provided must be an Enum.", nameof(TEnum));

    result = default;
    if (value == null)
      return false;

    value = value.Trim();
    if (value.Length == 0)
      return false;

    ulong bits;
    if (char.IsDigit(value[0]) || value[0] is '-' or '+') {
      if (_TryParseNumber(Type.GetTypeCode(type), value, out bits)) {
        result = (TEnum)_ToEnum(type, bits);
        return true;
      }
    }

    // GetNames and GetValues share their order
    var names = Enum.GetNames(type);
    var values = Enum.GetValues(type);
    var comparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
    bits = 0;
    foreach (var part in value.Split(',')) {
      var name = part.Trim();
      var index = Array.FindIndex(names, n => string.Equals(n, name, comparison));
      if (index < 0)
        return false;

      bits |= _ToBits(values.GetValue(index)!);
    }

    result = (TEnum)_ToEnum(type, bits);
    return true;
  }

  private static bool _TryParseNumber(TypeCode code, string text, out ulong bits) {
    const NumberStyles style = NumberStyles.AllowLeadingSign | NumberStyles.AllowTrailingWhite;
    var culture = CultureInfo.InvariantCulture;
    bits = 0;
    if (code == TypeCode.UInt64)
      return ulong.TryParse(text, style, culture, out bits);

    if (!long.TryParse(text, style, culture, out var number))
      return false;

    var (minimum, maximum) = code switch {
      TypeCode.SByte => (sbyte.MinValue, sbyte.MaxValue),
      TypeCode.Byte => (byte.MinValue, byte.MaxValue),
      TypeCode.Int16 => (short.MinValue, short.MaxValue),
      TypeCode.UInt16 => (ushort.MinValue, ushort.MaxValue),
      TypeCode.Int32 => (int.MinValue, int.MaxValue),
      TypeCode.UInt32 => (uint.MinValue, uint.MaxValue),
      _ => (long.MinValue, long.MaxValue)
    };
    bits = unchecked((ulong)number);
    return number >= minimum && number <= maximum;
  }

  private static ulong _ToBits(object value)
    => Type.GetTypeCode(value.GetType()) == TypeCode.UInt64
      ? Convert.ToUInt64(value, CultureInfo.InvariantCulture)
      : unchecked((ulong)Convert.ToInt64(value, CultureInfo.InvariantCulture));

  private static object _ToEnum(Type type, ulong bits) => Enum.ToObject(type, bits);

}

#endif
