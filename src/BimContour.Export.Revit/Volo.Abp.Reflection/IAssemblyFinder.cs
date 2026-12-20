using System.Collections.Generic;
using System.Reflection;

namespace Volo.Abp.Reflection;

internal interface IAssemblyFinder
{
	IReadOnlyList<Assembly> Assemblies { get; }
}
