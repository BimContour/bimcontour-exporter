using System.Collections.Generic;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BimContour.Export.Revit.Services;
using BimContour.Export.Revit.Utils.ExportPdf;
using BimContour.Export.Revit.ViewModels;
using BimContour.Export.Revit.Views;

namespace BimContour.Export.Revit.External;

[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
public class ChangeSettingsExCommand : IExternalCommand
{
	public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
	{
		bool loadPersonalCompany = SettingsStorage.Instance.Export.LoadPersonalCompany;
		SettingsStorage.Instance.ReadSettings();
		IReadOnlyList<string> sheetParameterNames = SheetParameterCollector.CollectParameterNames(commandData.Application.ActiveUIDocument?.Document);
		ChangeSettingsViewModel changeSettingsViewModel = new ChangeSettingsViewModel(SettingsStorage.Instance, AuthManager.Instance.SelectedCompany, AuthManager.Instance.IsAdmin, sheetParameterNames);
		bool? flag = new ChangeSettingsWindow
		{
			DataContext = changeSettingsViewModel
		}.ShowDialog();
		if (flag.HasValue && flag.Value)
		{
			changeSettingsViewModel.ApplySheetFilterRulesToStorage();
			changeSettingsViewModel.PersistDestinationDefaults();
			SettingsStorage.Instance.WriteSettings();
			if (loadPersonalCompany != SettingsStorage.Instance.Export.LoadPersonalCompany)
			{
				AuthManager.Instance.FetchCompanies();
				if (AuthManager.Instance.UserInfo != null || AuthManager.Instance.User != null)
				{
					App.Instance.UpdateCompanyButtonDisplay();
					AuthManager.Instance.SetControlButtonVisible();
				}
			}
			if (SettingsStorage.Instance.Export.IsWorker && !AgentConnectionManager.Instance.IsOnline && AgentConnectionManager.Instance != null)
			{
				AgentConnectionManager.Instance.Connect(BimContourCoreUrls.Instance.GetRevitAgentService() + "/api/app/agentHub", commandData.Application.Application.VersionNumber).GetAwaiter().GetResult();
			}
		}
		return Result.Succeeded;
	}
}
