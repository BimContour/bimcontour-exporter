using System;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Options;

namespace Microsoft.Extensions.DependencyInjection;

internal static class ServiceCollectionPreConfigureExtensions
{
	public static IServiceCollection PreConfigure<TOptions>(this IServiceCollection services, Action<TOptions> optionsAction)
	{
		services.GetPreConfigureActions<TOptions>().Add(optionsAction);
		return services;
	}

	public static TOptions ExecutePreConfiguredActions<TOptions>(this IServiceCollection services) where TOptions : new()
	{
		return ExecutePreConfiguredActions(services, new TOptions());
	}

	public static TOptions ExecutePreConfiguredActions<TOptions>(this IServiceCollection services, TOptions options)
	{
		services.GetPreConfigureActions<TOptions>().Configure(options);
		return options;
	}

	public static PreConfigureActionList<TOptions> GetPreConfigureActions<TOptions>(this IServiceCollection services)
	{
		PreConfigureActionList<TOptions> preConfigureActionList = services.GetSingletonInstanceOrNull<IObjectAccessor<PreConfigureActionList<TOptions>>>()?.Value;
		if (preConfigureActionList == null)
		{
			preConfigureActionList = new PreConfigureActionList<TOptions>();
			services.AddObjectAccessor(preConfigureActionList);
		}
		return preConfigureActionList;
	}
}
