using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Modularity;

namespace Volo.Abp;

internal static class AbpApplicationFactory
{
	public static async Task<IAbpApplicationWithInternalServiceProvider> CreateAsync<TStartupModule>(Action<AbpApplicationCreationOptions>? optionsAction = null) where TStartupModule : IAbpModule
	{
		IAbpApplicationWithInternalServiceProvider app = Create(typeof(TStartupModule), (AbpApplicationCreationOptions options) =>
		{
			options.SkipConfigureServices = true;
			optionsAction?.Invoke(options);
		});
		await app.ConfigureServicesAsync().ConfigureAwait(continueOnCapturedContext: false);
		return app;
	}

	public static async Task<IAbpApplicationWithInternalServiceProvider> CreateAsync(Type startupModuleType, Action<AbpApplicationCreationOptions>? optionsAction = null)
	{
		AbpApplicationWithInternalServiceProvider app = new AbpApplicationWithInternalServiceProvider(startupModuleType, (AbpApplicationCreationOptions options) =>
		{
			options.SkipConfigureServices = true;
			optionsAction?.Invoke(options);
		});
		await app.ConfigureServicesAsync().ConfigureAwait(continueOnCapturedContext: false);
		return app;
	}

	public static async Task<IAbpApplicationWithExternalServiceProvider> CreateAsync<TStartupModule>(IServiceCollection services, Action<AbpApplicationCreationOptions>? optionsAction = null) where TStartupModule : IAbpModule
	{
		IAbpApplicationWithExternalServiceProvider app = Create(typeof(TStartupModule), services, (AbpApplicationCreationOptions options) =>
		{
			options.SkipConfigureServices = true;
			optionsAction?.Invoke(options);
		});
		await app.ConfigureServicesAsync().ConfigureAwait(continueOnCapturedContext: false);
		return app;
	}

	public static async Task<IAbpApplicationWithExternalServiceProvider> CreateAsync(Type startupModuleType, IServiceCollection services, Action<AbpApplicationCreationOptions>? optionsAction = null)
	{
		AbpApplicationWithExternalServiceProvider app = new AbpApplicationWithExternalServiceProvider(startupModuleType, services, (AbpApplicationCreationOptions options) =>
		{
			options.SkipConfigureServices = true;
			optionsAction?.Invoke(options);
		});
		await app.ConfigureServicesAsync().ConfigureAwait(continueOnCapturedContext: false);
		return app;
	}

	public static IAbpApplicationWithInternalServiceProvider Create<TStartupModule>(Action<AbpApplicationCreationOptions>? optionsAction = null) where TStartupModule : IAbpModule
	{
		return Create(typeof(TStartupModule), optionsAction);
	}

	public static IAbpApplicationWithInternalServiceProvider Create(Type startupModuleType, Action<AbpApplicationCreationOptions>? optionsAction = null)
	{
		return new AbpApplicationWithInternalServiceProvider(startupModuleType, optionsAction);
	}

	public static IAbpApplicationWithExternalServiceProvider Create<TStartupModule>(IServiceCollection services, Action<AbpApplicationCreationOptions>? optionsAction = null) where TStartupModule : IAbpModule
	{
		return Create(typeof(TStartupModule), services, optionsAction);
	}

	public static IAbpApplicationWithExternalServiceProvider Create(Type startupModuleType, IServiceCollection services, Action<AbpApplicationCreationOptions>? optionsAction = null)
	{
		return new AbpApplicationWithExternalServiceProvider(startupModuleType, services, optionsAction);
	}
}
