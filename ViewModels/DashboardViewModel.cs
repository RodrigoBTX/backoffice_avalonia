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

        // --- Propriedades expostas no Dashboard ---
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

        public ReactiveCommand<Unit, Unit> RefreshCommand { get; }

        public DashboardViewModel(BackofficeDbContext db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            RefreshCommand = ReactiveCommand.Create(Refresh);

            Refresh();
        }

        private void Refresh()
        {
            try
            {
                var dt = _db.ExecDataTable("sp_Get_DashboardCounts");

                if (dt.Rows.Count > 0)
                {
                    var r = dt.Rows[0];

                    TotalUtilizadores = SafeInt(r, "TotalUtilizadores");
                    TotalSetores = SafeInt(r, "TotalSetores");
                    TotalDispositivos = SafeInt(r, "TotalDispositivos");
                    TotalParametros = SafeInt(r, "TotalParametros");  // só se existir
                }
            }
            catch
            {
                TotalUtilizadores = 0;
                TotalSetores = 0;
                TotalDispositivos = 0;
                TotalParametros = 0;
            }
        }

        private int SafeInt(DataRow row, string column)
        {
            return row.Table.Columns.Contains(column) && row[column] != DBNull.Value
                ? Convert.ToInt32(row[column])
                : 0;
        }
    }
}
