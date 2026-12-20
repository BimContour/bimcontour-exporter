using System;
using Microsoft.AspNetCore.Shared;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Localization;

namespace Microsoft.Extensions.DependencyInjection;

internal static class LocalizationServiceCollectionExtensions
{
	public static IServiceCollection AddLocalization(this IServiceCollection services)
	{
		ArgumentNullThrowHelper.ThrowIfNull(services, "services");
		services.AddOptions();
		AddLocalizationServices(services);
		return services;
	}

	public static IServiceCollection AddLocalization(this IServiceCollection services, Action<LocalizationOptions> setupAction)
	{
		ArgumentNullThrowHelper.ThrowIfNull(services, "services");
		ArgumentNullThrowHelper.ThrowIfNull(setupAction, "setupAction");
		services.AddOptions();
		AddLocalizationServices(services, setupAction);
		return services;
	}

	internal static void AddLocalizationServices(IServiceCollection services)
	{
		services.TryAddSingleton<IStringLocalizerFactory, ResourceManagerStringLocalizerFactory>();
		services.TryAddTransient(typeof(IStringLocalizer<>), typeof(StringLocalizer<>));
	}

	internal static void AddLocalizationServices(IServiceCollection services, Action<LocalizationOptions> setupAction)
	{
		AddLocalizationServices(services);
		services.Configure(setupAction);
	}
}
