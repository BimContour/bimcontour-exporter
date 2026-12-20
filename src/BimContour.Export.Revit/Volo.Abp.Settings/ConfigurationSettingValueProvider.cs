using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp.Settings;

internal class ConfigurationSettingValueProvider : ISettingValueProvider, ITransientDependency
{
	public const string ConfigurationNamePrefix = "Settings:";

	public const string ProviderName = "C";

	public string Name => "C";

	protected IConfiguration Configuration { get; }

	public ConfigurationSettingValueProvider(IConfiguration configuration)
	{
		Configuration = configuration;
	}

	public virtual Task<string?> GetOrNullAsync(SettingDefinition setting)
	{
		return Task.FromResult(Configuration["Settings:" + setting.Name]);
	}

	public Task<List<SettingValue>> GetAllAsync(SettingDefinition[] settings)
	{
		return Task.FromResult(settings.Select((SettingDefinition x) => new SettingValue(x.Name, Configuration["Settings:" + x.Name])).ToList());
	}
}
