using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Volo.Abp.Options;

namespace Microsoft.Extensions.DependencyInjection;

internal static class ServiceCollectionOptionsExtensions
{
	public static OptionsBuilder<TOptions> AddAbpOptions<TOptions>(this IServiceCollection services) where TOptions : class
	{
		services.TryAddSingleton<IOptions<TOptions>, AbpUnnamedOptionsManager<TOptions>>();
		return services.AddOptions<TOptions>();
	}
}
