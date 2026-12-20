using System.Linq;

namespace System.Reflection;

internal static class AbpMemberInfoExtensions
{
	public static TAttribute? GetSingleAttributeOrNull<TAttribute>(this MemberInfo memberInfo, bool inherit = true) where TAttribute : Attribute
	{
		if (memberInfo == null)
		{
			throw new ArgumentNullException("memberInfo");
		}
		object[] array = memberInfo.GetCustomAttributes(typeof(TAttribute), inherit).ToArray();
		if (array.Length != 0)
		{
			return (TAttribute)array[0];
		}
		return null;
	}

	public static TAttribute? GetSingleAttributeOfTypeOrBaseTypesOrNull<TAttribute>(this Type type, bool inherit = true) where TAttribute : Attribute
	{
		TAttribute singleAttributeOrNull = type.GetTypeInfo().GetSingleAttributeOrNull<TAttribute>();
		if (singleAttributeOrNull != null)
		{
			return singleAttributeOrNull;
		}
		if (type.GetTypeInfo().BaseType == null)
		{
			return null;
		}
		Type baseType = type.GetTypeInfo().BaseType;
		if ((object)baseType == null)
		{
			return null;
		}
		return baseType.GetSingleAttributeOfTypeOrBaseTypesOrNull<TAttribute>(inherit);
	}
}
