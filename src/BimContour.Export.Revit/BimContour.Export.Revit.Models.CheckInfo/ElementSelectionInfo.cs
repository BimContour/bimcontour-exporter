using Autodesk.Revit.DB;

namespace BimContour.Export.Revit.Models.CheckInfo;

public class ElementSelectionInfo
{
	public ElementId ElementId { get; set; }

	public Document Document { get; set; }

	public RevitLinkInstance LinkInstance { get; set; }

	public bool ElementIsFound { get; set; }

	public ElementSelectionInfo(ElementId elementId, Document document, RevitLinkInstance linkInstance, bool elementIsFound)
	{
		ElementId = elementId;
		Document = document;
		LinkInstance = linkInstance;
		ElementIsFound = elementIsFound;
	}
}
