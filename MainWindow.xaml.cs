using System.Windows;

namespace BookCatalog
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // отсюда xaml берет все свои binding, список и кнопки
            DataContext = new MainViewModel();
        }
    }
}
