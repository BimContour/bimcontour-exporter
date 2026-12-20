using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Extensions.Primitives;

namespace Microsoft.Net.Http.Server;

internal class HeaderCollection : IDictionary<string, StringValues>, ICollection<KeyValuePair<string, StringValues>>, IEnumerable<KeyValuePair<string, StringValues>>, IEnumerable
{
	private IDictionary<string, StringValues> Store { get; set; }

	public bool IsReadOnly { get; internal set; }

	public StringValues this[string key]
	{
		get
		{
			if (!TryGetValue(key, out var value))
			{
				return StringValues.Empty;
			}
			return value;
		}
		set
		{
			ThrowIfReadOnly();
			if (StringValues.IsNullOrEmpty(value))
			{
				Remove(key);
				return;
			}
			ValidateHeaderCharacters(key);
			ValidateHeaderCharacters(value);
			Store[key] = value;
		}
	}

	StringValues IDictionary<string, StringValues>.this[string key]
	{
		get
		{
			return Store[key];
		}
		set
		{
			ThrowIfReadOnly();
			ValidateHeaderCharacters(key);
			ValidateHeaderCharacters(value);
			Store[key] = value;
		}
	}

	public int Count => Store.Count;

	public ICollection<string> Keys => Store.Keys;

	public ICollection<StringValues> Values => Store.Values;

	public HeaderCollection()
		: this(new Dictionary<string, StringValues>(4, StringComparer.OrdinalIgnoreCase))
	{
	}

	public HeaderCollection(IDictionary<string, StringValues> store)
	{
		Store = store;
	}

	public void Add(KeyValuePair<string, StringValues> item)
	{
		ThrowIfReadOnly();
		ValidateHeaderCharacters(item.Key);
		ValidateHeaderCharacters(item.Value);
		Store.Add(item);
	}

	public void Add(string key, StringValues value)
	{
		ThrowIfReadOnly();
		ValidateHeaderCharacters(key);
		ValidateHeaderCharacters(value);
		Store.Add(key, value);
	}

	public void Append(string key, string value)
	{
		ThrowIfReadOnly();
		ValidateHeaderCharacters(key);
		ValidateHeaderCharacters(value);
		Store.TryGetValue(key, out var value2);
		Store[key] = StringValues.Concat(value2, (StringValues)value);
	}

	public void Clear()
	{
		ThrowIfReadOnly();
		Store.Clear();
	}

	public bool Contains(KeyValuePair<string, StringValues> item)
	{
		return Store.Contains(item);
	}

	public bool ContainsKey(string key)
	{
		return Store.ContainsKey(key);
	}

	public void CopyTo(KeyValuePair<string, StringValues>[] array, int arrayIndex)
	{
		Store.CopyTo(array, arrayIndex);
	}

	public IEnumerator<KeyValuePair<string, StringValues>> GetEnumerator()
	{
		return Store.GetEnumerator();
	}

	public IEnumerable<string> GetValues(string key)
	{
		if (Store.TryGetValue(key, out var value))
		{
			return HeaderParser.SplitValues(value);
		}
		return HeaderParser.Empty;
	}

	public bool Remove(KeyValuePair<string, StringValues> item)
	{
		ThrowIfReadOnly();
		return Store.Remove(item);
	}

	public bool Remove(string key)
	{
		ThrowIfReadOnly();
		return Store.Remove(key);
	}

	public bool TryGetValue(string key, out StringValues value)
	{
		return Store.TryGetValue(key, out value);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	private void ThrowIfReadOnly()
	{
		if (IsReadOnly)
		{
			throw new InvalidOperationException("The response headers cannot be modified because the response has already started.");
		}
	}

	public static void ValidateHeaderCharacters(StringValues headerValues)
	{
		foreach (string? item in headerValues)
		{
			ValidateHeaderCharacters(item);
		}
	}

	public static void ValidateHeaderCharacters(string headerCharacters)
	{
		if (headerCharacters == null)
		{
			return;
		}
		foreach (char c in headerCharacters)
		{
			if (c < ' ')
			{
				throw new InvalidOperationException($"Invalid control character in header: 0x{(byte)c:X2}");
			}
		}
	}
}
