using System;
using BimContour.Revit.BiExport.Services;
using BimContour.Revit.BiExport.ViewModels;
using BimContour.Revit.BiExport.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BimContour.Revit.BiExport;

/// <summary>Minimal dependency injection host of the standalone exporter add-in.</summary>
public static class Host
{
    private static IServiceProvider? _services;
    private static readonly object Sync = new();

    public static void Start()
    {
        if (_services is not null) return;
        lock (Sync)
        {
            if (_services is not null) return;
            var services = new ServiceCollection();
            services.AddLogging(builder =>
            {
                builder.SetMinimumLevel(LogLevel.Information);
                builder.AddDebug();
            });
            services.AddSingleton<SettingsStore>();
            services.AddSingleton<RevitTaskExecutor>();
            services.AddSingleton<BiModelReader>();
            services.AddSingleton<InstructionLauncher>();
            services.AddSingleton<ExportTabViewModel>();
            services.AddSingleton<SettingsTabViewModel>();
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<MainWindow>();
            services.AddSingleton<ExporterManager>();
            _services = services.BuildServiceProvider();
        }
    }

    public static T GetService<T>() where T : class
    {
        Start();
        return _services!.GetRequiredService<T>();
    }

    public static T? TryGetService<T>() where T : class => _services?.GetService<T>();

    public static void Shutdown()
    {
        lock (Sync)
        {
            try { (_services as IDisposable)?.Dispose(); } catch (Exception) { /* Revit is shutting down */ }
            _services = null;
        }
    }
}
