using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using System;
using System.Collections.Generic;
using System.Linq;
using testov.Data;
using Microsoft.EntityFrameworkCore;

namespace testov;

public partial class productsPage : UserControl
{
        public productsPage()
        {
            InitializeComponent();
            // Настройка комбобоксов при старте
            // Categories — твоя таблица-справочник
            CatCombo.ItemsSource = App.dbContext.Sostoyanies.ToList();
            // Тексты для сортировки (можешь менять названия)
            SortCombo.ItemsSource = new List<string> { "Имя А-Я", "Имя Я-А", "Дешевле", "Дороже" };
            Refresh();
        }

    private void Refresh()
    {
        try
        {
            // Items — твоя главная таблица в БД
            var query = App.dbContext.Products.AsQueryable();

            // 1. Поиск: x.Name — меняй 'Name' на столбец, по которому ищешь (напр. Title)
            if (!string.IsNullOrWhiteSpace(SearchBox.Text))
                query = query.Where(x => x.Name.Contains(SearchBox.Text));

            // 2. Фильтр: x.IdCategory — меняй на свой внешний ключ (FK)
            if (CatCombo.SelectedItem is Sostoyanie c)
                query = query.Where(x => x.IdSostoyanie == c.Id);

            // 3. Сортировка: меняй x.Name и x.Price на свои столбцы для сортировки
            query = SortCombo.SelectedIndex switch
            {
                0 => query.OrderBy(x => x.Name),
                1 => query.OrderByDescending(x => x.Name),
                2 => query.OrderBy(x => x.Cost),
                3 => query.OrderByDescending(x => x.Cost),
                _ => query
            };

            // Вывод итогового списка в DataGrid
            DataGrid.ItemsSource = query.ToList();
        }
        catch (Exception)
        {
            // Если данных нет или БД недоступна, просто очищаем таблицу
            DataGrid.ItemsSource = null;
        }
    }

    // Это событие вешается на TextChanged у поиска и SelectionChanged у комбобоксов
    // Для TextBox (поиск)
    private void FilterTextChanged(object? s, TextChangedEventArgs e) => Refresh();

    // Для ComboBox (фильтр и сортировка)
    private void FilterSelectionChanged(object? s, SelectionChangedEventArgs e) => Refresh();

    private async void Add_Click(object? s, RoutedEventArgs e)
        {
            // 'Item' — класс твоей главной сущности. 'AddEditWindow' — имя окна
            await new AddEditWindow(new Product()).ShowDialog((Window)this.VisualRoot);
            Refresh();
        }

        private async void Edit_Click(object? s, RoutedEventArgs e)
        {
            // Достаем объект из кнопки. 'Item' — твоя сущность
            var item = (s as Button).Tag as Product;
            await new AddEditWindow(item).ShowDialog((Window)this.VisualRoot);
            Refresh();
        }

    private async void Sost_Click(object? s, RoutedEventArgs e)
    {

        MainWindow.Instance.Navigate(new sostoyaniePage());
    }

    private void Delete_Click(object? s, RoutedEventArgs e)
        {
            var item = (s as Button).Tag as Product;
            if (item == null) return;

            try
            {
                App.dbContext.Products.Remove(item);
                App.dbContext.SaveChanges();
                Refresh();
            }
            catch (Exception)
            {
                // Важно: если удаление не вышло, нужно отменить изменения в контексте, 
                // иначе при следующей попытке сохранить что-то другое, ошибка повторится.
                App.dbContext.Entry(item).State = Microsoft.EntityFrameworkCore.EntityState.Unchanged;

                // Выведи сообщение (можно в заголовок окна или специальный TextBlock)
                // Если нет MessageBox, можно использовать заголовок страницы:
                this.Tag = "Ошибка: Данные используются в других таблицах!";
            }
        }
    }
