using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Volo.Abp.Settings;

internal class DefaultValueSettingValueProvider : SettingValueProvider
{
	public const string ProviderName = "D";

	public override string Name => "D";

	public DefaultValueSettingValueProvider(ISettingStore settingStore)
		: base(settingStore)
	{
	}

	public override Task<string?> GetOrNullAsync(SettingDefinition setting)
	{
		return Task.FromResult(setting.DefaultValue);
	}

	public override Task<List<SettingValue>> GetAllAsync(SettingDefinition[] settings)
	{
		return Task.FromResult(settings.Select((SettingDefinition x) => new SettingValue(x.Name, x.DefaultValue)).ToList());
	}
}
