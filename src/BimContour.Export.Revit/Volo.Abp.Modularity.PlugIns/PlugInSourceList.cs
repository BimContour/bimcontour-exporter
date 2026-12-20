using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;

namespace Volo.Abp.Modularity.PlugIns;

internal class PlugInSourceList : List<IPlugInSource>
{
	internal Type[] GetAllModules(ILogger logger)
	{
		return this.SelectMany((IPlugInSource pluginSource) => pluginSource.GetModulesWithAllDependencies(logger)).Distinct().ToArray();
	}
}
