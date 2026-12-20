using System.Collections.Generic;
using System.Threading.Tasks;

namespace Volo.Abp.Settings;

internal interface IDynamicSettingDefinitionStore
{
	Task<SettingDefinition> GetAsync(string name);

	Task<IReadOnlyList<SettingDefinition>> GetAllAsync();

	Task<SettingDefinition?> GetOrNullAsync(string name);
}
