using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace Volo.Abp.Reflection;

internal static class ReflectionHelper
{
	private static readonly ConcurrentDictionary<Type, Func<object, byte[]?>> NullableGetterCache = new ConcurrentDictionary<Type, Func<object, byte[]>>();

	public static bool IsAssignableToGenericType(Type givenType, Type genericType)
	{
		TypeInfo typeInfo = givenType.GetTypeInfo();
		if (typeInfo.IsGenericType && givenType.GetGenericTypeDefinition() == genericType)
		{
			return true;
		}
		Type[] interfaces = typeInfo.GetInterfaces();
		foreach (Type type in interfaces)
		{
			if (type.GetTypeInfo().IsGenericType && type.GetGenericTypeDefinition() == genericType)
			{
				return true;
			}
		}
		if (typeInfo.BaseType == null)
		{
			return false;
		}
		return IsAssignableToGenericType(typeInfo.BaseType, genericType);
	}

	public static List<Type> GetImplementedGenericTypes(Type givenType, Type genericType)
	{
		List<Type> result = new List<Type>();
		AddImplementedGenericTypes(result, givenType, genericType);
		return result;
	}

	private static void AddImplementedGenericTypes(List<Type> result, Type givenType, Type genericType)
	{
		TypeInfo typeInfo = givenType.GetTypeInfo();
		if (typeInfo.IsGenericType && givenType.GetGenericTypeDefinition() == genericType)
		{
			result.AddIfNotContains(givenType);
		}
		Type[] interfaces = typeInfo.GetInterfaces();
		foreach (Type type in interfaces)
		{
			if (type.GetTypeInfo().IsGenericType && type.GetGenericTypeDefinition() == genericType)
			{
				result.AddIfNotContains(type);
			}
		}
		if (!(typeInfo.BaseType == null))
		{
			AddImplementedGenericTypes(result, typeInfo.BaseType, genericType);
		}
	}

	public static TAttribute? GetSingleAttributeOrDefault<TAttribute>(MemberInfo memberInfo, TAttribute? defaultValue = null, bool inherit = true) where TAttribute : Attribute
	{
		if (memberInfo.IsDefined(typeof(TAttribute), inherit))
		{
			return memberInfo.GetCustomAttributes(typeof(TAttribute), inherit).Cast<TAttribute>().First();
		}
		return defaultValue;
	}

	public static TAttribute? GetSingleAttributeOfMemberOrDeclaringTypeOrDefault<TAttribute>(MemberInfo memberInfo, TAttribute? defaultValue = null, bool inherit = true) where TAttribute : class
	{
		object obj = memberInfo.GetCustomAttributes(inherit: true).OfType<TAttribute>().FirstOrDefault();
		if (obj == null)
		{
			Type declaringType = memberInfo.DeclaringType;
			obj = (((object)declaringType != null) ? declaringType.GetTypeInfo().GetCustomAttributes(inherit: true).OfType<TAttribute>()
				.FirstOrDefault() : null) ?? defaultValue;
		}
		return (TAttribute?)obj;
	}

	public static IEnumerable<TAttribute> GetAttributesOfMemberOrDeclaringType<TAttribute>(MemberInfo memberInfo, bool inherit = true) where TAttribute : class
	{
		IEnumerable<TAttribute> enumerable = memberInfo.GetCustomAttributes(inherit: true).OfType<TAttribute>();
		IEnumerable<TAttribute> enumerable2 = memberInfo.DeclaringType?.GetTypeInfo().GetCustomAttributes(inherit: true).OfType<TAttribute>();
		if (enumerable2 == null)
		{
			return enumerable;
		}
		return enumerable.Concat(enumerable2).Distinct();
	}

	public static object? GetValueByPath(object obj, Type objectType, string propertyPath)
	{
		object obj2 = obj;
		Type type = objectType;
		string fullName = type.FullName;
		string text = propertyPath;
		if (fullName != null && text.StartsWith(fullName))
		{
			text = text.Replace(fullName + ".", "");
		}
		string[] array = text.Split('.');
		foreach (string name in array)
		{
			PropertyInfo property = type.GetProperty(name);
			if (property != null)
			{
				if (obj2 != null)
				{
					obj2 = property.GetValue(obj2, null);
				}
				type = property.PropertyType;
				continue;
			}
			obj2 = null;
			break;
		}
		return obj2;
	}

	internal static void SetValueByPath(object obj, Type objectType, string propertyPath, object value)
	{
		Type type = objectType;
		string fullName = type.FullName;
		string text = propertyPath;
		if (text.StartsWith(fullName))
		{
			text = text.Replace(fullName + ".", "");
		}
		string[] array = text.Split('.');
		if (array.Length == 1)
		{
			objectType.GetProperty(array.First()).SetValue(obj, value);
			return;
		}
		for (int i = 0; i < array.Length - 1; i++)
		{
			PropertyInfo property = type.GetProperty(array[i]);
			obj = property.GetValue(obj, null);
			type = property.PropertyType;
		}
		type.GetProperty(array.Last()).SetValue(obj, value);
	}

	public static string[] GetPublicConstantsRecursively(Type type)
	{
		List<string> list = new List<string>();
		Recursively(list, type, 1);
		return list.ToArray();
		static void Recursively(List<string> constants, Type targetType, int currentDepth)
		{
			if (currentDepth <= 8)
			{
				constants.AddRange(from x in targetType.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy)
					where x.IsLiteral && !x.IsInitOnly
					select x.GetValue(null).ToString());
				Type[] nestedTypes = targetType.GetNestedTypes(BindingFlags.Public);
				foreach (Type targetType2 in nestedTypes)
				{
					Recursively(constants, targetType2, currentDepth + 1);
				}
			}
		}
	}

	public static bool IsNullable(PropertyInfo propertyInfo)
	{
		if (TypeHelper.IsNullable(propertyInfo.PropertyType))
		{
			return true;
		}
		Attribute attribute = propertyInfo.GetCustomAttributes().FirstOrDefault((Attribute a) => a.GetType().FullName == "System.Runtime.CompilerServices.NullableAttribute");
		if (attribute != null)
		{
			byte[] array = NullableGetterCache.GetOrAdd(attribute.GetType(), CreateNullableAccessor)(attribute);
			return ((array != null) ? new byte?(array[0]) : ((byte?)null)) == 2;
		}
		return false;
	}

	private static Func<object, byte[]?> CreateNullableAccessor(Type attrType)
	{
		ParameterExpression parameterExpression = Expression.Parameter(typeof(object), "attr");
		UnaryExpression expression = Expression.Convert(parameterExpression, attrType);
		FieldInfo field = attrType.GetField("NullableFlags");
		if (field == null)
		{
			return (object _) => (byte[]?)null;
		}
		return Expression.Lambda<Func<object, byte[]>>(Expression.Field(expression, field), new ParameterExpression[1] { parameterExpression }).Compile();
	}
}
