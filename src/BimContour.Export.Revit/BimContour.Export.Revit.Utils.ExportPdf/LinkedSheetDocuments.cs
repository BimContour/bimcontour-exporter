using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;

namespace BimContour.Export.Revit.Utils.ExportPdf;

internal static class LinkedSheetDocuments
{
	public static IEnumerable<LinkedSheetDocument> GetUniqueLoaded(Document hostDoc)
	{
		HashSet<ElementId> seenTypeIds = new HashSet<ElementId>();
		foreach (RevitLinkInstance item in new FilteredElementCollector(hostDoc).OfClass(typeof(RevitLinkInstance)).Cast<RevitLinkInstance>())
		{
			ElementId typeId = item.GetTypeId();
			if (seenTypeIds.Add(typeId))
			{
				Document linkDocument = item.GetLinkDocument();
				if (linkDocument != null)
				{
					yield return new LinkedSheetDocument(linkDocument, GetDisplayTitle(hostDoc, item, linkDocument, typeId));
				}
			}
		}
	}

	private static string GetDisplayTitle(Document hostDoc, RevitLinkInstance link, Document linkDocument, ElementId typeId)
	{
		if (!string.IsNullOrWhiteSpace(linkDocument.Title))
		{
			return linkDocument.Title;
		}
		if (hostDoc.GetElement(typeId) is RevitLinkType revitLinkType && !string.IsNullOrWhiteSpace(revitLinkType.Name))
		{
			return revitLinkType.Name;
		}
		return link.Name;
	}
}
