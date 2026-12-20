using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;

namespace BimContour.Export.Revit.Utils.ExportPdf;

internal static class SheetParameterCollector
{
	public static IReadOnlyList<string> CollectParameterNames(Document doc)
	{
		if (doc == null)
		{
			return Array.Empty<string>();
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		HashSet<ElementId> hashSet2 = new HashSet<ElementId>();
		foreach (ViewSheet item in SheetCollector.CollectAllSheets(doc, includeLinkedDocuments: false))
		{
			if (!hashSet2.Add(item.GetTypeId()))
			{
				continue;
			}
			foreach (Parameter orderedParameter in item.GetOrderedParameters())
			{
				string text = orderedParameter?.Definition?.Name;
				if (!string.IsNullOrWhiteSpace(text))
				{
					hashSet.Add(text);
				}
			}
		}
		return hashSet.OrderBy((string n) => n, StringComparer.OrdinalIgnoreCase).ToList();
	}
}
