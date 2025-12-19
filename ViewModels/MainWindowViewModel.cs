using BackofficeApp.Data;
using BackofficeApp.Services;
using BackofficeApp.Views;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using ReactiveUI;
using System;
using System.Reactive;
using System.Threading.Tasks;

namespace BackofficeApp.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly BackofficeDbContext _db;

        private ViewModelBase? _vistaAtual;
        public ViewModelBase? VistaAtual
        {
            get => _vistaAtual;
            set => this.RaiseAndSetIfChanged(ref _vistaAtual, value);
        }

        public ReactiveCommand<Unit, Unit> AbrirDashboardCommand { get; }
        public ReactiveCommand<Unit, Unit> AbrirUtilizadoresCommand { get; }
        public ReactiveCommand<Unit, Unit> AbrirSetoresCommand { get; }
        public ReactiveCommand<Unit, Unit> AbrirDispositivosCommand { get; }
        public ReactiveCommand<Unit, Unit> AbrirParametrosCommand { get; }
        public ReactiveCommand<Unit, Unit> AbrirConfiguracaoCommand { get; }
        public ReactiveCommand<Unit, Unit> LogoutCommand { get; }

        public MainWindowViewModel(BackofficeDbContext db)
        {
            _db = db;

            // 1. Definir primeiro os comandos de navegação
            AbrirDashboardCommand = ReactiveCommand.Create(() => {
                VistaAtual = new DashboardViewModel(_db, AbrirUtilizadoresCommand, AbrirSetoresCommand, AbrirDispositivosCommand, AbrirParametrosCommand);
                return Unit.Default;
            });

            // Navegação entre ViewModels (Páginas)
            // AbrirDashboardCommand = ReactiveCommand.Create(() => { VistaAtual = new DashboardViewModel(_db); return Unit.Default; });
            AbrirUtilizadoresCommand = ReactiveCommand.Create(() => { VistaAtual = new UtilizadoresViewModel(_db); return Unit.Default; });
            AbrirSetoresCommand = ReactiveCommand.Create(() => { VistaAtual = new SetoresViewModel(_db); return Unit.Default; });
            AbrirDispositivosCommand = ReactiveCommand.Create(() => { VistaAtual = new DispositivosViewModel(_db); return Unit.Default; });
            AbrirParametrosCommand = ReactiveCommand.Create(() => { VistaAtual = new ParametrosViewModel(_db); return Unit.Default; });


            

            // Abrir Janela de Configuração (Pop-up Modal)
            AbrirConfiguracaoCommand = ReactiveCommand.CreateFromTask(async () =>
            {
                // Se der erro aqui, verifique se o nome é ConfigWindow ou ConfigView
                var configWindow = new ConfigWindow();
                var configService = new ConfigService();

                var vm = new ConfigViewModel(configService, configWindow);
                configWindow.DataContext = vm;

                if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
                {
                    await configWindow.ShowDialog(desktop.MainWindow);
                }
            });

            LogoutCommand = ReactiveCommand.Create(() => Environment.Exit(0));


            AbrirDashboardCommand.Execute().Subscribe();
            //VistaAtual = new DashboardViewModel(_db);
        }
    }
}