using Avalonia.Controls;
using BackofficeApp.ViewModels;
using BackofficeApp.Data;

namespace BackofficeApp.Views
{
    public partial class MainWindow : Window
    {
        // Construtor Vazio (ADICIONADO)
        // Necessário para o compilador XAML e design mode.
        public MainWindow()
        {
            InitializeComponent();
        }

        // Construtor Existente (Corrigido para usar o construtor vazio)
        // Usado no App.axaml.cs para injetar o contexto da base de dados.
        public MainWindow(BackofficeDbContext db) : this()
        {
            // O InitializeComponent() é chamado no construtor vazio.
            DataContext = new MainWindowViewModel(db);
        }
    }
}