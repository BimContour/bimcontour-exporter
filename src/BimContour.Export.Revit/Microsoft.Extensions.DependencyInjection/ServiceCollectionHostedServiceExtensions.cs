using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace Microsoft.Extensions.DependencyInjection;

internal static class ServiceCollectionHostedServiceExtensions
{
	public static IServiceCollection AddHostedService<[_003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003EDynamicallyAccessedMembers(_003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003EDynamicallyAccessedMemberTypes.PublicConstructors)] THostedService>(this IServiceCollection services) where THostedService : class, IHostedService
	{
		services.TryAddEnumerable(ServiceDescriptor.Singleton<IHostedService, THostedService>());
		return services;
	}

	public static IServiceCollection AddHostedService<THostedService>(this IServiceCollection services, Func<IServiceProvider, THostedService> implementationFactory) where THostedService : class, IHostedService
	{
		services.TryAddEnumerable(ServiceDescriptor.Singleton((Func<IServiceProvider, IHostedService>)implementationFactory));
		return services;
	}
}
