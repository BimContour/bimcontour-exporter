using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Volo.Abp;

namespace Microsoft.Extensions.DependencyInjection;

internal static class ServiceCollectionConfigurationExtensions
{
	public static IServiceCollection ReplaceConfiguration(this IServiceCollection services, IConfiguration configuration)
	{
		return services.Replace(ServiceDescriptor.Singleton(configuration));
	}

	public static IConfiguration GetConfiguration(this IServiceCollection services)
	{
		return services.GetConfigurationOrNull() ?? throw new AbpException("Could not find an implementation of " + typeof(IConfiguration).AssemblyQualifiedName + " in the service collection.");
	}

	public static IConfiguration? GetConfigurationOrNull(this IServiceCollection services)
	{
		HostBuilderContext singletonInstanceOrNull = services.GetSingletonInstanceOrNull<HostBuilderContext>();
		if (singletonInstanceOrNull?.Configuration != null)
		{
			return singletonInstanceOrNull.Configuration as IConfigurationRoot;
		}
		return services.GetSingletonInstanceOrNull<IConfiguration>();
	}
}
