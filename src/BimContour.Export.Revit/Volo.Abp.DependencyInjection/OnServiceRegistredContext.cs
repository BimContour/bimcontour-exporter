using System;
using Volo.Abp.Collections;
using Volo.Abp.DynamicProxy;

namespace Volo.Abp.DependencyInjection;

internal class OnServiceRegistredContext : IOnServiceRegistredContext
{
	public virtual ITypeList<IAbpInterceptor> Interceptors { get; }

	public virtual Type ServiceType { get; }

	public virtual Type ImplementationType { get; }

	public virtual object? ServiceKey { get; }

	public OnServiceRegistredContext(Type serviceType, Type implementationType, object? serviceKey = null)
	{
		ServiceType = Check.NotNull(serviceType, "serviceType");
		ImplementationType = Check.NotNull(implementationType, "implementationType");
		ServiceKey = serviceKey;
		Interceptors = new TypeList<IAbpInterceptor>();
	}
}
