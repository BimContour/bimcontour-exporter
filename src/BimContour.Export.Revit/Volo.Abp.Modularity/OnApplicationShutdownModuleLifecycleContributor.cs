using System.Threading.Tasks;

namespace Volo.Abp.Modularity;

internal class OnApplicationShutdownModuleLifecycleContributor : ModuleLifecycleContributorBase
{
	public override async Task ShutdownAsync(ApplicationShutdownContext context, IAbpModule module)
	{
		if (module is IOnApplicationShutdown onApplicationShutdown)
		{
			await onApplicationShutdown.OnApplicationShutdownAsync(context).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	public override void Shutdown(ApplicationShutdownContext context, IAbpModule module)
	{
		(module as IOnApplicationShutdown)?.OnApplicationShutdown(context);
	}
}
