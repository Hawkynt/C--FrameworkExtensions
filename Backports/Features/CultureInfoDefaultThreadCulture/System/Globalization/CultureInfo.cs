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

// CultureInfo.DefaultThreadCurrentCulture and DefaultThreadCurrentUICulture were added in .NET Framework 4.5
#if !SUPPORTS_CULTUREINFO_DEFAULT_THREAD_CULTURE

using System.Reflection;

namespace System.Globalization;

public static partial class CultureInfoPolyfills {

  extension(CultureInfo) {

    /// <summary>
    /// Gets or sets the default culture for threads in the current application domain.
    /// </summary>
    /// <value>The default culture, or <see langword="null"/> if the current system culture is the default.</value>
    /// <exception cref="NotSupportedException">The value is a neutral culture and the running framework cannot format with one (.NET Framework 2.0 and 3.5).</exception>
    /// <remarks>
    /// Applies to every thread that has no culture of its own, running ones included.
    /// Before .NET Framework 4.5 <see cref="CultureInfo.ClearCachedData"/> removes the default from the threads; set it again afterwards.
    /// </remarks>
    /// <example>
    /// <code>
    /// CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
    /// new Thread(() => Console.WriteLine(1.5)).Start(); // 1.5, whatever the user's settings are
    /// </code>
    /// </example>
    public static CultureInfo? DefaultThreadCurrentCulture {
      get => DefaultCultureSlot.Culture.Value;
      set {
        // .NET Framework 2.0 and 3.5 refuse to format with a neutral culture. Asking here lets the framework throw
        // its own exception at the assignment, as for Thread.CurrentCulture, and not later in any thread.
        if (value is { IsNeutralCulture: true })
          _ = value.NumberFormat;

        DefaultCultureSlot.Culture.Value = value;
      }
    }

    /// <summary>
    /// Gets or sets the default UI culture for threads in the current application domain.
    /// </summary>
    /// <value>The default UI culture, or <see langword="null"/> if the current system UI culture is the default.</value>
    /// <exception cref="ArgumentException">The name of the culture cannot be used to locate a resource file.</exception>
    /// <remarks>
    /// Applies to every thread that has no UI culture of its own, running ones included.
    /// Before .NET Framework 4.5 <see cref="CultureInfo.ClearCachedData"/> removes the default from the threads; set it again afterwards.
    /// </remarks>
    public static CultureInfo? DefaultThreadCurrentUICulture {
      get => DefaultCultureSlot.UICulture.Value;
      set {
        if (value != null)
          _VerifyResourceName(value);

        DefaultCultureSlot.UICulture.Value = value;
      }
    }

  }

  private static void _VerifyResourceName(CultureInfo culture) {
    // The framework's own class has checked its name already.
    if (culture.GetType() == typeof(CultureInfo))
      return;

    var name = culture.Name;
    foreach (var character in name)
      if (!char.IsLetterOrDigit(character) && character != '-' && character != '_')
        throw new ArgumentException($"The given culture name '{name}' cannot be used to locate a resource file. Resource filenames must consist of only letters, numbers, hyphens or underscores.");
  }

  /// <summary>
  /// The place where the running framework looks for the culture of a thread that has none of its own.
  /// </summary>
  private sealed class DefaultCultureSlot {

    public static readonly DefaultCultureSlot Culture = new("DefaultThreadCurrentCulture", "s_userDefaultCulture", "m_userDefaultCulture");
    public static readonly DefaultCultureSlot UICulture = new("DefaultThreadCurrentUICulture", "s_userDefaultUICulture", "m_userDefaultUICulture");

    // An assembly for an older framework may run on .NET Framework 4.5 or later, which has the property.
    private readonly PropertyInfo? _property;

    // The cached user default: "s_" on .NET Framework 4.0, "m_" on 2.0 and 3.5. The framework reads the user's
    // settings again when it is null.
    private readonly FieldInfo? _field;

    private volatile CultureInfo? _value;

    private DefaultCultureSlot(string propertyName, string fieldName, string olderFieldName) {
      this._property = typeof(CultureInfo).GetProperty(propertyName, BindingFlags.Public | BindingFlags.Static);
      if (this._property != null)
        return;

      const BindingFlags PRIVATE_STATIC = BindingFlags.NonPublic | BindingFlags.Static;
      this._field = typeof(CultureInfo).GetField(fieldName, PRIVATE_STATIC) ?? typeof(CultureInfo).GetField(olderFieldName, PRIVATE_STATIC);
    }

    public CultureInfo? Value {
      get => this._property == null ? this._value : (CultureInfo?)this._property.GetValue(null, null);
      set {
        if (this._property != null) {
          this._property.SetValue(null, value, null);
          return;
        }

        if (this._field == null)
          throw new PlatformNotSupportedException("The running framework has no known place for the default culture of its threads.");

        this._field.SetValue(null, value);
        this._value = value;
      }
    }

  }

}

#endif
