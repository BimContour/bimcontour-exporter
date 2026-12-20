using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp.Modularity;

internal abstract class ModuleLifecycleContributorBase : IModuleLifecycleContributor, ITransientDependency
{
	public virtual Task InitializeAsync(ApplicationInitializationContext context, IAbpModule module)
	{
		return Task.CompletedTask;
	}

	public virtual void Initialize(ApplicationInitializationContext context, IAbpModule module)
	{
	}

	public virtual Task ShutdownAsync(ApplicationShutdownContext context, IAbpModule module)
	{
		return Task.CompletedTask;
	}

	public virtual void Shutdown(ApplicationShutdownContext context, IAbpModule module)
	{
	}
}
