using System;
using System.Collections.Concurrent;
using System.IO;
using System.Reflection;
using System.Resources;
using Microsoft.AspNetCore.Shared;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Microsoft.Extensions.Localization;

internal class ResourceManagerStringLocalizerFactory : IStringLocalizerFactory
{
	private readonly IResourceNamesCache _resourceNamesCache = new ResourceNamesCache();

	private readonly ConcurrentDictionary<string, ResourceManagerStringLocalizer> _localizerCache = new ConcurrentDictionary<string, ResourceManagerStringLocalizer>();

	private readonly string _resourcesRelativePath;

	private readonly ILoggerFactory _loggerFactory;

	public ResourceManagerStringLocalizerFactory(IOptions<LocalizationOptions> localizationOptions, ILoggerFactory loggerFactory)
	{
		ArgumentNullThrowHelper.ThrowIfNull(localizationOptions, "localizationOptions");
		ArgumentNullThrowHelper.ThrowIfNull(loggerFactory, "loggerFactory");
		_resourcesRelativePath = localizationOptions.Value.ResourcesPath ?? string.Empty;
		_loggerFactory = loggerFactory;
		if (!string.IsNullOrEmpty(_resourcesRelativePath))
		{
			_resourcesRelativePath = _resourcesRelativePath.Replace(Path.AltDirectorySeparatorChar, '.').Replace(Path.DirectorySeparatorChar, '.') + ".";
		}
	}

	protected virtual string GetResourcePrefix(TypeInfo typeInfo)
	{
		ArgumentNullThrowHelper.ThrowIfNull(typeInfo, "typeInfo");
		return GetResourcePrefix(typeInfo, GetRootNamespace(typeInfo.Assembly), GetResourcePath(typeInfo.Assembly));
	}

	protected virtual string GetResourcePrefix(TypeInfo typeInfo, string? baseNamespace, string? resourcesRelativePath)
	{
		ArgumentNullThrowHelper.ThrowIfNull(typeInfo, "typeInfo");
		ArgumentThrowHelper.ThrowIfNullOrEmpty(baseNamespace, "baseNamespace");
		ArgumentThrowHelper.ThrowIfNullOrEmpty(typeInfo.FullName, "typeInfo.FullName");
		if (string.IsNullOrEmpty(resourcesRelativePath))
		{
			return typeInfo.FullName;
		}
		return baseNamespace + "." + resourcesRelativePath + TrimPrefix(typeInfo.FullName, baseNamespace + ".");
	}

	protected virtual string GetResourcePrefix(string baseResourceName, string baseNamespace)
	{
		ArgumentThrowHelper.ThrowIfNullOrEmpty(baseResourceName, "baseResourceName");
		ArgumentThrowHelper.ThrowIfNullOrEmpty(baseNamespace, "baseNamespace");
		Assembly assembly = Assembly.Load(new AssemblyName(baseNamespace));
		string rootNamespace = GetRootNamespace(assembly);
		string resourcePath = GetResourcePath(assembly);
		baseResourceName = string.Concat(rootNamespace + "." + resourcePath, TrimPrefix(baseResourceName, baseNamespace + "."));
		return baseResourceName;
	}

	public IStringLocalizer Create(Type resourceSource)
	{
		ArgumentNullThrowHelper.ThrowIfNull(resourceSource, "resourceSource");
		if (!_localizerCache.TryGetValue(resourceSource.AssemblyQualifiedName, out ResourceManagerStringLocalizer value))
		{
			TypeInfo typeInfo = resourceSource.GetTypeInfo();
			string resourcePrefix = GetResourcePrefix(typeInfo);
			Assembly assembly = typeInfo.Assembly;
			value = CreateResourceManagerStringLocalizer(assembly, resourcePrefix);
			_localizerCache[resourceSource.AssemblyQualifiedName] = value;
		}
		return value;
	}

	public IStringLocalizer Create(string baseName, string location)
	{
		ArgumentNullThrowHelper.ThrowIfNull(baseName, "baseName");
		ArgumentNullThrowHelper.ThrowIfNull(location, "location");
		return _localizerCache.GetOrAdd("B=" + baseName + ",L=" + location, (string _) =>
		{
			Assembly assembly = Assembly.Load(new AssemblyName(location));
			baseName = GetResourcePrefix(baseName, location);
			return CreateResourceManagerStringLocalizer(assembly, baseName);
		});
	}

	protected virtual ResourceManagerStringLocalizer CreateResourceManagerStringLocalizer(Assembly assembly, string baseName)
	{
		return new ResourceManagerStringLocalizer(new ResourceManager(baseName, assembly), assembly, baseName, _resourceNamesCache, _loggerFactory.CreateLogger<ResourceManagerStringLocalizer>());
	}

	protected virtual string GetResourcePrefix(string location, string baseName, string resourceLocation)
	{
		return location + "." + resourceLocation + TrimPrefix(baseName, location + ".");
	}

	protected virtual ResourceLocationAttribute? GetResourceLocationAttribute(Assembly assembly)
	{
		return assembly.GetCustomAttribute<ResourceLocationAttribute>();
	}

	protected virtual RootNamespaceAttribute? GetRootNamespaceAttribute(Assembly assembly)
	{
		return assembly.GetCustomAttribute<RootNamespaceAttribute>();
	}

	private string GetRootNamespace(Assembly assembly)
	{
		RootNamespaceAttribute rootNamespaceAttribute = GetRootNamespaceAttribute(assembly);
		if (rootNamespaceAttribute != null)
		{
			return rootNamespaceAttribute.RootNamespace;
		}
		return assembly.GetName().Name;
	}

	private string GetResourcePath(Assembly assembly)
	{
		ResourceLocationAttribute resourceLocationAttribute = GetResourceLocationAttribute(assembly);
		return ((resourceLocationAttribute == null) ? _resourcesRelativePath : (resourceLocationAttribute.ResourceLocation + ".")).Replace(Path.DirectorySeparatorChar, '.').Replace(Path.AltDirectorySeparatorChar, '.');
	}

	private static string TrimPrefix(string name, string prefix)
	{
		if (name.StartsWith(prefix, StringComparison.Ordinal))
		{
			return name.Substring(prefix.Length);
		}
		return name;
	}
}
