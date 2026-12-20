using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BimContour.Export.Domain.Companies;
using BimContour.Export.Revit.Dtos.ExportBySchedule;
using BimContour.Export.Revit.Services;
using BimContour.Export.Revit.Views;

namespace BimContour.Export.Revit.External;

[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
internal class ChooseCompanyExCommand : IExternalCommand
{
	public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
	{
		CompanyDto selectedCompany = AuthManager.Instance.SelectedCompany;
		if (new CompanyWindow
		{
			DataContext = AuthManager.Instance
		}.ShowDialog() != true)
		{
			AuthManager.Instance.SelectedCompany = selectedCompany;
		}
		SettingsStorage.Instance.Auth.SelectedCompanyId = AuthManager.Instance.SelectedCompany?.Id ?? Guid.Empty;
		string personalAccessToken = BimContour.Export.Revit.Dtos.ExportBySchedule.Settings.Instance.PersonalAccessToken;
		if (!string.IsNullOrEmpty(personalAccessToken) && SettingsStorage.Instance.Auth.SelectedCompanyId != Guid.Empty)
		{
			AuthManager.Instance.IsUserCanSendModels = AuthManager.Instance.CheckAuthByPersonalToken(SettingsStorage.Instance.Auth.SelectedCompanyId, personalAccessToken).GetAwaiter().GetResult();
		}
		SettingsStorage.Instance.WriteSettings();
		if (AuthManager.Instance.UserInfo != null || AuthManager.Instance.User != null)
		{
			App.Instance.UpdateCompanyButtonDisplay();
			AuthManager.Instance.SetControlButtonVisible();
		}
		if ((SettingsStorage.Instance.Export.IsWorker || AgentConnectionManager.Instance.IsOnline) && AgentConnectionManager.Instance != null)
		{
			AgentConnectionManager.Instance.Close();
			AgentConnectionManager.Instance.Connect(BimContourCoreUrls.Instance.GetRevitAgentService() + "/api/app/agentHub", commandData.Application.Application.VersionNumber).GetAwaiter().GetResult();
		}
		return Result.Succeeded;
	}
}
