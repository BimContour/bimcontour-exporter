using BimContour.Export.Revit.Services;

namespace BimContour.Export.Revit.Utils;

internal static class RevitExportSettingsReader
{
	public static bool ExportAllSheetsOnBatchExport => SettingsStorage.Instance.Export.ExportAllSheetsOnBatchExport;

	public static bool ExportLinkedSheets
	{
		get
		{
			if (!SettingsStorage.Instance.Export.OverrideGlobalSettings)
			{
				return AuthManager.Instance.SelectedCompany.GlobalSettings.Export.Revit.ExportLinkedSheets;
			}
			return SettingsStorage.Instance.Export.ExportLinkedSheets;
		}
	}

	public static bool ExportOnlyVisibleGeometry
	{
		get
		{
			if (!SettingsStorage.Instance.Export.OverrideGlobalSettings)
			{
				return AuthManager.Instance.SelectedCompany.GlobalSettings.Export.Revit.ExportOnlyVisibleGeometry;
			}
			return SettingsStorage.Instance.Export.ExportOnlyVisibleGeometry;
		}
	}
}
