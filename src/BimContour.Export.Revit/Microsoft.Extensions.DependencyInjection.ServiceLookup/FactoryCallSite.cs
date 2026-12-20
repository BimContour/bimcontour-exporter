using System;

namespace Microsoft.Extensions.DependencyInjection.ServiceLookup;

internal sealed class FactoryCallSite : ServiceCallSite
{
	public Func<IServiceProvider, object> Factory { get; }

	public override Type ServiceType { get; }

	public override Type? ImplementationType => null;

	public override CallSiteKind Kind { get; }

	public FactoryCallSite(ResultCache cache, Type serviceType, Func<IServiceProvider, object> factory)
		: base(cache, null)
	{
		Factory = factory;
		ServiceType = serviceType;
	}

	public FactoryCallSite(ResultCache cache, Type serviceType, object serviceKey, Func<IServiceProvider, object, object> factory)
		: base(cache, serviceKey)
	{
		Factory = (IServiceProvider sp) => factory(sp, serviceKey);
		ServiceType = serviceType;
	}
}
