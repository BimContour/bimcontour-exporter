using System;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Extensions.DependencyInjection.ServiceLookup;

internal sealed class ILEmitServiceProviderEngine : ServiceProviderEngine
{
	private readonly ILEmitResolverBuilder _expressionResolverBuilder;

	[_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ERequiresDynamicCode("Creates DynamicMethods")]
	public ILEmitServiceProviderEngine(ServiceProvider serviceProvider)
	{
		_expressionResolverBuilder = new ILEmitResolverBuilder(serviceProvider);
	}

	public override Func<ServiceProviderEngineScope, object?> RealizeService(ServiceCallSite callSite)
	{
		return _expressionResolverBuilder.Build(callSite);
	}
}
