using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using KvalikAvalonia.Data;
using KvalikAvalonia.Helpers;
using System;
using System.Linq;

namespace KvalikAvalonia;

public partial class ItemsPage : UserControl
{
    public ItemsPage()
    {
        InitializeComponent();
        UpdateDataGrid();
    }

    private void UpdateDataGrid()
    {
        DataGridItems.ItemsSource = App.dbContext.Items.ToList().OrderBy(x => x.Id);
    }

    private async void RemoveButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var selectedItem = DataGridItems.SelectedItem as Item;
        if (selectedItem == null)
        {
            await MessageBoxHelper.ShowMessage("Ошибка", "Выберите товар для удаления", this.VisualRoot as Window);
            return;
        }

        // Подтверждение удаления
        var result = await MessageBoxHelper.ShowConfirmation(
            "Подтверждение удаления",
            $"Вы уверены, что хотите удалить товар '{selectedItem.Name}'?",
            this.VisualRoot as Window
        );

        if (!result) return;

        try
        {
            App.dbContext.Items.Remove(selectedItem);
            App.dbContext.SaveChanges();
            UpdateDataGrid();
            await MessageBoxHelper.ShowMessage("Успех", "Товар успешно удален", this.VisualRoot as Window);
        }
        catch (Exception ex)
        {
            await MessageBoxHelper.ShowMessage("Ошибка", $"Не удалось удалить товар:\n{ex.Message}", this.VisualRoot as Window);
        }
    }

    private async void AddButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var parent = this.VisualRoot as Window;
        var add = new AddEditItem();
        await add.ShowDialog(parent);

        UpdateDataGrid();
    }

    private async void DataGrid_DoubleTapped(object? sender, Avalonia.Input.TappedEventArgs e)
    {
        var selectedItem = DataGridItems.SelectedItem as Item;
        if (selectedItem == null) return;

        var parent = this.VisualRoot as Window;
        var editor = new AddEditItem(selectedItem);
        await editor.ShowDialog(parent);
        UpdateDataGrid();
    }

    private void Button_Click_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is Item selectedItem)
        {
            var newItemToBusket = new Busket()
            {
                IdItem = selectedItem.Id,
                IdUser = Auth.CurrentUserId
            };
            App.dbContext.Buskets.Add(newItemToBusket);
            App.dbContext.SaveChanges();

        }
    }
}