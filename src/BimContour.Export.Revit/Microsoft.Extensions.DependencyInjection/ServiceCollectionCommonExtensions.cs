using System;
using System.Linq;
using System.Reflection;
using Volo.Abp;
using Volo.Abp.Reflection;

namespace Microsoft.Extensions.DependencyInjection;

internal static class ServiceCollectionCommonExtensions
{
	public static bool IsAdded<T>(this IServiceCollection services)
	{
		return services.IsAdded(typeof(T));
	}

	public static bool IsAdded(this IServiceCollection services, Type type)
	{
		return services.Any((ServiceDescriptor d) => d.ServiceType == type);
	}

	public static ITypeFinder GetTypeFinder(this IServiceCollection services)
	{
		return services.GetSingletonInstance<ITypeFinder>();
	}

	public static T? GetSingletonInstanceOrNull<T>(this IServiceCollection services)
	{
		return (T)(services.FirstOrDefault((ServiceDescriptor d) => d.ServiceType == typeof(T))?.NormalizedImplementationInstance());
	}

	public static T GetSingletonInstance<T>(this IServiceCollection services)
	{
		return services.GetSingletonInstanceOrNull<T>() ?? throw new InvalidOperationException("Could not find singleton service: " + typeof(T).AssemblyQualifiedName);
	}

	public static IServiceProvider BuildServiceProviderFromFactory(this IServiceCollection services)
	{
		Check.NotNull(services, "services");
		foreach (ServiceDescriptor service in services)
		{
			Type type = service.NormalizedImplementationInstance()?.GetType().GetTypeInfo().GetInterfaces()
				.FirstOrDefault((Type i) => i.GetTypeInfo().IsGenericType && i.GetGenericTypeDefinition() == typeof(IServiceProviderFactory<>));
			if (!(type == null))
			{
				Type type2 = type.GenericTypeArguments[0];
				return (IServiceProvider)typeof(ServiceCollectionCommonExtensions).GetTypeInfo().GetMethods().Single((MethodInfo m) => m.Name == "BuildServiceProviderFromFactory" && m.IsGenericMethod)
					.MakeGenericMethod(type2)
					.Invoke(null, new object[2] { services, null });
			}
		}
		return services.BuildServiceProvider();
	}

	public static IServiceProvider BuildServiceProviderFromFactory<TContainerBuilder>(this IServiceCollection services, Action<TContainerBuilder>? builderAction = null) where TContainerBuilder : notnull
	{
		Check.NotNull(services, "services");
		IServiceProviderFactory<TContainerBuilder>? serviceProviderFactory = services.GetSingletonInstanceOrNull<IServiceProviderFactory<TContainerBuilder>>() ?? throw new AbpException($"Could not find {typeof(IServiceProviderFactory<TContainerBuilder>).FullName} in {services}.");
		TContainerBuilder val = serviceProviderFactory.CreateBuilder(services);
		builderAction?.Invoke(val);
		return serviceProviderFactory.CreateServiceProvider(val);
	}

	internal static T? GetService<T>(this IServiceCollection services)
	{
		return services.GetSingletonInstance<IAbpApplication>().ServiceProvider.GetService<T>();
	}

	internal static object? GetService(this IServiceCollection services, Type type)
	{
		return services.GetSingletonInstance<IAbpApplication>().ServiceProvider.GetService(type);
	}

	public static T GetRequiredService<T>(this IServiceCollection services) where T : notnull
	{
		return services.GetSingletonInstance<IAbpApplication>().ServiceProvider.GetRequiredService<T>();
	}

	public static object GetRequiredService(this IServiceCollection services, Type type)
	{
		return services.GetSingletonInstance<IAbpApplication>().ServiceProvider.GetRequiredService(type);
	}

	public static Lazy<T?> GetServiceLazy<T>(this IServiceCollection services)
	{
		return new Lazy<T>(services.GetService<T>, isThreadSafe: true);
	}

	public static Lazy<object?> GetServiceLazy(this IServiceCollection services, Type type)
	{
		return new Lazy<object>(() => services.GetService(type), isThreadSafe: true);
	}

	public static Lazy<T> GetRequiredServiceLazy<T>(this IServiceCollection services) where T : notnull
	{
		return new Lazy<T>(services.GetRequiredService<T>, isThreadSafe: true);
	}

	public static Lazy<object> GetRequiredServiceLazy(this IServiceCollection services, Type type)
	{
		return new Lazy<object>(() => services.GetRequiredService(type), isThreadSafe: true);
	}

	public static IServiceProvider? GetServiceProviderOrNull(this IServiceCollection services)
	{
		return services.GetObjectOrNull<IServiceProvider>();
	}
}
