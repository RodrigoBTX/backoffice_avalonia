using BackofficeApp.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace BackofficeApp.Data
{
    /// <summary>
    /// Contexto de Acesso a Dados (DAO) para o Backoffice, utilizando ADO.NET puro.
    /// Contém métodos genéricos de execução e métodos específicos para entidades (CRUD).
    /// </summary>
    public class BackofficeDbContext : IDisposable
    {
        private readonly string _connectionString;

        public BackofficeDbContext(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        // ***************************************************************
        // MÉTODOS GENÉRICOS DE ACESSO A DADOS (Mantidos)
        // ***************************************************************

        public bool TestConnection(out string? error)
        {
            error = null;
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();
                conn.Close();
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Executa um Stored Procedure que devolve dados (DataTable).
        /// </summary>
        public DataTable ExecDataTable(string spName, params SqlParameter[]? parameters)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(spName, conn) { CommandType = CommandType.StoredProcedure };
            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);
            using var da = new SqlDataAdapter(cmd);
            var dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        /// <summary>
        /// Executa uma query SQL T-SQL que devolve dados (DataTable).
        /// </summary>
        public DataTable ExecQueryDataTable(string sql, params SqlParameter[]? parameters)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn) { CommandType = CommandType.Text };
            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);
            using var da = new SqlDataAdapter(cmd);
            var dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        /// <summary>
        /// Executa um Stored Procedure que não devolve dados (INSERT/UPDATE/DELETE).
        /// Retorna o número de linhas afetadas.
        /// </summary>
        public int ExecNonQuery(string spName, params SqlParameter[]? parameters)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(spName, conn) { CommandType = CommandType.StoredProcedure };
            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);
            conn.Open();
            return cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Executa um Stored Procedure que devolve um único valor.
        /// </summary>
        public object? ExecScalar(string spName, params SqlParameter[]? parameters)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(spName, conn) { CommandType = CommandType.StoredProcedure };
            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);
            conn.Open();
            return cmd.ExecuteScalar();
        }

        // ***************************************************************
        // MÉTODOS PRIVADOS DE MAPPER (Helpers para converter DataRow em Modelos)
        // ***************************************************************

        /// <summary>
        /// Mapeia uma DataRow para um objeto Utilizador.
        /// Nota: Os nomes das colunas ('Stamp', 'Nome', etc.) devem corresponder aos nomes reais
        /// devolvidos pelo seu Stored Procedure (ex: sp_get_users).
        /// </summary>
        private Utilizador MapDataRowToUtilizador(DataRow row)
        {
            // Note: Column names must match the actual columns returned by the Stored Procedure.
            return new Utilizador
            {
                // Os campos do SP 'sp_get_users.sql' são: str_userstamp, str_name, str_login, bit_admin, bit_backoffice, bit_worker, int_pin, str_inis
                Stamp = row.Table.Columns.Contains("str_userstamp") && row["str_userstamp"] != DBNull.Value ? row["str_userstamp"].ToString() ?? string.Empty : string.Empty,
                Nome = row.Table.Columns.Contains("str_name") && row["str_name"] != DBNull.Value ? row["str_name"].ToString() ?? string.Empty : string.Empty,
                Login = row.Table.Columns.Contains("str_login") && row["str_login"] != DBNull.Value ? row["str_login"].ToString() ?? string.Empty : string.Empty,
                Iniciais = row.Table.Columns.Contains("str_inis") && row["str_inis"] != DBNull.Value ? row["str_inis"].ToString() ?? string.Empty : string.Empty,
                Pin = row.Table.Columns.Contains("int_pin") && row["int_pin"] != DBNull.Value ? Convert.ToInt32(row["int_pin"]) : 0,
                IsAdmin = row.Table.Columns.Contains("bit_admin") && row["bit_admin"] != DBNull.Value && Convert.ToBoolean(row["bit_admin"]),
                IsBackoffice = row.Table.Columns.Contains("bit_backoffice") && row["bit_backoffice"] != DBNull.Value && Convert.ToBoolean(row["bit_backoffice"]),
                IsWorker = row.Table.Columns.Contains("bit_worker") && row["bit_worker"] != DBNull.Value && Convert.ToBoolean(row["bit_worker"]),
            };
        }

        /// <summary>
        /// Mapeia uma DataRow para um objeto Parametro.
        /// Assume-se que a coluna de valor atual do DB deve ser mapeada para a propriedade 'NovoValor',
        /// pois o modelo 'Parametro' parece ser usado principalmente para edição (ReactiveUI).
        /// </summary>
        private Parametro MapDataRowToParametro(DataRow row)
        {
            // Assume-se que o SP devolve 'Id_Stamp' e a coluna com o valor atual é 'Valor' ou 'str_valor'
            return new Parametro
            {
                Nome = row.Table.Columns.Contains("Nome") && row["Nome"] != DBNull.Value ? row["Nome"].ToString() ?? string.Empty : string.Empty,
                Id = row.Table.Columns.Contains("Id_Stamp") && row["Id_Stamp"] != DBNull.Value ? row["Id_Stamp"].ToString() ?? string.Empty : string.Empty,
                Tipo = row.Table.Columns.Contains("Tipo") && row["Tipo"] != DBNull.Value ? Convert.ToInt32(row["Tipo"]) : 0,
                AppStamp = row.Table.Columns.Contains("AppStamp") && row["AppStamp"] != DBNull.Value ? row["AppStamp"].ToString() ?? string.Empty : string.Empty,
                SettingStamp = row.Table.Columns.Contains("SettingStamp") && row["SettingStamp"] != DBNull.Value ? row["SettingStamp"].ToString() ?? string.Empty : string.Empty,
                // Mapeamos o valor lido do DB para a propriedade de edição 'NovoValor'
                NovoValor = row.Table.Columns.Contains("Valor") && row["Valor"] != DBNull.Value ? row["Valor"].ToString() ?? string.Empty : string.Empty,
            };
        }

        // ***************************************************************
        // IMPLEMENTAÇÃO DOS MÉTODOS DE UTILIZADOR (CRUD)
        // ***************************************************************

        /// <summary>
        /// Salva (insere/atualiza) um Utilizador. (Método Original)
        /// </summary>
        public void SaveUser(Utilizador user, string hashedPasswordBase64)
        {
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@user_stamp", SqlDbType.VarChar, 25) { Value = (object)user.Stamp ?? DBNull.Value },
                new SqlParameter("@name", SqlDbType.VarChar, 50) { Value = (object)user.Nome ?? DBNull.Value },
                new SqlParameter("@login", SqlDbType.VarChar, 50) { Value = (object)user.Login ?? DBNull.Value },
                new SqlParameter("@inis", SqlDbType.VarChar, 5) { Value = (object)user.Iniciais ?? DBNull.Value },
                new SqlParameter("@new_pass", SqlDbType.VarChar, 255) { Value = (object)hashedPasswordBase64 ?? DBNull.Value },
                new SqlParameter("@pin", SqlDbType.Int) { Value = user.Pin },
                new SqlParameter("@admin", SqlDbType.Bit) { Value = user.IsAdmin },
                new SqlParameter("@backoffice", SqlDbType.Bit) { Value = user.IsBackoffice },
                new SqlParameter("@worker", SqlDbType.Bit) { Value = user.IsWorker }
            };

            ExecNonQuery("sp_save_user", parameters.ToArray());
        }

        /// <summary>
        /// Elimina um Utilizador. (Método Original)
        /// </summary>
        public void DeleteUser(string stamp)
        {
            var parameter = new SqlParameter("@user_stamp", SqlDbType.VarChar, 25)
            {
                Value = (object)stamp ?? DBNull.Value
            };

            ExecNonQuery("sp_delete_user", new[] { parameter });
        }

        /// <summary>
        /// Obtém todos os Utilizadores. (Corrigido para GetUsers e SP 'sp_get_users')
        /// Este método resolve o erro CS1061 'GetUsers' não definido.
        /// </summary>
        public List<Utilizador> GetUsers()
        {
            var dt = ExecDataTable("sp_get_users");

            return dt.AsEnumerable()
                     .Select(row => MapDataRowToUtilizador(row))
                     .ToList();
        }

        /// <summary>
        /// Obtém um Utilizador pelo Login. (NOVO)
        /// Assume-se o SP 'sp_get_user_by_login'.
        /// </summary>
        public Utilizador? GetUserByLogin(string login)
        {
            var parameters = new SqlParameter[]
            {
                new SqlParameter("@login", SqlDbType.VarChar, 50) { Value = login }
            };

            var dt = ExecDataTable("sp_get_user_by_login", parameters);

            return dt.AsEnumerable()
                     .Select(row => MapDataRowToUtilizador(row))
                     .FirstOrDefault();
        }

        // ***************************************************************
        // IMPLEMENTAÇÃO DOS MÉTODOS DE PARAMETROS (CRUD)
        // ***************************************************************

        /// <summary>
        /// Chama o sp_save_parametro para inserir ou atualizar um parâmetro. (Método Original)
        /// </summary>
        public void SaveParametro(Parametro parametro)
        {
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@nome", SqlDbType.VarChar, 50) { Value = (object)parametro.Nome ?? DBNull.Value },
                new SqlParameter("@id_stamp", SqlDbType.VarChar, 50) { Value = (object)parametro.Id ?? DBNull.Value },
                new SqlParameter("@tipo", SqlDbType.Int) { Value = parametro.Tipo },
                new SqlParameter("@app_stamp", SqlDbType.VarChar, 25) { Value = (object)parametro.AppStamp ?? DBNull.Value },
                new SqlParameter("@setting_stamp", SqlDbType.VarChar, 25) { Value = (object)parametro.SettingStamp ?? DBNull.Value },
                new SqlParameter("@novo_valor", SqlDbType.VarChar, 255) { Value = (object)parametro.NovoValor ?? DBNull.Value },
            };

            ExecNonQuery("sp_save_parametro", parameters.ToArray());
        }

        /// <summary>
        /// Chama o sp_delete_parametro para eliminar um parâmetro pelo seu SettingStamp. (Método Original)
        /// </summary>
        public void DeleteParametro(string settingStamp)
        {
            var parameter = new SqlParameter("@setting_stamp", SqlDbType.VarChar, 25)
            {
                Value = (object)settingStamp ?? DBNull.Value
            };

            ExecNonQuery("sp_delete_parametro", new[] { parameter });
        }

        /// <summary>
        /// Obtém todos os Parâmetros. (NOVO)
        /// Assume-se o SP 'sp_get_all_parametros' que devolve todas as colunas necessárias.
        /// </summary>
        public List<Parametro> GetAllParametros()
        {
            var dt = ExecDataTable("sp_get_all_parametros");

            return dt.AsEnumerable()
                     .Select(row => MapDataRowToParametro(row))
                     .ToList();
        }

        // ***************************************************************
        // IMPLEMENTAÇÃO DE IDisposable (Mantido)
        // ***************************************************************

        public void Dispose()
        {
            // O uso de 'using var' nos métodos genéricos garante que as conexões são fechadas e descartadas.
            GC.SuppressFinalize(this);
        }
    }
}