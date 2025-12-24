using Avalonia.Controls;

namespace KvalikAvalonia.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainControl.Content = new MainContentControl();
        }
    }
}