using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Volo.Abp.Localization.External;
using Volo.Abp.Threading;

namespace Volo.Abp.Localization;

internal class AbpStringLocalizerFactory : IStringLocalizerFactory, IAbpStringLocalizerFactory
{
	protected class StringLocalizerCacheItem
	{
		public AbpDictionaryBasedStringLocalizer Localizer { get; }

		public StringLocalizerCacheItem(AbpDictionaryBasedStringLocalizer localizer)
		{
			Localizer = localizer;
		}
	}

	protected internal AbpLocalizationOptions AbpLocalizationOptions { get; }

	protected ResourceManagerStringLocalizerFactory InnerFactory { get; }

	protected IServiceProvider ServiceProvider { get; }

	protected IExternalLocalizationStore ExternalLocalizationStore { get; }

	protected ConcurrentDictionary<string, StringLocalizerCacheItem> LocalizerCache { get; }

	protected SemaphoreSlim LocalizerCacheSemaphore { get; } = new SemaphoreSlim(1, 1);

	public AbpStringLocalizerFactory(ResourceManagerStringLocalizerFactory innerFactory, IOptions<AbpLocalizationOptions> abpLocalizationOptions, IServiceProvider serviceProvider, IExternalLocalizationStore externalLocalizationStore)
	{
		InnerFactory = innerFactory;
		ServiceProvider = serviceProvider;
		ExternalLocalizationStore = externalLocalizationStore;
		AbpLocalizationOptions = abpLocalizationOptions.Value;
		LocalizerCache = new ConcurrentDictionary<string, StringLocalizerCacheItem>();
	}

	public virtual IStringLocalizer Create(Type resourceType)
	{
		return Create(resourceType, lockCache: true);
	}

	private IStringLocalizer Create(Type resourceType, bool lockCache)
	{
		LocalizationResourceBase orNull = AbpLocalizationOptions.Resources.GetOrNull(resourceType);
		if (orNull == null)
		{
			return InnerFactory.Create(resourceType);
		}
		return CreateInternal(orNull.ResourceName, orNull, lockCache);
	}

	public IStringLocalizer? CreateByResourceNameOrNull(string resourceName)
	{
		return CreateByResourceNameOrNullInternal(resourceName, lockCache: true);
	}

	private IStringLocalizer? CreateByResourceNameOrNullInternal(string resourceName, bool lockCache)
	{
		LocalizationResourceBase localizationResourceBase = AbpLocalizationOptions.Resources.GetOrDefault(resourceName);
		if (localizationResourceBase == null)
		{
			localizationResourceBase = ExternalLocalizationStore.GetResourceOrNull(resourceName);
			if (localizationResourceBase == null)
			{
				return null;
			}
		}
		return CreateInternal(resourceName, localizationResourceBase, lockCache);
	}

	public Task<IStringLocalizer?> CreateByResourceNameOrNullAsync(string resourceName)
	{
		return CreateByResourceNameOrNullInternalAsync(resourceName, lockCache: true);
	}

	private async Task<IStringLocalizer?> CreateByResourceNameOrNullInternalAsync(string resourceName, bool lockCache)
	{
		LocalizationResourceBase localizationResourceBase = AbpLocalizationOptions.Resources.GetOrDefault(resourceName);
		if (localizationResourceBase == null)
		{
			localizationResourceBase = await ExternalLocalizationStore.GetResourceOrNullAsync(resourceName).ConfigureAwait(continueOnCapturedContext: false);
			if (localizationResourceBase == null)
			{
				return null;
			}
		}
		return await CreateInternalAsync(resourceName, localizationResourceBase, lockCache).ConfigureAwait(continueOnCapturedContext: false);
	}

	private IStringLocalizer CreateInternal(string resourceName, LocalizationResourceBase resource, bool lockCache)
	{
		if (LocalizerCache.TryGetValue(resourceName, out StringLocalizerCacheItem value))
		{
			return value.Localizer;
		}
		if (lockCache)
		{
			using (LocalizerCacheSemaphore.Lock())
			{
				return GetOrCreateLocalizer();
			}
		}
		return GetOrCreateLocalizer();
		IStringLocalizer GetOrCreateLocalizer()
		{
			if (LocalizerCache.TryGetValue(resourceName, out StringLocalizerCacheItem value2))
			{
				return value2.Localizer;
			}
			return LocalizerCache.GetOrAdd(resourceName, (string _) => CreateStringLocalizerCacheItem(resource)).Localizer;
		}
	}

