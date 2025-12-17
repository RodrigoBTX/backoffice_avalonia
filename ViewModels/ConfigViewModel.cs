using Avalonia.Controls;
using BackofficeApp.Config;
using BackofficeApp.Data;
using BackofficeApp.Services;
using ReactiveUI;
using System.Reactive;
using System.Reactive.Linq;
using Microsoft.Data.SqlClient;

namespace BackofficeApp.ViewModels
{
    public class ConfigViewModel : ViewModelBase
    {
        private readonly ConfigService _configService;
        private readonly Window _window;

        // Propriedade para indicar o sucesso da configuração ao fechar a janela.
        public bool? ConfigurationSuccessful { get; private set; } = null;

        // --- Propriedades de Formulário ---
        private string _server = "";
        public string Server { get => _server; set => this.RaiseAndSetIfChanged(ref _server, value); }

        private string _database = "";
        public string Database { get => _database; set => this.RaiseAndSetIfChanged(ref _database, value); }

        private string _user = "";
        public string User { get => _user; set => this.RaiseAndSetIfChanged(ref _user, value); }

        private string _password = "";
        public string Password { get => _password; set => this.RaiseAndSetIfChanged(ref _password, value); }

        // --- Propriedades de Estado da UI ---
        private string _errorMessage = "";
        public string ErrorMessage { get => _errorMessage; set => this.RaiseAndSetIfChanged(ref _errorMessage, value); }

        private bool _isConnectionTested = false;
        public bool IsConnectionTested { get => _isConnectionTested; set => this.RaiseAndSetIfChanged(ref _isConnectionTested, value); }

        private string _errorColor = "Red";
        public string ErrorColor { get => _errorColor; set => this.RaiseAndSetIfChanged(ref _errorColor, value); }

        // --- Comandos ---
        public ReactiveCommand<Unit, Unit> TestConnectionCommand { get; }
        public ReactiveCommand<Unit, Unit> SaveCommand { get; }
        public ReactiveCommand<Unit, Unit> CancelCommand { get; }

        private readonly ObservableAsPropertyHelper<bool> _canExecuteCommands;
        public bool CanExecuteCommands => _canExecuteCommands.Value;


        public ConfigViewModel(ConfigService configService, Window window)
        {
            _configService = configService;
            _window = window;

            var canTest = this.WhenAnyValue(
                x => x.Server,
                x => x.Database,
                (s, d) => !string.IsNullOrWhiteSpace(s) && !string.IsNullOrWhiteSpace(d));

            // Fix CS0121: Especifica o valor inicial (false) e deferSubscription (true).
            _canExecuteCommands = canTest.ToProperty(this, x => x.CanExecuteCommands, false, true);


            TestConnectionCommand = ReactiveCommand.Create(TestConnection, canTest);
            SaveCommand = ReactiveCommand.Create(SaveAndClose, this.WhenAnyValue(x => x.IsConnectionTested));
            // O comando Cancelar define a propriedade ConfigurationSuccessful como false.
            CancelCommand = ReactiveCommand.Create(() =>
            {
                ConfigurationSuccessful = false;
                _window.Close();
            });

            // Se a configuração existir, preencha os campos
            if (_configService.ConfigExists())
            {
                try
                {
                    var cfg = _configService.Load();
                    Server = cfg.Server;
                    Database = cfg.Database;
                    User = cfg.User;
                    Password = cfg.Password;
                }
                catch { /* Ignorar erros de carregamento de ficheiro */ }
            }
        }

        private void TestConnection()
        {
            ErrorMessage = "A testar conexão...";
            ErrorColor = "Orange";
            IsConnectionTested = false;

            var cfg = new AppConfig { Server = Server, Database = Database, User = User, Password = Password };
            var db = new BackofficeDbContext(cfg.BuildConnectionString());

            if (db.TestConnection(out var err))
            {
                ErrorMessage = "Conexão bem-sucedida! Pode agora Guardar.";
                ErrorColor = "Green";
                IsConnectionTested = true;
            }
            else
            {
                ErrorMessage = "Falha na Conexão: " + err;
                ErrorColor = "Red";
                IsConnectionTested = false;
            }
        }

        private void SaveAndClose()
        {
            ErrorMessage = "A guardar configuração...";
            ErrorColor = "Blue";

            var cfg = new AppConfig { Server = Server, Database = Database, User = User, Password = Password };
            _configService.Save(cfg);

            // Define a propriedade como sucesso antes de fechar.
            ConfigurationSuccessful = true;
            _window.Close();
        }
    }
}