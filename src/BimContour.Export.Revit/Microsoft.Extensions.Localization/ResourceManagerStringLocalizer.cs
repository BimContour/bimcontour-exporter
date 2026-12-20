using System;
using System.CodeDom.Compiler;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Resources;
using Microsoft.AspNetCore.Shared;
using Microsoft.Extensions.Logging;

namespace Microsoft.Extensions.Localization;

internal class ResourceManagerStringLocalizer : IStringLocalizer
{
	private static class Log
	{
		[GeneratedCode("Microsoft.Extensions.Logging.Generators", "10.0.14.27113")]
		private static readonly Action<ILogger, string, string, CultureInfo, Exception> __SearchedLocationCallback = LoggerMessage.Define<string, string, CultureInfo>(LogLevel.Debug, new EventId(1, "SearchedLocation"), "ResourceManagerStringLocalizer searched for '{Key}' in '{LocationSearched}' with culture '{Culture}'.", new LogDefineOptions
		{
			SkipEnabledCheck = true
		});

		[LoggerMessage(1, LogLevel.Debug, "ResourceManagerStringLocalizer searched for '{Key}' in '{LocationSearched}' with culture '{Culture}'.", EventName = "SearchedLocation")]
		[GeneratedCode("Microsoft.Extensions.Logging.Generators", "10.0.14.27113")]
		public static void SearchedLocation(ILogger logger, string key, string locationSearched, CultureInfo culture)
		{
			if (logger.IsEnabled(LogLevel.Debug))
			{
				__SearchedLocationCallback(logger, key, locationSearched, culture, null);
			}
		}
	}

	private readonly ConcurrentDictionary<string, object> _missingManifestCache = new ConcurrentDictionary<string, object>();

	private readonly IResourceNamesCache _resourceNamesCache;

	private readonly ResourceManager _resourceManager;

	private readonly IResourceStringProvider _resourceStringProvider;

	private readonly string _resourceBaseName;

	private readonly ILogger _logger;

	public virtual LocalizedString this[string name]
	{
		get
		{
			ArgumentNullThrowHelper.ThrowIfNull(name, "name");
			string stringSafely = GetStringSafely(name, null);
			return new LocalizedString(name, stringSafely ?? name, stringSafely == null, _resourceBaseName);
		}
	}

	public virtual LocalizedString this[string name, params object[] arguments]
	{
		get
		{
			ArgumentNullThrowHelper.ThrowIfNull(name, "name");
			string stringSafely = GetStringSafely(name, null);
			string value = string.Format(CultureInfo.CurrentCulture, stringSafely ?? name, arguments);
			return new LocalizedString(name, value, stringSafely == null, _resourceBaseName);
		}
	}

	public ResourceManagerStringLocalizer(ResourceManager resourceManager, Assembly resourceAssembly, string baseName, IResourceNamesCache resourceNamesCache, ILogger logger)
		: this(resourceManager, new AssemblyWrapper(resourceAssembly), baseName, resourceNamesCache, logger)
	{
	}

	internal ResourceManagerStringLocalizer(ResourceManager resourceManager, AssemblyWrapper resourceAssemblyWrapper, string baseName, IResourceNamesCache resourceNamesCache, ILogger logger)
		: this(resourceManager, new ResourceManagerStringProvider(resourceNamesCache, resourceManager, resourceAssemblyWrapper.Assembly, baseName), baseName, resourceNamesCache, logger)
	{
	}

	internal ResourceManagerStringLocalizer(ResourceManager resourceManager, IResourceStringProvider resourceStringProvider, string baseName, IResourceNamesCache resourceNamesCache, ILogger logger)
	{
		ArgumentNullThrowHelper.ThrowIfNull(resourceManager, "resourceManager");
		ArgumentNullThrowHelper.ThrowIfNull(resourceStringProvider, "resourceStringProvider");
		ArgumentNullThrowHelper.ThrowIfNull(baseName, "baseName");
		ArgumentNullThrowHelper.ThrowIfNull(resourceNamesCache, "resourceNamesCache");
		ArgumentNullThrowHelper.ThrowIfNull(logger, "logger");
		_resourceStringProvider = resourceStringProvider;
		_resourceManager = resourceManager;
		_resourceBaseName = baseName;
		_resourceNamesCache = resourceNamesCache;
		_logger = logger;
	}

	public virtual IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures)
	{
		return GetAllStrings(includeParentCultures, CultureInfo.CurrentUICulture);
	}

	protected IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures, CultureInfo culture)
	{
		ArgumentNullThrowHelper.ThrowIfNull(culture, "culture");
		IEnumerable<string> enumerable;
		if (!includeParentCultures)
		{
			IEnumerable<string> allResourceStrings = _resourceStringProvider.GetAllResourceStrings(culture, throwOnMissing: true);
			enumerable = allResourceStrings;
		}
		else
		{
			enumerable = GetResourceNamesFromCultureHierarchy(culture);
		}
		IEnumerable<string> enumerable2 = enumerable;
		foreach (string item in enumerable2 ?? Enumerable.Empty<string>())
		{
			string stringSafely = GetStringSafely(item, culture);
			yield return new LocalizedString(item, stringSafely ?? item, stringSafely == null, _resourceBaseName);
		}
	}

	protected string? GetStringSafely(string name, CultureInfo? culture)
	{
		ArgumentNullThrowHelper.ThrowIfNull(name, "name");
		CultureInfo cultureInfo = culture ?? CultureInfo.CurrentUICulture;
		string key = "name=" + name + "&culture=" + cultureInfo.Name;
		Log.SearchedLocation(_logger, name, _resourceBaseName, cultureInfo);
		if (_missingManifestCache.ContainsKey(key))
		{
			return null;
		}
		try
		{
			return _resourceManager.GetString(name, culture);
		}
		catch (MissingManifestResourceException)
		{
			_missingManifestCache.TryAdd(key, null);
			return null;
		}
	}

	private IEnumerable<string> GetResourceNamesFromCultureHierarchy(CultureInfo startingCulture)
	{
		CultureInfo cultureInfo = startingCulture;
		HashSet<string> hashSet = new HashSet<string>();
		bool flag = false;
		while (true)
		{
			IList<string> allResourceStrings = _resourceStringProvider.GetAllResourceStrings(cultureInfo, throwOnMissing: false);
			if (allResourceStrings != null)
			{
				foreach (string item in allResourceStrings)
				{
					hashSet.Add(item);
				}
				flag = true;
			}
			if (cultureInfo == cultureInfo.Parent)
			{
				break;
			}
			cultureInfo = cultureInfo.Parent;
		}
		if (!flag)
		{
			throw new MissingManifestResourceException(Resources.Localization_MissingManifest_Parent);
		}
		return hashSet;
	}
}
