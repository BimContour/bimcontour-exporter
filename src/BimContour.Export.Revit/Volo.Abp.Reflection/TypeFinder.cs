using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using Microsoft.Extensions.Logging;

namespace Volo.Abp.Reflection;

internal class TypeFinder : ITypeFinder
{
	private readonly ILogger<TypeFinder> _logger;

	private readonly IAssemblyFinder _assemblyFinder;

	private readonly Lazy<IReadOnlyList<Type>> _types;

	public IReadOnlyList<Type> Types => _types.Value;

	public TypeFinder(ILogger<TypeFinder> logger, IAssemblyFinder assemblyFinder)
	{
		_assemblyFinder = assemblyFinder;
		_logger = logger;
		_types = new Lazy<IReadOnlyList<Type>>(FindAll, LazyThreadSafetyMode.ExecutionAndPublication);
	}

	private IReadOnlyList<Type> FindAll()
	{
		List<Type> list = new List<Type>();
		foreach (Assembly assembly in _assemblyFinder.Assemblies)
		{
			try
			{
				IReadOnlyList<Type> allTypes = AssemblyHelper.GetAllTypes(assembly);
				if (allTypes.Any())
				{
					list.AddRange(allTypes.Where((Type type) => type != null));
				}
			}
			catch (ReflectionTypeLoadException ex)
			{
				list = ex.Types.Select((Type x) => x).ToList();
				_logger.LogException(ex);
			}
			catch (Exception ex2)
			{
				_logger.LogException(ex2);
			}
		}
		return list;
	}
}
