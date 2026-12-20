using System.Threading.Tasks;

namespace Volo.Abp.Modularity;

internal class OnPreApplicationInitializationModuleLifecycleContributor : ModuleLifecycleContributorBase
{
	public override async Task InitializeAsync(ApplicationInitializationContext context, IAbpModule module)
	{
		if (module is IOnPreApplicationInitialization onPreApplicationInitialization)
		{
			await onPreApplicationInitialization.OnPreApplicationInitializationAsync(context).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	public override void Initialize(ApplicationInitializationContext context, IAbpModule module)
	{
		(module as IOnPreApplicationInitialization)?.OnPreApplicationInitialization(context);
	}
}
