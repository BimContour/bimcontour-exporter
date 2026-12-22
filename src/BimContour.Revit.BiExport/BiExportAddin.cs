using System;
using Autodesk.Revit.UI;
using BimContour.Revit.BiExport.Contracts;
using BimContour.Revit.BiExport.Services;

namespace BimContour.Revit.BiExport;

/// <summary>
///     Entry point shared by the recovered standalone add-in (via <see cref="Start" />) and the
///     BimContour.Revit.Host module (via <see cref="Hosting.BiExportPlugin" /> and its ribbon
///     command). Builds the service host lazily and opens the exporter window.
/// </summary>
[UsedImplicitly]
public sealed class BiExportAddin : IBiExportAddin
{
    public string Version => typeof(BiExportAddin).Assembly.GetName().Version?.ToString() ?? "0.0.0";

    public void Start(UIApplication application)
    {
        ExporterLog.Write("Module Start " + Version + " · " + typeof(BiExportAddin).Assembly.GetName().Name);
        try
        {
            Host.Start();
            Host.GetService<ExporterManager>().Run(application);
        }
        catch (Exception exception)
        {
            ExporterLog.Write("Module Start failed: " + exception);
            TaskDialog.Show("BimContour Exporter", "Не удалось открыть окно выгрузки: " + exception.Message);
        }
    }

    public void Stop()
    {
        ExporterLog.Write("Module Stop " + Version);
        try
        {
            Host.TryGetService<ExporterManager>()?.Shutdown();
        }
        catch (Exception exception)
        {
            ExporterLog.Write("Module Stop failed: " + exception.Message);
        }

        Host.Shutdown();
    }
}
