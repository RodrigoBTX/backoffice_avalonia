using System;
using System.Text;
using System.Threading.Tasks;
using BackofficeApp.Data;
using BackofficeApp.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BackofficeApp.Services
{
    public class AuthenticationService
    {
        private readonly BackofficeDbContext _db;

        public AuthenticationService(BackofficeDbContext db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        public async Task<bool> LoginAsync(string username, string password)
        {
            // Converte a password para Base64, já que a base armazena assim
            string passwordBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(password));

            // Consulta SQL para buscar o utilizador pelo username
            var query = "SELECT str_name, str_pass, bit_backoffice FROM tbl_users (NOLOCK) WHERE str_name = @username";
            var dtUser = await Task.Run(() => _db.ExecQueryDataTable(query, new SqlParameter("@username", username)));

            if (dtUser.Rows.Count == 0)
                return false; // Utilizador não encontrado

            var row = dtUser.Rows[0];
            var dbPassBase64 = row["str_pass"]?.ToString();

            // Verifica se a password bate e se o bit_backoffice está ativo (== 1)
            bool hasBackofficeAccess = row["bit_backoffice"] != DBNull.Value && Convert.ToBoolean(row["bit_backoffice"]);

            if (dbPassBase64 == passwordBase64 && hasBackofficeAccess)
            {
                // Se quiser, pode popular mais propriedades do utilizador aqui
                LoggedUser = new Utilizador
                {
                    Nome = row["str_name"]?.ToString() ?? string.Empty,
                    // preencha outras propriedades conforme necessário
                };
                return true;
            }

            return false; // Login falhou
        }

        public Utilizador? LoggedUser { get; private set; }

        // Propriedade para verificar se há utilizador autenticado
        public bool IsAuthenticated => LoggedUser != null;
    }
}
