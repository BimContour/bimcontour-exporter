using System;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Volo.Abp.Modularity;

internal abstract class AbpModule : IAbpModule, IOnPreApplicationInitialization, IOnApplicationInitialization, IOnPostApplicationInitialization, IOnApplicationShutdown, IPreConfigureServices, IPostConfigureServices
{
	private ServiceConfigurationContext? _serviceConfigurationContext;

	protected internal bool SkipAutoServiceRegistration { get; protected set; }

	protected internal ServiceConfigurationContext ServiceConfigurationContext
	{
		get
		{
			if (_serviceConfigurationContext == null)
			{
				throw new AbpException("ServiceConfigurationContext is only available in the ConfigureServices, PreConfigureServices and PostConfigureServices methods.");
			}
			return _serviceConfigurationContext;
		}
		internal set
		{
			_serviceConfigurationContext = value;
		}
	}

	public virtual Task PreConfigureServicesAsync(ServiceConfigurationContext context)
	{
		PreConfigureServices(context);
		return Task.CompletedTask;
	}

	public virtual void PreConfigureServices(ServiceConfigurationContext context)
	{
	}

	public virtual Task ConfigureServicesAsync(ServiceConfigurationContext context)
	{
		ConfigureServices(context);
		return Task.CompletedTask;
	}

	public virtual void ConfigureServices(ServiceConfigurationContext context)
	{
	}

	public virtual Task PostConfigureServicesAsync(ServiceConfigurationContext context)
	{
		PostConfigureServices(context);
		return Task.CompletedTask;
	}

	public virtual void PostConfigureServices(ServiceConfigurationContext context)
	{
	}

	public virtual Task OnPreApplicationInitializationAsync(ApplicationInitializationContext context)
	{
		OnPreApplicationInitialization(context);
		return Task.CompletedTask;
	}

	public virtual void OnPreApplicationInitialization(ApplicationInitializationContext context)
	{
	}

	public virtual Task OnApplicationInitializationAsync(ApplicationInitializationContext context)
	{
		OnApplicationInitialization(context);
		return Task.CompletedTask;
	}

	public virtual void OnApplicationInitialization(ApplicationInitializationContext context)
	{
	}

	public virtual Task OnPostApplicationInitializationAsync(ApplicationInitializationContext context)
	{
		OnPostApplicationInitialization(context);
		return Task.CompletedTask;
	}

	public virtual void OnPostApplicationInitialization(ApplicationInitializationContext context)
	{
	}

	public virtual Task OnApplicationShutdownAsync(ApplicationShutdownContext context)
	{
		OnApplicationShutdown(context);
		return Task.CompletedTask;
	}

	public virtual void OnApplicationShutdown(ApplicationShutdownContext context)
	{
	}

	public static bool IsAbpModule(Type type)
	{
		TypeInfo typeInfo = type.GetTypeInfo();
		if (typeInfo.IsClass && !typeInfo.IsAbstract && !typeInfo.IsGenericType)
		{
			return typeof(IAbpModule).GetTypeInfo().IsAssignableFrom(type);
		}
		return false;
	}

	internal static void CheckAbpModuleType(Type moduleType)
	{
		if (!IsAbpModule(moduleType))
		{
			throw new ArgumentException("Given type is not an ABP module: " + moduleType.AssemblyQualifiedName);
		}
	}

	protected void Configure<TOptions>(Action<TOptions> configureOptions) where TOptions : class
	{
		ServiceConfigurationContext.Services.Configure(configureOptions);
	}

	protected void Configure<TOptions>(string name, Action<TOptions> configureOptions) where TOptions : class
	{
		ServiceConfigurationContext.Services.Configure(name, configureOptions);
	}

	protected void Configure<TOptions>(IConfiguration configuration) where TOptions : class
	{
		ServiceConfigurationContext.Services.Configure<TOptions>(configuration);
	}

	protected void Configure<TOptions>(IConfiguration configuration, Action<BinderOptions> configureBinder) where TOptions : class
	{
		ServiceConfigurationContext.Services.Configure<TOptions>(configuration, configureBinder);
	}

	protected void Configure<TOptions>(string name, IConfiguration configuration) where TOptions : class
	{
		ServiceConfigurationContext.Services.Configure<TOptions>(name, configuration);
	}

	protected void PreConfigure<TOptions>(Action<TOptions> configureOptions) where TOptions : class
	{
		ServiceConfigurationContext.Services.PreConfigure(configureOptions);
	}

	protected void PostConfigure<TOptions>(Action<TOptions> configureOptions) where TOptions : class
	{
		ServiceConfigurationContext.Services.PostConfigure(configureOptions);
	}

	protected void PostConfigureAll<TOptions>(Action<TOptions> configureOptions) where TOptions : class
	{
		ServiceConfigurationContext.Services.PostConfigureAll(configureOptions);
	}
}
