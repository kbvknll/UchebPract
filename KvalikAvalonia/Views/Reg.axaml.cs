using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using KvalikAvalonia.Data;
using KvalikAvalonia.Helpers;
using KvalikAvalonia.Views;
using System.Linq;
using System;

namespace KvalikAvalonia;

public partial class Reg : Window
{
    public Reg()
    {
        InitializeComponent();
    }

    private async void AuthButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var auth = new Auth();
        auth.Show();
        this.Close();
    }

    private async void RegButton_Click_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var username = tbUsername.Text?.Trim();
        var password = tbPassword.Text;
        var repeatPassword = tbRepeatPassword.Text;

        // Базовая валидация
        if (string.IsNullOrEmpty(username) || username.Length < 3)
        {
            await MessageBoxHelper.ShowMessage("Ошибка", "Имя пользователя должно содержать минимум 3 символа", this);
            return;
        }

        if (string.IsNullOrEmpty(password) || password.Length < 4)
        {
            await MessageBoxHelper.ShowMessage("Ошибка", "Пароль должен содержать минимум 4 символа", this);
            return;
        }

        if (password != repeatPassword)
        {
            await MessageBoxHelper.ShowMessage("Ошибка", "Пароли не совпадают", this);
            return;
        }

        // Проверка уникальности
        var existingUser = App.dbContext.Users.FirstOrDefault(u => u.Username == username);
        if (existingUser != null)
        {
            await MessageBoxHelper.ShowMessage("Ошибка", "Пользователь с таким именем уже существует", this);
            return;
        }

        try
        {
            var newUser = new User()
            {
                Username = username,
                Password = password,
                IdRole = 1
            };

            App.dbContext.Users.Add(newUser);
            App.dbContext.SaveChanges();

            Auth.CurrentUserId = newUser.Id;

            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
        catch (Exception ex)
        {
            await MessageBoxHelper.ShowMessage("Ошибка регистрации", $"Не удалось зарегистрировать пользователя:\n{ex.Message}", this);
        }
    }
}