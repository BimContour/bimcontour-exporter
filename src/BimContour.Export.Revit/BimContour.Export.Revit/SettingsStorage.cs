using System.Windows;
using BimContour.Export.Domain.Settings;

namespace BimContour.Export.Revit;

public class SettingsStorage : SettingsStorageBase
{
	private const string Path = "BimContourCore\\Revit\\BimContourCoreExportRevit.cfg";

	public static SettingsStorage Instance { get; set; } = new SettingsStorage();

	public AuthBlock Auth { get; set; } = new AuthBlock();

	public ExportBlock Export { get; set; } = new ExportBlock();

	public ProxyBlock Proxy { get; set; } = new ProxyBlock();

	public override SettingsStorageBase ReadSettings()
	{
		Instance = ReadSettings<SettingsStorage>("BimContourCore\\Revit\\BimContourCoreExportRevit.cfg");
		return Instance;
	}

	public override void ShowAlert(string message)
	{
		MessageBox.Show(message, "BimContourCore", MessageBoxButton.OK, MessageBoxImage.None, MessageBoxResult.OK, MessageBoxOptions.DefaultDesktopOnly);
	}

	public override void WriteSettings()
	{
		WriteSettings("BimContourCore\\Revit\\BimContourCoreExportRevit.cfg", Instance);
	}
}
