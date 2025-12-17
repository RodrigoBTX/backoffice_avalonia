using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace BackofficeApp.Views
{
    public partial class DispositivosView : UserControl
    {
        public DispositivosView()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}
