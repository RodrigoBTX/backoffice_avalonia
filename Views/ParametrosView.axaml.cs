using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace BackofficeApp.Views
{
    public partial class ParametrosView : UserControl
    {
        public ParametrosView()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}
