using System.Diagnostics;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace BimContour.Export.Revit.External;

[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
public class DownloadNewVersion : IExternalCommand
{
	public Result Execute(ExternalCommandData commandData, ref string messege, ElementSet elements)
	{
		Process.Start("https://github.com/BimContour/bimcontour-exporter/releases");
		return Result.Succeeded;
	}
}
