using BackofficeApp.Data;
using BackofficeApp.Models;
using ReactiveUI;
using System;
using System.Collections.ObjectModel;
using System.Data;
using System.Reactive;

namespace BackofficeApp.ViewModels
{
    public class DispositivosViewModel : ViewModelBase
    {
        private readonly BackofficeDbContext _db;

        public ObservableCollection<Dispositivo> Dispositivos { get; } = new();

        public ReactiveCommand<Unit, Unit> RefreshCommand { get; }

        public DispositivosViewModel(BackofficeDbContext db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));

            RefreshCommand = ReactiveCommand.Create(Refresh);

            Refresh();
        }

        private void Refresh()
        {
            Dispositivos.Clear();

            try
            {
                var dt = _db.ExecDataTable("sp_get_devices");

                foreach (DataRow r in dt.Rows)
                {
                    var d = new Dispositivo
                    {
                        DevStamp = r.Table.Columns.Contains("str_devstamp") && r["str_devstamp"] != DBNull.Value
                            ? r["str_devstamp"].ToString()!
                            : "",

                        Nome = r.Table.Columns.Contains("str_name") && r["str_name"] != DBNull.Value
                            ? r["str_name"].ToString()!
                            : "",

                        DeviceId = r.Table.Columns.Contains("str_id") && r["str_id"] != DBNull.Value
                            ? r["str_id"].ToString()!
                            : "",

                        Serial = r.Table.Columns.Contains("str_serial") && r["str_serial"] != DBNull.Value
                            ? r["str_serial"].ToString()!
                            : ""
                    };

                    Dispositivos.Add(d);
                }
            }
            catch
            {
                // Se falhar deixa a lista vazia e não crasha a app
            }
        }
    }
}
