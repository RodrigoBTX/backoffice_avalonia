// BackofficeApp/ViewModels/LoginViewModel.cs
using Avalonia.Controls;
using BackofficeApp.Services;
using ReactiveUI;
using System.Reactive;
using System.Threading.Tasks;

namespace BackofficeApp.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        private readonly AuthenticationService _auth;
        private readonly Window _window;

        private string _username = "";
        public string Username { get => _username; set => this.RaiseAndSetIfChanged(ref _username, value); }

        private string _password = "";
        public string Password { get => _password; set => this.RaiseAndSetIfChanged(ref _password, value); }

        private string _errorMessage = "";
        public string ErrorMessage { get => _errorMessage; set => this.RaiseAndSetIfChanged(ref _errorMessage, value); }

        public ReactiveCommand<Unit, Unit> LoginCommand { get; }
        public ReactiveCommand<Unit, Unit> CancelCommand { get; }

        public LoginViewModel(AuthenticationService auth, Window window)
        {
            _auth = auth;
            _window = window;
            LoginCommand = ReactiveCommand.CreateFromTask(LoginAsync);
            CancelCommand = ReactiveCommand.Create(() => _window.Close());
        }

        private async Task LoginAsync()
        {
            ErrorMessage = "";
            var ok = await _auth.LoginAsync(Username, Password);
            if (!ok)
            {
                ErrorMessage = "Credenciais inválidas";
                return;
            }
            _window.Close();
        }
    }
}
