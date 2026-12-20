using System;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Microsoft.Extensions.DependencyInjection;

internal static class LoggingServiceCollectionExtensions
{
	public static IServiceCollection AddLogging(this IServiceCollection services)
	{
		return services.AddLogging((ILoggingBuilder builder) =>
		{
		});
	}

	public static IServiceCollection AddLogging(this IServiceCollection services, Action<ILoggingBuilder> configure)
	{
		_003Cd33df230_002Dfba9_002D4590_002Da567_002Deec898bf2425_003EExceptionPolyfills.ThrowIfNull(services, "services");
		services.AddOptions();
		services.TryAdd(ServiceDescriptor.Singleton<ILoggerFactory, LoggerFactory>());
		services.TryAdd(ServiceDescriptor.Singleton(typeof(ILogger<>), typeof(Logger<>)));
		services.TryAddEnumerable(ServiceDescriptor.Singleton((IConfigureOptions<LoggerFilterOptions>)new DefaultLoggerLevelConfigureOptions(LogLevel.Information)));
		configure(new LoggingBuilder(services));
		return services;
	}
}
