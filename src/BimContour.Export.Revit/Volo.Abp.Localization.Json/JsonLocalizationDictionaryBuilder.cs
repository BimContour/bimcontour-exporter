using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.Extensions.Localization;

namespace Volo.Abp.Localization.Json;

internal static class JsonLocalizationDictionaryBuilder
{
	private static readonly JsonSerializerOptions DeserializeOptions = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true,
		DictionaryKeyPolicy = JsonNamingPolicy.CamelCase,
		ReadCommentHandling = JsonCommentHandling.Skip,
		AllowTrailingCommas = true
	};

	public static ILocalizationDictionary? BuildFromFile(string filePath)
	{
		try
		{
			return BuildFromJsonString(File.ReadAllText(filePath));
		}
		catch (Exception innerException)
		{
			throw new AbpException("Invalid localization file format: " + filePath, innerException);
		}
	}

	public static ILocalizationDictionary? BuildFromJsonString(string jsonString)
	{
		JsonLocalizationFile jsonLocalizationFile;
		try
		{
			jsonLocalizationFile = JsonSerializer.Deserialize<JsonLocalizationFile>(jsonString, DeserializeOptions);
		}
		catch (JsonException ex)
		{
			throw new AbpException("Can not parse json string. " + ex.Message);
		}
		if (jsonLocalizationFile == null)
		{
			return null;
		}
		string culture = jsonLocalizationFile.Culture;
		if (string.IsNullOrEmpty(culture))
		{
			return null;
		}
		Dictionary<string, LocalizedString> dictionary = new Dictionary<string, LocalizedString>();
		foreach (KeyValuePair<string, string> item in FlattenTexts(jsonLocalizationFile.Texts))
		{
			if (string.IsNullOrEmpty(item.Key))
			{
				throw new AbpException("The key is empty in given json string.");
			}
			dictionary[item.Key] = new LocalizedString(item.Key, item.Value.NormalizeLineEndings());
		}
		return new StaticLocalizationDictionary(culture, dictionary);
	}

	private static Dictionary<string, string> FlattenTexts(Dictionary<string, object> texts, string prefix = "")
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (KeyValuePair<string, object> text2 in texts)
		{
			string text = (string.IsNullOrEmpty(prefix) ? text2.Key : (prefix + "__" + text2.Key));
			object value = text2.Value;
			if (!(value is JsonElement element))
			{
				if (!(value is string value2))
				{
					if (value == null)
					{
						dictionary[text] = "";
					}
					else
					{
						dictionary[text] = text2.Value.ToString() ?? "";
					}
				}
				else
				{
					dictionary[text] = value2;
				}
				continue;
			}
			foreach (KeyValuePair<string, string> item in FlattenJsonElement(element, text))
			{
				dictionary[item.Key] = item.Value;
			}
		}
		return dictionary;
	}

	private static IEnumerable<KeyValuePair<string, string>> FlattenJsonElement(JsonElement element, string prefix)
	{
		switch (element.ValueKind)
		{
		case JsonValueKind.String:
			yield return new KeyValuePair<string, string>(prefix, element.GetString() ?? "");
			break;
		case JsonValueKind.Object:
			foreach (JsonProperty item in element.EnumerateObject())
			{
				string prefix3 = prefix + "__" + item.Name;
				foreach (KeyValuePair<string, string> item2 in FlattenJsonElement(item.Value, prefix3))
				{
					yield return item2;
				}
			}
			break;
		case JsonValueKind.Array:
		{
			int i = 0;
			foreach (JsonElement item3 in element.EnumerateArray())
			{
				string prefix2 = $"{prefix}__{i}";
				foreach (KeyValuePair<string, string> item4 in FlattenJsonElement(item3, prefix2))
				{
					yield return item4;
				}
				i++;
			}
			break;
		}
		default:
			yield return new KeyValuePair<string, string>(prefix, element.ToString());
			break;
		}
	}
}
