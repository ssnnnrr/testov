using Avalonia.Controls;

namespace testov
{
    public partial class MainWindow : Window
    {
        public static MainWindow Instance { get; private set; }
        public MainWindow()
        {
            InitializeComponent();
            Instance = this;

            // Устанавливаем первую страницу при запуске
            Navigate(new productsPage());
        }

        // Метод для смены страниц
        public void Navigate(UserControl page)
        {
            MainContainer.Content = page;
        }
    }
}