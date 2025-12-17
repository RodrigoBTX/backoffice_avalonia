using BackofficeApp.Data;
using BackofficeApp.Models;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using System;
using System.Collections.ObjectModel;
using System.Data;
using System.Reactive;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Reactive.Linq;

namespace BackofficeApp.ViewModels
{
    public class ParametrosViewModel : ViewModelBase
    {
        private readonly BackofficeDbContext _db;

        public ObservableCollection<Parametro> Parametros { get; } = new();

        [Reactive] public Parametro? ParametroSelecionado { get; set; }
        [Reactive] public Parametro? ParametroEmEdicao { get; set; }
        [Reactive] public bool IsEditing { get; set; } = false;

        public ReactiveCommand<Unit, Unit> RefreshCommand { get; }
        public ReactiveCommand<Unit, Unit> GuardarCommand { get; }
        public ReactiveCommand<Unit, Unit> CancelarEdicaoCommand { get; }

        [Reactive] public string AppStamp { get; set; } = "AMIT";
        [Reactive] public string DeviceStamp { get; set; } = "DEVICE1";

        public ParametrosViewModel(BackofficeDbContext db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));

            RefreshCommand = ReactiveCommand.CreateFromTask(
                () => RefreshAsync(),
                outputScheduler: RxApp.MainThreadScheduler
            );

            CancelarEdicaoCommand = ReactiveCommand.Create(() =>
            {
                IsEditing = false;
                return Unit.Default;
            });

            GuardarCommand = ReactiveCommand.CreateFromTask(GuardarAsyncPlaceholder);

            this.WhenAnyValue(x => x.ParametroSelecionado)
                .Where(p => p != null && !IsEditing)
                .Subscribe(p =>
                {
                    ParametroEmEdicao = p!.CloneParametro();
                    IsEditing = true;
                });

            RefreshCommand.Execute(Unit.Default).Subscribe();
        }

        private async Task<Unit> RefreshAsync()
        {
            Parametros.Clear();

            try
            {
                var dt = await Task.Run(() => _db.ExecDataTable(
                    "sp_get_params",
                    new SqlParameter("@app_stamp", AppStamp),
                    new SqlParameter("@device_stamp", DeviceStamp)
                ));

                foreach (DataRow r in dt.Rows)
                {
                    Parametros.Add(new Parametro
                    {
                        Nome = r.Field<string>("str_nome") ?? "",
                        Id = r.Field<string>("str_id") ?? "",
                        Tipo = r.Field<int?>("int_tipo") ?? 0,
                        AppStamp = r.Field<string>("str_stamp_app") ?? "",
                        SettingStamp = r.Field<string>("str_stamp_setting") ?? "",
                        NovoValor = "Valor Atual (Ainda a ser implementado)"
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao carregar parâmetros: {ex.Message}");
            }

            return Unit.Default;
        }

        private Task<Unit> GuardarAsyncPlaceholder()
        {
            Console.WriteLine("Aviso: Guardar Parâmetros está temporariamente desativado para resolver erro de compilação.");
            IsEditing = false;
            return Task.FromResult(Unit.Default);
        }
    }
}
