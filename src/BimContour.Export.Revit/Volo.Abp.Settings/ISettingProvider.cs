using System.Collections.Generic;
using System.Threading.Tasks;

namespace Volo.Abp.Settings;

internal interface ISettingProvider
{
	Task<string?> GetOrNullAsync(string name);

	Task<List<SettingValue>> GetAllAsync(string[] names);

	Task<List<SettingValue>> GetAllAsync();
}
