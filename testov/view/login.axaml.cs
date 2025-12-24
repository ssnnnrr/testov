using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using System;
using System.Linq;

namespace testov;

public partial class login : Window
{
    public login()
    {
        InitializeComponent();
    }

    private void LoginButton_Click(object? sender, RoutedEventArgs e)
    {
        // Проверка пустых полей (имена NameTextBox и PasswordBox из твоей верстки)
        if (string.IsNullOrWhiteSpace(NameTextBox.Text) || string.IsNullOrWhiteSpace(PasswordBox.Text))
        {
            ErrorTextBlock.Text = "Заполните все поля!";
            return;
        }

        try
        {
            // App.dbContext.Users — 'Users' это имя таблицы в C# (обычно с большой буквы)
            // u.Name — меняй 'Name' на имя столбца логина из БД
            var user = App.dbContext.Users.FirstOrDefault(u => u.Name == NameTextBox.Text);

            if (user == null)
            {
                ErrorTextBlock.Text = "Пользователь не найден.";
                return;
            }

            // user.Password — меняй 'Password' на имя столбца пароля из БД
            if (user.Password == PasswordBox.Text)
            {
                // SessionService — класс для хранения текущего пользователя (создай его отдельно)
                SessionService.CurrentUser = user;
                var mainWindow = new MainWindow(); // Имя твоего главного окна
                mainWindow.Show();
                this.Close();
            }
            else { ErrorTextBlock.Text = "Неверный пароль."; }
        }
        catch (Exception) { ErrorTextBlock.Text = "Ошибка подключения к БД."; }
    }
}