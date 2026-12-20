using System.Collections.Generic;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Revit.Async.ExternalEvents;

namespace BimContour.Export.Revit.ExternalEvents;

internal class DeleteDirectShapesExternalEvent : SyncGenericExternalEventHandler<List<ElementId>, bool>
{
	public override string GetName()
	{
		return "DeleteDirectShapesExternalEvent";
	}

	protected override bool Handle(UIApplication app, List<ElementId> directShapeIds)
	{
		Document document = app.ActiveUIDocument.Document;
		using (Transaction transaction = new Transaction(document, "Delete DirectShape"))
		{
			transaction.Start();
			document.Delete(directShapeIds);
			transaction.Commit();
		}
		return true;
	}
}
