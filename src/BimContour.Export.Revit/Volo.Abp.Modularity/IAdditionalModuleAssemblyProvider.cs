using System.Reflection;

namespace Volo.Abp.Modularity;

internal interface IAdditionalModuleAssemblyProvider
{
	Assembly[] GetAssemblies();
}
