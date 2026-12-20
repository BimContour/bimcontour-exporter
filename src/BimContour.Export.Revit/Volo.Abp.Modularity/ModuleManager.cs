using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp.Modularity;

internal class ModuleManager : IModuleManager, ISingletonDependency
{
	private readonly IModuleContainer _moduleContainer;

	private readonly IEnumerable<IModuleLifecycleContributor> _lifecycleContributors;

	private readonly ILogger<ModuleManager> _logger;

	public ModuleManager(IModuleContainer moduleContainer, ILogger<ModuleManager> logger, IOptions<AbpModuleLifecycleOptions> options, IServiceProvider serviceProvider)
	{
		_moduleContainer = moduleContainer;
		_logger = logger;
		_lifecycleContributors = options.Value.Contributors.Select(serviceProvider.GetRequiredService).Cast<IModuleLifecycleContributor>().ToArray();
	}

	public virtual async Task InitializeModulesAsync(ApplicationInitializationContext context)
	{
		foreach (IModuleLifecycleContributor contributor in _lifecycleContributors)
		{
			foreach (IAbpModuleDescriptor module in _moduleContainer.Modules)
			{
				try
				{
					await contributor.InitializeAsync(context, module.Instance).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (Exception ex)
				{
					throw new AbpInitializationException("An error occurred during the initialize " + contributor.GetType().FullName + " phase of the module " + module.Type.AssemblyQualifiedName + ": " + ex.Message + ". See the inner exception for details.", ex);
				}
			}
		}
		_logger.LogInformation("Initialized all ABP modules.");
	}

	public void InitializeModules(ApplicationInitializationContext context)
	{
		foreach (IModuleLifecycleContributor lifecycleContributor in _lifecycleContributors)
		{
			foreach (IAbpModuleDescriptor module in _moduleContainer.Modules)
			{
				try
				{
					lifecycleContributor.Initialize(context, module.Instance);
				}
				catch (Exception ex)
				{
					throw new AbpInitializationException("An error occurred during the initialize " + lifecycleContributor.GetType().FullName + " phase of the module " + module.Type.AssemblyQualifiedName + ": " + ex.Message + ". See the inner exception for details.", ex);
				}
			}
		}
		_logger.LogInformation("Initialized all ABP modules.");
	}

	public virtual async Task ShutdownModulesAsync(ApplicationShutdownContext context)
	{
		List<IAbpModuleDescriptor> modules = _moduleContainer.Modules.Reverse().ToList();
		foreach (IModuleLifecycleContributor contributor in _lifecycleContributors)
		{
			foreach (IAbpModuleDescriptor module in modules)
			{
				try
				{
					await contributor.ShutdownAsync(context, module.Instance).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (Exception ex)
				{
					throw new AbpShutdownException("An error occurred during the shutdown " + contributor.GetType().FullName + " phase of the module " + module.Type.AssemblyQualifiedName + ": " + ex.Message + ". See the inner exception for details.", ex);
				}
			}
		}
	}

	public void ShutdownModules(ApplicationShutdownContext context)
	{
		List<IAbpModuleDescriptor> list = _moduleContainer.Modules.Reverse().ToList();
		foreach (IModuleLifecycleContributor lifecycleContributor in _lifecycleContributors)
		{
			foreach (IAbpModuleDescriptor item in list)
			{
				try
				{
					lifecycleContributor.Shutdown(context, item.Instance);
				}
				catch (Exception ex)
				{
					throw new AbpShutdownException("An error occurred during the shutdown " + lifecycleContributor.GetType().FullName + " phase of the module " + item.Type.AssemblyQualifiedName + ": " + ex.Message + ". See the inner exception for details.", ex);
				}
			}
		}
	}
}
