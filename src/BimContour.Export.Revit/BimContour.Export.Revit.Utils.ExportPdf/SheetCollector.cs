using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;

namespace BimContour.Export.Revit.Utils.ExportPdf;

internal static class SheetCollector
{
	public static List<ViewSheet> CollectAllSheets(Document hostDoc, bool includeLinkedDocuments)
	{
		List<ViewSheet> list = new List<ViewSheet>();
		list.AddRange(CollectFromDocument(hostDoc));
		if (!includeLinkedDocuments)
		{
			return list;
		}
		foreach (LinkedSheetDocument item in LinkedSheetDocuments.GetUniqueLoaded(hostDoc))
		{
			list.AddRange(CollectFromDocument(item.Document));
		}
		return list;
	}

	private static IEnumerable<ViewSheet> CollectFromDocument(Document doc)
	{
		return (from ViewSheet s in new FilteredElementCollector(doc).OfClass(typeof(ViewSheet))
			where !s.IsPlaceholder && s.CanBePrinted
			select s).OrderBy((ViewSheet s) => s.SheetNumber, StringComparer.OrdinalIgnoreCase).ThenBy((ViewSheet s) => s.Name, StringComparer.OrdinalIgnoreCase);
	}
}
