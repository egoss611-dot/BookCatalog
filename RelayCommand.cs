using System;
using System.Windows.Input;

namespace BookCatalog
{
    // команда вместо клика по кнопке
    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;        // что делать
        private readonly Func<object, bool> _canExecute; // можно ли щас

        public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        // если false то кнопка серая
        public bool CanExecute(object parameter)
        {
            return _canExecute == null || _canExecute(parameter);
        }

        public void Execute(object parameter)
        {
            _execute(parameter);
        }

        // тут wpf сам перепроверяет можно ли нажать кнопку
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}
