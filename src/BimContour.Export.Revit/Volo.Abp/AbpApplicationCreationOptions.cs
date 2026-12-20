using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Modularity.PlugIns;

namespace Volo.Abp;

internal class AbpApplicationCreationOptions
{
	public IServiceCollection Services { get; }

	public PlugInSourceList PlugInSources { get; }

	public AbpConfigurationBuilderOptions Configuration { get; }

	public bool SkipConfigureServices { get; set; }

	public string? ApplicationName { get; set; }

	public string? Environment { get; set; }

	public AbpApplicationCreationOptions(IServiceCollection services)
	{
		Services = Check.NotNull(services, "services");
		PlugInSources = new PlugInSourceList();
		Configuration = new AbpConfigurationBuilderOptions();
	}
}
