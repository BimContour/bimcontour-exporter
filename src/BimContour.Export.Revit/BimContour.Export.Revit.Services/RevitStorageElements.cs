using System.Collections.Generic;
using BimContour.Export.Domain.Services;
using BimContour.Export.Revit.Models;

namespace BimContour.Export.Revit.Services;

public class RevitStorageElements : SingleThreadedStorage
{
	public RevitStorageElements()
		: base(0)
	{
	}

	public override IEnumerable<object> AddElements(IEnumerable<object> els)
	{
		List<object> list = new List<object>();
		foreach (object el in els)
		{
			if (el is ExportElement exportElement && !Elements.ContainsKey(exportElement.Id))
			{
				Elements.Add(exportElement.Id, new StoredItem(MaxNumberElements, el));
				list.Add(exportElement);
				MaxNumberElements++;
			}
		}
		return list;
	}
}
