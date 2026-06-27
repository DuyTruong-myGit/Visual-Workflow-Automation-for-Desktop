using System;
using System.Windows;
using FlowClick.Core.Interfaces;
using FlowClick.Engine;
using FlowClick.Engine.Persistence;
using FlowClick.Infrastructure.Simulation;
using FlowClick.UI.Logging;
using FlowClick.UI.Services;
using FlowClick.UI.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FlowClick.UI
{
    public partial class App : Application
    {
        public static IServiceProvider? ServiceProvider { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();

            // Core & Infrastructure & Engine
            services.AddSingleton<IInputSimulator, Win32InputSimulator>();
            services.AddSingleton<IProfileRepository, JsonProfileRepository>();
            services.AddSingleton<IWorkflowEngine, WorkflowEngine>();

            // Logging
            services.AddSingleton<IObservableLogSink, ObservableLogSink>();
            services.AddLogging(builder =>
            {
                builder.ClearProviders();
                builder.SetMinimumLevel(LogLevel.Information);
            });

            services.AddSingleton<ILoggerProvider, ObservableLoggerProvider>(sp => 
                new ObservableLoggerProvider(sp.GetRequiredService<IObservableLogSink>()));

            // UI Services
            services.AddSingleton<ICoordinatePicker, CoordinatePickerService>();

            // ViewModels
            services.AddSingleton<MainViewModel>();

            // Views
            services.AddSingleton<MainWindow>(sp => new MainWindow
            {
                DataContext = sp.GetRequiredService<MainViewModel>()
            });

            ServiceProvider = services.BuildServiceProvider();

            // Resolve and show MainWindow
            var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }
    }
}
