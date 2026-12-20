using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;

namespace Volo.Abp.Reflection;

internal static class AssemblyHelper
{
	public static List<Assembly> LoadAssemblies(string folderPath, SearchOption searchOption)
	{
		return GetAssemblyFiles(folderPath, searchOption).Select((Func<string, Assembly>)AssemblyLoadContext.Default.LoadFromAssemblyPath).ToList();
	}

	public static IEnumerable<string> GetAssemblyFiles(string folderPath, SearchOption searchOption)
	{
		return from s in Directory.EnumerateFiles(folderPath, "*.*", searchOption)
			where s.EndsWith(".dll") || s.EndsWith(".exe")
			select s;
	}

	public static IReadOnlyList<Type> GetAllTypes(Assembly assembly)
	{
		return assembly.GetTypes();
	}
}
