using System.Collections.Concurrent;
using System.Dynamic;

namespace System.Collections.Generic;

internal static class AbpDictionaryExtensions
{
	internal static bool TryGetValue<T>(this IDictionary<string, object> dictionary, string key, out T? value)
	{
		if (dictionary.TryGetValue(key, out object value2) && value2 is T)
		{
			value = (T)value2;
			return true;
		}
		value = default;
		return false;
	}

	public static TValue? GetOrDefault<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, TKey key) where TKey : notnull
	{
		if (!dictionary.TryGetValue(key, out TValue value))
		{
			return default;
		}
		return value;
	}

	public static TValue? GetOrDefault<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key)
	{
		if (!dictionary.TryGetValue(key, out TValue value))
		{
			return default;
		}
		return value;
	}

	public static TValue? GetOrDefault<TKey, TValue>(this IReadOnlyDictionary<TKey, TValue> dictionary, TKey key)
	{
		if (!dictionary.TryGetValue(key, out TValue value))
		{
			return default;
		}
		return value;
	}

	public static TValue? GetOrDefault<TKey, TValue>(this ConcurrentDictionary<TKey, TValue> dictionary, TKey key) where TKey : notnull
	{
		if (!dictionary.TryGetValue(key, out TValue value))
		{
			return default;
		}
		return value;
	}

	public static TValue GetOrAdd<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key, Func<TKey, TValue> factory)
	{
		if (dictionary.TryGetValue(key, out TValue value))
		{
			return value;
		}
		return dictionary[key] = factory(key);
	}

	public static TValue GetOrAdd<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key, Func<TValue> factory)
	{
		return dictionary.GetOrAdd(key, (TKey k) => factory());
	}

	public static TValue GetOrAdd<TKey, TValue>(this ConcurrentDictionary<TKey, TValue> dictionary, TKey key, Func<TValue> factory) where TKey : notnull
	{
		return dictionary.GetOrAdd(key, (TKey k) => factory());
	}

	public static dynamic ConvertToDynamicObject(this Dictionary<string, object> dictionary)
	{
		ExpandoObject expandoObject = new ExpandoObject();
		ICollection<KeyValuePair<string, object>> collection = expandoObject;
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			collection.Add(item);
		}
		return expandoObject;
	}
}
