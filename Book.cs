using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BookCatalog
{
    // тут просто данные книги и экран сам обновляется когда они меняются
    public class Book : INotifyPropertyChanged
    {
        private string _title;
        private string _author;
        private int _year;

        public string Title
        {
            get { return _title; }
            set { _title = value; OnPropertyChanged(); }
        }

        public string Author
        {
            get { return _author; }
            set { _author = value; OnPropertyChanged(); }
        }

        public int Year
        {
            get { return _year; }
            set { _year = value; OnPropertyChanged(); }
        }

        // на это событие wpf сам подписывается
        public event PropertyChangedEventHandler PropertyChanged;

        // имя свойства подставится само можно не писать руками
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
