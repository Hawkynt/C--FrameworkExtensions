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

#if !SUPPORTS_PARAMETERINFO_HASDEFAULTVALUE

using Guard;

namespace System.Reflection;

public static partial class ParameterInfoPolyfills {

  /// <param name="this">This <see cref="ParameterInfo"/></param>
  extension(ParameterInfo @this)
  {
    /// <summary>Gets a value that indicates whether this parameter has a default value.</summary>
    /// <remarks>
    /// <see cref="ParameterInfo.DefaultValue"/> answers <see cref="DBNull.Value"/> for a parameter without a default
    /// and <see cref="Missing.Value"/> for an optional one without a default; every other answer, <see langword="null"/>
    /// included, is a declared default, the same rule the framework applies from 4.5 on.
    /// </remarks>
    public bool HasDefaultValue {
      get {
        Against.ThisIsNull(@this);
        var value = @this.DefaultValue;
        return value != DBNull.Value && value != Missing.Value;
      }
    }
  }
}

#endif
