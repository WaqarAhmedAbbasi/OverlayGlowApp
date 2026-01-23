using System;
using System.Windows.Input;

namespace OverlayGlowApp.LegacyCode
{
    /// <summary>
    /// A simple WPF-compatible ICommand implementation
    /// that allows delegates for Execute and CanExecute.
    /// </summary>
    public class MyDelegateCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Predicate<object?>? _canExecute;

        /// <summary>
        /// Creates a command that is always executable.
        /// </summary>
        public MyDelegateCommand(Action<object?> execute)
            : this(execute, null)
        {
        }

        /// <summary>
        /// Creates a command with custom execution and can-execute logic.
        /// </summary>
        public MyDelegateCommand(
            Action<object?> execute,
            Predicate<object?>? canExecute)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        /// <summary>
        /// Occurs when changes occur that affect whether the command should execute.
        /// Hooked into WPF CommandManager.
        /// </summary>
        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        /// <summary>
        /// Determines whether the command can execute.
        /// </summary>
        public bool CanExecute(object? parameter)
        {
            return _canExecute?.Invoke(parameter) ?? true;
        }

        /// <summary>
        /// Executes the command.
        /// </summary>
        public void Execute(object? parameter)
        {
            _execute(parameter);
        }

        /// <summary>
        /// Forces WPF to re-query CanExecute.
        /// </summary>
        public void RaiseCanExecuteChanged()
        {
            CommandManager.InvalidateRequerySuggested();
        }
    }
}
