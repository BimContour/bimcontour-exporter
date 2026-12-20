using System.Collections.Generic;
using Microsoft.Extensions.Localization;

namespace Volo.Abp.Localization;

internal class StaticLocalizationDictionary : ILocalizationDictionary
{
	public string CultureName { get; }

	protected Dictionary<string, LocalizedString> Dictionary { get; }

	public StaticLocalizationDictionary(string cultureName, Dictionary<string, LocalizedString> dictionary)
	{
		CultureName = cultureName;
		Dictionary = dictionary;
	}

	public virtual LocalizedString? GetOrNull(string name)
	{
		return Dictionary.GetOrDefault(name);
	}

	public void Fill(Dictionary<string, LocalizedString> dictionary)
	{
		foreach (KeyValuePair<string, LocalizedString> item in Dictionary)
		{
			dictionary[item.Key] = item.Value;
		}
	}
}
