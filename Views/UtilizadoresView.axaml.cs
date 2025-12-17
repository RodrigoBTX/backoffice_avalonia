using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace BackofficeApp.Views
{
    public partial class UtilizadoresView : UserControl
    {
        public UtilizadoresView()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}
