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

// Dictionary<TKey, TValue>.Remove(TKey, out TValue) was added in .NET Core 2.0 / .NET Standard 2.1
#if !SUPPORTS_DICTIONARY_REMOVE_VALUE

using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Guard;
using MethodImplOptions = Utilities.MethodImplOptions;

namespace System.Collections.Generic;

public static partial class DictionaryPolyfills {

  extension<TKey, TValue>(Dictionary<TKey, TValue> @this) {

    /// <summary>
    /// Removes the value with the specified key from the dictionary, and copies the element to the <paramref name="value"/> parameter.
    /// </summary>
    /// <param name="key">The key of the element to remove.</param>
    /// <param name="value">The removed element, or the default value of <typeparamref name="TValue"/> when <paramref name="key"/> was not found.</param>
    /// <returns><see langword="true"/> if the element was found and removed; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="key"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Remove(TKey key, [MaybeNullWhen(false)] out TValue value) {
      Against.ThisIsNull(@this);

      if (!@this.TryGetValue(key, out value))
        return false;

      @this.Remove(key);
      return true;
    }

  }

}

#endif
