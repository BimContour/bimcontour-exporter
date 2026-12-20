using System.Collections.Generic;

namespace Volo.Abp.Modularity;

internal interface IModuleContainer
{
	IReadOnlyList<IAbpModuleDescriptor> Modules { get; }
}
