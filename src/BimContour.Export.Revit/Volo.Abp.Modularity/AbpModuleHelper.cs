using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Extensions.Logging;

namespace Volo.Abp.Modularity;

internal static class AbpModuleHelper
{
	public static List<Type> FindAllModuleTypes(Type startupModuleType, ILogger? logger)
	{
		List<Type> list = new List<Type>();
		logger?.Log(LogLevel.Debug, "Loaded ABP modules:");
		AddModuleAndDependenciesRecursively(list, startupModuleType, logger);
		return list;
	}

	public static List<Type> FindDependedModuleTypes(Type moduleType)
	{
		AbpModule.CheckAbpModuleType(moduleType);
		List<Type> list = new List<Type>();
		foreach (IDependedTypesProvider item2 in moduleType.GetCustomAttributes().OfType<IDependedTypesProvider>())
		{
			Type[] dependedTypes = item2.GetDependedTypes();
			foreach (Type item in dependedTypes)
			{
				list.AddIfNotContains(item);
			}
		}
		return list;
	}

	public static Assembly[] GetAllAssemblies(Type moduleType)
	{
		List<Assembly> list = new List<Assembly>();
		foreach (IAdditionalModuleAssemblyProvider item2 in moduleType.GetCustomAttributes().OfType<IAdditionalModuleAssemblyProvider>())
		{
			Assembly[] assemblies = item2.GetAssemblies();
			foreach (Assembly item in assemblies)
			{
				list.AddIfNotContains(item);
			}
		}
		list.Add(moduleType.Assembly);
		return list.ToArray();
	}

	private static void AddModuleAndDependenciesRecursively(List<Type> moduleTypes, Type moduleType, ILogger? logger, int depth = 0)
	{
		AbpModule.CheckAbpModuleType(moduleType);
		if (moduleTypes.Contains(moduleType))
		{
			return;
		}
		moduleTypes.Add(moduleType);
		logger?.Log(LogLevel.Debug, new string(' ', depth * 2) + "- " + moduleType.FullName);
		foreach (Type item in FindDependedModuleTypes(moduleType))
		{
			AddModuleAndDependenciesRecursively(moduleTypes, item, logger, depth + 1);
		}
	}
}
