using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Modularity;

namespace Volo.Abp;

internal class AbpApplicationWithExternalServiceProvider : AbpApplicationBase, IAbpApplicationWithExternalServiceProvider, IAbpApplication, IModuleContainer, IApplicationInfoAccessor, IDisposable
{
	public AbpApplicationWithExternalServiceProvider(Type startupModuleType, IServiceCollection services, Action<AbpApplicationCreationOptions>? optionsAction)
		: base(startupModuleType, services, optionsAction)
	{
		services.AddSingleton((IAbpApplicationWithExternalServiceProvider)this);
	}

	void IAbpApplicationWithExternalServiceProvider.SetServiceProvider(IServiceProvider serviceProvider)
	{
		Check.NotNull(serviceProvider, "serviceProvider");
		if (ServiceProvider != null)
		{
			if (ServiceProvider != serviceProvider)
			{
				throw new AbpException("Service provider was already set before to another service provider instance.");
			}
		}
		else
		{
			SetServiceProvider(serviceProvider);
		}
	}

	public async Task InitializeAsync(IServiceProvider serviceProvider)
	{
		Check.NotNull(serviceProvider, "serviceProvider");
		SetServiceProvider(serviceProvider);
		await InitializeModulesAsync().ConfigureAwait(continueOnCapturedContext: false);
		await SetupTelemetryTrackingAsync().ConfigureAwait(continueOnCapturedContext: false);
	}

	public void Initialize(IServiceProvider serviceProvider)
	{
		Check.NotNull(serviceProvider, "serviceProvider");
		SetServiceProvider(serviceProvider);
		InitializeModules();
		SetupTelemetryTracking();
	}

	public override void Dispose()
	{
		base.Dispose();
		if (ServiceProvider is IDisposable disposable)
		{
			disposable.Dispose();
		}
	}
}
