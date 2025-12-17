using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace BackofficeApp.Views
{
    public partial class ConfigWindow : Window
    {
        public ConfigWindow()
        {
            InitializeComponent();
        }

        private void InitializeComponent() => AvaloniaXamlLoader.Load(this);
    }
}
