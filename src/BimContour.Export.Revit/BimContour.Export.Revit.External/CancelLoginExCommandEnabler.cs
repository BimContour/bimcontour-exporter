using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BimContour.Export.Revit.Services;

namespace BimContour.Export.Revit.External;

internal class CancelLoginExCommandEnabler : IExternalCommandAvailability
{
	public bool IsCommandAvailable(UIApplication applicationData, CategorySet selectedCategories)
	{
		return AuthManager.Instance.IsLogging;
	}
}
