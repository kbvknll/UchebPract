using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using KvalikAvalonia.Helpers;
using KvalikAvalonia.Views;
using System;
using System.Linq;

namespace KvalikAvalonia;

public partial class Auth : Window
{
    public static int CurrentUserId { get; set; }

    public Auth()
    {
        InitializeComponent();
    }

    private async void AuthButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var username = tbUsername.Text?.Trim();
        var password = tbPassword.Text;

        // Простая валидация
        if (string.IsNullOrEmpty(username))
        {
            await MessageBoxHelper.ShowMessage("Ошибка", "Введите имя пользователя", this);
            return;
        }

        if (string.IsNullOrEmpty(password))
        {
            await MessageBoxHelper.ShowMessage("Ошибка", "Введите пароль", this);
            return;
        }

        try
        {
            var user = App.dbContext.Users.FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user == null)
            {
                await MessageBoxHelper.ShowMessage("Ошибка авторизации", "Неверное имя пользователя или пароль", this);
                return;
            }

            CurrentUserId = user.Id;

            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
        catch (Exception ex)
        {
            await MessageBoxHelper.ShowMessage("Ошибка базы данных", $"Не удалось подключиться к базе данных:\n{ex.Message}", this);
        }
    }

    private async void RegButton_Click_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var register = new Reg();
        register.Show();
        this.Close();
    }
}