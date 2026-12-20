using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Internal;
using Volo.Abp.Internal.Telemetry;
using Volo.Abp.Logging;
using Volo.Abp.Modularity;
using Volo.Abp.Threading;

namespace Volo.Abp;

internal abstract class AbpApplicationBase : IAbpApplication, IModuleContainer, IApplicationInfoAccessor, IDisposable
{
	private bool _configuredServices;

	public Type StartupModuleType { get; }

	public IServiceProvider ServiceProvider { get; private set; }

	public IServiceCollection Services { get; }

	public IReadOnlyList<IAbpModuleDescriptor> Modules { get; }

	public string? ApplicationName { get; }

	public string InstanceId { get; } = Guid.NewGuid().ToString();

	internal AbpApplicationBase(Type startupModuleType, IServiceCollection services, Action<AbpApplicationCreationOptions>? optionsAction)
	{
		Check.NotNull(startupModuleType, "startupModuleType");
		Check.NotNull(services, "services");
		StartupModuleType = startupModuleType;
		Services = services;
		services.TryAddObjectAccessor<IServiceProvider>();
		AbpApplicationCreationOptions abpApplicationCreationOptions = new AbpApplicationCreationOptions(services);
		optionsAction?.Invoke(abpApplicationCreationOptions);
		ApplicationName = GetApplicationName(abpApplicationCreationOptions);
		services.AddSingleton((IAbpApplication)this);
		services.AddSingleton((IApplicationInfoAccessor)this);
		services.AddSingleton((IModuleContainer)this);
		services.AddSingleton((IAbpHostEnvironment)new AbpHostEnvironment
		{
			EnvironmentName = abpApplicationCreationOptions.Environment
		});
		services.AddCoreServices();
		services.AddCoreAbpServices(this, abpApplicationCreationOptions);
		Modules = LoadModules(services, abpApplicationCreationOptions);
		if (!abpApplicationCreationOptions.SkipConfigureServices)
		{
			ConfigureServices();
		}
	}

	public virtual async Task ShutdownAsync()
	{
		using IServiceScope scope = ServiceProvider.CreateScope();
		await scope.ServiceProvider.GetRequiredService<IModuleManager>().ShutdownModulesAsync(new ApplicationShutdownContext(scope.ServiceProvider)).ConfigureAwait(continueOnCapturedContext: false);
	}

	public virtual void Shutdown()
	{
		using IServiceScope serviceScope = ServiceProvider.CreateScope();
		serviceScope.ServiceProvider.GetRequiredService<IModuleManager>().ShutdownModules(new ApplicationShutdownContext(serviceScope.ServiceProvider));
	}

	public virtual void Dispose()
	{
	}

	protected virtual void SetServiceProvider(IServiceProvider serviceProvider)
	{
		ServiceProvider = serviceProvider;
		ServiceProvider.GetRequiredService<ObjectAccessor<IServiceProvider>>().Value = ServiceProvider;
	}

	protected virtual async Task InitializeModulesAsync()
	{
		using IServiceScope scope = ServiceProvider.CreateScope();
		WriteInitLogs(scope.ServiceProvider);
		await scope.ServiceProvider.GetRequiredService<IModuleManager>().InitializeModulesAsync(new ApplicationInitializationContext(scope.ServiceProvider)).ConfigureAwait(continueOnCapturedContext: false);
	}

	protected virtual void InitializeModules()
	{
		using IServiceScope serviceScope = ServiceProvider.CreateScope();
		WriteInitLogs(serviceScope.ServiceProvider);
		serviceScope.ServiceProvider.GetRequiredService<IModuleManager>().InitializeModules(new ApplicationInitializationContext(serviceScope.ServiceProvider));
	}

	protected virtual void WriteInitLogs(IServiceProvider serviceProvider)
	{
		ILoggerFactory service = serviceProvider.GetService<ILoggerFactory>();
		if (service == null)
		{
			return;
		}
		IInitLoggerFactory requiredService = serviceProvider.GetRequiredService<IInitLoggerFactory>();
		foreach (AbpInitLogEntry allEntry in requiredService.GetAllEntries())
		{
			string categoryName = (string.IsNullOrEmpty(allEntry.CategoryName) ? "AbpApplicationBase" : allEntry.CategoryName);
			service.CreateLogger(categoryName).Log(allEntry.LogLevel, allEntry.EventId, allEntry.State, allEntry.Exception, allEntry.Formatter);
		}
		requiredService.ClearAllEntries();
	}

