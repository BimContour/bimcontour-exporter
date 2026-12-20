using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BimContour.Export.Revit.Services;

namespace BimContour.Export.Revit.External;

internal class CommandsEnabler : IExternalCommandAvailability
{
	public bool IsCommandAvailable(UIApplication applicationData, CategorySet selectedCategories)
	{
		if (applicationData.ActiveUIDocument == null)
		{
			return false;
		}
		if (applicationData.ActiveUIDocument.Document.IsFamilyDocument)
		{
			return false;
		}
		if (!AuthManager.Instance.IsLogged)
		{
			return false;
		}
		return true;
	}
}
