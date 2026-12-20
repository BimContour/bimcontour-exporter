using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace BimContour.Export.Revit.External;

public class ConnectToAgentCommandEnabler : IExternalCommandAvailability
{
	public bool IsCommandAvailable(UIApplication applicationData, CategorySet selectedCategories)
	{
		return true;
	}
}
