using System.Collections.Generic;
using System.Collections.Immutable;

namespace Volo.Abp.Settings;

internal class SettingDefinitionContext : ISettingDefinitionContext
{
	protected Dictionary<string, SettingDefinition> Settings { get; }

	public SettingDefinitionContext(Dictionary<string, SettingDefinition> settings)
	{
		Settings = settings;
	}

	public virtual SettingDefinition? GetOrNull(string name)
	{
		return Settings.GetOrDefault(name);
	}

	public virtual IReadOnlyList<SettingDefinition> GetAll()
	{
		return Settings.Values.ToImmutableList();
	}

	public virtual void Add(params SettingDefinition[] definitions)
	{
		if (!definitions.IsNullOrEmpty())
		{
			foreach (SettingDefinition settingDefinition in definitions)
			{
				Settings[settingDefinition.Name] = settingDefinition;
			}
		}
	}
}
