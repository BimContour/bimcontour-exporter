using System;
using System.Collections.Generic;

namespace Volo.Abp.Localization;

internal class LocalizationResourceDictionary : Dictionary<string, LocalizationResourceBase>
{
	private readonly Dictionary<Type, LocalizationResourceBase> _resourcesByTypes = new Dictionary<Type, LocalizationResourceBase>();

	public LocalizationResource Add<TResouce>(string? defaultCultureName = null)
	{
		return Add(typeof(TResouce), defaultCultureName);
	}

	public LocalizationResource Add(Type resourceType, string? defaultCultureName = null)
	{
		string name = LocalizationResourceNameAttribute.GetName(resourceType);
		if (ContainsKey(name))
		{
			throw new AbpException("This resource is already added before: " + resourceType.AssemblyQualifiedName);
		}
		LocalizationResource localizationResource = (LocalizationResource)(base[name] = new LocalizationResource(resourceType, defaultCultureName));
		_resourcesByTypes[resourceType] = localizationResource;
		return localizationResource;
	}

	public NonTypedLocalizationResource Add(string resourceName, string? defaultCultureName = null)
	{
		Check.NotNullOrWhiteSpace(resourceName, "resourceName");
		if (ContainsKey(resourceName))
		{
			throw new AbpException("This resource is already added before: " + resourceName);
		}
		return (NonTypedLocalizationResource)(base[resourceName] = new NonTypedLocalizationResource(resourceName, defaultCultureName));
	}

	public LocalizationResourceBase Get<TResource>()
	{
		Type typeFromHandle = typeof(TResource);
		return _resourcesByTypes.GetOrDefault(typeFromHandle) ?? throw new AbpException("Can not find a resource with given type: " + typeFromHandle.AssemblyQualifiedName);
	}

	public LocalizationResourceBase Get(string resourceName)
	{
		return this.GetOrDefault(resourceName) ?? throw new AbpException("Can not find a resource with given name: " + resourceName);
	}

	public LocalizationResourceBase Get(Type resourceType)
	{
		return GetOrNull(resourceType) ?? throw new AbpException("Can not find a resource with given type: " + resourceType);
	}

	public LocalizationResourceBase? GetOrNull(Type resourceType)
	{
		return _resourcesByTypes.GetOrDefault(resourceType);
	}

	public bool ContainsResource(Type resourceType)
	{
		return _resourcesByTypes.ContainsKey(resourceType);
	}
}
