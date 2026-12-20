using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace IdentityModel.Client;

internal static class JObjectExtensions
{
	public static IEnumerable<Claim> ToClaims(this JObject json, params string[] excludeKeys)
	{
		List<Claim> list = new List<Claim>();
		List<string> list2 = excludeKeys.ToList();
		foreach (KeyValuePair<string, JToken> item in json)
		{
			if (list2.Contains(item.Key))
			{
				continue;
			}
			if (item.Value is JArray jArray)
			{
				foreach (JToken item2 in jArray)
				{
					list.Add(new Claim(item.Key, Stringify(item2)));
				}
			}
			else
			{
				list.Add(new Claim(item.Key, Stringify(item.Value)));
			}
		}
		return list;
	}

	private static string Stringify(JToken item)
	{
		if (item.Type != JTokenType.String)
		{
			return item.ToString(Formatting.None, Array.Empty<JsonConverter>());
		}
		return item.ToString();
	}

	public static JToken TryGetValue(this JObject json, string name)
	{
		if (json != null && json.TryGetValue(name, StringComparison.OrdinalIgnoreCase, out JToken value))
		{
			return value;
		}
		return null;
	}

	public static int? TryGetInt(this JObject json, string name)
	{
		string text = json.TryGetString(name);
		if (text != null && int.TryParse(text, out var result))
		{
			return result;
		}
		return null;
	}

	public static string TryGetString(this JObject json, string name)
	{
		return json.TryGetValue(name)?.ToString();
	}

	public static bool? TryGetBoolean(this JObject json, string name)
	{
		if (bool.TryParse(json.TryGetString(name), out var result))
		{
			return result;
		}
		return null;
	}

	public static IEnumerable<string> TryGetStringArray(this JObject json, string name)
	{
		List<string> list = new List<string>();
		if (json.TryGetValue(name) is JArray jArray)
		{
			foreach (JToken item in jArray)
			{
				list.Add(item.ToString());
			}
		}
		return list;
	}
}
