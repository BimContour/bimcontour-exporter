using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Volo.Abp.DependencyInjection;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
internal class ExposeServicesAttribute : Attribute, IExposedServiceTypesProvider
{
	public Type[] ServiceTypes { get; }

	public bool IncludeDefaults { get; set; }

	public bool IncludeSelf { get; set; }

	public ExposeServicesAttribute(params Type[] serviceTypes)
	{
		ServiceTypes = serviceTypes ?? Type.EmptyTypes;
	}

	public Type[] GetExposedServiceTypes(Type targetType)
	{
		List<Type> list = ServiceTypes.ToList();
		if (IncludeDefaults)
		{
			foreach (Type defaultService in GetDefaultServices(targetType))
			{
				list.AddIfNotContains(defaultService);
			}
			if (IncludeSelf)
			{
				list.AddIfNotContains(targetType);
			}
		}
		else if (IncludeSelf)
		{
			list.AddIfNotContains(targetType);
		}
		return list.ToArray();
	}

	private static List<Type> GetDefaultServices(Type type)
	{
		List<Type> list = new List<Type>();
		Type[] interfaces = type.GetTypeInfo().GetInterfaces();
		foreach (Type type2 in interfaces)
		{
			string text = type2.Name;
			if (type2.IsGenericType)
			{
				text = type2.Name.Left(type2.Name.IndexOf('`'));
			}
			if (text.StartsWith("I"))
			{
				text = text.Right(text.Length - 1);
			}
			if (type.Name.EndsWith(text, StringComparison.OrdinalIgnoreCase))
			{
				list.Add(type2);
			}
		}
		return list;
	}
}
