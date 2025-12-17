using BackofficeApp.Data;
using BackofficeApp.Models;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;
using System.Reactive.Linq; // CRUCIAL para Select, Where, e Cast
using System.Threading.Tasks;

namespace BackofficeApp.ViewModels
{
    /// <summary>
    /// ViewModel para gerir a lista e edição de utilizadores.
    /// </summary>
    public class UtilizadoresViewModel : ViewModelBase
    {
        private readonly BackofficeDbContext _dbContext;

        // --- Coleção de Dados ---
        [Reactive] public ObservableCollection<Utilizador> Users { get; set; } = new ObservableCollection<Utilizador>();
        [Reactive] public Utilizador? SelectedUser { get; set; }

        // --- Edição e Estado ---
        [Reactive] public Utilizador? UtilizadorEmEdicao { get; set; }
        [Reactive] public bool IsEditing { get; set; } = false;
        [Reactive] public string StatusMessage { get; set; } = "Pronto.";
        [Reactive] public bool IsBusy { get; set; } = false;

        // --- Comandos ---
        public ReactiveCommand<Unit, Unit> LoadUsersCommand { get; }
        public ReactiveCommand<Unit, Unit> NewUserCommand { get; }
        public ReactiveCommand<Unit, Unit> SaveUserCommand { get; }
        public ReactiveCommand<Unit, Unit> CancelEditCommand { get; }
        public ReactiveCommand<Unit, Unit> DeleteUserCommand { get; }

        private readonly ObservableAsPropertyHelper<bool> _canSave;
        public bool CanSave => _canSave.Value;

        private readonly ObservableAsPropertyHelper<bool> _canDelete;
        public bool CanDelete => _canDelete.Value;


        public UtilizadoresViewModel(BackofficeDbContext dbContext)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));

            // Definição das condições para os comandos
            var isUserSelected = this.WhenAnyValue(x => x.SelectedUser).Select(u => u != null);

            var isEditingValid = this.WhenAnyValue(x => x.UtilizadorEmEdicao)
                .Select(u => u != null && !string.IsNullOrWhiteSpace(u.Nome) && !string.IsNullOrWhiteSpace(u.Login));

            _canSave = isEditingValid.ToProperty(this, x => x.CanSave);
            _canDelete = isUserSelected.ToProperty(this, x => x.CanDelete);

            // Criação dos Comandos
            LoadUsersCommand = ReactiveCommand.CreateFromTask(LoadUsers);
            NewUserCommand = ReactiveCommand.Create(NewUser);
            SaveUserCommand = ReactiveCommand.CreateFromTask(SaveUser, isEditingValid);
            CancelEditCommand = ReactiveCommand.Create(CancelEdit);
            DeleteUserCommand = ReactiveCommand.CreateFromTask(DeleteUser, isUserSelected);

            // FIX ESSENCIAL: Observa a seleção para iniciar a edição
            // 1. Where(user => user != null && !IsEditing) - Garante que só processa seleções válidas e não em loop.
            // 2. .Cast<Utilizador>() - Resolve o warning CS8622 e o problema de "não fazer nada", 
            //    garantindo que o delegate SelectUserForEditing recebe um Utilizador não nulo.
            this.WhenAnyValue(x => x.SelectedUser)
                .Where(user => user != null && !IsEditing)
                // Usamos o '!' para dizer ao compilador que garantimos que não é nulo devido ao Where acima
                .Select(user => user!)
                .Subscribe(SelectUserForEditing);

            // Inicia o carregamento dos utilizadores
            LoadUsersCommand.Execute().Subscribe();
        }

        private async Task LoadUsers()
        {
            IsBusy = true;
            StatusMessage = "A carregar utilizadores...";

            try
            {
                // Simulação de acesso a dados no thread de background
                var usersFromDb = await Task.Run(() => _dbContext.GetUsers());

                Users.Clear();
                foreach (var user in usersFromDb.OrderBy(u => u.Nome))
                {
                    Users.Add(user);
                }

                StatusMessage = $"{Users.Count} utilizadores carregados.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Erro ao carregar utilizadores: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void NewUser()
        {
            // Começa a editar um novo utilizador
            UtilizadorEmEdicao = new Utilizador
            {
                Nome = "Novo Utilizador",
                Login = string.Empty,
                Iniciais = "USR",
                Pin = 0,
                IsAdmin = false,
                IsBackoffice = true,
                IsWorker = false
            };
            IsEditing = true;
            SelectedUser = null;
            StatusMessage = "A criar novo utilizador...";
        }

        private async Task SaveUser()
        {
            if (UtilizadorEmEdicao == null || !CanSave) return;

            IsBusy = true;
            StatusMessage = UtilizadorEmEdicao.IsNew ? "A criar utilizador..." : "A guardar alterações...";

            try
            {
                if (UtilizadorEmEdicao.IsNew && string.IsNullOrWhiteSpace(UtilizadorEmEdicao.NovaPassword))
                {
                    StatusMessage = "Erro: A password é obrigatória para novos utilizadores.";
                    return;
                }

                var hashedPasswordBase64 = string.IsNullOrWhiteSpace(UtilizadorEmEdicao.NovaPassword)
                    ? string.Empty
                    : UtilizadorEmEdicao.NovaPassword;

                await Task.Run(() => _dbContext.SaveUser(UtilizadorEmEdicao, hashedPasswordBase64));

                await LoadUsers();

                IsEditing = false;

                var updatedUser = Users.FirstOrDefault(u => u.Login == UtilizadorEmEdicao?.Login);
                SelectedUser = updatedUser;

                UtilizadorEmEdicao = null;
                StatusMessage = "Utilizador guardado com sucesso!";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Erro ao guardar utilizador: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void SelectUserForEditing(Utilizador user)
        {
            // Usa o método de extensão seguro.
            UtilizadorEmEdicao = user.CloneUtilizador();

            if (UtilizadorEmEdicao != null)
                UtilizadorEmEdicao.NovaPassword = string.Empty;

            IsEditing = true;
            StatusMessage = $"A editar utilizador: {user.Nome}";
        }


        private void CancelEdit()
        {
            UtilizadorEmEdicao = null;
            IsEditing = false;
            SelectedUser = null;
            StatusMessage = "Edição cancelada.";
        }

        private async Task DeleteUser()
        {
            if (SelectedUser == null) return;

            IsBusy = true;
            StatusMessage = $"A eliminar utilizador: {SelectedUser.Nome}...";

            try
            {
                var userToDelete = SelectedUser;

                await Task.Run(() => _dbContext.DeleteUser(userToDelete.Stamp));

                await LoadUsers();

                UtilizadorEmEdicao = null;
                IsEditing = false;
                StatusMessage = $"Utilizador {userToDelete.Nome} eliminado com sucesso!";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Erro ao eliminar utilizador: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}