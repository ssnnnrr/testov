using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using System;
using System.Linq;
using testov.Data;

namespace testov;

public partial class AddEditWindow : Window
{
    private Product _product;
    public AddEditWindow(Product product)
    {
        InitializeComponent();
        _product = product;
        // Наполняем комбобокс категориями
        CatCombo.ItemsSource = App.dbContext.Sostoyanies.ToList();

        // Переносим данные из БД в текстовые поля
        NameBox.Text = _product.Name; // Меняй 'Name' на свой столбец
        PriceBox.Text = _product.Cost.ToString(); // Меняй 'Price'
        // Выбираем текущую категорию в комбобоксе
        CatCombo.SelectedItem = App.dbContext.Sostoyanies.FirstOrDefault(x => x.Id == _product.IdSostoyanie);
    }

    private void Save_Click(object? s, RoutedEventArgs e)
    {
        try
        {
            // Переносим данные из полей обратно в объект
            _product.Name = NameBox.Text;
            // decimal.TryParse нужен, чтобы программа не упала, если ввели буквы
            _product.Cost = decimal.TryParse(PriceBox.Text, out var p) ? p : 0;
            // Сохраняем ID выбранной категории
            _product.IdSostoyanie = (CatCombo.SelectedItem as Sostoyanie)?.Id ?? 1;

            // Если это новый объект (Id == 0), добавляем его в таблицу
            if (_product.Id == 0) App.dbContext.Products.Add(_product);

            App.dbContext.SaveChanges(); // Сохраняем всё в БД
            Close(); // Закрываем окно
        }
        catch (Exception ex)
        {
            // Ошибка может быть, если, например, поле Name в базе NOT NULL, а мы его не ввели
            // Или если строка слишком длинная для VARCHAR(n)
            // Можно выводить ошибку прямо в заголовок окна для быстроты
            this.Title = "Ошибка сохранения!";
        }
    }
}