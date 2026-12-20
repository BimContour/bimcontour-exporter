using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp.Settings;

internal class SettingDefinitionManager : ISettingDefinitionManager, ISingletonDependency
{
	protected readonly IStaticSettingDefinitionStore StaticStore;

	protected readonly IDynamicSettingDefinitionStore DynamicStore;

	public SettingDefinitionManager(IStaticSettingDefinitionStore staticStore, IDynamicSettingDefinitionStore dynamicStore)
	{
		StaticStore = staticStore;
		DynamicStore = dynamicStore;
	}

	public virtual async Task<SettingDefinition> GetAsync(string name)
	{
		return (await GetOrNullAsync(name).ConfigureAwait(continueOnCapturedContext: false)) ?? throw new AbpException("Undefined setting: " + name);
	}

	public virtual async Task<SettingDefinition?> GetOrNullAsync(string name)
	{
		Check.NotNull<string>(name, "name");
		SettingDefinition settingDefinition = await StaticStore.GetOrNullAsync(name).ConfigureAwait(continueOnCapturedContext: false);
		if (settingDefinition == null)
		{
			settingDefinition = await DynamicStore.GetOrNullAsync(name).ConfigureAwait(continueOnCapturedContext: false);
		}
		return settingDefinition;
	}

	public virtual async Task<IReadOnlyList<SettingDefinition>> GetAllAsync()
	{
		IReadOnlyList<SettingDefinition> staticSettings = await StaticStore.GetAllAsync().ConfigureAwait(continueOnCapturedContext: false);
		ImmutableHashSet<string> staticSettingNames = staticSettings.Select((SettingDefinition p) => p.Name).ToImmutableHashSet();
		return staticSettings.Concat((await DynamicStore.GetAllAsync().ConfigureAwait(continueOnCapturedContext: false)).Where((SettingDefinition d) => !staticSettingNames.Contains(d.Name))).ToImmutableList();
	}
}