	private async Task<IStringLocalizer> CreateInternalAsync(string resourceName, LocalizationResourceBase resource, bool lockCache)
	{
		if (LocalizerCache.TryGetValue(resourceName, out StringLocalizerCacheItem value))
		{
			return value.Localizer;
		}
		if (lockCache)
		{
			using (await LocalizerCacheSemaphore.LockAsync().ConfigureAwait(continueOnCapturedContext: false))
			{
				return await GetOrCreateLocalizerAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		return await GetOrCreateLocalizerAsync().ConfigureAwait(continueOnCapturedContext: false);
		async Task<IStringLocalizer> GetOrCreateLocalizerAsync()
		{
			if (LocalizerCache.TryGetValue(resourceName, out StringLocalizerCacheItem value2))
			{
				return value2.Localizer;
			}
			StringLocalizerCacheItem stringLocalizerCacheItem = await CreateStringLocalizerCacheItemAsync(resource).ConfigureAwait(continueOnCapturedContext: false);
			LocalizerCache[resourceName] = stringLocalizerCacheItem;
			return stringLocalizerCacheItem.Localizer;
		}
	}

	private StringLocalizerCacheItem CreateStringLocalizerCacheItem(LocalizationResourceBase resource)
	{
		foreach (Type globalContributor in AbpLocalizationOptions.GlobalContributors)
		{
			resource.Contributors.Add(Activator.CreateInstance(globalContributor).As<ILocalizationResourceContributor>());
		}
		LocalizationResourceInitializationContext context = new LocalizationResourceInitializationContext(resource, ServiceProvider);
		foreach (ILocalizationResourceContributor contributor in resource.Contributors)
		{
			contributor.Initialize(context);
		}
		return new StringLocalizerCacheItem(new AbpDictionaryBasedStringLocalizer(resource, (from x in resource.BaseResourceNames
			select CreateByResourceNameOrNullInternal(x, lockCache: false) into x
			where x != null
			select x).ToList(), AbpLocalizationOptions));
	}

	private async Task<StringLocalizerCacheItem> CreateStringLocalizerCacheItemAsync(LocalizationResourceBase resource)
	{
		foreach (Type globalContributor in AbpLocalizationOptions.GlobalContributors)
		{
			resource.Contributors.Add(Activator.CreateInstance(globalContributor).As<ILocalizationResourceContributor>());
		}
		LocalizationResourceInitializationContext context = new LocalizationResourceInitializationContext(resource, ServiceProvider);
		foreach (ILocalizationResourceContributor contributor in resource.Contributors)
		{
			contributor.Initialize(context);
		}
		List<IStringLocalizer> baseLocalizers = new List<IStringLocalizer>();
		foreach (string baseResourceName in resource.BaseResourceNames)
		{
			IStringLocalizer stringLocalizer = await CreateByResourceNameOrNullInternalAsync(baseResourceName, lockCache: false).ConfigureAwait(continueOnCapturedContext: false);
			if (stringLocalizer != null)
			{
				baseLocalizers.Add(stringLocalizer);
			}
		}
		return new StringLocalizerCacheItem(new AbpDictionaryBasedStringLocalizer(resource, baseLocalizers, AbpLocalizationOptions));
	}

	public virtual IStringLocalizer Create(string baseName, string location)
	{
		return InnerFactory.Create(baseName, location);
	}

	internal static void Replace(IServiceCollection services)
	{
		services.Replace(ServiceDescriptor.Singleton<IStringLocalizerFactory, AbpStringLocalizerFactory>());
		services.AddSingleton<ResourceManagerStringLocalizerFactory>();
	}

	public IStringLocalizer? CreateDefaultOrNull()
	{
		if (AbpLocalizationOptions.DefaultResourceType == null)
		{
			return null;
		}
		return Create(AbpLocalizationOptions.DefaultResourceType);
	}
}
