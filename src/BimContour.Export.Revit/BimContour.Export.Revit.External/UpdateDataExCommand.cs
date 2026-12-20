using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BimContour.Export.Revit.Services;

namespace BimContour.Export.Revit.External;

[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
internal class UpdateDataExCommand : IExternalCommand
{
	public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
	{
		AuthManager.Instance.FetchCompanies();
		return Result.Succeeded;
	}
}
