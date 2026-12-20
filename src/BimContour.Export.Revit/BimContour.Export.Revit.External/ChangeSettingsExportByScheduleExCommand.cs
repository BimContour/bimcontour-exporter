using System;
using System.Windows.Forms;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BimContour.Export.Revit.Dtos.ExportBySchedule;
using BimContour.Export.Revit.Services;
using BimContour.Export.Revit.Utils.ExportPdf;
using BimContour.Export.Revit.ViewModels.ExportBySchedule;
using BimContour.Export.Revit.Views;

namespace BimContour.Export.Revit.External;

[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
internal class ChangeSettingsExportByScheduleExCommand : IExternalCommand
{
	public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
	{
		try
		{
			LogManager.LogFactory.GetCurrentClassLogger();
			SettingsStorage.Instance.ReadSettings();
			Guid selectedCompanyId = SettingsStorage.Instance.Auth.SelectedCompanyId;
			int revitVersion = int.Parse(commandData.Application.Application.VersionNumber);
			BimContour.Export.Revit.Dtos.ExportBySchedule.Settings.Instance.TryReadSettings(revitVersion, selectedCompanyId);
			bool exportByScheduleIsActive = BimContour.Export.Revit.Dtos.ExportBySchedule.Settings.Instance.ExportByScheduleIsActive;
			ChangeSettingsExportByScheduleWindow changeSettingsExportByScheduleWindow = new ChangeSettingsExportByScheduleWindow();
			ViewModel dataContext = new ViewModel(sheetParameterNames: SheetParameterCollector.CollectParameterNames(commandData.Application.ActiveUIDocument?.Document), view: changeSettingsExportByScheduleWindow, revitVersion: revitVersion, selectedCompanyGuid: selectedCompanyId, isAdmin: AuthManager.Instance.IsAdmin);
			changeSettingsExportByScheduleWindow.DataContext = dataContext;
			bool? flag = changeSettingsExportByScheduleWindow.ShowDialog();
			if (flag.HasValue && flag.Value)
			{
				bool exportByScheduleIsActive2 = BimContour.Export.Revit.Dtos.ExportBySchedule.Settings.Instance.ExportByScheduleIsActive;
				if (exportByScheduleIsActive != exportByScheduleIsActive2)
				{
					if (exportByScheduleIsActive2)
					{
						App.AddOnIdlingHandler();
					}
					else
					{
						App.DeleteOnIdlingHandler();
					}
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message + ex.StackTrace, "Ошибка");
		}
		return Result.Succeeded;
	}
}
