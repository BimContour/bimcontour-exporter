using System.Collections.Generic;
using System.IO;
using System.Linq.Dynamic.Core.Validation;
using System.Reflection;

namespace System.Linq.Dynamic.Core;

internal class DefaultAssemblyHelper(ParsingConfig parsingConfig) : IAssemblyHelper
{
	private readonly ParsingConfig _config = Check.NotNull(parsingConfig, "parsingConfig");

	public Assembly[] GetAssemblies()
	{
		List<Assembly> list = AppDomain.CurrentDomain.GetAssemblies().ToList();
		List<string> loadedPaths = new List<string>();
		foreach (Assembly item in list)
		{
			try
			{
				if (!item.IsDynamic)
				{
					loadedPaths.Add(item.Location);
				}
			}
			catch
			{
			}
		}
		if (!_config.LoadAdditionalAssembliesFromCurrentDomainBaseDirectory)
		{
			return list.ToArray();
		}
		string[] source;
		try
		{
			source = Directory.GetFiles(AppDomain.CurrentDomain.BaseDirectory, "*.dll");
		}
		catch
		{
			source = Array.Empty<string>();
		}
		string[] array = source.Where((string referencedPath) => !loadedPaths.Contains(referencedPath, StringComparer.InvariantCultureIgnoreCase)).ToArray();
		foreach (string assemblyFile in array)
		{
			try
			{
				list.Add(AppDomain.CurrentDomain.Load(AssemblyName.GetAssemblyName(assemblyFile)));
			}
			catch
			{
			}
		}
		return list.ToArray();
	}
}
