using System;
using System.Linq;
using System.Reflection;
using System.Windows.Media.Imaging;
using Autodesk.Revit.UI;

namespace BimContour.Revit.BiExport.Host;

/// <summary>
///     Stable standalone add-in: creates the “BimContour BI” tab once and delegates each button
///     click to <see cref="HotModuleHost" />, which loads the newest exporter build from bytes.
/// </summary>
[UsedImplicitly]
public class Application : IExternalApplication
{
    private const string TabName = "BimContour BI";
    private const string PanelName = "Экспорт";
    private const string ButtonName = "BimContourBiExport";

    public Result OnStartup(UIControlledApplication application)
    {
        HostLog.Write("Host OnStartup " + typeof(Application).Assembly.GetName().Version);
        try
        {
            try
            {
                application.CreateRibbonTab(TabName);
                HostLog.Write("Ribbon: tab '" + TabName + "' created.");
            }
            catch (Autodesk.Revit.Exceptions.ArgumentException)
            {
                HostLog.Write("Ribbon: tab '" + TabName + "' already exists.");
            }

            var panel = application.GetRibbonPanels(TabName).FirstOrDefault(item => item.Name == PanelName)
                ?? application.CreateRibbonPanel(TabName, PanelName);
            if (!panel.GetItems().Any(item => item.Name == ButtonName))
            {
                var button = new PushButtonData(
                    ButtonName,
                    "BimContour\nExporter",
                    Assembly.GetExecutingAssembly().Location,
                    typeof(HotCommand).FullName)
                {
                    ToolTip = "Выгрузка данных модели Revit в BimContour Storage",
                    LongDescription = "Передаёт видимые на активном виде элементы, параметры и реальную геометрию в BimContour Storage. Кнопка всегда запускает новейшую сборку модуля (hot reload в Debug)."
                };
                var small = LoadIcon("RibbonIcon16.png");
                var large = LoadIcon("RibbonIcon32.png");
                if (small is not null) button.Image = small;
                if (large is not null) button.LargeImage = large;
                panel.AddItem(button);
                HostLog.Write("Ribbon: button added.");
            }

            return Result.Succeeded;
        }
        catch (Exception exception)
        {
            HostLog.Write("Host ribbon failed: " + exception);
            return Result.Failed;
        }
    }

    public Result OnShutdown(UIControlledApplication application)
    {
        HostLog.Write("Host OnShutdown");
        HotModuleHost.Shutdown();
        return Result.Succeeded;
    }

    private static BitmapImage? LoadIcon(string fileName)
    {
        try
        {
            var assemblyName = typeof(Application).Assembly.GetName().Name;
            return new BitmapImage(new Uri("pack://application:,,,/" + assemblyName + ";component/Resources/Icons/" + fileName));
        }
        catch (Exception)
        {
            return null;
        }
    }
}
