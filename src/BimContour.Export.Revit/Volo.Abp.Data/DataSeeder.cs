using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Uow;

namespace Volo.Abp.Data;

internal class DataSeeder : IDataSeeder, ITransientDependency
{
	protected IServiceScopeFactory ServiceScopeFactory { get; }

	protected AbpDataSeedOptions Options { get; }

	public DataSeeder(IOptions<AbpDataSeedOptions> options, IServiceScopeFactory serviceScopeFactory)
	{
		ServiceScopeFactory = serviceScopeFactory;
		Options = options.Value;
	}

	[UnitOfWork]
	public virtual async Task SeedAsync(DataSeedContext context)
	{
		using IServiceScope scope = ServiceScopeFactory.CreateScope();
		if (context.Properties.ContainsKey("__SeedInSeparateUow"))
		{
			IUnitOfWorkManager manager = scope.ServiceProvider.GetRequiredService<IUnitOfWorkManager>();
			foreach (Type contributor in Options.Contributors)
			{
				AbpUnitOfWorkOptions options = (context.Properties.TryGetValue("__SeedInSeparateUowOptions", out object value) ? ((AbpUnitOfWorkOptions)value) : new AbpUnitOfWorkOptions());
				bool requiresNew = context.Properties.TryGetValue("__SeedInSeparateUowRequiresNew", out object value2) && (bool)value2;
				using IUnitOfWork uow = manager.Begin(options, requiresNew);
				await ((IDataSeedContributor)scope.ServiceProvider.GetRequiredService(contributor)).SeedAsync(context).ConfigureAwait(continueOnCapturedContext: false);
				await uow.CompleteAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
			return;
		}
		foreach (Type contributor2 in Options.Contributors)
		{
			await ((IDataSeedContributor)scope.ServiceProvider.GetRequiredService(contributor2)).SeedAsync(context).ConfigureAwait(continueOnCapturedContext: false);
		}
	}
}
