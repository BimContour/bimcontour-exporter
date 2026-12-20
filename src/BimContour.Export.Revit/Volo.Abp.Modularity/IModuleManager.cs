using System.Threading.Tasks;

namespace Volo.Abp.Modularity;

internal interface IModuleManager
{
	Task InitializeModulesAsync(ApplicationInitializationContext context);

	void InitializeModules(ApplicationInitializationContext context);

	Task ShutdownModulesAsync(ApplicationShutdownContext context);

	void ShutdownModules(ApplicationShutdownContext context);
}
