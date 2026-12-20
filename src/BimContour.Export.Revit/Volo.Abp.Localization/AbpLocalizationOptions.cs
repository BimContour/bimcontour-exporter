using System;
using System.Collections.Generic;
using Volo.Abp.Collections;

namespace Volo.Abp.Localization;

internal class AbpLocalizationOptions
{
	public LocalizationResourceDictionary Resources { get; }

	public Type? DefaultResourceType { get; set; }

	public ITypeList<ILocalizationResourceContributor> GlobalContributors { get; }

	public List<LanguageInfo> Languages { get; }

	public Dictionary<string, List<NameValue>> LanguagesMap { get; }

	public Dictionary<string, List<NameValue>> LanguageFilesMap { get; }

	public bool TryToGetFromBaseCulture { get; set; }

	public bool TryToGetFromDefaultCulture { get; set; }

	public AbpLocalizationOptions()
	{
		Resources = new LocalizationResourceDictionary();
		GlobalContributors = new TypeList<ILocalizationResourceContributor>();
		Languages = new List<LanguageInfo>();
		LanguagesMap = new Dictionary<string, List<NameValue>>();
		LanguageFilesMap = new Dictionary<string, List<NameValue>>();
		TryToGetFromBaseCulture = true;
		TryToGetFromDefaultCulture = true;
	}
}
