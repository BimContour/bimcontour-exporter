using System;
using System.Collections;
using System.Collections.Generic;

namespace PdfSharp.Charting;

internal abstract class DocumentObjectCollection : DocumentObject, IList, ICollection, IEnumerable
{
	private List<DocumentObject?> _elements = new List<DocumentObject>();

	public virtual DocumentObject? this[int index]
	{
		get
		{
			return _elements[index];
		}
		internal set
		{
			_elements[index] = value;
		}
	}

	public int Count => _elements.Count;

	public DocumentObject? First
	{
		get
		{
			if (Count <= 0)
			{
				return null;
			}
			return this[0];
		}
	}

	public DocumentObject? LastObject
	{
		get
		{
			int count = _elements.Count;
			if (count <= 0)
			{
				return null;
			}
			return _elements[count - 1];
		}
	}

	bool IList.IsReadOnly => false;

	bool IList.IsFixedSize => false;

	object? IList.this[int index]
	{
		get
		{
			return _elements[index];
		}
		set
		{
			_elements[index] = ((DocumentObject)value) ?? throw new ArgumentNullException("value");
		}
	}

	bool ICollection.IsSynchronized => false;

	object ICollection.SyncRoot { get; } = new object();

	internal DocumentObjectCollection()
	{
	}

	internal DocumentObjectCollection(DocumentObject parent)
		: base(parent)
	{
	}

	public new DocumentObjectCollection Clone()
	{
		return (DocumentObjectCollection)DeepCopy();
	}

	protected override object DeepCopy()
	{
		DocumentObjectCollection documentObjectCollection = (DocumentObjectCollection)base.DeepCopy();
		int count = Count;
		documentObjectCollection._elements = new List<DocumentObject>(count);
		for (int i = 0; i < count; i++)
		{
			documentObjectCollection._elements.Add((DocumentObject)(this[i]?.Clone()));
		}
		return documentObjectCollection;
	}

	public void CopyTo(Array array, int index)
	{
		_elements.CopyTo(_elements.ToArray(), index);
	}

	public void Clear()
	{
		_elements.Clear();
	}

	public virtual void InsertObject(int index, DocumentObject val)
	{
		_elements.Insert(index, val);
	}

	public int IndexOf(DocumentObject val)
	{
		return _elements.IndexOf(val);
	}

	public void RemoveObjectAt(int index)
	{
		_elements.RemoveAt(index);
	}

	public virtual void Add(DocumentObject? value)
	{
		if (value != null)
		{
			value.Parent = this;
		}
		_elements.Add(value);
	}

	void IList.RemoveAt(int index)
	{
		throw new NotImplementedException("IList.RemoveAt");
	}

	void IList.Insert(int index, object? value)
	{
		throw new NotImplementedException("IList.Insert");
	}

	void IList.Remove(object? value)
	{
		throw new NotImplementedException("IList.Remove");
	}

	bool IList.Contains(object? value)
	{
		throw new NotImplementedException("IList.Contains");
	}

	int IList.IndexOf(object? value)
	{
		throw new NotImplementedException("IList.IndexOf");
	}

	int IList.Add(object? value)
	{
		throw new NotImplementedException("IList.Add");
	}

	public IEnumerator GetEnumerator()
	{
		return _elements.GetEnumerator();
	}
}
