using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace PdfSharp.Pdf.Content.Objects;

[DebuggerDisplay("(count={Count})")]
internal class CSequence : CObject, IList<CObject>, ICollection<CObject>, IEnumerable<CObject>, IEnumerable
{
	private List<CObject> _items = new List<CObject>();

	public CObject this[int index]
	{
		get
		{
			return _items[index];
		}
		set
		{
			_items[index] = value;
		}
	}

	public int Count => _items.Count;

	CObject IList<CObject>.this[int index]
	{
		get
		{
			return _items[index];
		}
		set
		{
			_items[index] = value;
		}
	}

	int ICollection<CObject>.Count => _items.Count;

	bool ICollection<CObject>.IsReadOnly => false;

	public new CSequence Clone()
	{
		return (CSequence)Copy();
	}

	protected override CObject Copy()
	{
		CSequence cSequence = (CSequence)base.Copy();
		cSequence._items = new List<CObject>();
		for (int i = 0; i < _items.Count; i++)
		{
			cSequence._items.Add(_items[i].Clone());
		}
		return cSequence;
	}

	public void Add(CSequence sequence)
	{
		int count = sequence.Count;
		for (int i = 0; i < count; i++)
		{
			_items.Add(sequence[i]);
		}
	}

	public void Add(CObject value)
	{
		_items.Add(value);
	}

	public void Clear()
	{
		_items.Clear();
	}

	public bool Contains(CObject value)
	{
		return _items.Contains(value);
	}

	public int IndexOf(CObject value)
	{
		return _items.IndexOf(value);
	}

	public void Insert(int index, CObject value)
	{
		_items.Insert(index, value);
	}

	public bool Remove(CObject value)
	{
		return _items.Remove(value);
	}

	public void RemoveAt(int index)
	{
		_items.RemoveAt(index);
	}

	public void CopyTo(CObject[] array, int index)
	{
		_items.CopyTo(array, index);
	}

	public IEnumerator<CObject> GetEnumerator()
	{
		return _items.GetEnumerator();
	}

	public byte[] ToContent()
	{
		MemoryStream memoryStream = new MemoryStream();
		ContentWriter contentWriter = new ContentWriter(memoryStream);
		WriteObject(contentWriter);
		contentWriter.Close(closeUnderlyingStream: false);
		memoryStream.Position = 0L;
		int num = (int)memoryStream.Length;
		byte[] array = new byte[num];
		memoryStream.Read(array, 0, num);
		memoryStream.Close();
		return array;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < _items.Count; i++)
		{
			stringBuilder.Append(_items[i]);
		}
		return stringBuilder.ToString();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	internal override void WriteObject(ContentWriter writer)
	{
		for (int i = 0; i < _items.Count; i++)
		{
			_items[i].WriteObject(writer);
		}
	}

	int IList<CObject>.IndexOf(CObject item)
	{
		return _items.IndexOf(item);
	}

	void IList<CObject>.Insert(int index, CObject item)
	{
		_items.Insert(index, item);
	}

	void IList<CObject>.RemoveAt(int index)
	{
		_items.RemoveAt(index);
	}

	void ICollection<CObject>.Add(CObject item)
	{
		Add(item);
	}

	void ICollection<CObject>.Clear()
	{
		Clear();
	}

	bool ICollection<CObject>.Contains(CObject item)
	{
		return Contains(item);
	}

	void ICollection<CObject>.CopyTo(CObject[] array, int arrayIndex)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		if (arrayIndex < 0)
		{
			throw new ArgumentOutOfRangeException("array");
		}
		if (_items.Count > array.Length - arrayIndex)
		{
			throw new ArgumentException("The number of elements in the source collection is greater than the available space from arrayIndex to the end of the destination array.");
		}
		for (int i = arrayIndex; i < _items.Count; i++)
		{
			array[i] = _items[i];
		}
	}

	bool ICollection<CObject>.Remove(CObject item)
	{
		return _items.Remove(item);
	}

	IEnumerator<CObject> IEnumerable<CObject>.GetEnumerator()
	{
		return _items.GetEnumerator();
	}
}
