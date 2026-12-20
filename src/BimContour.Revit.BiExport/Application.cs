using System;
using System.Linq;
using System.Reflection;
using System.Windows.Media.Imaging;
using Autodesk.Revit.UI;
using BimContour.Revit.BiExport.Services;
using Microsoft.Extensions.Logging;
using Nice3point.Revit.Toolkit.External;

namespace BimContour.Revit.BiExport;

/// <summary>
///     Standalone Revit add-in entry point. Creates its own “BimContour BI” ribbon tab with one
///     button; the plugin is independent from the multi-module BimContour.Revit.Host.
/// </summary>
[UsedImplicitly]
public class Application : ExternalApplication
{
    private const string TabName = "BimContour BI";
    private const string PanelName = "Экспорт";
    private const string ButtonName = "BimContourBiExport";

    public override void OnStartup()
    {
        ExporterLog.Write("OnStartup: BimContour Exporter " + typeof(Application).Assembly.GetName().Version);
        try
        {
            Host.Start();
            CreateRibbon();
        }
        catch (Exception exception)
        {
            ExporterLog.Write("OnStartup failed: " + exception);
        }
    }

    public override void OnShutdown()
    {
        ExporterLog.Write("OnShutdown");
        ExporterManager.PersistGeometryIfShown();
        Host.Shutdown();
    }

    private void CreateRibbon()
    {
        try
        {
            // Ribbon tabs can only be created during application startup. GetRibbonPanels(tabName)
            // throws ArgumentException when the tab does not exist yet, so create it first and treat
            // "already exists" as success.
            try
            {
                Application.CreateRibbonTab(TabName);
                ExporterLog.Write("Ribbon: tab '" + TabName + "' created.");
            }
            catch (Autodesk.Revit.Exceptions.ArgumentException)
            {
                ExporterLog.Write("Ribbon: tab '" + TabName + "' already exists.");
            }

            var panel = Application.GetRibbonPanels(TabName).FirstOrDefault(item => item.Name == PanelName)
                ?? Application.CreateRibbonPanel(TabName, PanelName);
            if (panel.GetItems().Any(item => item.Name == ButtonName))
            {
                ExporterLog.Write("Ribbon: button already exists.");
                return;
            }

            var button = new PushButtonData(
                ButtonName,
                "BimContour\nExporter",
                Assembly.GetExecutingAssembly().Location,
                typeof(StartupCommand).FullName)
            {
                ToolTip = "Выгрузка данных модели Revit в BimContour Storage",
                LongDescription = "Передаёт элементы, параметры и геометрию активной модели в BimContour Storage для второго источника данных BimContour BI и BimContour Viewer."
            };
            var small = LoadIcon("RibbonIcon16.png");
            var large = LoadIcon("RibbonIcon32.png");
            if (small is not null) button.Image = small;
            if (large is not null) button.LargeImage = large;
            panel.AddItem(button);
            ExporterLog.Write("Ribbon: button '" + ButtonName + "' added to tab '" + TabName + "', panel '" + PanelName + "'.");
        }
        catch (Exception exception)
        {
            ExporterLog.Write("Ribbon: failed: " + exception);
            Host.TryGetService<Microsoft.Extensions.Logging.ILogger<Application>>()?.LogError(exception, "BiExport: не удалось создать кнопку ленты.");
        }
    }

    private static BitmapImage? LoadIcon(string fileName)
    {
        try
        {
            var assemblyName = typeof(Application).Assembly.GetName().Name;
            var uri = new Uri("pack://application:,,,/" + assemblyName + ";component/Resources/Icons/" + fileName);
            return new BitmapImage(uri);
        }
        catch (Exception)
        {
            return null;
        }
    }
}
