using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Modularity;

namespace Volo.Abp.Uow;

internal class AbpUnitOfWorkModule : AbpModule
{
	public override void PreConfigureServices(ServiceConfigurationContext context)
	{
		context.Services.OnRegistered(UnitOfWorkInterceptorRegistrar.RegisterIfNeeded);
	}
}
