using System.Threading.Tasks;

namespace Volo.Abp;

internal interface IOnApplicationInitialization
{
	Task OnApplicationInitializationAsync(ApplicationInitializationContext context);

	void OnApplicationInitialization(ApplicationInitializationContext context);
}
