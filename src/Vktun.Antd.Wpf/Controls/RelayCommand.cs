using System;
using System.Windows.Input;

namespace Vktun.Antd.Wpf;

/// <summary>
/// A command that delegates execution and eligibility to callbacks and
/// forwards <see cref="ICommand.CanExecuteChanged"/> through
/// <see cref="CommandManager.RequerySuggested"/>.
/// </summary>
internal sealed class RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null) : ICommand
{
    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public bool CanExecute(object? parameter)
    {
        return canExecute?.Invoke(parameter) ?? true;
    }

    public void Execute(object? parameter)
    {
        execute(parameter);
    }
}
