namespace BackofficeApp.Config
{
    public class AppConfig
    {
        public string Server { get; set; } = "";
        public string Database { get; set; } = "";
        public string User { get; set; } = "";
        public string Password { get; set; } = "";

        public string BuildConnectionString()
        {
            return $"Server={Server};Database={Database};User ID={User};Password={Password};TrustServerCertificate=True;";
        }
    }
}
