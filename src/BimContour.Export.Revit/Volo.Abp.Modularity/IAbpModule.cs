using System.Threading.Tasks;

namespace Volo.Abp.Modularity;

internal interface IAbpModule
{
	Task ConfigureServicesAsync(ServiceConfigurationContext context);

	void ConfigureServices(ServiceConfigurationContext context);
}
