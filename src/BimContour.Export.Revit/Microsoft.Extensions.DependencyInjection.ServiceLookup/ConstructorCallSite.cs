using System;
using System.Reflection;

namespace Microsoft.Extensions.DependencyInjection.ServiceLookup;

internal sealed class ConstructorCallSite : ServiceCallSite
{
	internal ConstructorInfo ConstructorInfo { get; }

	internal ServiceCallSite[] ParameterCallSites { get; }

	public override Type ServiceType { get; }

	public override Type? ImplementationType => ConstructorInfo.DeclaringType;

	public override CallSiteKind Kind { get; } = CallSiteKind.Constructor;

	public ConstructorCallSite(ResultCache cache, Type serviceType, ConstructorInfo constructorInfo, object? serviceKey)
		: this(cache, serviceType, constructorInfo, Array.Empty<ServiceCallSite>(), serviceKey)
	{
	}

	public ConstructorCallSite(ResultCache cache, Type serviceType, ConstructorInfo constructorInfo, ServiceCallSite[] parameterCallSites, object? serviceKey)
		: base(cache, serviceKey)
	{
		if (!serviceType.IsAssignableFrom(constructorInfo.DeclaringType))
		{
			throw new ArgumentException(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.Format(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.ImplementationTypeCantBeConvertedToServiceType, constructorInfo.DeclaringType, serviceType));
		}
		ServiceType = serviceType;
		ConstructorInfo = constructorInfo;
		ParameterCallSites = parameterCallSites;
	}
}
