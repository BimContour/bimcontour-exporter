using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Net.Http.Server;

internal class UrlPrefixCollection : ICollection<UrlPrefix>, IEnumerable<UrlPrefix>, IEnumerable
{
	private readonly IDictionary<int, UrlPrefix> _prefixes = new Dictionary<int, UrlPrefix>(1);

	private UrlGroup _urlGroup;

	private int _nextId = 1;

	public int Count
	{
		get
		{
			lock (_prefixes)
			{
				return _prefixes.Count;
			}
		}
	}

	public bool IsReadOnly => false;

	internal UrlPrefixCollection()
	{
	}

	public void Add(string prefix)
	{
		Add(UrlPrefix.Create(prefix));
	}

	public void Add(UrlPrefix item)
	{
		lock (_prefixes)
		{
			int num = _nextId++;
			if (_urlGroup != null)
			{
				_urlGroup.RegisterPrefix(item.FullPrefix, num);
			}
			_prefixes.Add(num, item);
		}
	}

	internal UrlPrefix GetPrefix(int id)
	{
		lock (_prefixes)
		{
			return _prefixes[id];
		}
	}

	public void Clear()
	{
		lock (_prefixes)
		{
			if (_urlGroup != null)
			{
				UnregisterAllPrefixes();
			}
			_prefixes.Clear();
		}
	}

	public bool Contains(UrlPrefix item)
	{
		lock (_prefixes)
		{
			return _prefixes.Values.Contains(item);
		}
	}

	public void CopyTo(UrlPrefix[] array, int arrayIndex)
	{
		lock (_prefixes)
		{
			_prefixes.Values.CopyTo(array, arrayIndex);
		}
	}

	public bool Remove(string prefix)
	{
		return Remove(UrlPrefix.Create(prefix));
	}

	public bool Remove(UrlPrefix item)
	{
		lock (_prefixes)
		{
			int? num = null;
			foreach (KeyValuePair<int, UrlPrefix> prefix in _prefixes)
			{
				if (prefix.Value.Equals(item))
				{
					num = prefix.Key;
					if (_urlGroup != null)
					{
						_urlGroup.UnregisterPrefix(prefix.Value.FullPrefix);
					}
				}
			}
			if (num.HasValue)
			{
				_prefixes.Remove(num.Value);
				return true;
			}
			return false;
		}
	}

	public IEnumerator<UrlPrefix> GetEnumerator()
	{
		lock (_prefixes)
		{
			return _prefixes.Values.GetEnumerator();
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	internal void RegisterAllPrefixes(UrlGroup urlGroup)
	{
		lock (_prefixes)
		{
			_urlGroup = urlGroup;
			foreach (KeyValuePair<int, UrlPrefix> prefix in _prefixes)
			{
				_urlGroup.RegisterPrefix(prefix.Value.FullPrefix, prefix.Key);
			}
		}
	}

	internal void UnregisterAllPrefixes()
	{
		lock (_prefixes)
		{
			foreach (UrlPrefix value in _prefixes.Values)
			{
				_urlGroup.UnregisterPrefix(value.FullPrefix);
			}
		}
	}
}
