using System.Collections.Generic;

namespace BimContour.Export.Domain.Services;

public abstract class SingleThreadedStorage : IStorage
{
	public int InitNumber { get; protected set; }

	public int MaxNumberElements { get; protected set; }

	public bool End { get; set; }

	public IDictionary<object, StoredItem> Elements { get; }

	public IDictionary<object, StoredItem> ReferenceElements { get; }

	public SingleThreadedStorage(int initNumber)
	{
		Elements = new Dictionary<object, StoredItem>();
		ReferenceElements = new Dictionary<object, StoredItem>();
		End = false;
		InitNumber = initNumber;
		MaxNumberElements = 0;
	}

	public bool Contains(object id)
	{
		return Elements.ContainsKey(id) || ReferenceElements.ContainsKey(id);
	}

	public abstract IEnumerable<object> AddElements(IEnumerable<object> els);

	public int AddRefElement(object id, object el)
	{
		int num = MaxNumberElements + ReferenceElements.Count;
		ReferenceElements.Add(id, new StoredItem(num, el));
		return num;
	}

	public int? GetIndex(object id)
	{
		if (Elements.ContainsKey(id))
		{
			return Elements[id].Index;
		}
		if (ReferenceElements.ContainsKey(id))
		{
			return ReferenceElements[id].Index;
		}
		return null;
	}

	public void Clear()
	{
		ReferenceElements.Clear();
		Elements.Clear();
		InitNumber = 0;
		MaxNumberElements = InitNumber;
	}
}
