using System;
using System.Collections.Generic;

namespace IdentityModel.Internal;

internal static class DictionaryExtensions
{
	public static void AddOptional(this IDictionary<string, string> parameters, string key, string value)
	{
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		if (value.IsPresent())
		{
			if (parameters.ContainsKey(key))
			{
				throw new InvalidOperationException("Duplicate parameter: " + key);
			}
			parameters.Add(key, value);
		}
	}

	public static void AddRequired(this IDictionary<string, string> parameters, string key, string value, bool allowEmpty = false)
	{
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		if (value.IsPresent())
		{
			if (parameters.ContainsKey(key))
			{
				throw new InvalidOperationException("Duplicate parameter: " + key);
			}
			parameters.Add(key, value);
		}
		else
		{
			if (!allowEmpty)
			{
				throw new ArgumentException("Parameter is required", key);
			}
			parameters.Add(key, "");
		}
	}
}
