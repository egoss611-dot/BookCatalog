using System.Windows;

namespace BookCatalog
{
    // все окошки тут чтобы вьюмодел их не трогала
    public class DialogService
    {
        // открывает окно и ждет пока закроют
        public bool ShowBookEditor(Book book)
        {
            var window = new BookEditWindow(book);
            window.Owner = Application.Current.MainWindow;
            return window.ShowDialog() == true;
        }

        public bool Confirm(string message)
        {
            return MessageBox.Show(message, "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
        }
    }
}
