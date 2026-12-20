using System.Collections.Generic;
using System.Linq.Dynamic.Core.Validation;
using System.Reflection;

namespace System.Linq.Dynamic.Core.CustomTypeProviders;

internal abstract class AbstractDynamicLinqCustomTypeProvider
{
	protected readonly IList<Type> AdditionalTypes;

	protected AbstractDynamicLinqCustomTypeProvider(IList<Type> additionalTypes)
	{
		AdditionalTypes = Check.NotNull(additionalTypes, "additionalTypes");
	}

	protected Type[] FindTypesMarkedWithDynamicLinqTypeAttribute(IEnumerable<Assembly> assemblies)
	{
		Check.NotNull(assemblies, "assemblies");
		assemblies = assemblies.Where((Assembly a) => !a.IsDynamic);
		return GetAssemblyTypesWithDynamicLinqTypeAttribute(assemblies).Distinct().ToArray();
	}

	protected Type? ResolveType(IEnumerable<Assembly> assemblies, string typeName)
	{
		Check.NotNull(assemblies, "assemblies");
		Check.NotEmpty(typeName, "typeName");
		return FindTypesMarkedWithDynamicLinqTypeAttribute(assemblies).Union(AdditionalTypes).FirstOrDefault((Type t) => t.FullName == typeName);
	}

	protected Type? ResolveTypeBySimpleName(IEnumerable<Assembly> assemblies, string simpleTypeName)
	{
		Check.NotNull(assemblies, "assemblies");
		Check.NotEmpty(simpleTypeName, "simpleTypeName");
		IEnumerable<Type> source = FindTypesMarkedWithDynamicLinqTypeAttribute(assemblies).Union(AdditionalTypes);
		string[] source2 = source.Select((Type t) => t.FullName).Distinct().ToArray();
		string firstMatchingFullname = source2.FirstOrDefault((string fn) => fn.EndsWith("." + simpleTypeName));
		if (firstMatchingFullname != null)
		{
			return source.FirstOrDefault((Type t) => t.FullName == firstMatchingFullname);
		}
		return null;
	}

	protected Type[] GetAssemblyTypesWithDynamicLinqTypeAttribute(IEnumerable<Assembly> assemblies)
	{
		Check.NotNull(assemblies, "assemblies");
		List<Type> list = new List<Type>();
		assemblies = assemblies.Where((Assembly a) => !a.GlobalAssemblyCache).ToArray();
		foreach (Assembly assembly in assemblies)
		{
			Type[] array;
			try
			{
				array = assembly.GetTypes();
			}
			catch (ReflectionTypeLoadException ex)
			{
				array = ex.Types.OfType<Type>().ToArray();
			}
			catch
			{
				array = Type.EmptyTypes;
			}
			Type[] array2 = array;
			foreach (Type type in array2)
			{
				try
				{
					if (type.IsDefined(typeof(DynamicLinqTypeAttribute), inherit: false))
					{
						list.Add(type);
					}
				}
				catch
				{
				}
			}
		}
		return list.Distinct().ToArray();
	}
}
