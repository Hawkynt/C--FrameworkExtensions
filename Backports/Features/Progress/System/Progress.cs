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

using System.Threading;

namespace System;

/// <summary>
///   Provides an <see cref="IProgress{T}" /> that invokes a callback for each reported progress value.
/// </summary>
/// <remarks>
///   The callback runs on the <see cref="SynchronizationContext" /> that was current when the instance
///   was constructed, or on the thread pool when there was none - the same as the framework type.
///   The framework's <c>ProgressChanged</c> event is not provided: before .NET Framework 4.5,
///   <see cref="EventHandler{TEventArgs}" /> only accepts <see cref="EventArgs" /> types.
/// </remarks>
/// <typeparam name="T">Specifies the type of the progress report value.</typeparam>
public class Progress<T> : IProgress<T> {

  private static readonly SynchronizationContext _DEFAULT_CONTEXT = new();

  private readonly SynchronizationContext _synchronizationContext;
  private readonly Action<T>? _handler;
  private readonly SendOrPostCallback _invokeHandlers;

  /// <summary>
  ///   Initializes the <see cref="Progress{T}" /> object.
  /// </summary>
  public Progress() {
    this._synchronizationContext = SynchronizationContext.Current ?? _DEFAULT_CONTEXT;
    this._invokeHandlers = this._InvokeHandlers;
  }

  /// <summary>
  ///   Initializes the <see cref="Progress{T}" /> object with the specified callback.
  /// </summary>
  /// <param name="handler">A handler to invoke for each reported progress value.</param>
  /// <exception cref="ArgumentNullException"><paramref name="handler" /> is <see langword="null" />.</exception>
  public Progress(Action<T> handler) : this() => this._handler = handler ?? throw new ArgumentNullException(nameof(handler));

  /// <summary>
  ///   Reports a progress change.
  /// </summary>
  /// <param name="value">The value of the updated progress.</param>
  protected virtual void OnReport(T value) {
    if (this._handler != null)
      this._synchronizationContext.Post(this._invokeHandlers, value);
  }

  void IProgress<T>.Report(T value) => this.OnReport(value);

  private void _InvokeHandlers(object? state) => this._handler?.Invoke((T)state!);
}

#endif
