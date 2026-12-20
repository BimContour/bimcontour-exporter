using System.Threading.Tasks;

namespace Volo.Abp.Modularity;

internal class OnApplicationInitializationModuleLifecycleContributor : ModuleLifecycleContributorBase
{
	public override async Task InitializeAsync(ApplicationInitializationContext context, IAbpModule module)
	{
		if (module is IOnApplicationInitialization onApplicationInitialization)
		{
			await onApplicationInitialization.OnApplicationInitializationAsync(context).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	public override void Initialize(ApplicationInitializationContext context, IAbpModule module)
	{
		(module as IOnApplicationInitialization)?.OnApplicationInitialization(context);
	}
}
