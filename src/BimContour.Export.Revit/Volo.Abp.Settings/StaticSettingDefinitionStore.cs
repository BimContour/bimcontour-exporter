using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Volo.Abp.DependencyInjection;
using Volo.Abp.StaticDefinitions;

namespace Volo.Abp.Settings;

internal class StaticSettingDefinitionStore : IStaticSettingDefinitionStore, ISingletonDependency
{
	protected IServiceProvider ServiceProvider { get; }

	protected AbpSettingOptions Options { get; }

	protected IStaticDefinitionCache<SettingDefinition, Dictionary<string, SettingDefinition>> DefinitionCache { get; }

	public StaticSettingDefinitionStore(IServiceProvider serviceProvider, IOptions<AbpSettingOptions> options, IStaticDefinitionCache<SettingDefinition, Dictionary<string, SettingDefinition>> definitionCache)
	{
		ServiceProvider = serviceProvider;
		Options = options.Value;
		DefinitionCache = definitionCache;
	}

	public virtual async Task<SettingDefinition> GetAsync(string name)
	{
		Check.NotNull<string>(name, "name");
		return (await GetOrNullAsync(name).ConfigureAwait(continueOnCapturedContext: false)) ?? throw new AbpException("Undefined setting: " + name);
	}

	public virtual async Task<IReadOnlyList<SettingDefinition>> GetAllAsync()
	{
		return (await GetSettingDefinitionsAsync().ConfigureAwait(continueOnCapturedContext: false)).Values.ToImmutableList();
	}

	public virtual async Task<SettingDefinition?> GetOrNullAsync(string name)
	{
		return (await GetSettingDefinitionsAsync().ConfigureAwait(continueOnCapturedContext: false)).GetOrDefault(name);
	}

	protected virtual async Task<Dictionary<string, SettingDefinition>> GetSettingDefinitionsAsync()
	{
		return await DefinitionCache.GetOrCreateAsync(CreateSettingDefinitionsAsync).ConfigureAwait(continueOnCapturedContext: false);
	}

	protected virtual Task<Dictionary<string, SettingDefinition>> CreateSettingDefinitionsAsync()
	{
		Dictionary<string, SettingDefinition> dictionary = new Dictionary<string, SettingDefinition>();
		IServiceScope scope = ServiceProvider.CreateScope();
		try
		{
			foreach (ISettingDefinitionProvider item in Options.DefinitionProviders.Select((Type p) => scope.ServiceProvider.GetRequiredService(p) as ISettingDefinitionProvider).ToList())
			{
				item?.Define(new SettingDefinitionContext(dictionary));
			}
		}
		finally
		{
			if (scope != null)
			{
				scope.Dispose();
			}
		}
		return Task.FromResult(dictionary);
	}
}
