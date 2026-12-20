using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BimContour.Export.Revit.Services;

namespace BimContour.Export.Revit.External;

[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
public class SwitchEnvironmentExCommand : IExternalCommand
{
	public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
	{
		AuthManager.Instance.LogoutAsync();
		return Result.Succeeded;
	}
}
