using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace BimContour.Revit.BiExport.Host;

/// <summary>Stable ribbon command: every click runs the newest loaded/build module.</summary>
[UsedImplicitly]
[Transaction(TransactionMode.Manual)]
public class HotCommand : IExternalCommand
{
    public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
    {
        try
        {
            HotModuleHost.Run(commandData.Application);
            return Result.Succeeded;
        }
        catch (Exception exception)
        {
            HostLog.Write("HotCommand failed: " + exception);
            message = exception.Message;
            TaskDialog.Show("BimContour Exporter", "Не удалось запустить выгрузку: " + exception.Message);
            return Result.Failed;
        }
    }
}
