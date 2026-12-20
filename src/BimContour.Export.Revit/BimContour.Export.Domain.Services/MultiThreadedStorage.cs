using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace BimContour.Export.Domain.Services;

public abstract class MultiThreadedStorage : IConcurrentStorage
{
	public int InitNumber { get; protected set; }

	public int MaxNumberElements { get; protected set; }

	public ConcurrentDictionary<object, StoredItem> Elements { get; }

	public ConcurrentDictionary<object, StoredItem> ReferenceElements { get; }

	public MultiThreadedStorage(int initNumber)
	{
		Elements = new ConcurrentDictionary<object, StoredItem>();
		ReferenceElements = new ConcurrentDictionary<object, StoredItem>();
		InitNumber = initNumber;
	}

	public virtual bool Contains(object el)
	{
		throw new NotImplementedException();
	}

	public virtual IDictionary<int, object> AddElements(IList<object> els)
	{
		throw new NotImplementedException();
	}

	public virtual IDictionary<int, object> AddElements(IDictionary<int, object> els)
	{
		throw new NotImplementedException();
	}

	public virtual void AddElementData(int idx, object el, StringBuilder sb)
	{
		throw new NotImplementedException();
	}

	public virtual int GetIndex(object id)
	{
		Elements.TryGetValue(id, out var value);
		if (value == null)
		{
			throw new NullReferenceException();
		}
		return value.Index;
	}

	public void Clear()
	{
		ReferenceElements.Clear();
		Elements.Clear();
		InitNumber = 0;
	}
}
