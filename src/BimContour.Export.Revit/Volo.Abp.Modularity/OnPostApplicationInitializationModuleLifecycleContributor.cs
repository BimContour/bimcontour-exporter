using System.Threading.Tasks;

namespace Volo.Abp.Modularity;

internal class OnPostApplicationInitializationModuleLifecycleContributor : ModuleLifecycleContributorBase
{
	public override async Task InitializeAsync(ApplicationInitializationContext context, IAbpModule module)
	{
		if (module is IOnPostApplicationInitialization onPostApplicationInitialization)
		{
			await onPostApplicationInitialization.OnPostApplicationInitializationAsync(context).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	public override void Initialize(ApplicationInitializationContext context, IAbpModule module)
	{
		(module as IOnPostApplicationInitialization)?.OnPostApplicationInitialization(context);
	}
}
