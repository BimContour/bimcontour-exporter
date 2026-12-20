using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Reflection;
using System.Threading;
using Volo.Abp.Modularity;

namespace Volo.Abp.Reflection;

internal class AssemblyFinder : IAssemblyFinder
{
	private readonly IModuleContainer _moduleContainer;

	private readonly Lazy<IReadOnlyList<Assembly>> _assemblies;

	public IReadOnlyList<Assembly> Assemblies => _assemblies.Value;

	public AssemblyFinder(IModuleContainer moduleContainer)
	{
		_moduleContainer = moduleContainer;
		_assemblies = new Lazy<IReadOnlyList<Assembly>>(FindAll, LazyThreadSafetyMode.ExecutionAndPublication);
	}

	public IReadOnlyList<Assembly> FindAll()
	{
		List<Assembly> list = new List<Assembly>();
		foreach (IAbpModuleDescriptor module in _moduleContainer.Modules)
		{
			list.AddRange(module.AllAssemblies);
		}
		return list.Distinct().ToImmutableList();
	}
}
