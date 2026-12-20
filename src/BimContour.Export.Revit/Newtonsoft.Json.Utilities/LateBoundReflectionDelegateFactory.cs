using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json.Utilities;

internal class LateBoundReflectionDelegateFactory : ReflectionDelegateFactory
{
	private static readonly LateBoundReflectionDelegateFactory _instance = new LateBoundReflectionDelegateFactory();

	internal static ReflectionDelegateFactory Instance => _instance;

	[_003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003ERequiresDynamicCode("Newtonsoft.Json relies on dynamically creating types that may not be available with Ahead of Time compilation.")]
	public override ObjectConstructor<object> CreateParameterizedConstructor(MethodBase method)
	{
		ValidationUtils.ArgumentNotNull(method, "method");
		ConstructorInfo c = method as ConstructorInfo;
		if ((object)c != null)
		{
			return (object?[] a) => c.Invoke(a);
		}
		return (object?[] a) => method.Invoke(null, a);
	}

	[_003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003ERequiresDynamicCode("Newtonsoft.Json relies on dynamically creating types that may not be available with Ahead of Time compilation.")]
	public override MethodCall<T, object?> CreateMethodCall<T>(MethodBase method)
	{
		ValidationUtils.ArgumentNotNull(method, "method");
		ConstructorInfo c = method as ConstructorInfo;
		if ((object)c != null)
		{
			return (T o, object?[] a) => c.Invoke(a);
		}
		return (T o, object?[] a) => method.Invoke(o, a);
	}

	[_003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003ERequiresDynamicCode("Newtonsoft.Json relies on dynamically creating types that may not be available with Ahead of Time compilation.")]
	public override Func<T> CreateDefaultConstructor<T>([_003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003EDynamicallyAccessedMembers(_003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003EDynamicallyAccessedMemberTypes.PublicConstructors | _003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003EDynamicallyAccessedMemberTypes.NonPublicConstructors)] Type type)
	{
		ValidationUtils.ArgumentNotNull(type, "type");
		if (type.IsValueType())
		{
			return () => (T)Activator.CreateInstance(type);
		}
		ConstructorInfo constructorInfo = ReflectionUtils.GetDefaultConstructor(type, nonPublic: true);
		if (constructorInfo == null)
		{
			throw new InvalidOperationException("Unable to find default constructor for " + type.FullName);
		}
		return () => (T)constructorInfo.Invoke(null);
	}

	[_003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003ERequiresDynamicCode("Newtonsoft.Json relies on dynamically creating types that may not be available with Ahead of Time compilation.")]
	public override Func<T, object?> CreateGet<T>(PropertyInfo propertyInfo)
	{
		ValidationUtils.ArgumentNotNull(propertyInfo, "propertyInfo");
		return (T o) => propertyInfo.GetValue(o, null);
	}

	[_003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003ERequiresDynamicCode("Newtonsoft.Json relies on dynamically creating types that may not be available with Ahead of Time compilation.")]
	public override Func<T, object?> CreateGet<T>(FieldInfo fieldInfo)
	{
		ValidationUtils.ArgumentNotNull(fieldInfo, "fieldInfo");
		return (T o) => fieldInfo.GetValue(o);
	}

	[_003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003ERequiresDynamicCode("Newtonsoft.Json relies on dynamically creating types that may not be available with Ahead of Time compilation.")]
	public override Action<T, object?> CreateSet<T>(FieldInfo fieldInfo)
	{
		ValidationUtils.ArgumentNotNull(fieldInfo, "fieldInfo");
		return (T o, object? v) =>
		{
			fieldInfo.SetValue(o, v);
		};
	}

	[_003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003ERequiresDynamicCode("Newtonsoft.Json relies on dynamically creating types that may not be available with Ahead of Time compilation.")]
	public override Action<T, object?> CreateSet<T>(PropertyInfo propertyInfo)
	{
		ValidationUtils.ArgumentNotNull(propertyInfo, "propertyInfo");
		return (T o, object? v) =>
		{
			propertyInfo.SetValue(o, v, null);
		};
	}
}
