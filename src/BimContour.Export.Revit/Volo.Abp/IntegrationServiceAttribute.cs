using System;

namespace Volo.Abp;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface)]
internal class IntegrationServiceAttribute : Attribute
{
	public static bool IsDefinedOrInherited<T>()
	{
		return IsDefinedOrInherited(typeof(T));
	}

	public static bool IsDefinedOrInherited(Type type)
	{
		if (type.IsDefined(typeof(IntegrationServiceAttribute), inherit: true))
		{
			return true;
		}
		Type[] interfaces = type.GetInterfaces();
		for (int i = 0; i < interfaces.Length; i++)
		{
			if (interfaces[i].IsDefined(typeof(IntegrationServiceAttribute), inherit: true))
			{
				return true;
			}
		}
		return false;
	}
}
