using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Volo.Abp.Localization;

internal static class AbpLocalizationOptionsExtensions
{
	public static AbpLocalizationOptions AddLanguagesMapOrUpdate(this AbpLocalizationOptions localizationOptions, string packageName, params NameValue[] maps)
	{
		foreach (NameValue value in maps)
		{
			AddOrUpdate(localizationOptions.LanguagesMap, packageName, value);
		}
		return localizationOptions;
	}

	public static string GetLanguagesMap(this AbpLocalizationOptions localizationOptions, string packageName, string language)
	{
		if (!localizationOptions.LanguagesMap.TryGetValue(packageName, out List<NameValue> value))
		{
			return language;
		}
		return value.FirstOrDefault((NameValue x) => x.Name == language)?.Value ?? language;
	}

	public static string GetCurrentUICultureLanguagesMap(this AbpLocalizationOptions localizationOptions, string packageName)
	{
		return localizationOptions.GetLanguagesMap(packageName, CultureInfo.CurrentUICulture.Name);
	}

	public static AbpLocalizationOptions AddLanguageFilesMapOrUpdate(this AbpLocalizationOptions localizationOptions, string packageName, params NameValue[] maps)
	{
		foreach (NameValue value in maps)
		{
			AddOrUpdate(localizationOptions.LanguageFilesMap, packageName, value);
		}
		return localizationOptions;
	}

	public static string GetLanguageFilesMap(this AbpLocalizationOptions localizationOptions, string packageName, string language)
	{
		if (!localizationOptions.LanguageFilesMap.TryGetValue(packageName, out List<NameValue> value))
		{
			return language;
		}
		return value.FirstOrDefault((NameValue x) => x.Name == language)?.Value ?? language;
	}

	public static string GetCurrentUICultureLanguageFilesMap(this AbpLocalizationOptions localizationOptions, string packageName)
	{
		return localizationOptions.GetLanguageFilesMap(packageName, CultureInfo.CurrentUICulture.Name);
	}

	private static void AddOrUpdate(IDictionary<string, List<NameValue>> maps, string packageName, NameValue value)
	{
		if (maps.TryGetValue(packageName, out List<NameValue> value2))
		{
			value2.GetOrAdd((NameValue x) => x.Name == value.Name, () => value).Value = value.Value;
		}
		else
		{
			maps.Add(packageName, new List<NameValue> { value });
		}
	}
}
