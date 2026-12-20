using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Resources;
using System.Threading.Tasks;
using Microsoft.Extensions.Localization;

namespace Volo.Abp.Localization;

internal class AbpDictionaryBasedStringLocalizer : IAbpStringLocalizer, IStringLocalizer
{
	public class CultureWrapperStringLocalizer : IAbpStringLocalizer, IStringLocalizer
	{
		private readonly string _cultureName;

		private readonly AbpDictionaryBasedStringLocalizer _innerLocalizer;

		LocalizedString IStringLocalizer.this[string name] => _innerLocalizer.GetLocalizedString(name, _cultureName);

		LocalizedString IStringLocalizer.this[string name, params object[] arguments] => _innerLocalizer.GetLocalizedStringFormatted(name, _cultureName, arguments);

		public CultureWrapperStringLocalizer(string cultureName, AbpDictionaryBasedStringLocalizer innerLocalizer)
		{
			_cultureName = cultureName;
			_innerLocalizer = innerLocalizer;
		}

		public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures)
		{
			return _innerLocalizer.GetAllStrings(_cultureName, includeParentCultures);
		}

		public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures, bool includeBaseLocalizers, bool includeDynamicContributors)
		{
			return _innerLocalizer.GetAllStrings(_cultureName, includeParentCultures, includeBaseLocalizers, includeDynamicContributors);
		}

		public Task<IEnumerable<LocalizedString>> GetAllStringsAsync(bool includeParentCultures)
		{
			return _innerLocalizer.GetAllStringsAsync(includeParentCultures);
		}

		public Task<IEnumerable<LocalizedString>> GetAllStringsAsync(bool includeParentCultures, bool includeBaseLocalizers, bool includeDynamicContributors)
		{
			return _innerLocalizer.GetAllStringsAsync(includeParentCultures, includeBaseLocalizers, includeDynamicContributors);
		}

		public Task<IEnumerable<string>> GetSupportedCulturesAsync()
		{
			return _innerLocalizer.GetSupportedCulturesAsync();
		}
	}

	public LocalizationResourceBase Resource { get; }

	public List<IStringLocalizer> BaseLocalizers { get; }

	public AbpLocalizationOptions AbpLocalizationOptions { get; }

	public virtual LocalizedString this[string name] => GetLocalizedString(name);

	public virtual LocalizedString this[string name, params object[] arguments] => GetLocalizedStringFormatted(name, arguments);

	public AbpDictionaryBasedStringLocalizer(LocalizationResourceBase resource, List<IStringLocalizer> baseLocalizers, AbpLocalizationOptions abpLocalizationOptions)
	{
		Resource = resource;
		BaseLocalizers = baseLocalizers;
		AbpLocalizationOptions = abpLocalizationOptions;
	}

	public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures)
	{
		return GetAllStrings(CultureInfo.CurrentUICulture.Name, includeParentCultures);
	}

	public async Task<IEnumerable<LocalizedString>> GetAllStringsAsync(bool includeParentCultures)
	{
		return await GetAllStringsAsync(CultureInfo.CurrentUICulture.Name, includeParentCultures).ConfigureAwait(continueOnCapturedContext: false);
	}

	public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures, bool includeBaseLocalizers, bool includeDynamicContributors)
	{
		return GetAllStrings(CultureInfo.CurrentUICulture.Name, includeParentCultures, includeBaseLocalizers, includeDynamicContributors);
	}

	public async Task<IEnumerable<LocalizedString>> GetAllStringsAsync(bool includeParentCultures, bool includeBaseLocalizers, bool includeDynamicContributors)
	{
		return await GetAllStringsAsync(CultureInfo.CurrentUICulture.Name, includeParentCultures, includeBaseLocalizers, includeDynamicContributors).ConfigureAwait(continueOnCapturedContext: false);
	}

	public Task<IEnumerable<string>> GetSupportedCulturesAsync()
	{
		return Resource.Contributors.GetSupportedCulturesAsync();
	}

	protected virtual LocalizedString GetLocalizedStringFormatted(string name, params object[] arguments)
	{
		return GetLocalizedStringFormatted(name, CultureInfo.CurrentUICulture.Name, arguments);
	}

	protected virtual LocalizedString GetLocalizedStringFormatted(string name, string cultureName, params object[] arguments)
	{
		LocalizedString localizedString = GetLocalizedString(name, cultureName);
		return new LocalizedString(name, string.Format(localizedString.Value, arguments), localizedString.ResourceNotFound, localizedString.SearchedLocation);
	}

	protected virtual LocalizedString GetLocalizedString(string name)
	{
		return GetLocalizedString(name, CultureInfo.CurrentUICulture.Name);
	}

	protected virtual LocalizedString GetLocalizedString(string name, string cultureName)
	{
		LocalizedString localizedStringOrNull = GetLocalizedStringOrNull(name, cultureName);
		if (localizedStringOrNull == null)
		{
			foreach (IStringLocalizer baseLocalizer in BaseLocalizers)
			{
				using (CultureHelper.Use(CultureInfo.GetCultureInfo(cultureName)))
				{
					LocalizedString localizedString = baseLocalizer[name];
					if (localizedString != null && !localizedString.ResourceNotFound)
					{
						return localizedString;
					}
				}
			}
			return new LocalizedString(name, name, resourceNotFound: true);
		}
		return localizedStringOrNull;
	}

	protected virtual LocalizedString? GetLocalizedStringOrNull(string name, string cultureName, bool tryDefaults = true)
	{
		LocalizedString orNull = Resource.Contributors.GetOrNull(cultureName, name);
		if (orNull != null)
		{
			return orNull;
		}
		if (!tryDefaults)
		{
			return null;
		}
		if (AbpLocalizationOptions.TryToGetFromBaseCulture && cultureName.Contains("-"))
		{
			LocalizedString orNull2 = Resource.Contributors.GetOrNull(CultureHelper.GetBaseCultureName(cultureName), name);
			if (orNull2 != null)
			{
				return orNull2;
			}
		}
		if (AbpLocalizationOptions.TryToGetFromDefaultCulture && !Resource.DefaultCultureName.IsNullOrEmpty())
		{
			LocalizedString orNull3 = Resource.Contributors.GetOrNull(Resource.DefaultCultureName, name);
			if (orNull3 != null)
			{
				return orNull3;
			}
		}
		return null;
	}

	protected virtual IReadOnlyList<LocalizedString> GetAllStrings(string cultureName, bool includeParentCultures = true, bool includeBaseLocalizers = true, bool includeDynamicContributors = true)
	{
		Dictionary<string, LocalizedString> dictionary = new Dictionary<string, LocalizedString>();
		if (includeBaseLocalizers)
		{
			foreach (IStringLocalizer item in BaseLocalizers.Select((IStringLocalizer l) => l))
			{
				using (CultureHelper.Use(CultureInfo.GetCultureInfo(cultureName)))
				{
					try
					{
						foreach (LocalizedString allString in item.GetAllStrings(includeParentCultures, includeBaseLocalizers, includeDynamicContributors))
						{
							dictionary[allString.Name] = allString;
						}
					}
					catch (MissingManifestResourceException)
					{
					}
				}
			}
		}
		if (includeParentCultures)
		{
			if (!Resource.DefaultCultureName.IsNullOrEmpty())
			{
				Resource.Contributors.Fill(Resource.DefaultCultureName, dictionary, includeDynamicContributors);
			}
			if (cultureName.Contains("-"))
			{
				Resource.Contributors.Fill(CultureHelper.GetBaseCultureName(cultureName), dictionary, includeDynamicContributors);
			}
		}
		Resource.Contributors.Fill(cultureName, dictionary, includeDynamicContributors);
		return dictionary.Values.ToImmutableList();
	}

	protected virtual async Task<IReadOnlyList<LocalizedString>> GetAllStringsAsync(string cultureName, bool includeParentCultures = true, bool includeBaseLocalizers = true, bool includeDynamicContributors = true)
	{
		Dictionary<string, LocalizedString> allStrings = new Dictionary<string, LocalizedString>();
		if (includeBaseLocalizers)
		{
			foreach (IStringLocalizer item in BaseLocalizers.Select((IStringLocalizer l) => l))
			{
				using (CultureHelper.Use(CultureInfo.GetCultureInfo(cultureName)))
				{
					try
					{
						foreach (LocalizedString item2 in await item.GetAllStringsAsync(includeParentCultures, includeBaseLocalizers, includeDynamicContributors).ConfigureAwait(continueOnCapturedContext: false))
						{
							allStrings[item2.Name] = item2;
						}
					}
					catch (MissingManifestResourceException)
					{
					}
				}
			}
		}
		if (includeParentCultures)
		{
			if (!Resource.DefaultCultureName.IsNullOrEmpty())
			{
				await Resource.Contributors.FillAsync(Resource.DefaultCultureName, allStrings, includeDynamicContributors).ConfigureAwait(continueOnCapturedContext: false);
			}
			if (cultureName.Contains("-"))
			{
				await Resource.Contributors.FillAsync(CultureHelper.GetBaseCultureName(cultureName), allStrings, includeDynamicContributors).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		await Resource.Contributors.FillAsync(cultureName, allStrings, includeDynamicContributors).ConfigureAwait(continueOnCapturedContext: false);
		return allStrings.Values.ToImmutableList();
	}
}
