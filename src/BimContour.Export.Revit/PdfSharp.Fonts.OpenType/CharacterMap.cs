using System;
using System.Collections;
using System.Collections.Generic;

namespace PdfSharp.Fonts.OpenType;

internal sealed class CharacterMap : IDictionary<int, ushort>, ICollection<KeyValuePair<int, ushort>>, IEnumerable<KeyValuePair<int, ushort>>, IEnumerable
{
	private ushort _glyphCount;

	private readonly Dictionary<int, ushort> _map = new Dictionary<int, ushort>();

	public int Count => _map.Count;

	public bool IsReadOnly => true;

	public ushort this[int key]
	{
		get
		{
			return _map[key];
		}
		set
		{
			_map[key] = value;
		}
	}

	public ICollection<int> Keys => _map.Keys;

	public ICollection<ushort> Values => _map.Values;

	internal void SetGlyphCount(ushort glyphCount)
	{
		_glyphCount = glyphCount;
	}

	internal void SetCharacterEntry(int i, ushort value)
	{
		if (value < _glyphCount)
		{
			_map[i] = value;
		}
	}

	private int GetGlyphPointer(int key)
	{
		return _map[key];
	}

	public IEnumerator<KeyValuePair<int, ushort>> GetEnumerator()
	{
		return _map.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(KeyValuePair<int, ushort> item)
	{
		throw new NotSupportedException();
	}

	public void Clear()
	{
		throw new NotSupportedException();
	}

	public bool Contains(KeyValuePair<int, ushort> item)
	{
		throw new NotSupportedException();
	}

	public void CopyTo(KeyValuePair<int, ushort>[] array, int arrayIndex)
	{
		throw new NotImplementedException();
	}

	public bool Remove(KeyValuePair<int, ushort> item)
	{
		throw new NotSupportedException();
	}

	public void Add(int key, ushort value)
	{
		throw new NotSupportedException();
	}

	public bool ContainsKey(int key)
	{
		return _map.ContainsKey(key);
	}

	public bool Remove(int key)
	{
		throw new NotSupportedException();
	}

	public bool TryGetValue(int key, out ushort value)
	{
		return _map.TryGetValue(key, out value);
	}
}
