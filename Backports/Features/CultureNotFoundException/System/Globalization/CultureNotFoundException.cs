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

// CultureNotFoundException was added in .NET Framework 4.0
// Ported from https://github.com/dotnet/runtime, src/libraries/System.Private.CoreLib
// Copyright (c) .NET Foundation and Contributors, MIT license
#if !SUPPORTS_CULTURE_NOT_FOUND_EXCEPTION

using System.Runtime.Serialization;

namespace System.Globalization;

/// <summary>
/// The exception that is thrown when a method attempts to construct a culture that is not available.
/// </summary>
/// <remarks>
/// .NET Framework 2.0 and 3.5 throw the base class <see cref="ArgumentException"/> themselves; catch that to cover both.
/// </remarks>
[Serializable]
public class CultureNotFoundException : ArgumentException, ISerializable {

  private const string _DEFAULT_MESSAGE = "Culture is not supported.";

  private readonly string? _invalidCultureName;
  private readonly int? _invalidCultureId;

  /// <summary>
  /// Gets the culture identifier that cannot be found, or <see langword="null"/>.
  /// </summary>
  public virtual int? InvalidCultureId => this._invalidCultureId;

  /// <summary>
  /// Gets the culture name that cannot be found, or <see langword="null"/>.
  /// </summary>
  public virtual string? InvalidCultureName => this._invalidCultureName;

  /// <summary>
  /// Gets the error message that explains the reason for the exception, with the invalid culture if there is one.
  /// </summary>
  public override string Message {
    get {
      var message = base.Message;
      if (this._invalidCultureId == null && this._invalidCultureName == null)
        return message;

      var id = this.InvalidCultureId;
      var culture = id == null ? this.InvalidCultureName : string.Format(CultureInfo.InvariantCulture, "{0} (0x{0:x4})", id.Value);
      return message + Environment.NewLine + culture + " is an invalid culture identifier.";
    }
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="CultureNotFoundException"/> class with a system-supplied message.
  /// </summary>
  public CultureNotFoundException() : base(_DEFAULT_MESSAGE) { }

  /// <summary>
  /// Initializes a new instance of the <see cref="CultureNotFoundException"/> class with the specified error message.
  /// </summary>
  /// <param name="message">The error message to display with this exception.</param>
  public CultureNotFoundException(string? message) : base(message ?? _DEFAULT_MESSAGE) { }

  /// <summary>
  /// Initializes a new instance of the <see cref="CultureNotFoundException"/> class with a specified error message and the name of the parameter that is the cause of this exception.
  /// </summary>
  /// <param name="paramName">The name of the parameter that is the cause of the current exception.</param>
  /// <param name="message">The error message to display with this exception.</param>
  public CultureNotFoundException(string? paramName, string? message) : base(message ?? _DEFAULT_MESSAGE, paramName) { }

  /// <summary>
  /// Initializes a new instance of the <see cref="CultureNotFoundException"/> class with a specified error message and a reference to the inner exception that is the cause of this exception.
  /// </summary>
  /// <param name="message">The error message to display with this exception.</param>
  /// <param name="innerException">The exception that is the cause of the current exception, or <see langword="null"/>.</param>
  public CultureNotFoundException(string? message, Exception? innerException) : base(message ?? _DEFAULT_MESSAGE, innerException) { }

  /// <summary>
  /// Initializes a new instance of the <see cref="CultureNotFoundException"/> class with a specified error message, the invalid culture name, and the name of the parameter that is the cause of this exception.
  /// </summary>
  /// <param name="paramName">The name of the parameter that is the cause of the current exception.</param>
  /// <param name="invalidCultureName">The culture name that cannot be found.</param>
  /// <param name="message">The error message to display with this exception.</param>
  public CultureNotFoundException(string? paramName, string? invalidCultureName, string? message) : base(message ?? _DEFAULT_MESSAGE, paramName)
    => this._invalidCultureName = invalidCultureName;

  /// <summary>
  /// Initializes a new instance of the <see cref="CultureNotFoundException"/> class with a specified error message, the invalid culture name, and a reference to the inner exception that is the cause of this exception.
  /// </summary>
  /// <param name="message">The error message to display with this exception.</param>
  /// <param name="invalidCultureName">The culture name that cannot be found.</param>
  /// <param name="innerException">The exception that is the cause of the current exception, or <see langword="null"/>.</param>
  public CultureNotFoundException(string? message, string? invalidCultureName, Exception? innerException) : base(message ?? _DEFAULT_MESSAGE, innerException)
    => this._invalidCultureName = invalidCultureName;

  /// <summary>
  /// Initializes a new instance of the <see cref="CultureNotFoundException"/> class with a specified error message, the invalid culture identifier, and a reference to the inner exception that is the cause of this exception.
  /// </summary>
  /// <param name="message">The error message to display with this exception.</param>
  /// <param name="invalidCultureId">The culture identifier that cannot be found.</param>
  /// <param name="innerException">The exception that is the cause of the current exception, or <see langword="null"/>.</param>
  public CultureNotFoundException(string? message, int invalidCultureId, Exception? innerException) : base(message ?? _DEFAULT_MESSAGE, innerException)
    => this._invalidCultureId = invalidCultureId;

  /// <summary>
  /// Initializes a new instance of the <see cref="CultureNotFoundException"/> class with a specified error message, the invalid culture identifier, and the name of the parameter that is the cause of this exception.
  /// </summary>
  /// <param name="paramName">The name of the parameter that is the cause of the current exception.</param>
  /// <param name="invalidCultureId">The culture identifier that cannot be found.</param>
  /// <param name="message">The error message to display with this exception.</param>
  public CultureNotFoundException(string? paramName, int invalidCultureId, string? message) : base(message ?? _DEFAULT_MESSAGE, paramName)
    => this._invalidCultureId = invalidCultureId;

  /// <summary>
  /// Initializes a new instance of the <see cref="CultureNotFoundException"/> class with serialized data.
  /// </summary>
  /// <param name="info">The object that holds the serialized object data about the exception being thrown.</param>
  /// <param name="context">The contextual information about the source or destination.</param>
  protected CultureNotFoundException(SerializationInfo info, StreamingContext context) : base(info, context) {
    this._invalidCultureId = (int?)info.GetValue("InvalidCultureId", typeof(int?));
    this._invalidCultureName = (string?)info.GetValue("InvalidCultureName", typeof(string));
  }

  /// <summary>
  /// Sets the <see cref="SerializationInfo"/> object with the parameter name and additional exception information.
  /// </summary>
  /// <param name="info">The object that holds the serialized object data.</param>
  /// <param name="context">The contextual information about the source or destination.</param>
  /// <exception cref="ArgumentNullException"><paramref name="info"/> is <see langword="null"/>.</exception>
  public override void GetObjectData(SerializationInfo info, StreamingContext context) {
    base.GetObjectData(info, context);
    info.AddValue("InvalidCultureId", this._invalidCultureId, typeof(int?));
    info.AddValue("InvalidCultureName", this._invalidCultureName, typeof(string));
  }

}

#endif
