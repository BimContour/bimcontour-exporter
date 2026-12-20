using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Volo.Abp.Logging;

namespace Microsoft.Extensions.DependencyInjection;

internal static class ServiceCollectionLoggingExtensions
{
	public static ILogger<T> GetInitLogger<T>(this IServiceCollection services)
	{
		IInitLoggerFactory singletonInstanceOrNull = services.GetSingletonInstanceOrNull<IInitLoggerFactory>();
		if (singletonInstanceOrNull != null)
		{
			return singletonInstanceOrNull.Create<T>();
		}
		return NullLogger<T>.Instance;
	}
}
