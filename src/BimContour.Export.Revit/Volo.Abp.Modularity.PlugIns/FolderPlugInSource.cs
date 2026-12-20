using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using Volo.Abp.Reflection;

namespace Volo.Abp.Modularity.PlugIns;

internal class FolderPlugInSource : IPlugInSource
{
	public string Folder { get; }

	public SearchOption SearchOption { get; set; }

	public Func<string, bool>? Filter { get; set; }

	public FolderPlugInSource(string folder, SearchOption searchOption = SearchOption.TopDirectoryOnly)
	{
		Check.NotNull<string>(folder, "folder");
		Folder = folder;
		SearchOption = searchOption;
	}

	public Type[] GetModules()
	{
		List<Type> list = new List<Type>();
		foreach (Assembly assembly in GetAssemblies())
		{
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

	private List<Assembly> GetAssemblies()
	{
		IEnumerable<string> source = AssemblyHelper.GetAssemblyFiles(Folder, SearchOption);
		if (Filter != null)
		{
			source = source.Where(Filter);
		}
		return source.Select((Func<string, Assembly>)AssemblyLoadContext.Default.LoadFromAssemblyPath).ToList();
	}
}
