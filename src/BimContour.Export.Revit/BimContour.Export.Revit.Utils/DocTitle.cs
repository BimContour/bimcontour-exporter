using Autodesk.Revit.DB;
using BimContour.Export.Domain.Utils;

namespace BimContour.Export.Revit.Utils;

internal static class DocTitle
{
	public static string Get(Document doc)
	{
		return DocTitleNormalizer.Normalize(doc.Title, doc.Application.Username, SettingsStorage.Instance.Export.DeleteUserName, SettingsStorage.Instance.Export.DeleteDetached);
	}
}
