using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Reflection;

namespace System.Linq.Dynamic.Core.Parser;

internal static class EnumerationsFromMscorlib
{
	public static readonly IDictionary<string, Type> PredefinedEnumerationTypes;

	static EnumerationsFromMscorlib()
	{
		PredefinedEnumerationTypes = new ConcurrentDictionary<string, Type>();
		List<Type> list = new List<Type>(AddEnumsFromAssembly(typeof(UriFormat).GetTypeInfo().Assembly.FullName));
		list.AddRange(AddEnumsFromAssembly("mscorlib"));
		foreach (IGrouping<string, Type> item in from t in list
			group t by t.Name)
		{
			Add(item);
		}
	}

	private static IEnumerable<Type> AddEnumsFromAssembly(string assemblyName)
	{
		try
		{
			return from t in Assembly.Load(new AssemblyName(assemblyName)).GetTypes()
				where t.GetTypeInfo().IsEnum && t.GetTypeInfo().IsPublic
				select t;
		}
		catch
		{
			return Enumerable.Empty<Type>();
		}
	}

	private static void Add(IGrouping<string, Type> group)
	{
		if (group.Count() == 1)
		{
			Type type = group.Single();
			PredefinedEnumerationTypes.Add(group.Key, type);
			PredefinedEnumerationTypes.Add(type.FullName, type);
			return;
		}
		foreach (Type item in group)
		{
			PredefinedEnumerationTypes.Add(item.FullName, item);
		}
	}
}
