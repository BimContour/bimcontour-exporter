using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Modularity;

namespace Volo.Abp;

internal class AbpApplicationWithInternalServiceProvider : AbpApplicationBase, IAbpApplicationWithInternalServiceProvider, IAbpApplication, IModuleContainer, IApplicationInfoAccessor, IDisposable
{
	public IServiceScope? ServiceScope { get; private set; }

	public AbpApplicationWithInternalServiceProvider(Type startupModuleType, Action<AbpApplicationCreationOptions>? optionsAction)
		: this(startupModuleType, new ServiceCollection(), optionsAction)
	{
	}

	private AbpApplicationWithInternalServiceProvider(Type startupModuleType, IServiceCollection services, Action<AbpApplicationCreationOptions>? optionsAction)
		: base(startupModuleType, services, optionsAction)
	{
		Services.AddSingleton((IAbpApplicationWithInternalServiceProvider)this);
	}

	public IServiceProvider CreateServiceProvider()
	{
		if (ServiceProvider != null)
		{
			return ServiceProvider;
		}
		ServiceScope = Services.BuildServiceProviderFromFactory().CreateScope();
		SetServiceProvider(ServiceScope.ServiceProvider);
		return ServiceProvider;
	}

	public async Task InitializeAsync()
	{
		CreateServiceProvider();
		await InitializeModulesAsync().ConfigureAwait(continueOnCapturedContext: false);
		await SetupTelemetryTrackingAsync().ConfigureAwait(continueOnCapturedContext: false);
	}

	public void Initialize()
	{
		CreateServiceProvider();
		InitializeModules();
		SetupTelemetryTracking();
	}

	public override void Dispose()
	{
		base.Dispose();
		ServiceScope?.Dispose();
	}
}
