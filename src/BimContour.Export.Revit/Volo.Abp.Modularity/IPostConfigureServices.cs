using System.Threading.Tasks;

namespace Volo.Abp.Modularity;

internal interface IPostConfigureServices
{
	Task PostConfigureServicesAsync(ServiceConfigurationContext context);

	void PostConfigureServices(ServiceConfigurationContext context);
}
