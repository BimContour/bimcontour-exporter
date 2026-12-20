using System.Threading.Tasks;

namespace Volo.Abp.Modularity;

internal interface IPreConfigureServices
{
	Task PreConfigureServicesAsync(ServiceConfigurationContext context);

	void PreConfigureServices(ServiceConfigurationContext context);
}
