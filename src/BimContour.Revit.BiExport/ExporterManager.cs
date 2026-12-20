using System;
using Autodesk.Revit.UI;
using BimContour.Revit.BiExport.ViewModels;
using BimContour.Revit.BiExport.Views;
using Microsoft.Extensions.Logging;

namespace BimContour.Revit.BiExport;

/// <summary>Opens the modeless exporter window and remembers that it was shown.</summary>
public sealed class ExporterManager
{
    private readonly MainViewModel _viewModel;
    private readonly MainWindow _window;
    private readonly ILogger<ExporterManager> _logger;
    private static bool _windowShown;

    public ExporterManager(MainViewModel viewModel, MainWindow window, ILogger<ExporterManager> logger)
    {
        _viewModel = viewModel;
        _window = window;
        _logger = logger;
        _window.DataContext = viewModel;
    }

    public void Run(UIApplication uiApplication)
    {
        try
        {
            _viewModel.Initialize(uiApplication);
            _window.ShowOwned(uiApplication.MainWindowHandle);
            _windowShown = true;
        }
        catch (Exception exception)
        {
            Services.ExporterLog.Write("ExporterManager.Run failed: " + exception);
            _logger.LogError(exception, "BiExport: не удалось открыть окно.");
            TaskDialog.Show("BimContour Exporter", "Не удалось открыть окно выгрузки: " + exception.Message);
        }
    }

    public static void PersistGeometryIfShown()
    {
        if (!_windowShown) return;
        try
        {
            Host.TryGetService<ExporterManager>()?._window.PersistGeometry();
        }
        catch (Exception)
        {
            // Best-effort during Revit shutdown.
        }
    }

    /// <summary>Closes the exporter window when Revit shuts down or a newer hot build replaces the module.</summary>
    public void Shutdown()
    {
        try
        {
            _window.CloseForShutdown();
        }
        catch (Exception exception)
        {
            Services.ExporterLog.Write("ExporterManager.Shutdown failed: " + exception.Message);
        }
    }
}
