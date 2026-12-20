using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.DependencyInjection;
using Volo.Abp.DynamicProxy;
using Volo.Abp.Internal.Telemetry.Activity.Contracts;

namespace Volo.Abp.Internal.Telemetry.Activity.Providers;

internal abstract class TelemetryActivityEventEnricher : ITelemetryActivityEventEnricher, IScopedDependency
{
	private readonly IServiceProvider _serviceProvider;

	public virtual int ExecutionOrder { get; set; }

	protected bool IgnoreChildren { get; set; }

	protected virtual Type? ReplaceParentType { get; set; }

	protected TelemetryActivityEventEnricher(IServiceProvider serviceProvider)
	{
		_serviceProvider = serviceProvider;
	}

	public async Task EnrichAsync(ActivityContext context)
	{
		if (await CanExecuteAsync(context).ConfigureAwait(continueOnCapturedContext: false))
		{
			await ExecuteAsync(context).ConfigureAwait(continueOnCapturedContext: false);
			await ExecuteChildrenAsync(context).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	protected virtual Task<bool> CanExecuteAsync(ActivityContext context)
	{
		return Task.FromResult(result: true);
	}

	protected abstract Task ExecuteAsync(ActivityContext context);

	protected virtual async Task ExecuteChildrenAsync(ActivityContext context)
	{
		if (IgnoreChildren)
		{
			return;
		}
		using IServiceScope scope = _serviceProvider.CreateScope();
		ITelemetryActivityEventEnricher[] children = GetChildren(scope.ServiceProvider);
		for (int i = 0; i < children.Length; i++)
		{
			await children[i].EnrichAsync(context).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private ITelemetryActivityEventEnricher[] GetChildren(IServiceProvider serviceProvider)
	{
		Type type = ReplaceParentType ?? ProxyHelper.GetUnProxiedType(this);
		Type type2 = typeof(IHasParentTelemetryActivityEventEnricher<>).MakeGenericType(type);
		Type serviceType = typeof(IEnumerable<>).MakeGenericType(type2);
		return ((IEnumerable<object>)serviceProvider.GetRequiredService(serviceType)).Cast<ITelemetryActivityEventEnricher>().ToArray();
	}
}
