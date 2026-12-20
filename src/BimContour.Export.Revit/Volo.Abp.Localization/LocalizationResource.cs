using System;
using System.Collections.Generic;
using System.Linq;

namespace Volo.Abp.Localization;

internal class LocalizationResource : LocalizationResourceBase
{
	public Type ResourceType { get; }

	public LocalizationResource(Type resourceType, string? defaultCultureName = null, ILocalizationResourceContributor? initialContributor = null)
		: base(LocalizationResourceNameAttribute.GetName(resourceType), defaultCultureName, initialContributor)
	{
		ResourceType = Check.NotNull(resourceType, "resourceType");
		AddBaseResourceTypes();
	}

	protected virtual void AddBaseResourceTypes()
	{
		foreach (IInheritedResourceTypesProvider item in ResourceType.GetCustomAttributes(inherit: true).OfType<IInheritedResourceTypesProvider>())
		{
			Type[] inheritedResourceTypes = item.GetInheritedResourceTypes();
			foreach (Type resourceType in inheritedResourceTypes)
			{
				BaseResourceNames.AddIfNotContains(LocalizationResourceNameAttribute.GetName(resourceType));
			}
		}
	}
}
