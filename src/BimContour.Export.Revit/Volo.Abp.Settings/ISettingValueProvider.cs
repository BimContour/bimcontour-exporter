using System.Collections.Generic;
using System.Threading.Tasks;

namespace Volo.Abp.Settings;

internal interface ISettingValueProvider
{
	string Name { get; }

	Task<string?> GetOrNullAsync(SettingDefinition setting);

	Task<List<SettingValue>> GetAllAsync(SettingDefinition[] settings);
}
