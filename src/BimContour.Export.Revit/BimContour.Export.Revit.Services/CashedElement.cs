using Autodesk.Revit.DB;

namespace BimContour.Export.Revit.Services;

public class CashedElement
{
	internal ElementId Id;

	public string Json;

	public CashedElement(ElementId id)
	{
		Id = id;
	}
}
