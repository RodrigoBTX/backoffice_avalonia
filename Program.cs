using Avalonia;
using Avalonia.ReactiveUI; 
using System;
using ReactiveUI;

namespace BackofficeApp
{
    internal class Program
    {
        // Ponto de entrada da aplicação.
        [STAThread]
        public static void Main(string[] args)
        {
            BuildAvaloniaApp()
                .StartWithClassicDesktopLifetime(args);
        }

        // Configuração da aplicação Avalonia
        public static AppBuilder BuildAvaloniaApp()
            => AppBuilder.Configure<App>()
                .UsePlatformDetect()
                .LogToTrace()
                .UseReactiveUI() // IMPORTANT: Garantir que o ReactiveUI é usado no setup.
                // Garantir que o ReactiveUI sabe qual é o Main UI Thread.
                .AfterSetup(_ =>
                {
                    // Define o Scheduler principal do ReactiveUI para usar o Dispatcher do Avalonia
                    // Isto resolve o "Call from invalid thread" nos ReactiveCommands.
                    RxApp.MainThreadScheduler = AvaloniaScheduler.Instance;
                });
    }
}