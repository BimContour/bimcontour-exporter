using System;
using System.Reflection;

namespace Volo.Abp;

[Serializable]
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Interface)]
internal class RemoteServiceAttribute : Attribute
{
	public bool IsEnabled { get; set; }

	public bool IsMetadataEnabled { get; set; }

	public string Name { get; set; }

	public RemoteServiceAttribute(bool isEnabled = true)
	{
		IsEnabled = isEnabled;
		IsMetadataEnabled = true;
	}

	public virtual bool IsEnabledFor(Type type)
	{
		return IsEnabled;
	}

	public virtual bool IsEnabledFor(MethodInfo method)
	{
		return IsEnabled;
	}

	public virtual bool IsMetadataEnabledFor(Type type)
	{
		return IsMetadataEnabled;
	}

	public virtual bool IsMetadataEnabledFor(MethodInfo method)
	{
		return IsMetadataEnabled;
	}

	public static bool IsExplicitlyEnabledFor(Type type)
	{
		return type.GetTypeInfo().GetSingleAttributeOrNull<RemoteServiceAttribute>()?.IsEnabledFor(type) ?? false;
	}

	public static bool IsExplicitlyDisabledFor(Type type)
	{
		RemoteServiceAttribute singleAttributeOrNull = type.GetTypeInfo().GetSingleAttributeOrNull<RemoteServiceAttribute>();
		if (singleAttributeOrNull != null)
		{
			return !singleAttributeOrNull.IsEnabledFor(type);
		}
		return false;
	}

	public static bool IsMetadataExplicitlyEnabledFor(Type type)
	{
		return type.GetTypeInfo().GetSingleAttributeOrNull<RemoteServiceAttribute>()?.IsMetadataEnabledFor(type) ?? false;
	}

	public static bool IsMetadataExplicitlyDisabledFor(Type type)
	{
		RemoteServiceAttribute singleAttributeOrNull = type.GetTypeInfo().GetSingleAttributeOrNull<RemoteServiceAttribute>();
		if (singleAttributeOrNull != null)
		{
			return !singleAttributeOrNull.IsMetadataEnabledFor(type);
		}
		return false;
	}

	public static bool IsMetadataExplicitlyDisabledFor(MethodInfo method)
	{
		RemoteServiceAttribute singleAttributeOrNull = method.GetSingleAttributeOrNull<RemoteServiceAttribute>();
		if (singleAttributeOrNull != null)
		{
			return !singleAttributeOrNull.IsMetadataEnabledFor(method);
		}
		return false;
	}

	public static bool IsMetadataExplicitlyEnabledFor(MethodInfo method)
	{
		return method.GetSingleAttributeOrNull<RemoteServiceAttribute>()?.IsMetadataEnabledFor(method) ?? false;
	}
}
