using System.Threading.Tasks;

namespace Volo.Abp.Modularity;

internal interface IOnPostApplicationInitialization
{
	Task OnPostApplicationInitializationAsync(ApplicationInitializationContext context);

	void OnPostApplicationInitialization(ApplicationInitializationContext context);
}
