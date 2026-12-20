using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Volo.Abp.Modularity.PlugIns;

namespace Volo.Abp.Modularity;

internal class ModuleLoader : IModuleLoader
{
	public IAbpModuleDescriptor[] LoadModules(IServiceCollection services, Type startupModuleType, PlugInSourceList plugInSources)
	{
		Check.NotNull(services, "services");
		Check.NotNull(startupModuleType, "startupModuleType");
		Check.NotNull(plugInSources, "plugInSources");
		List<IAbpModuleDescriptor> descriptors = GetDescriptors(services, startupModuleType, plugInSources);
		descriptors = SortByDependency(descriptors, startupModuleType);
		return descriptors.ToArray();
	}

	private List<IAbpModuleDescriptor> GetDescriptors(IServiceCollection services, Type startupModuleType, PlugInSourceList plugInSources)
	{
		List<AbpModuleDescriptor> list = new List<AbpModuleDescriptor>();
		FillModules(list, services, startupModuleType, plugInSources);
		SetDependencies(list);
		return list.Cast<IAbpModuleDescriptor>().ToList();
	}

	protected virtual void FillModules(List<AbpModuleDescriptor> modules, IServiceCollection services, Type startupModuleType, PlugInSourceList plugInSources)
	{
		ILogger<AbpApplicationBase> initLogger = services.GetInitLogger<AbpApplicationBase>();
		foreach (Type item in AbpModuleHelper.FindAllModuleTypes(startupModuleType, initLogger))
		{
			modules.Add(CreateModuleDescriptor(services, item));
		}
		Type[] allModules = plugInSources.GetAllModules(initLogger);
		foreach (Type moduleType in allModules)
		{
			if (!modules.Any((AbpModuleDescriptor m) => m.Type == moduleType))
			{
				modules.Add(CreateModuleDescriptor(services, moduleType, isLoadedAsPlugIn: true));
			}
		}
	}

	protected virtual void SetDependencies(List<AbpModuleDescriptor> modules)
	{
		foreach (AbpModuleDescriptor module in modules)
		{
			SetDependencies(modules, module);
		}
	}

	protected virtual List<IAbpModuleDescriptor> SortByDependency(List<IAbpModuleDescriptor> modules, Type startupModuleType)
	{
		List<IAbpModuleDescriptor> list = modules.SortByDependencies((IAbpModuleDescriptor m) => m.Dependencies);
		list.MoveItem((IAbpModuleDescriptor m) => m.Type == startupModuleType, modules.Count - 1);
		return list;
	}

	protected virtual AbpModuleDescriptor CreateModuleDescriptor(IServiceCollection services, Type moduleType, bool isLoadedAsPlugIn = false)
	{
		return new AbpModuleDescriptor(moduleType, CreateAndRegisterModule(services, moduleType), isLoadedAsPlugIn);
	}

	protected virtual IAbpModule CreateAndRegisterModule(IServiceCollection services, Type moduleType)
	{
		IAbpModule abpModule = (IAbpModule)Activator.CreateInstance(moduleType);
		services.AddSingleton(moduleType, abpModule);
		return abpModule;
	}

	protected virtual void SetDependencies(List<AbpModuleDescriptor> modules, AbpModuleDescriptor module)
	{
		foreach (Type dependedModuleType in AbpModuleHelper.FindDependedModuleTypes(module.Type))
		{
			AbpModuleDescriptor abpModuleDescriptor = modules.FirstOrDefault((AbpModuleDescriptor m) => m.Type == dependedModuleType);
			if (abpModuleDescriptor == null)
			{
				throw new AbpException("Could not find a depended module " + dependedModuleType.AssemblyQualifiedName + " for " + module.Type.AssemblyQualifiedName);
			}
			module.AddDependency(abpModuleDescriptor);
		}
	}
}
