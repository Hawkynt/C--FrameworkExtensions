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

// INotifyDataErrorInfo and its event arguments arrived with .NET Framework 4.5.
#if !SUPPORTS_INOTIFYDATAERRORINFO

using System.Collections;

namespace System.ComponentModel;

/// <summary>
/// Defines members that data entity classes can implement to provide custom synchronous and
/// asynchronous validation support.
/// </summary>
public interface INotifyDataErrorInfo {
  /// <summary>Gets a value that indicates whether the entity has validation errors.</summary>
  bool HasErrors { get; }

  /// <summary>Occurs when the validation errors have changed for a property or for the entire entity.</summary>
  event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

  /// <summary>Gets the validation errors for a specified property or for the entire entity.</summary>
  /// <param name="propertyName">The name of the property, or <see langword="null"/> or <see cref="string.Empty"/> for entity-level errors.</param>
  /// <returns>The validation errors for the property or entity.</returns>
  IEnumerable GetErrors(string? propertyName);
}

/// <summary>Provides data for the <see cref="INotifyDataErrorInfo.ErrorsChanged"/> event.</summary>
public class DataErrorsChangedEventArgs : EventArgs {
  /// <summary>Initializes a new instance of the <see cref="DataErrorsChangedEventArgs"/> class.</summary>
  /// <param name="propertyName">The name of the property that has an error, or <see langword="null"/> or <see cref="string.Empty"/> if the error is object-level.</param>
  public DataErrorsChangedEventArgs(string? propertyName) => this.PropertyName = propertyName;

  /// <summary>Gets the name of the property that has an error.</summary>
  public virtual string? PropertyName { get; }
}

#endif
