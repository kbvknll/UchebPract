using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using KvalikAvalonia.Data;
using KvalikAvalonia.Helpers;
using System;
using System.Linq;
using System.Xml.Linq;

namespace KvalikAvalonia;

public partial class AddEditItem : Window
{
    private Item? _item;

    public AddEditItem()
    {
        InitializeComponent();
        LoadUsers(); // Загружаем список пользователей
    }

    public AddEditItem(Item? item = null)
    {
        InitializeComponent();
        _item = item;

        LoadUsers(); // Загружаем список пользователей

        if (_item != null)
        {
            tbName.Text = _item.Name;
            tbDescription.Text = _item.Description;
            tbPrice.Text = _item.Price.ToString();

            // Устанавливаем выбранного пользователя
            if (_item.IdUser.HasValue)
            {
                // Находим пользователя по Id в списке пользователей
                var selectedUser = cbUser.Items
                    .Cast<User>()
                    .FirstOrDefault(u => u.Id == _item.IdUser.Value);

                if (selectedUser != null)
                {
                    cbUser.SelectedItem = selectedUser;
                }
            }
        }
    }

    // Метод для загрузки пользователей в ComboBox
    private void LoadUsers()
    {
        try
        {
            // Получаем всех пользователей из базы данных
            var users = App.dbContext.Users.ToList();

            // Устанавливаем источник данных для ComboBox
            cbUser.ItemsSource = users;

            // Если это Avalonia 11+, используйте привязку для отображения
            // Avalonia 11+ автоматически использует ToString() или DisplayMemberPath
        }
        catch (Exception ex)
        {
            // В реальном приложении лучше показать сообщение об ошибке
            Console.WriteLine($"Ошибка загрузки пользователей: {ex.Message}");
        }
    }

    private async void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var name = tbName.Text?.Trim();
        var description = tbDescription.Text?.Trim();
        var priceText = tbPrice.Text?.Trim();

        // Простая валидация
        if (string.IsNullOrEmpty(name))
        {
            await MessageBoxHelper.ShowMessage("Ошибка", "Введите название товара", this);
            return;
        }

        if (string.IsNullOrEmpty(description))
        {
            await MessageBoxHelper.ShowMessage("Ошибка", "Введите описание товара", this);
            return;
        }

        if (!decimal.TryParse(priceText, out decimal price) || price <= 0)
        {
            await MessageBoxHelper.ShowMessage("Ошибка", "Введите корректную цену (положительное число)", this);
            return;
        }

        try
        {
            var selectedUser = cbUser.SelectedItem as User;

            if (_item == null)
            {
                // Проверка на дубликат при создании
                var existingItem = App.dbContext.Items.FirstOrDefault(i => i.Name == name);
                if (existingItem != null)
                {
                    await MessageBoxHelper.ShowMessage("Ошибка", "Товар с таким названием уже существует", this);
                    return;
                }

                var newItem = new Item()
                {
                    Name = name,
                    Description = description,
                    Price = price,
                    IdUser = selectedUser?.Id
                };

                App.dbContext.Items.Add(newItem);
            }
            else
            {
                // Проверка на дубликат при редактировании (кроме себя)
                var existingItem = App.dbContext.Items.FirstOrDefault(i => i.Name == name && i.Id != _item.Id);
                if (existingItem != null)
                {
                    await MessageBoxHelper.ShowMessage("Ошибка", "Товар с таким названием уже существует", this);
                    return;
                }

                _item.Name = name;
                _item.Description = description;
                _item.Price = price;
                _item.IdUser = selectedUser?.Id;
                App.dbContext.Items.Update(_item);
            }

            App.dbContext.SaveChanges();
            this.Close();
        }
        catch (Exception ex)
        {
            await MessageBoxHelper.ShowMessage("Ошибка сохранения", $"Не удалось сохранить товар:\n{ex.Message}", this);
        }
    }
}