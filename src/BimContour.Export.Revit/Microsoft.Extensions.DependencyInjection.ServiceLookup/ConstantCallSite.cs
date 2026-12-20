using System;

namespace Microsoft.Extensions.DependencyInjection.ServiceLookup;

internal sealed class ConstantCallSite : ServiceCallSite
{
	private readonly Type _serviceType;

	internal object? DefaultValue => Value;

	public override Type ServiceType => _serviceType;

	public override Type ImplementationType => DefaultValue?.GetType() ?? _serviceType;

	public override CallSiteKind Kind { get; } = CallSiteKind.Constant;

	public ConstantCallSite(Type serviceType, object? defaultValue, object? serviceKey = null)
		: base(ResultCache.None(serviceType), serviceKey)
	{
		_serviceType = serviceType ?? throw new ArgumentNullException("serviceType");
		if (defaultValue != null && !serviceType.IsInstanceOfType(defaultValue))
		{
			throw new ArgumentException(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.Format(_003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ESR.ConstantCantBeConvertedToServiceType, defaultValue.GetType(), serviceType));
		}
		Value = defaultValue;
	}
}
