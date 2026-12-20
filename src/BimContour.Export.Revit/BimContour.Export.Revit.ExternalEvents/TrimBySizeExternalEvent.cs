using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Revit.Async.ExternalEvents;

namespace BimContour.Export.Revit.ExternalEvents;

internal class TrimBySizeExternalEvent : SyncGenericExternalEventHandler<(double, XYZ), bool>
{
	public override string GetName()
	{
		return "TrimBySizeExternalEvent";
	}

	protected override bool Handle(UIApplication uiapp, (double, XYZ) parameters)
	{
		double num = parameters.Item1 / 304.8;
		XYZ item = parameters.Item2;
		UIDocument activeUIDocument = uiapp.ActiveUIDocument;
		_ = activeUIDocument.Document;
		View3D view3D = activeUIDocument.ActiveView as View3D;
		using Transaction transaction = new Transaction(activeUIDocument.Document, "Set off trim box");
		if (((Element)view3D).get_Parameter(BuiltInParameter.VIEWER_MODEL_CLIP_BOX_ACTIVE).AsInteger() == 1)
		{
			transaction.Start();
			((Element)view3D).get_Parameter(BuiltInParameter.VIEWER_MODEL_CLIP_BOX_ACTIVE).Set(0);
			transaction.Commit();
		}
		BoundingBoxXYZ boundingBoxXYZ = new BoundingBoxXYZ();
		boundingBoxXYZ.Max = new XYZ(item.X + num / 2.0, item.Y + num / 2.0, item.Z + num / 2.0);
		boundingBoxXYZ.Min = new XYZ(item.X - num / 2.0, item.Y - num / 2.0, item.Z - num / 2.0);
		transaction.Start();
		view3D.IsSectionBoxActive = true;
		view3D.SetSectionBox(boundingBoxXYZ);
		transaction.Commit();
		return true;
	}
}
