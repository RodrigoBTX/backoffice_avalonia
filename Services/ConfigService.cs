// BackofficeApp/Services/ConfigService.cs
using System;
using System.IO;
using System.Text.Json;
using BackofficeApp.Config;

namespace BackofficeApp.Services
{
    public class ConfigService
    {
        private string ConfigFolder =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "BackofficeApp");

        private string ConfigFile => Path.Combine(ConfigFolder, "config.json");

        public bool ConfigExists() => File.Exists(ConfigFile);
        public bool IsConfigured()
        {
            if (!ConfigExists()) return false;
            try
            {
                var cfg = Load();
                return !string.IsNullOrWhiteSpace(cfg.BuildConnectionString());
            }
            catch { return false; }
        }

        public AppConfig Load()
        {
            if (!ConfigExists())
                throw new FileNotFoundException("Config file not found.");

            var json = File.ReadAllText(ConfigFile);
            return JsonSerializer.Deserialize<AppConfig>(json)!;
        }

        public void Save(AppConfig config)
        {
            if (!Directory.Exists(ConfigFolder)) Directory.CreateDirectory(ConfigFolder);
            var json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(ConfigFile, json);
        }
    }
}
