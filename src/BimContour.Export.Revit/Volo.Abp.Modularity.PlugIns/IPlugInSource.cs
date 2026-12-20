using System;

namespace Volo.Abp.Modularity.PlugIns;

internal interface IPlugInSource
{
	Type[] GetModules();
}
