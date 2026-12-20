using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;
using BimContour.Export.Revit.ViewModels.ImportCollisions;

namespace BimContour.Export.Revit.Models.AnalysisTree.MatrixCollision;

internal class DirectShapeInfo
{
	public ElementId ParentElementId { get; set; }

	public string DocumentTitle { get; set; }

	public bool IsDirectShapeForLinkInstance { get; set; }

	public string PersonalLinkInstanceName { get; set; }

	public string LinkTypeName { get; set; }

	public DirectShapeInfo(Element directShape)
	{
		ExtractDataFromDirectShape(directShape);
	}

	private void ExtractDataFromDirectShape(Element ds)
	{
		Schema schema = Schema.Lookup(MatrixResultViewModel._schemaGuid);
		Entity entity = ds.GetEntity(schema);
		ParentElementId = entity.Get<ElementId>("ParentElementId");
		DocumentTitle = entity.Get<string>("DocumentTitle");
		IsDirectShapeForLinkInstance = entity.Get<bool>("IsDirectShapeForLinkInstance");
		PersonalLinkInstanceName = entity.Get<string>("PersonalLinkInstanceName");
		LinkTypeName = entity.Get<string>("LinkTypeName");
	}
}
