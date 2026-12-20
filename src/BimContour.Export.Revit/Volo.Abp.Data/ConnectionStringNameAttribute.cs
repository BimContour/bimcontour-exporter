using System;
using System.Reflection;

namespace Volo.Abp.Data;

internal class ConnectionStringNameAttribute : Attribute
{
	public string Name { get; }

	public ConnectionStringNameAttribute(string name)
	{
		Check.NotNull<string>(name, "name");
		Name = name;
	}

	public static string GetConnStringName<T>()
	{
		return GetConnStringName(typeof(T));
	}

	public static string GetConnStringName(Type type)
	{
		ConnectionStringNameAttribute customAttribute = type.GetTypeInfo().GetCustomAttribute<ConnectionStringNameAttribute>();
		if (customAttribute == null)
		{
			return type.FullName;
		}
		return customAttribute.Name;
	}
}
