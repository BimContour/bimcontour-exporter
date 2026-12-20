using System;
using System.Reflection;
using Volo.Abp.DependencyInjection;
using Volo.Abp.DynamicProxy;

namespace Volo.Abp.Uow;

internal static class UnitOfWorkInterceptorRegistrar
{
	public static void RegisterIfNeeded(IOnServiceRegistredContext context)
	{
		if (ShouldIntercept(context.ImplementationType))
		{
			context.Interceptors.TryAdd<UnitOfWorkInterceptor>();
		}
	}

	private static bool ShouldIntercept(Type type)
	{
		if (!DynamicProxyIgnoreTypes.Contains(type))
		{
			return UnitOfWorkHelper.IsUnitOfWorkType(type.GetTypeInfo());
		}
		return false;
	}
}
