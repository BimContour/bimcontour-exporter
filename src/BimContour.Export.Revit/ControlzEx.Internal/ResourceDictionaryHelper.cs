using System.Windows;

namespace ControlzEx.Internal;

internal static class ResourceDictionaryHelper
{
	public static object? GetValueFromKey(ResourceDictionary resourceDictionary, object key)
	{
		foreach (object key2 in resourceDictionary.Keys)
		{
			if (key.Equals(key2))
			{
				try
				{
					return resourceDictionary[key2];
				}
				catch
				{
				}
			}
		}
		return null;
	}

	public static bool ContainsKey(ResourceDictionary resourceDictionary, object key)
	{
		foreach (object key2 in resourceDictionary.Keys)
		{
			if (key.Equals(key2))
			{
				return true;
			}
		}
		return false;
	}
}
