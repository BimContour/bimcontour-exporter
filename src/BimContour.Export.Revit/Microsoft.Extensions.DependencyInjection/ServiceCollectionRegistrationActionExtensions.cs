using System;
using Volo.Abp;
using Volo.Abp.DependencyInjection;

namespace Microsoft.Extensions.DependencyInjection;

internal static class ServiceCollectionRegistrationActionExtensions
{
	public static void OnRegistered(this IServiceCollection services, Action<IOnServiceRegistredContext> registrationAction)
	{
		GetOrCreateRegistrationActionList(services).Add(registrationAction);
	}

	public static ServiceRegistrationActionList GetRegistrationActionList(this IServiceCollection services)
	{
		return GetOrCreateRegistrationActionList(services);
	}

	private static ServiceRegistrationActionList GetOrCreateRegistrationActionList(IServiceCollection services)
	{
		ServiceRegistrationActionList serviceRegistrationActionList = services.GetSingletonInstanceOrNull<IObjectAccessor<ServiceRegistrationActionList>>()?.Value;
		if (serviceRegistrationActionList == null)
		{
			serviceRegistrationActionList = new ServiceRegistrationActionList();
			services.AddObjectAccessor(serviceRegistrationActionList);
		}
		return serviceRegistrationActionList;
	}

	public static void DisableAbpClassInterceptors(this IServiceCollection services)
	{
		GetOrCreateRegistrationActionList(services).IsClassInterceptorsDisabled = true;
	}

	public static bool IsAbpClassInterceptorsDisabled(this IServiceCollection services)
	{
		return GetOrCreateRegistrationActionList(services).IsClassInterceptorsDisabled;
	}

	public static void DisableAbpClassInterceptors(this IServiceCollection services, NamedTypeSelector selector)
	{
		GetOrCreateRegistrationActionList(services).DisabledClassInterceptorsSelectors.Add(selector);
	}

	public static void OnExposing(this IServiceCollection services, Action<IOnServiceExposingContext> exposeAction)
	{
		GetOrCreateExposingList(services).Add(exposeAction);
	}

	public static ServiceExposingActionList GetExposingActionList(this IServiceCollection services)
	{
		return GetOrCreateExposingList(services);
	}

	private static ServiceExposingActionList GetOrCreateExposingList(IServiceCollection services)
	{
		ServiceExposingActionList serviceExposingActionList = services.GetSingletonInstanceOrNull<IObjectAccessor<ServiceExposingActionList>>()?.Value;
		if (serviceExposingActionList == null)
		{
			serviceExposingActionList = new ServiceExposingActionList();
			services.AddObjectAccessor(serviceExposingActionList);
		}
		return serviceExposingActionList;
	}
}
