using System;
using System.Collections.Generic;
using System.Reflection;

namespace Volo.Abp.Modularity;

internal interface IAbpModuleDescriptor
{
	Type Type { get; }

	Assembly Assembly { get; }

	Assembly[] AllAssemblies { get; }

	IAbpModule Instance { get; }

	bool IsLoadedAsPlugIn { get; }

	IReadOnlyList<IAbpModuleDescriptor> Dependencies { get; }
}
