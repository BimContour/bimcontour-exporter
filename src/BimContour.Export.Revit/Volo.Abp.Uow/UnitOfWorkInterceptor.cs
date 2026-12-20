using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Volo.Abp.DependencyInjection;
using Volo.Abp.DynamicProxy;

namespace Volo.Abp.Uow;

internal class UnitOfWorkInterceptor : AbpInterceptor, ITransientDependency
{
	private readonly IServiceScopeFactory _serviceScopeFactory;

	public UnitOfWorkInterceptor(IServiceScopeFactory serviceScopeFactory)
	{
		_serviceScopeFactory = serviceScopeFactory;
	}

	public override async Task InterceptAsync(IAbpMethodInvocation invocation)
	{
		if (!UnitOfWorkHelper.IsUnitOfWorkMethod(invocation.Method, out UnitOfWorkAttribute unitOfWorkAttribute))
		{
			await invocation.ProceedAsync().ConfigureAwait(continueOnCapturedContext: false);
			return;
		}
		using IServiceScope scope = _serviceScopeFactory.CreateScope();
		AbpUnitOfWorkOptions options = CreateOptions(scope.ServiceProvider, invocation, unitOfWorkAttribute);
		IUnitOfWorkManager unitOfWorkManager = scope.ServiceProvider.GetRequiredService<IUnitOfWorkManager>();
		if (unitOfWorkManager.TryBeginReserved("_AbpActionUnitOfWork", options))
		{
			await invocation.ProceedAsync().ConfigureAwait(continueOnCapturedContext: false);
			if (unitOfWorkManager.Current != null)
			{
				await unitOfWorkManager.Current.SaveChangesAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
			return;
		}
		using IUnitOfWork uow = unitOfWorkManager.Begin(options);
		await invocation.ProceedAsync().ConfigureAwait(continueOnCapturedContext: false);
		await uow.CompleteAsync().ConfigureAwait(continueOnCapturedContext: false);
	}

	private AbpUnitOfWorkOptions CreateOptions(IServiceProvider serviceProvider, IAbpMethodInvocation invocation, UnitOfWorkAttribute? unitOfWorkAttribute)
	{
		AbpUnitOfWorkOptions abpUnitOfWorkOptions = new AbpUnitOfWorkOptions();
		unitOfWorkAttribute?.SetOptions(abpUnitOfWorkOptions);
		if (unitOfWorkAttribute == null || !unitOfWorkAttribute.IsTransactional.HasValue)
		{
			AbpUnitOfWorkDefaultOptions value = serviceProvider.GetRequiredService<IOptions<AbpUnitOfWorkDefaultOptions>>().Value;
			abpUnitOfWorkOptions.IsTransactional = value.CalculateIsTransactional(serviceProvider.GetRequiredService<IUnitOfWorkTransactionBehaviourProvider>().IsTransactional ?? (!invocation.Method.Name.StartsWith("Get", StringComparison.InvariantCultureIgnoreCase)));
		}
		return abpUnitOfWorkOptions;
	}
}
