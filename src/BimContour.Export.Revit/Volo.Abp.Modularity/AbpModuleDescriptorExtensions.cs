using System;
using System.Linq;
using System.Reflection;

namespace Volo.Abp.Modularity;

internal static class AbpModuleDescriptorExtensions
{
	public static Assembly[] GetAdditionalAssemblies(this IAbpModuleDescriptor module)
	{
		if (module.AllAssemblies.Length > 1)
		{
			return module.AllAssemblies.Where((Assembly x) => x != module.Assembly).ToArray();
		}
		return Array.Empty<Assembly>();
	}
}
