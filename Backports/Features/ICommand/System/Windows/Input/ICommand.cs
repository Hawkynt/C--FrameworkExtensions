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

// ICommand lived in WPF's PresentationCore before .NET Framework 4.5 moved it into System.dll.
#if !SUPPORTS_ICOMMAND

namespace System.Windows.Input;

/// <summary>
/// Defines a command: an action a control invokes, and whether it can be invoked right now.
/// </summary>
public interface ICommand {
  /// <summary>Occurs when changes occur that affect whether the command should execute.</summary>
  event EventHandler? CanExecuteChanged;

  /// <summary>Determines whether the command can execute in its current state.</summary>
  /// <param name="parameter">Data used by the command, or <see langword="null"/> if it requires none.</param>
  /// <returns><see langword="true"/> if this command can be executed; otherwise, <see langword="false"/>.</returns>
  bool CanExecute(object? parameter);

  /// <summary>Executes the command.</summary>
  /// <param name="parameter">Data used by the command, or <see langword="null"/> if it requires none.</param>
  void Execute(object? parameter);
}

#endif
