using System;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Extensions.DependencyInjection.ServiceLookup;

internal abstract class CompiledServiceProviderEngine : ServiceProviderEngine
{
	public ILEmitResolverBuilder ResolverBuilder { get; }

	[_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ERequiresDynamicCode("Creates DynamicMethods")]
	public CompiledServiceProviderEngine(ServiceProvider provider)
	{
		ResolverBuilder = new ILEmitResolverBuilder(provider);
	}

	public override Func<ServiceProviderEngineScope, object?> RealizeService(ServiceCallSite callSite)
	{
		return ResolverBuilder.Build(callSite);
	}
}
