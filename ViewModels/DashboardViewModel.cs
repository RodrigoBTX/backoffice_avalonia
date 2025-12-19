using BackofficeApp.Data;
using BackofficeApp.Models;
using ReactiveUI;
using System;
using System.Collections.ObjectModel;
using System.Data;
using System.Reactive;

namespace BackofficeApp.ViewModels
{
    public class DashboardViewModel : ViewModelBase
    {
        private readonly BackofficeDbContext _db;

        // --- Propriedades dos Contadores ---
        private int _totalUtilizadores;
        public int TotalUtilizadores
        {
            get => _totalUtilizadores;
            set => this.RaiseAndSetIfChanged(ref _totalUtilizadores, value);
        }

        private int _totalSetores;
        public int TotalSetores
        {
            get => _totalSetores;
            set => this.RaiseAndSetIfChanged(ref _totalSetores, value);
        }

        private int _totalDispositivos;
        public int TotalDispositivos
        {
            get => _totalDispositivos;
            set => this.RaiseAndSetIfChanged(ref _totalDispositivos, value);
        }

        private int _totalParametros;
        public int TotalParametros
        {
            get => _totalParametros;
            set => this.RaiseAndSetIfChanged(ref _totalParametros, value);
        }

        // --- Comandos ---
        public ReactiveCommand<Unit, Unit> RefreshCommand { get; }

        // Comandos de navegação que virão do MainWindowViewModel
        public ReactiveCommand<Unit, Unit>? IrParaUtilizadores { get; }
        public ReactiveCommand<Unit, Unit>? IrParaSetores { get; }
        public ReactiveCommand<Unit, Unit>? IrParaDispositivos { get; }
        public ReactiveCommand<Unit, Unit>? IrParaParametros { get; }

        // --- Construtor ---
        public DashboardViewModel(
            BackofficeDbContext db,
            ReactiveCommand<Unit, Unit>? navUsers = null,
            ReactiveCommand<Unit, Unit>? navSectors = null,
            ReactiveCommand<Unit, Unit>? navDevices = null,
            ReactiveCommand<Unit, Unit>? navParams = null)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));

            // Inicializa o comando de refresh
            RefreshCommand = ReactiveCommand.Create(Refresh);

            // Atribui os comandos de navegação recebidos
            IrParaUtilizadores = navUsers;
            IrParaSetores = navSectors;
            IrParaDispositivos = navDevices;
            IrParaParametros = navParams;

            // Carrega os dados logo ao abrir
            Refresh();
        }

        // --- Lógica de Dados ---
        private void Refresh()
        {
            try
            {
                // Executa a tua Stored Procedure
                var dt = _db.ExecDataTable("sp_Get_DashboardCounts");

                if (dt != null && dt.Rows.Count > 0)
                {
                    var r = dt.Rows[0];

                    TotalUtilizadores = SafeInt(r, "TotalUtilizadores");
                    TotalSetores = SafeInt(r, "TotalSetores");
                    TotalDispositivos = SafeInt(r, "TotalDispositivos");
                    TotalParametros = SafeInt(r, "TotalParametros");
                }
            }
            catch (Exception ex)
            {
                // Em caso de erro, garante que os contadores não ficam com lixo
                TotalUtilizadores = 0;
                TotalSetores = 0;
                TotalDispositivos = 0;
                TotalParametros = 0;

                // Opcional: Logar o erro ex.Message
                System.Diagnostics.Debug.WriteLine($"Erro no Dashboard: {ex.Message}");
            }
        }

        // Método auxiliar para conversão segura
        private int SafeInt(DataRow row, string column)
        {
            return row.Table.Columns.Contains(column) && row[column] != DBNull.Value
                ? Convert.ToInt32(row[column])
                : 0;
        }
    }
}