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

// ConditionalWeakTable.AddOrUpdate arrived with .NET Core 2.0 / .NET Standard 2.1.
#if !SUPPORTS_CONDITIONAL_WEAK_TABLE_ADDORUPDATE

namespace System.Runtime.CompilerServices;

public static partial class ConditionalWeakTablePolyfills {

  extension<TKey, TValue>(ConditionalWeakTable<TKey, TValue> @this) where TKey : class where TValue : class {

    /// <summary>Adds the key and value if the key is not in the table, or replaces the value stored for it.</summary>
    /// <param name="key">The key to add or update.</param>
    /// <param name="value">The value to associate with <paramref name="key"/>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="key"/> is <see langword="null"/>.</exception>
    /// <remarks>Atomic with respect to other callers of this method on the same table.</remarks>
    public void AddOrUpdate(TKey key, TValue value) {
      if (key == null)
        throw new ArgumentNullException(nameof(key));

      lock (@this) {
        @this.Remove(key);
        @this.Add(key, value);
      }
    }

  }
}

#endif
