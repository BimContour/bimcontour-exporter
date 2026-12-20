using System;
using System.Collections.Generic;
using System.Reflection;
using Volo.Abp.DependencyInjection;

namespace Microsoft.Extensions.DependencyInjection;

internal static class ServiceCollectionConventionalRegistrationExtensions
{
	public static IServiceCollection AddConventionalRegistrar(this IServiceCollection services, IConventionalRegistrar registrar)
	{
		GetOrCreateRegistrarList(services).Add(registrar);
		return services;
	}

	public static List<IConventionalRegistrar> GetConventionalRegistrars(this IServiceCollection services)
	{
		return GetOrCreateRegistrarList(services);
	}

	private static ConventionalRegistrarList GetOrCreateRegistrarList(IServiceCollection services)
	{
		ConventionalRegistrarList conventionalRegistrarList = services.GetSingletonInstanceOrNull<IObjectAccessor<ConventionalRegistrarList>>()?.Value;
		if (conventionalRegistrarList == null)
		{
			conventionalRegistrarList = new ConventionalRegistrarList
			{
				new DefaultConventionalRegistrar()
			};
			services.AddObjectAccessor(conventionalRegistrarList);
		}
		return conventionalRegistrarList;
	}

	public static IServiceCollection AddAssemblyOf<T>(this IServiceCollection services)
	{
		return services.AddAssembly(typeof(T).GetTypeInfo().Assembly);
	}

	public static IServiceCollection AddAssembly(this IServiceCollection services, Assembly assembly)
	{
		foreach (IConventionalRegistrar conventionalRegistrar in services.GetConventionalRegistrars())
		{
			conventionalRegistrar.AddAssembly(services, assembly);
		}
		return services;
	}

	public static IServiceCollection AddTypes(this IServiceCollection services, params Type[] types)
	{
		foreach (IConventionalRegistrar conventionalRegistrar in services.GetConventionalRegistrars())
		{
			conventionalRegistrar.AddTypes(services, types);
		}
		return services;
	}

	public static IServiceCollection AddType<TType>(this IServiceCollection services)
	{
		return services.AddType(typeof(TType));
	}

	public static IServiceCollection AddType(this IServiceCollection services, Type type)
	{
		foreach (IConventionalRegistrar conventionalRegistrar in services.GetConventionalRegistrars())
		{
			conventionalRegistrar.AddType(services, type);
		}
		return services;
	}
}
