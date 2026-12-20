using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.UI;
using Nice3point.Revit.Toolkit.External;

namespace BimContour.Revit.BiExport;

/// <summary>Ribbon command: opens the exporter window bound to the active document.</summary>
[UsedImplicitly]
[Transaction(TransactionMode.Manual)]
public class StartupCommand : ExternalCommand
{
    public override void Execute()
    {
        try
        {
            Host.GetService<ExporterManager>().Run(Application);
        }
        catch (Exception exception)
        {
            Services.ExporterLog.Write("StartupCommand failed: " + exception);
            TaskDialog.Show("BimContour Exporter", "Не удалось открыть окно выгрузки: " + exception.Message);
        }
    }
}
