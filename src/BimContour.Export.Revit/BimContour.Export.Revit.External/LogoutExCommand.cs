using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BimContour.Export.Revit.Services;

namespace BimContour.Export.Revit.External;

[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
public class LogoutExCommand : IExternalCommand
{
	public UIDocument UiDoc;

	public Document Doc { get; set; }

	public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
	{
		AuthManager.Instance.LogoutAsync();
		App.Instance.UpdateCompanyButtonDisplay();
		return Result.Succeeded;
	}
}
