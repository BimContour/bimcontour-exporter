using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace BimContour.Export.Revit.Utils;

public interface IExternalBimContourCoreApi
{
	void SendModelWithDetails(Application app, UIDocument uiDoc, MetaModelSettings metaModelSetting);

	void SendModelWithDetails(Application app, Document doc, MetaModelSettings metaModelSetting);

	string SaveExportedModelLocal(Application app, Document doc, MetaModelSettings metaModelSetting, string pathToSaveExportedModel = "");

	void ChangeSettings(string culture = "", bool callProductionSettingsWindow = false);
}
