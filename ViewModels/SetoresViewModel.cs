using BackofficeApp.Data;
using BackofficeApp.Models;
using ReactiveUI;
using System;
using System.Collections.ObjectModel;
using System.Data;
using System.Reactive;

namespace BackofficeApp.ViewModels
{
    public class SetoresViewModel : ViewModelBase
    {
        private readonly BackofficeDbContext _db;

        public ObservableCollection<Setor> Setores { get; } = new();

        public ReactiveCommand<Unit, Unit> RefreshCommand { get; }

        public SetoresViewModel(BackofficeDbContext db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));

            RefreshCommand = ReactiveCommand.Create(Refresh);

            Refresh();
        }

        private void Refresh()
        {
            Setores.Clear();

            try
            {
                var dt = _db.ExecDataTable("sp_get_workcenters");

                foreach (DataRow r in dt.Rows)
                {
                    var s = new Setor
                    {
                        Nome = r.Table.Columns.Contains("str_name") && r["str_name"] != DBNull.Value
                            ? r["str_name"].ToString()!
                            : "",

                        Ordem = r.Table.Columns.Contains("int_order") && r["int_order"] != DBNull.Value
                            ? Convert.ToInt32(r["int_order"])
                            : 0
                    };

                    Setores.Add(s);
                }
            }
            catch
            {
                // falha silenciosa
            }
        }
    }
}
