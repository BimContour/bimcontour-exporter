using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Volo.Abp.Reflection;

namespace Volo.Abp.DependencyInjection;

internal abstract class ConventionalRegistrarBase : IConventionalRegistrar
{
	public virtual void AddAssembly(IServiceCollection services, Assembly assembly)
	{
		ILogger<ConventionalRegistrarBase> initLogger = services.GetInitLogger<ConventionalRegistrarBase>();
		Type[] types = Array.Empty<Type>();
		try
		{
			types = (from type in AssemblyHelper.GetAllTypes(assembly)
				where type != null && type.IsClass && !type.IsAbstract && !type.IsGenericType
				select type).ToArray();
		}
		catch (ReflectionTypeLoadException ex)
		{
			types = (from x in ex.Types
				where x != null && x.IsClass && !x.IsAbstract && !x.IsGenericType
				select (x)).ToArray();
			initLogger.LogException(ex);
		}
		catch (Exception ex2)
		{
			initLogger.LogException(ex2);
		}
		AddTypes(services, types);
	}

	public virtual void AddTypes(IServiceCollection services, params Type[] types)
	{
		foreach (Type type in types)
		{
			AddType(services, type);
		}
	}

	public abstract void AddType(IServiceCollection services, Type type);

	protected virtual bool IsConventionalRegistrationDisabled(Type type)
	{
		return type.IsDefined(typeof(DisableConventionalRegistrationAttribute), inherit: true);
	}

	protected virtual void TriggerServiceExposing(IServiceCollection services, Type implementationType, List<Type> serviceTypes)
	{
		TriggerServiceExposing(services, implementationType, serviceTypes.ConvertAll((Type t) => new ServiceIdentifier(t)));
	}

	protected virtual void TriggerServiceExposing(IServiceCollection services, Type implementationType, List<ServiceIdentifier> serviceTypes)
	{
		ServiceExposingActionList exposingActionList = services.GetExposingActionList();
		if (!exposingActionList.Any())
		{
			return;
		}
		OnServiceExposingContext obj = new OnServiceExposingContext(implementationType, serviceTypes);
		foreach (Action<IOnServiceExposingContext> item in exposingActionList)
		{
			item(obj);
		}
	}

	protected virtual DependencyAttribute? GetDependencyAttributeOrNull(Type type)
	{
		return type.GetCustomAttribute<DependencyAttribute>(inherit: true);
	}

	protected virtual ServiceLifetime? GetLifeTimeOrNull(Type type, DependencyAttribute? dependencyAttribute)
	{
		return dependencyAttribute?.Lifetime ?? GetServiceLifetimeFromClassHierarchy(type) ?? GetDefaultLifeTimeOrNull(type);
	}

	protected virtual ServiceLifetime? GetServiceLifetimeFromClassHierarchy(Type type)
	{
		if (typeof(ITransientDependency).GetTypeInfo().IsAssignableFrom(type))
		{
			return ServiceLifetime.Transient;
		}
		if (typeof(ISingletonDependency).GetTypeInfo().IsAssignableFrom(type))
		{
			return ServiceLifetime.Singleton;
		}
		if (typeof(IScopedDependency).GetTypeInfo().IsAssignableFrom(type))
		{
			return ServiceLifetime.Scoped;
		}
		return null;
	}

	protected virtual ServiceLifetime? GetDefaultLifeTimeOrNull(Type type)
	{
		return null;
	}

	protected virtual List<Type> GetExposedServiceTypes(Type type)
	{
		return ExposedServiceExplorer.GetExposedServices(type);
	}

	protected virtual List<ServiceIdentifier> GetExposedKeyedServiceTypes(Type type)
	{
		return ExposedServiceExplorer.GetExposedKeyedServices(type);
	}

	protected virtual ServiceDescriptor CreateServiceDescriptor(Type implementationType, object? serviceKey, Type exposingServiceType, List<ServiceIdentifier> allExposingServiceTypes, ServiceLifetime lifeTime)
	{
		if (lifeTime.IsIn(ServiceLifetime.Singleton, ServiceLifetime.Scoped))
		{
			Type redirectedType = GetRedirectedTypeOrNull(implementationType, exposingServiceType, allExposingServiceTypes);
			if (redirectedType != null)
			{
				if (serviceKey != null)
				{
					return ServiceDescriptor.DescribeKeyed(exposingServiceType, serviceKey, (IServiceProvider provider, object? key) => provider.GetKeyedService(redirectedType, key), lifeTime);
				}
				return ServiceDescriptor.Describe(exposingServiceType, (IServiceProvider provider) => provider.GetService(redirectedType), lifeTime);
			}
		}
		if (serviceKey != null)
		{
			return ServiceDescriptor.DescribeKeyed(exposingServiceType, serviceKey, implementationType, lifeTime);
		}
		return ServiceDescriptor.Describe(exposingServiceType, implementationType, lifeTime);
	}

	protected virtual Type? GetRedirectedTypeOrNull(Type implementationType, Type exposingServiceType, List<ServiceIdentifier> allExposingKeyedServiceTypes)
	{
		if (allExposingKeyedServiceTypes.Count < 2)
		{
			return null;
		}
		if (exposingServiceType == implementationType)
		{
			return null;
		}
		if (allExposingKeyedServiceTypes.Any((ServiceIdentifier t) => t.ServiceType == implementationType))
		{
			return implementationType;
		}
		return allExposingKeyedServiceTypes.FirstOrDefault((ServiceIdentifier t) => t.ServiceType != exposingServiceType && exposingServiceType.IsAssignableFrom(t.ServiceType)).ServiceType;
	}
}
