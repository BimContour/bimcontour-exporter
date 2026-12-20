using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BimContour.Export.Revit.Services;

namespace BimContour.Export.Revit.External;

[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
public class ConnectToAgentCommand : IExternalCommand
{
	public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
	{
		if (AgentConnectionManager.Instance != null)
		{
			AgentConnectionManager.Instance.Connect(BimContourCoreUrls.Instance.GetRevitAgentService() + "/api/app/agentHub", commandData.Application.Application.VersionNumber).GetAwaiter().GetResult();
		}
		return Result.Succeeded;
	}
}
