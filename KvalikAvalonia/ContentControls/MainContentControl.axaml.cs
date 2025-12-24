using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace KvalikAvalonia;

public partial class MainContentControl : UserControl
{
    public MainContentControl()
    {
        InitializeComponent();
    }

    private void ShowItemsButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        ContentControl.Content = new ItemsPage();
    }
}