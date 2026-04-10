using System;
using System.Windows.Input;

namespace BindingsAndCommandsLab.Common;

/// <summary>
/// Implements a simple command without using external libraries.
/// </summary>
public sealed class RelayCommand : ICommand
{
    /// <summary>
    /// Stores the command action.
    /// </summary>
    private readonly Action<object?> _execute;

    /// <summary>
    /// Stores the command availability predicate.
    /// </summary>
    private readonly Predicate<object?>? _canExecute;

    /// <summary>
    /// Initializes a new command instance.
    /// </summary>
    /// <param name="execute">Contains the command action.</param>
    /// <param name="canExecute">Contains the availability predicate.</param>
    public RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    /// <summary>
    /// Occurs when the availability state changes.
    /// </summary>
    public event EventHandler? CanExecuteChanged;

    /// <summary>
    /// Determines whether the command can execute.
    /// </summary>
    /// <param name="parameter">Contains the command parameter.</param>
    /// <returns>Returns true when the command is available.</returns>
    public bool CanExecute(object? parameter)
    {
        return _canExecute?.Invoke(parameter) ?? true;
    }

    /// <summary>
    /// Executes the command action.
    /// </summary>
    /// <param name="parameter">Contains the command parameter.</param>
    public void Execute(object? parameter)
    {
        _execute(parameter);
    }

    /// <summary>
    /// Notifies the view that availability has changed.
    /// </summary>
    public void NotifyCanExecuteChanged()
    {
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
