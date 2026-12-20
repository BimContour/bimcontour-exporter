using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace IdentityModel.Internal;

internal static class ValuesHelper
{
	public static Dictionary<string, string> ObjectToDictionary(object values)
	{
		if (values == null)
		{
			return null;
		}
		if (values is Dictionary<string, string> result)
		{
			return result;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (PropertyInfo runtimeProperty in values.GetType().GetRuntimeProperties())
		{
			string value = runtimeProperty.GetValue(values) as string;
			if (value.IsPresent())
			{
				dictionary.Add(runtimeProperty.Name, value);
			}
		}
		return dictionary;
	}

	public static Dictionary<string, string> Merge(Dictionary<string, string> explicitValues, Dictionary<string, string> additionalValues = null)
	{
		Dictionary<string, string> result = explicitValues;
		if (additionalValues != null)
		{
			result = explicitValues.Concat(additionalValues.Where((KeyValuePair<string, string> add) => !explicitValues.ContainsKey(add.Key))).ToDictionary((KeyValuePair<string, string> final) => final.Key, (KeyValuePair<string, string> final) => final.Value);
		}
		return result;
	}
}
