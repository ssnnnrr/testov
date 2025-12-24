using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using System.Linq;
using testov.Data;

namespace testov;

public partial class sostoyaniePage : UserControl
{
    public sostoyaniePage()
    {
        InitializeComponent();
        LoadData();
    }

    private void LoadData()
    {
        // Загружаем список из таблицы Sostoyanies
        SostGrid.ItemsSource = App.dbContext.Sostoyanies.ToList();
    }

    private void Back_Click(object? sender, RoutedEventArgs e)
    {
        // Возвращаемся на страницу продуктов
        // (Предполагается, что вы настроили навигацию в MainWindow, как обсуждалось ранее)
        if (MainWindow.Instance != null)
        {
            MainWindow.Instance.Navigate(new productsPage());
        }
    }
}