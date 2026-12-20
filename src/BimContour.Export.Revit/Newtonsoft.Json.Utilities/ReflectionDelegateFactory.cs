using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json.Utilities;

internal abstract class ReflectionDelegateFactory
{
	[_003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003ERequiresDynamicCode("Newtonsoft.Json relies on dynamically creating types that may not be available with Ahead of Time compilation.")]
	public Func<T, object?> CreateGet<T>(MemberInfo memberInfo)
	{
		if (memberInfo is PropertyInfo propertyInfo)
		{
			if (propertyInfo.PropertyType.IsByRef)
			{
				throw new InvalidOperationException("Could not create getter for {0}. ByRef return values are not supported.".FormatWith(CultureInfo.InvariantCulture, propertyInfo));
			}
			return CreateGet<T>(propertyInfo);
		}
		if (memberInfo is FieldInfo fieldInfo)
		{
			return CreateGet<T>(fieldInfo);
		}
		throw new Exception("Could not create getter for {0}.".FormatWith(CultureInfo.InvariantCulture, memberInfo));
	}

	[_003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003ERequiresDynamicCode("Newtonsoft.Json relies on dynamically creating types that may not be available with Ahead of Time compilation.")]
	public Action<T, object?> CreateSet<T>(MemberInfo memberInfo)
	{
		if (memberInfo is PropertyInfo propertyInfo)
		{
			return CreateSet<T>(propertyInfo);
		}
		if (memberInfo is FieldInfo fieldInfo)
		{
			return CreateSet<T>(fieldInfo);
		}
		throw new Exception("Could not create setter for {0}.".FormatWith(CultureInfo.InvariantCulture, memberInfo));
	}

	[_003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003ERequiresDynamicCode("Newtonsoft.Json relies on dynamically creating types that may not be available with Ahead of Time compilation.")]
	public abstract MethodCall<T, object?> CreateMethodCall<T>(MethodBase method);

	[_003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003ERequiresDynamicCode("Newtonsoft.Json relies on dynamically creating types that may not be available with Ahead of Time compilation.")]
	public abstract ObjectConstructor<object> CreateParameterizedConstructor(MethodBase method);

	[_003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003ERequiresDynamicCode("Newtonsoft.Json relies on dynamically creating types that may not be available with Ahead of Time compilation.")]
	public abstract Func<T> CreateDefaultConstructor<T>([_003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003EDynamicallyAccessedMembers(_003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003EDynamicallyAccessedMemberTypes.PublicConstructors | _003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003EDynamicallyAccessedMemberTypes.NonPublicConstructors)] Type type);

	[_003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003ERequiresDynamicCode("Newtonsoft.Json relies on dynamically creating types that may not be available with Ahead of Time compilation.")]
	public abstract Func<T, object?> CreateGet<T>(PropertyInfo propertyInfo);

	[_003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003ERequiresDynamicCode("Newtonsoft.Json relies on dynamically creating types that may not be available with Ahead of Time compilation.")]
	public abstract Func<T, object?> CreateGet<T>(FieldInfo fieldInfo);

	[_003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003ERequiresDynamicCode("Newtonsoft.Json relies on dynamically creating types that may not be available with Ahead of Time compilation.")]
	public abstract Action<T, object?> CreateSet<T>(FieldInfo fieldInfo);

	[_003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003ERequiresDynamicCode("Newtonsoft.Json relies on dynamically creating types that may not be available with Ahead of Time compilation.")]
	public abstract Action<T, object?> CreateSet<T>(PropertyInfo propertyInfo);
}
