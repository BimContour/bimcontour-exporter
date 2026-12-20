using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Resources;

namespace Microsoft.Extensions.Localization;

internal class ResourceManagerStringProvider : IResourceStringProvider
{
	private readonly IResourceNamesCache _resourceNamesCache;

	private readonly ResourceManager _resourceManager;

	private readonly Assembly _assembly;

	private readonly string _resourceBaseName;

	public ResourceManagerStringProvider(IResourceNamesCache resourceCache, ResourceManager resourceManager, Assembly assembly, string baseName)
	{
		_resourceManager = resourceManager;
		_resourceNamesCache = resourceCache;
		_assembly = assembly;
		_resourceBaseName = baseName;
	}

	private string GetResourceCacheKey(CultureInfo culture)
	{
		string baseName = _resourceManager.BaseName;
		return "Culture=" + culture.Name + ";resourceName=" + baseName + ";Assembly=" + _assembly.FullName;
	}

	private string GetResourceName(CultureInfo culture)
	{
		string text = _resourceBaseName;
		if (!string.IsNullOrEmpty(culture.Name))
		{
			text = text + "." + culture.Name;
		}
		return text + ".resources";
	}

	public IList<string>? GetAllResourceStrings(CultureInfo culture, bool throwOnMissing)
	{
		string resourceCacheKey = GetResourceCacheKey(culture);
		return _resourceNamesCache.GetOrAdd(resourceCacheKey, (string _) =>
		{
			ResourceSet resourceSet = _resourceManager.GetResourceSet(culture, createIfNotExists: true, tryParents: false);
			if (resourceSet == null)
			{
				if (throwOnMissing)
				{
					throw new MissingManifestResourceException(Resources.FormatLocalization_MissingManifest(GetResourceName(culture)));
				}
				return (IList<string>)null;
			}
			List<string> list = new List<string>();
			foreach (DictionaryEntry? item2 in resourceSet)
			{
				if (item2?.Key is string item)
				{
					list.Add(item);
				}
			}
			return list;
		});
	}
}
