using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BimContour.Export.Domain.Selector;
using Revit.Async.ExternalEvents;

namespace BimContour.Export.Revit.ExternalEvents;

public class SelectElementsExternalEvent : SyncGenericExternalEventHandler<(ICollection<(ElementId, Document, RevitLinkInstance)>, ISelector), bool>
{
	public override string GetName()
	{
		return "SelectElementsExternalEvent";
	}

	protected override bool Handle(UIApplication uiapp, (ICollection<(ElementId, Document, RevitLinkInstance)>, ISelector) elementInfos)
	{
		UIDocument activeUIDocument = uiapp.ActiveUIDocument;
		elementInfos.Item2.SelectElements(elementInfos.Item1.Select(((ElementId, Document, RevitLinkInstance) el) => ((object, object, object))(el.Item1, el.Item2, el.Item3)).ToList(), activeUIDocument);
		return true;
	}
}
