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

#if !SUPPORTS_PROGRESS

namespace System;

/// <summary>
///   Defines a provider for progress updates.
/// </summary>
/// <typeparam name="T">The type of progress update value.</typeparam>
public interface IProgress<in T> {

  /// <summary>
  ///   Reports a progress update.
  /// </summary>
  /// <param name="value">The value of the updated progress.</param>
  void Report(T value);
}

#endif
