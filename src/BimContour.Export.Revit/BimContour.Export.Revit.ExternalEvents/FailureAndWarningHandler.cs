using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Events;
using BimContour.Export.Revit.Utils;

namespace BimContour.Export.Revit.ExternalEvents;

public class FailureAndWarningHandler
{
	public void OnFailuresProcessing(object sender, FailuresProcessingEventArgs e)
	{
		FailuresAccessor failuresAccessor = e.GetFailuresAccessor();
		new WarningSwallower().PreprocessFailures(failuresAccessor);
	}
}
