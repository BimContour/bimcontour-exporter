using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BimContour.Export.Revit.Services;

namespace BimContour.Export.Revit.External;

internal class LoginExCommandEnabler : IExternalCommandAvailability
{
	public bool IsCommandAvailable(UIApplication applicationData, CategorySet selectedCategories)
	{
		if (AuthManager.Instance.IsLogged)
		{
			return false;
		}
		if (AuthManager.Instance.IsLogging)
		{
			return false;
		}
		return true;
	}
}
