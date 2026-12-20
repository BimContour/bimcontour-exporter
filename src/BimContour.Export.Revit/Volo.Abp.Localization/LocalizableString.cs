using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Localization;

namespace Volo.Abp.Localization;

internal class LocalizableString : ILocalizableString, IAsyncLocalizableString
{
	public string? ResourceName { get; }

	public Type? ResourceType { get; }

	public string Name { get; }

	public LocalizableString(Type? resourceType, string name)
	{
		Name = Check.NotNullOrEmpty(name, "name");
		ResourceType = resourceType;
		if (resourceType != null)
		{
			ResourceName = LocalizationResourceNameAttribute.GetName(resourceType);
		}
	}

	public LocalizableString(string name, string? resourceName = null)
	{
		Name = Check.NotNullOrEmpty(name, "name");
		ResourceName = resourceName;
	}

	public LocalizedString Localize(IStringLocalizerFactory stringLocalizerFactory)
	{
		IStringLocalizer stringLocalizer = CreateStringLocalizerOrNull(stringLocalizerFactory);
		if (stringLocalizer == null)
		{
			return new LocalizedString(Name, Name, resourceNotFound: true);
		}
		LocalizedString localizedString = stringLocalizer[Name];
		if (localizedString.ResourceNotFound && ResourceName != null)
		{
			stringLocalizer = stringLocalizerFactory.CreateDefaultOrNull();
			if (stringLocalizer != null)
			{
				localizedString = stringLocalizer[Name];
			}
		}
		return localizedString;
	}

	public async Task<LocalizedString> LocalizeAsync(IStringLocalizerFactory stringLocalizerFactory)
	{
		IStringLocalizer stringLocalizer = await CreateStringLocalizerOrNullAsync(stringLocalizerFactory).ConfigureAwait(continueOnCapturedContext: false);
		if (stringLocalizer == null)
		{
			throw new AbpException("Set ResourceName or configure the default localization resource type (in the AbpLocalizationOptions)!");
		}
		LocalizedString localizedString = stringLocalizer[Name];
		if (localizedString.ResourceNotFound && ResourceName != null)
		{
			stringLocalizer = stringLocalizerFactory.CreateDefaultOrNull();
			if (stringLocalizer != null)
			{
				localizedString = stringLocalizer[Name];
			}
		}
		return localizedString;
	}

	private IStringLocalizer? CreateStringLocalizerOrNull(IStringLocalizerFactory stringLocalizerFactory)
	{
		if (ResourceType != null)
		{
			return stringLocalizerFactory.Create(ResourceType);
		}
		if (ResourceName != null)
		{
			IStringLocalizer stringLocalizer = stringLocalizerFactory.CreateByResourceNameOrNull(ResourceName);
			if (stringLocalizer != null)
			{
				return stringLocalizer;
			}
		}
		return stringLocalizerFactory.CreateDefaultOrNull();
	}

	private async Task<IStringLocalizer?> CreateStringLocalizerOrNullAsync(IStringLocalizerFactory stringLocalizerFactory)
	{
		if (ResourceType != null)
		{
			return stringLocalizerFactory.Create(ResourceType);
		}
		if (ResourceName != null)
		{
			IStringLocalizer stringLocalizer = await stringLocalizerFactory.CreateByResourceNameOrNullAsync(ResourceName).ConfigureAwait(continueOnCapturedContext: false);
			if (stringLocalizer != null)
			{
				return stringLocalizer;
			}
		}
		return stringLocalizerFactory.CreateDefaultOrNull();
	}

	public static LocalizableString Create<TResource>(string name)
	{
		return Create(typeof(TResource), name);
	}

	public static LocalizableString Create(Type resourceType, string name)
	{
		return new LocalizableString(resourceType, name);
	}

	public static LocalizableString Create(string name, string? resourceName = null)
	{
		return new LocalizableString(name, resourceName);
	}
}
