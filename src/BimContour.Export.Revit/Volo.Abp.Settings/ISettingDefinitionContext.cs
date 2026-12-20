using System.Collections.Generic;

namespace Volo.Abp.Settings;

internal interface ISettingDefinitionContext
{
	SettingDefinition? GetOrNull(string name);

	IReadOnlyList<SettingDefinition> GetAll();

	void Add(params SettingDefinition[] definitions);
}
