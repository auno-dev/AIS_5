using System;
using System.Windows.Input;

namespace ViewModel
{
    public sealed class RelayCommand : ICommand
    {
        private readonly Action execute;
        private readonly Func<bool> canExecute;
        /// <summary>
        /// Создаёт команду с делегатом выполнения и необязательной проверкой возможности её выполнения.
        /// </summary>
        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            this.execute = execute;
            this.canExecute = canExecute;
        }
        /// <summary>
        /// Выполняет переданный метод.
        /// </summary>
        /// <param name="parameter">Неиспользуемый параметр команды.</param>
        public bool CanExecute(object parameter) => canExecute == null || canExecute();
        /// <summary>
        /// Проверяет возможность выполнения команды.
        /// </summary>
        /// <param name="parameter">Неиспользуемый параметр команды.</param>
        /// <returns>Доступность выполнения команды.</returns>
        public void Execute(object parameter) 
        { 
            if (CanExecute(parameter)) execute(); 
        }
        /// <summary>
        /// Уведомляет подписчиков о необходимости повторной проверки доступности выполнения команды.
        /// </summary>
        public event EventHandler CanExecuteChanged;
        /// <summary>
        /// Уведомляет подписчиков о необходимости повторной проверки доступности команды.
        /// </summary>
        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
