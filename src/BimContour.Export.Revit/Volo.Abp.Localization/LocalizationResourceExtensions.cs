using System;
using System.Collections.Generic;
using Volo.Abp.Localization.VirtualFiles.Json;

namespace Volo.Abp.Localization;

internal static class LocalizationResourceExtensions
{
	public static TLocalizationResource AddVirtualJson<TLocalizationResource>(this TLocalizationResource localizationResource, string virtualPath) where TLocalizationResource : LocalizationResourceBase
	{
		Check.NotNull(localizationResource, "localizationResource");
		Check.NotNull<string>(virtualPath, "virtualPath");
		localizationResource.Contributors.Add(new JsonVirtualFileLocalizationResourceContributor(virtualPath.EnsureStartsWith('/')));
		return localizationResource;
	}

	public static TLocalizationResource AddBaseTypes<TLocalizationResource>(this TLocalizationResource localizationResource, params Type[] types) where TLocalizationResource : LocalizationResourceBase
	{
		Check.NotNull(localizationResource, "localizationResource");
		Check.NotNull(types, "types");
		foreach (Type resourceType in types)
		{
			localizationResource.BaseResourceNames.AddIfNotContains(LocalizationResourceNameAttribute.GetName(resourceType));
		}
		return localizationResource;
	}

	public static TLocalizationResource AddBaseResources<TLocalizationResource>(this TLocalizationResource localizationResource, params string[] baseResourceNames) where TLocalizationResource : LocalizationResourceBase
	{
		Check.NotNull(localizationResource, "localizationResource");
		Check.NotNull(baseResourceNames, "baseResourceNames");
		foreach (string item in baseResourceNames)
		{
			localizationResource.BaseResourceNames.AddIfNotContains(item);
		}
		return localizationResource;
	}
}
