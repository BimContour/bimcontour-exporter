using Autodesk.Revit.Attributes;
using Autodesk.Revit.UI;
using BimContour.Revit.Ui.HotReload;

namespace BimContour.Revit.BiExport;

/// <summary>
///     Ribbon command of the exporter module. HotCommand lets the shared host route a click to the
///     newest stamped dev build; the first discovered build runs itself.
/// </summary>
[Transaction(TransactionMode.Manual)]
public sealed class BiExportCommand : HotCommand
{
    protected override void RunOwn(UIApplication application)
    {
        new BiExportAddin().Start(application);
    }
}
