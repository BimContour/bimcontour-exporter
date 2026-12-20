using System;
using System.Linq;
using System.Reflection;

namespace Volo.Abp.DynamicProxy;

internal static class ProxyHelper
{
	private const string ProxyNamespace = "Castle.Proxies";

	public static bool IsProxy(object obj)
	{
		return obj.GetType().Namespace == "Castle.Proxies";
	}

	public static object UnProxy(object obj)
	{
		if (obj.GetType().Namespace != "Castle.Proxies")
		{
			return obj;
		}
		FieldInfo fieldInfo = obj.GetType().GetFields(BindingFlags.Instance | BindingFlags.NonPublic).FirstOrDefault((FieldInfo f) => f.Name == "__target");
		if (fieldInfo == null)
		{
			return obj;
		}
		return fieldInfo.GetValue(obj);
	}

	public static Type GetUnProxiedType(object obj)
	{
		if (obj.GetType().Namespace == "Castle.Proxies")
		{
			object obj2 = UnProxy(obj);
			if (obj2 == obj)
			{
				return obj.GetType().GetTypeInfo().BaseType;
			}
			return obj2.GetType();
		}
		return obj.GetType();
	}
}
