using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BookCatalog
{
    public partial class BookEditWindow : Window
    {
        // команда вместо клика
        public ICommand SaveCommand { get; }

        public BookEditWindow(Book book)
        {
            // кнопка серая пока нет названия или в году не число
            SaveCommand = new RelayCommand(
                _ => this.DialogResult = true,
                _ => !string.IsNullOrWhiteSpace(book.Title)
                     && YearBox != null
                     && !Validation.GetHasError(YearBox));

            InitializeComponent();
            // поля в окне привязаны к этой книге и меняют ее сразу при вводе
            DataContext = book;
        }
    }
}
