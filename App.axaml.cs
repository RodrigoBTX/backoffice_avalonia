using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using BackofficeApp.Views;
using BackofficeApp.ViewModels;
using BackofficeApp.Config;
using BackofficeApp.Data;
using BackofficeApp.Services;
using System;
using System.Threading.Tasks;

namespace BackofficeApp
{
    public partial class App : Avalonia.Application
    {
        private ConfigService _configService = new ConfigService();
        
        private BackofficeDbContext? _dbContext = null;

        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public override async void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                bool configurationSuccessful = false;

                // Tenta carregar e testar a configuração existente.
                // Se for bem-sucedido, _dbContext fica preenchido.
                if (TryTestAndLoadDatabase())
                {
                    configurationSuccessful = true;
                }

                // Se a ligação falhar, mostra a janela de configuração.
                if (!configurationSuccessful)
                {
                    configurationSuccessful = await ShowConfigWindowAsync();

                    // Se o utilizador guardou com sucesso, precisamos de carregar a configuração 
                    // recentemente guardada e instanciar o _dbContext (SEM re-testar a conexão).
                    if (configurationSuccessful)
                    {
                        configurationSuccessful = TryLoadDatabaseContext();
                    }
                }

                // Verifica o resultado final e avança
                if (configurationSuccessful)
                {
                    if (_dbContext != null)
                    {
                        // Lança a janela principal
                        desktop.MainWindow = new MainWindow(_dbContext);
                    }
                    else
                    {
                        // Caso de segurança: se o contexto não foi carregado
                        configurationSuccessful = false;
                    }
                }

                if (!configurationSuccessful)
                {
                    // O utilizador cancelou ou a configuração/carregamento final falhou.
                    desktop.Shutdown();
                }
            }

            base.OnFrameworkInitializationCompleted();
        }
       
        /// Tenta carregar a configuração, instanciar o DBContext E TESTAR A CONEXÃO.
        /// Usado APENAS para o teste inicial (ao iniciar a App).

        private bool TryTestAndLoadDatabase()
        {
            if (!_configService.ConfigExists())
            {
                return false;
            }

            try
            {
                var cfg = _configService.Load();
                _dbContext = new BackofficeDbContext(cfg.BuildConnectionString());

                if (_dbContext.TestConnection(out var err))
                {
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao inicializar DB: {ex.Message}");
                return false;
            }
        }

        /// Tenta carregar a configuração guardada e instanciar o DBContext (SEM TESTE).
        /// Usado APENAS após a ConfigWindow fechar para carregar o contexto recém-guardado.
        private bool TryLoadDatabaseContext()
        {
            if (!_configService.ConfigExists())
            {
                return false;
            }

            try
            {
                var cfg = _configService.Load();
                // Apenas instancia o _dbContext, confiando que o teste foi feito na ConfigWindow.
                _dbContext = new BackofficeDbContext(cfg.BuildConnectionString());
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao carregar DB Context após Save: {ex.Message}");
                return false;
            }
        }

        /// Mostra a janela de configuração e espera assincronamente pelo seu fecho.
        private Task<bool> ShowConfigWindowAsync()
        {
            var configWindow = new ConfigWindow();
            var configViewModel = new ConfigViewModel(_configService, configWindow);
            configWindow.DataContext = configViewModel;

            var tcs = new TaskCompletionSource<bool>();

            // Assina o evento Closed.
            configWindow.Closed += (sender, args) =>
            {
                // Define o resultado da Task com base no ConfigurationSuccessful
                tcs.SetResult(configViewModel.ConfigurationSuccessful == true);
            };

            // Mostra a janela (não modal)
            configWindow.Show();

            return tcs.Task;
        }
    }
}