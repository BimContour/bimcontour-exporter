using System;
using System.Linq;
using Microsoft.Extensions.Logging;

namespace Volo.Abp.Modularity.PlugIns;

internal static class PlugInSourceExtensions
{
	public static Type[] GetModulesWithAllDependencies(this IPlugInSource plugInSource, ILogger logger)
	{
		Check.NotNull(plugInSource, "plugInSource");
		return plugInSource.GetModules().SelectMany((Type type) => AbpModuleHelper.FindAllModuleTypes(type, logger)).Distinct()
			.ToArray();
	}
}
