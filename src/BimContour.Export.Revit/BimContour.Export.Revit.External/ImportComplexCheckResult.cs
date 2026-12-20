using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BimContour.Export.Revit.Views;

namespace BimContour.Export.Revit.External;

[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
internal class ImportComplexCheckResult : IExternalCommand
{
	public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
	{
		if (DockablePane.PaneIsRegistered(ComplexCheckResultUserControl.PaneId))
		{
			DockablePane dockablePane = commandData.Application.GetDockablePane(ComplexCheckResultUserControl.PaneId);
			if (dockablePane.IsShown())
			{
				dockablePane.Hide();
			}
			else
			{
				dockablePane.Show();
			}
		}
		return Result.Succeeded;
	}
}
