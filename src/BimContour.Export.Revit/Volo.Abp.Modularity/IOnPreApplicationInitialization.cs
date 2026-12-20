using System.Threading.Tasks;

namespace Volo.Abp.Modularity;

internal interface IOnPreApplicationInitialization
{
	Task OnPreApplicationInitializationAsync(ApplicationInitializationContext context);

	void OnPreApplicationInitialization(ApplicationInitializationContext context);
}
