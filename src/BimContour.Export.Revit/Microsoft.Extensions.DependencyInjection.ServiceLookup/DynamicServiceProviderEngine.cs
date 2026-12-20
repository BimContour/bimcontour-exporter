using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;

namespace Microsoft.Extensions.DependencyInjection.ServiceLookup;

internal sealed class DynamicServiceProviderEngine : CompiledServiceProviderEngine
{
	private readonly ServiceProvider _serviceProvider;

	[_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ERequiresDynamicCode("Creates DynamicMethods")]
	public DynamicServiceProviderEngine(ServiceProvider serviceProvider)
		: base(serviceProvider)
	{
		_serviceProvider = serviceProvider;
	}

	public override Func<ServiceProviderEngineScope, object?> RealizeService(ServiceCallSite callSite)
	{
		int callCount = 0;
		return (ServiceProviderEngineScope scope) =>
		{
			object? result = CallSiteRuntimeResolver.Instance.Resolve(callSite, scope);
			if (Interlocked.Increment(ref callCount) == 2)
			{
				ThreadPool.UnsafeQueueUserWorkItem((object _) =>
				{
					try
					{
						_serviceProvider.ReplaceServiceAccessor(callSite, base.RealizeService(callSite));
					}
					catch (Exception exception)
					{
						DependencyInjectionEventSource.Log.ServiceRealizationFailed(exception, _serviceProvider.GetHashCode());
					}
				}, null);
			}
			return result;
		};
	}
}
