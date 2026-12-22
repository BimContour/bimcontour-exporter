using System;
using System.Linq;
using System.Windows.Media.Imaging;
using Autodesk.Revit.UI;
using BimContour.Revit.Abstractions;
using BimContour.Revit.BiExport.Services;
using BimContour.Revit.Ui.HotReload;

namespace BimContour.Revit.BiExport;

/// <summary>
///     Exporter module discovered by BimContour.Revit.Host. Unlike the old standalone
///     BimContour.Revit.BiExport.Host, the shared host owns the "BimContour" tab; this module only
///     adds its exporter button to the "Экспорт" panel and opens the Fluent window from that button.
/// </summary>
public sealed class BiExportPlugin : IBimContourPlugin
{
    private const string TabName = "BimContour";
    private const string PanelName = "Экспорт";

    public string Name => "BimContour.Revit.BiExport";

    public void OnStartup(UIControlledApplication application)
    {
        ExporterLog.Write("Plugin OnStartup " + typeof(BiExportPlugin).Assembly.GetName().Name);
        Host.Start();
        CreateRibbon(application);
    }

    public void OnShutdown(UIControlledApplication application)
    {
        ExporterLog.Write("Plugin OnShutdown " + typeof(BiExportPlugin).Assembly.GetName().Name);
        try
        {
            Host.TryGetService<ExporterManager>()?.Shutdown();
        }
        catch (Exception exception)
        {
            ExporterLog.Write("Plugin OnShutdown failed: " + exception.Message);
        }

        Host.Shutdown();
    }

    private static void CreateRibbon(UIControlledApplication application)
    {
        // A ribbon command from a hot-loaded replacement calls OnStartup again. The original
        // command from the first discovered build remains on the ribbon and routes clicks to the
        // newest build through HotCommand, so the button must not be added a second time.
        if (HotReloadRuntime.IsStartingHotModule) return;

        try
        {
            var panel = application.GetRibbonPanels(TabName).FirstOrDefault(item => item.Name == PanelName);
            if (panel is null)
            {
                try
                {
                    panel = application.CreateRibbonPanel(TabName, PanelName);
                }
                catch (Autodesk.Revit.Exceptions.ArgumentException)
                {
                    // Revit may have created the panel in the meantime; reuse it.
                    panel = application.GetRibbonPanels(TabName).FirstOrDefault(item => item.Name == PanelName);
                }
            }

            var commandType = typeof(BiExportCommand);
            var commandName = commandType.FullName ?? nameof(BiExportCommand);
            if (panel is null || panel.GetItems().Any(item => string.Equals(item.Name, commandName, StringComparison.Ordinal)))
            {
                return;
            }

            var button = new PushButtonData(
                commandName,
                "BimContour\nExporter",
                commandType.Assembly.Location,
                commandName)
            {
                ToolTip = "Выгрузка данных модели Revit в BimContour Storage",
                LongDescription = "Передаёт видимые на активном виде элементы, параметры и геометрию в BimContour Storage."
            };

            var smallIcon = LoadIcon("RibbonIcon16.png");
            var largeIcon = LoadIcon("RibbonIcon32.png");
            if (smallIcon is not null) button.Image = smallIcon;
            if (largeIcon is not null) button.LargeImage = largeIcon;

            panel.AddItem(button);
            ExporterLog.Write("Ribbon button added to tab '" + TabName + "', panel '" + PanelName + "'.");
        }
        catch (Exception exception)
        {
            ExporterLog.Write("CreateRibbon failed: " + exception);
        }
    }

    private static BitmapImage? LoadIcon(string fileName)
    {
        try
        {
            var assemblyName = typeof(BiExportPlugin).Assembly.GetName().Name;
            var image = new BitmapImage(new Uri(
                "pack://application:,,,/" + assemblyName + ";component/Resources/Icons/" + fileName,
                UriKind.Absolute));
            image.Freeze();
            return image;
        }
        catch (Exception exception)
        {
            ExporterLog.Write("Icon load failed (" + fileName + "): " + exception.Message);
            return null;
        }
    }
}
