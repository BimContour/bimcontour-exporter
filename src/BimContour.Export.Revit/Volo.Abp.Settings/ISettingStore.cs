using System.Collections.Generic;
using System.Threading.Tasks;

namespace Volo.Abp.Settings;

internal interface ISettingStore
{
	Task<string?> GetOrNullAsync(string name, string? providerName, string? providerKey);

	Task<List<SettingValue>> GetAllAsync(string[] names, string? providerName, string? providerKey);
}
