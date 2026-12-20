using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Loader;

namespace Volo.Abp.Modularity.PlugIns;

internal class FilePlugInSource : IPlugInSource
{
	public string[] FilePaths { get; }

	public FilePlugInSource(params string[]? filePaths)
	{
		FilePaths = filePaths ?? new string[0];
	}

	public Type[] GetModules()
	{
		List<Type> list = new List<Type>();
		string[] filePaths = FilePaths;
		foreach (string text in filePaths)
		{
			Assembly assembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(text);
			try
			{
				Type[] types = assembly.GetTypes();
				foreach (Type type in types)
				{
					if (AbpModule.IsAbpModule(type))
					{
						list.AddIfNotContains(type);
					}
				}
			}
			catch (Exception innerException)
			{
				throw new AbpException("Could not get module types from assembly: " + assembly.FullName, innerException);
			}
		}
		return list.ToArray();
	}
}
