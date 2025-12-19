using BackofficeApp.Data;
using BackofficeApp.Models;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading.Tasks;

namespace BackofficeApp.ViewModels
{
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

        // Helpers de validação para a UI
        private readonly ObservableAsPropertyHelper<bool> _canSave;
        public bool CanSave => _canSave.Value;

        private readonly ObservableAsPropertyHelper<bool> _canDelete;
        public bool CanDelete => _canDelete.Value;

        public UtilizadoresViewModel(BackofficeDbContext dbContext)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));

            // 1. Definição das condições (Observables)
            var isUserSelected = this.WhenAnyValue(x => x.SelectedUser)
                .Select(u => u != null);

            var isEditingValid = this.WhenAnyValue(x => x.UtilizadorEmEdicao)
                .Select(u => u != null && !string.IsNullOrWhiteSpace(u.Nome) && !string.IsNullOrWhiteSpace(u.Login));

            // 2. Inicialização dos Helpers ANTES dos comandos
            _canSave = isEditingValid.ToProperty(this, x => x.CanSave);
            _canDelete = isUserSelected.ToProperty(this, x => x.CanDelete);

            // 3. Criação dos Comandos
            LoadUsersCommand = ReactiveCommand.CreateFromTask(LoadUsers);
            NewUserCommand = ReactiveCommand.Create(NewUser);

            // Passamos os Observables de condição diretamente para os comandos
            SaveUserCommand = ReactiveCommand.CreateFromTask(SaveUser, isEditingValid);
            CancelEditCommand = ReactiveCommand.Create(CancelEdit);
            DeleteUserCommand = ReactiveCommand.CreateFromTask(DeleteUser, isUserSelected);

            // 4. Observar a seleção para iniciar a edição
            this.WhenAnyValue(x => x.SelectedUser)
                .Where(user => user != null) // Removemos a trava do IsEditing aqui
                .Subscribe(user =>
                {
                    // Se mudarmos de utilizador, atualizamos o formulário
                    SelectUserForEditing(user!);
                });

            // 5. CORREÇÃO DA NAVEGAÇÃO: Carregar dados sem bloquear o construtor
            // Em vez de .Execute().Subscribe(), usamos Task.Run para não travar a UI Thread
            //Task.Run(async () => await LoadUsers());

            Avalonia.Threading.Dispatcher.UIThread.Post(async () => await LoadUsers(), Avalonia.Threading.DispatcherPriority.Background);
        }

        // --- MÉTODOS DE AÇÃO ---

        private async Task LoadUsers()
        {
            if (IsBusy) return;
            IsBusy = true;
            StatusMessage = "A carregar utilizadores...";

            try
            {
                var usersFromDb = await Task.Run(() => _dbContext.GetUsers());
                var sortedUsers = usersFromDb.OrderBy(u => u.Nome).ToList();

                await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
                {
                    Users.Clear();
                    foreach (var user in sortedUsers)
                    {
                        Users.Add(user);
                    }
                });

                StatusMessage = $"{Users.Count} utilizadores carregados.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Erro ao carregar: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void NewUser()
        {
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
            if (UtilizadorEmEdicao == null) return;

            IsBusy = true;
            StatusMessage = UtilizadorEmEdicao.IsNew ? "A criar utilizador..." : "A guardar alterações...";

            try
            {
                if (UtilizadorEmEdicao.IsNew && string.IsNullOrWhiteSpace(UtilizadorEmEdicao.NovaPassword))
                {
                    StatusMessage = "Erro: Password obrigatória para novos.";
                    IsBusy = false;
                    return;
                }

                var password = UtilizadorEmEdicao.NovaPassword ?? string.Empty;

                await Task.Run(() => _dbContext.SaveUser(UtilizadorEmEdicao, password));

                // Recarrega a lista
                await LoadUsers();

                IsEditing = false;
                UtilizadorEmEdicao = null;
                StatusMessage = "Utilizador guardado com sucesso!";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Erro ao guardar: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void SelectUserForEditing(Utilizador user)
        {
            UtilizadorEmEdicao = user.CloneUtilizador();
            if (UtilizadorEmEdicao != null)
                UtilizadorEmEdicao.NovaPassword = string.Empty;

            IsEditing = true;
            StatusMessage = $"A editar: {user.Nome}";
        }

        private void CancelEdit()
        {
            UtilizadorEmEdicao = null;
            IsEditing = false;
            SelectedUser = null;
            StatusMessage = "Pronto.";
        }

        private async Task DeleteUser()
        {
            if (SelectedUser == null) return;

            IsBusy = true;
            try
            {
                var stamp = SelectedUser.Stamp;
                await Task.Run(() => _dbContext.DeleteUser(stamp));
                await LoadUsers();

                UtilizadorEmEdicao = null;
                IsEditing = false;
                StatusMessage = "Utilizador eliminado.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Erro ao eliminar: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}