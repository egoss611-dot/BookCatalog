using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace BookCatalog
{
    // тут список книг и команды для кнопок
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly DialogService _dialogs = new DialogService();
        private Book _selectedBook;

        // список сам обновляется когда добавили или удалили
        public ObservableCollection<Book> Books { get; }

        public Book SelectedBook
        {
            get { return _selectedBook; }
            set
            {
                _selectedBook = value;
                OnPropertyChanged();
                // перепроверить кнопки
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }

        public MainViewModel()
        {
            Books = new ObservableCollection<Book>
            {
                new Book { Title = "Война и мир", Author = "Л. Н. Толстой", Year = 1869 },
                new Book { Title = "Преступление и наказание", Author = "Ф. М. Достоевский", Year = 1866 }
            };

            AddCommand = new RelayCommand(OnAdd);
            // без выбранной книги кнопки серые
            EditCommand = new RelayCommand(OnEdit, HasSelection);
            DeleteCommand = new RelayCommand(OnDelete, HasSelection);
        }

        private bool HasSelection(object parameter)
        {
            return SelectedBook != null;
        }

        private void OnAdd(object parameter)
        {
            var book = new Book { Year = DateTime.Now.Year };

            if (_dialogs.ShowBookEditor(book))
            {
                Books.Add(book);
                SelectedBook = book;
            }
        }

        private void OnEdit(object parameter)
        {
            Book book = SelectedBook;

            // запоминаем старое на случай отмены
            string oldTitle = book.Title;
            string oldAuthor = book.Author;
            int oldYear = book.Year;

            if (!_dialogs.ShowBookEditor(book))
            {
                book.Title = oldTitle;
                book.Author = oldAuthor;
                book.Year = oldYear;
            }
        }

        private void OnDelete(object parameter)
        {
            if (_dialogs.Confirm("Удалить книгу «" + SelectedBook.Title + "»?"))
            {
                Books.Remove(SelectedBook);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
