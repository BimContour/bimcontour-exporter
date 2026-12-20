using System.Windows.Forms;
using Autodesk.Revit.DB;
using BimContour.Export.Revit.Localization;
using BimContour.Export.Revit.Resources;

namespace BimContour.Export.Revit.Utils;

internal static class DocumentSaveGuard
{
	public static bool IsSavedOrCloud(Document doc)
	{
		if (doc != null)
		{
			if (string.IsNullOrWhiteSpace(doc.PathName))
			{
				return doc.IsModelInCloud;
			}
			return true;
		}
		return false;
	}

	public static string GetNotSavedMessage()
	{
		return (LocalizationManager.Instance.Localize("ModelNotSavedBeforeSend") as string) ?? Strings.ModelNotSavedBeforeSend;
	}

	public static bool EnsureSavedOrShowMessage(Document doc)
	{
		if (IsSavedOrCloud(doc))
		{
			return true;
		}
		MessageBox.Show(GetNotSavedMessage());
		return false;
	}
}
