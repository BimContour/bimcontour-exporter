using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BimContour.Export.Domain.Selector;
using Revit.Async.ExternalEvents;

namespace BimContour.Export.Revit.ExternalEvents;

internal class TrimElementsExternalEvent : SyncGenericExternalEventHandler<(ICollection<(ElementId, Document, RevitLinkInstance, XYZ)>, ISelector), bool>
{
	public override string GetName()
	{
		return "TrimElementsExternalEvent";
	}

	protected override bool Handle(UIApplication uiapp, (ICollection<(ElementId, Document, RevitLinkInstance, XYZ)>, ISelector) elementInfos)
	{
		if (elementInfos.Item1.Count == 0)
		{
			return true;
		}
		UIDocument activeUIDocument = uiapp.ActiveUIDocument;
		Document document = activeUIDocument.Document;
		List<XYZ> list = new List<XYZ>();
		List<XYZ> list2 = new List<XYZ>();
		View3D view3D = activeUIDocument.ActiveView as View3D;
		using Transaction transaction = new Transaction(activeUIDocument.Document);
		transaction.Start("Temp set off trim box");
		((Element)view3D).get_Parameter(BuiltInParameter.VIEWER_MODEL_CLIP_BOX_ACTIVE).Set(0);
		transaction.Commit();
		foreach (var item4 in elementInfos.Item1)
		{
			Document item = item4.Item2;
			ElementId item2 = item4.Item1;
			Element element = item.GetElement(item2);
			if (element == null || !element.IsValidObject)
			{
				continue;
			}
			BoundingBoxXYZ boundingBoxXYZ;
			if (item.Title == document.Title)
			{
				boundingBoxXYZ = element.get_BoundingBox(item.ActiveView);
			}
			else
			{
				BoundingBoxXYZ boundingBoxXYZ2 = element.get_BoundingBox(item.ActiveView);
				if (boundingBoxXYZ2 == null)
				{
					continue;
				}
				RevitLinkInstance item3 = item4.Item3;
				if (item3 == null)
				{
					continue;
				}
				Transform transform = item3.GetTransform();
				XYZ min = transform.OfPoint(boundingBoxXYZ2.Min);
				XYZ max = transform.OfPoint(boundingBoxXYZ2.Max);
				boundingBoxXYZ = new BoundingBoxXYZ
				{
					Min = min,
					Max = max
				};
			}
			if (boundingBoxXYZ != null)
			{
				list.Add(boundingBoxXYZ.Min);
				list2.Add(boundingBoxXYZ.Max);
			}
		}
		if (list.Count == 0 || list2.Count == 0)
		{
			return true;
		}
		transaction.Start("Set trim");
		double num = 250.0 / 381.0;
		BoundingBoxXYZ boundingBoxXYZ3 = new BoundingBoxXYZ();
		boundingBoxXYZ3.Min = new XYZ(list.Select((XYZ pt) => pt.X).Min() - num, list.Select((XYZ pt) => pt.Y).Min() - num, list.Select((XYZ pt) => pt.Z).Min() - num);
		boundingBoxXYZ3.Max = new XYZ(list2.Select((XYZ pt) => pt.X).Max() + num, list2.Select((XYZ pt) => pt.Y).Max() + num, list2.Select((XYZ pt) => pt.Z).Max() + num);
		view3D.IsSectionBoxActive = true;
		view3D.SetSectionBox(boundingBoxXYZ3);
		transaction.Commit();
		elementInfos.Item2.SelectElements(elementInfos.Item1.Select(((ElementId, Document, RevitLinkInstance, XYZ) el) => ((object, object, object))(el.Item1, el.Item2, el.Item3)).ToList(), activeUIDocument);
		return true;
	}
}