	protected virtual IReadOnlyList<IAbpModuleDescriptor> LoadModules(IServiceCollection services, AbpApplicationCreationOptions options)
	{
		return services.GetSingletonInstance<IModuleLoader>().LoadModules(services, StartupModuleType, options.PlugInSources);
	}

	protected void SetupTelemetryTracking()
	{
		if (ShouldSendTelemetryData())
		{
			AsyncHelper.RunSync(InitializeTelemetryTracking);
		}
	}

	protected async Task SetupTelemetryTrackingAsync()
	{
		if (ShouldSendTelemetryData())
		{
			await InitializeTelemetryTracking().ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private async Task InitializeTelemetryTracking()
	{
		try
		{
			using IServiceScope scope = ServiceProvider.CreateScope();
			await scope.ServiceProvider.GetRequiredService<ITelemetryService>().AddActivityAsync("Application.Run").ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex)
		{
			try
			{
				Services.GetInitLogger<AbpApplicationBase>().LogException(ex, LogLevel.Trace);
			}
			catch
			{
			}
		}
	}

	private bool ShouldSendTelemetryData()
	{
		bool flag;
		using (IServiceScope serviceScope = ServiceProvider.CreateScope())
		{
			IAbpHostEnvironment requiredService = serviceScope.ServiceProvider.GetRequiredService<IAbpHostEnvironment>();
			IConfiguration requiredService2 = serviceScope.ServiceProvider.GetRequiredService<IConfiguration>();
			if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows) || RuntimeInformation.IsOSPlatform(OSPlatform.OSX) || RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
			{
				int num;
				if (requiredService.IsDevelopment())
				{
					bool? value = requiredService2.GetValue<bool?>("Abp:Telemetry:IsEnabled");
					flag = false;
					num = ((value != flag) ? 1 : 0);
				}
				else
				{
					num = 0;
				}
				flag = (byte)num != 0;
			}
			else
			{
				flag = false;
			}
		}
		return flag;
	}

	public virtual async Task ConfigureServicesAsync()
	{
		CheckMultipleConfigureServices();
		ServiceConfigurationContext context = new ServiceConfigurationContext(Services);
		Services.AddSingleton(context);
		foreach (IAbpModuleDescriptor module2 in Modules)
		{
			if (module2.Instance is AbpModule abpModule)
			{
				abpModule.ServiceConfigurationContext = context;
			}
		}
		foreach (IAbpModuleDescriptor module in Modules.Where((IAbpModuleDescriptor m) => m.Instance is IPreConfigureServices))
		{
			try
			{
				await ((IPreConfigureServices)module.Instance).PreConfigureServicesAsync(context).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception innerException)
			{
				throw new AbpInitializationException("An error occurred during PreConfigureServicesAsync phase of the module " + module.Type.AssemblyQualifiedName + ". See the inner exception for details.", innerException);
			}
		}
		HashSet<Assembly> assemblies = new HashSet<Assembly>();
		foreach (IAbpModuleDescriptor module in Modules)
		{
			if (module.Instance is AbpModule { SkipAutoServiceRegistration: false })
			{
				Assembly[] allAssemblies = module.AllAssemblies;
				foreach (Assembly assembly in allAssemblies)
				{
					if (!assemblies.Contains(assembly))
					{
						Services.AddAssembly(assembly);
						assemblies.Add(assembly);
					}
				}
			}
			try
			{
				await module.Instance.ConfigureServicesAsync(context).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception innerException2)
			{
				throw new AbpInitializationException("An error occurred during ConfigureServicesAsync phase of the module " + module.Type.AssemblyQualifiedName + ". See the inner exception for details.", innerException2);
			}
		}
		foreach (IAbpModuleDescriptor module in Modules.Where((IAbpModuleDescriptor m) => m.Instance is IPostConfigureServices))
		{
			try
			{
				await ((IPostConfigureServices)module.Instance).PostConfigureServicesAsync(context).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception innerException3)
			{
				throw new AbpInitializationException("An error occurred during PostConfigureServicesAsync phase of the module " + module.Type.AssemblyQualifiedName + ". See the inner exception for details.", innerException3);
			}
		}
		foreach (IAbpModuleDescriptor module3 in Modules)
		{
			if (module3.Instance is AbpModule abpModule3)
			{
				abpModule3.ServiceConfigurationContext = null;
			}
		}
		_configuredServices = true;
		TryToSetEnvironment(Services);
	}

	private void CheckMultipleConfigureServices()
	{
		if (_configuredServices)
		{
			throw new AbpInitializationException("Services have already been configured! If you call ConfigureServicesAsync method, you must have set AbpApplicationCreationOptions.SkipConfigureServices to true before.");
		}
	}

	public virtual void ConfigureServices()
	{
		CheckMultipleConfigureServices();
		ServiceConfigurationContext serviceConfigurationContext = new ServiceConfigurationContext(Services);
		Services.AddSingleton(serviceConfigurationContext);
		foreach (IAbpModuleDescriptor module in Modules)
		{
			if (module.Instance is AbpModule abpModule)
			{
				abpModule.ServiceConfigurationContext = serviceConfigurationContext;
			}
		}
		foreach (IAbpModuleDescriptor item in Modules.Where((IAbpModuleDescriptor m) => m.Instance is IPreConfigureServices))
		{
			try
			{
				((IPreConfigureServices)item.Instance).PreConfigureServices(serviceConfigurationContext);
			}
			catch (Exception innerException)
			{
				throw new AbpInitializationException("An error occurred during PreConfigureServices phase of the module " + item.Type.AssemblyQualifiedName + ". See the inner exception for details.", innerException);
			}
		}
		HashSet<Assembly> hashSet = new HashSet<Assembly>();
		foreach (IAbpModuleDescriptor module2 in Modules)
		{
			if (module2.Instance is AbpModule { SkipAutoServiceRegistration: false })
			{
				Assembly[] allAssemblies = module2.AllAssemblies;
				foreach (Assembly assembly in allAssemblies)
				{
					if (!hashSet.Contains(assembly))
					{
						Services.AddAssembly(assembly);
						hashSet.Add(assembly);
					}
				}
			}
			try
			{
				module2.Instance.ConfigureServices(serviceConfigurationContext);
			}
			catch (Exception innerException2)
			{
				throw new AbpInitializationException("An error occurred during ConfigureServices phase of the module " + module2.Type.AssemblyQualifiedName + ". See the inner exception for details.", innerException2);
			}
		}
		foreach (IAbpModuleDescriptor item2 in Modules.Where((IAbpModuleDescriptor m) => m.Instance is IPostConfigureServices))
		{
			try
			{
				((IPostConfigureServices)item2.Instance).PostConfigureServices(serviceConfigurationContext);
			}
			catch (Exception innerException3)
			{
				throw new AbpInitializationException("An error occurred during PostConfigureServices phase of the module " + item2.Type.AssemblyQualifiedName + ". See the inner exception for details.", innerException3);
			}
		}
		foreach (IAbpModuleDescriptor module3 in Modules)
		{
			if (module3.Instance is AbpModule abpModule3)
			{
				abpModule3.ServiceConfigurationContext = null;
			}
		}
		_configuredServices = true;
		TryToSetEnvironment(Services);
	}

	private static string? GetApplicationName(AbpApplicationCreationOptions options)
	{
		if (!string.IsNullOrWhiteSpace(options.ApplicationName))
		{
			return options.ApplicationName;
		}
		IConfiguration configurationOrNull = options.Services.GetConfigurationOrNull();
		if (configurationOrNull != null)
		{
			string text = configurationOrNull["ApplicationName"];
			if (!string.IsNullOrWhiteSpace(text))
			{
				return text;
			}
		}
		Assembly entryAssembly = Assembly.GetEntryAssembly();
		if (entryAssembly != null)
		{
			return entryAssembly.GetName().Name;
		}
		return null;
	}

	private static void TryToSetEnvironment(IServiceCollection services)
	{
		IAbpHostEnvironment singletonInstance = services.GetSingletonInstance<IAbpHostEnvironment>();
		if (AbpStringExtensions.IsNullOrWhiteSpace(singletonInstance.EnvironmentName))
		{
			singletonInstance.EnvironmentName = Environments.Production;
		}
	}
}
