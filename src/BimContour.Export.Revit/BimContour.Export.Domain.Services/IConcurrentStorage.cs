using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace BimContour.Export.Domain.Services;

public interface IConcurrentStorage
{
	ConcurrentDictionary<object, StoredItem> Elements { get; }

	ConcurrentDictionary<object, StoredItem> ReferenceElements { get; }

	void AddElementData(int idx, object el, StringBuilder sb);

	int GetIndex(object id);

	bool Contains(object el);

	IDictionary<int, object> AddElements(IList<object> els);

	IDictionary<int, object> AddElements(IDictionary<int, object> els);

	void Clear();
}
