using System.Collections.Generic;

namespace BimContour.Export.Domain.Services;

public interface IStorage
{
	IDictionary<object, StoredItem> Elements { get; }

	IDictionary<object, StoredItem> ReferenceElements { get; }

	bool End { get; set; }

	int AddRefElement(object id, object el);

	int? GetIndex(object id);

	bool Contains(object id);

	IEnumerable<object> AddElements(IEnumerable<object> els);

	void Clear();
}
