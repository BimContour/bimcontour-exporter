using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace System.Linq.Dynamic.Core.Parser;

internal static class TypeHelper
{
	internal static bool TryGetAsEnumerable(Type type, [_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ENotNullWhen(true)] out Type? enumerableType)
	{
		if (type.IsArray)
		{
			enumerableType = typeof(IEnumerable<>).MakeGenericType(type.GetElementType());
			return true;
		}
		if (type.GetTypeInfo().IsGenericType && type.GetGenericTypeDefinition() == typeof(IEnumerable<>))
		{
			enumerableType = type;
			return true;
		}
		enumerableType = null;
		return false;
	}

	public static bool TryGetFirstGenericArgument(Type type, [_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ENotNullWhen(true)] out Type? genericType)
	{
		Type[] genericTypeArguments = type.GetTypeInfo().GetGenericTypeArguments();
		if (genericTypeArguments.Length == 0)
		{
			genericType = null;
			return false;
		}
		genericType = genericTypeArguments[0];
		return true;
	}

	public static bool TryFindGenericType(Type generic, Type? type, [_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ENotNullWhen(true)] out Type? foundType)
	{
		while (type != null && type != typeof(object))
		{
			if (type.GetTypeInfo().IsGenericType && type.GetGenericTypeDefinition() == generic)
			{
				foundType = type;
				return true;
			}
			if (generic.GetTypeInfo().IsInterface)
			{
				Type[] interfaces = type.GetInterfaces();
				foreach (Type type2 in interfaces)
				{
					if (TryFindGenericType(generic, type2, out foundType))
					{
						return true;
					}
				}
			}
			type = type.GetTypeInfo().BaseType;
		}
		foundType = null;
		return false;
	}

	public static bool IsCompatibleWith(Type source, Type target)
	{
		if (source == target)
		{
			return true;
		}
		if (!target.IsValueType)
		{
			return target.IsAssignableFrom(source);
		}
		Type nonNullableType = GetNonNullableType(source);
		Type nonNullableType2 = GetNonNullableType(target);
		if (nonNullableType != source && nonNullableType2 == target)
		{
			return false;
		}
		TypeCode typeCode = (nonNullableType.GetTypeInfo().IsEnum ? TypeCode.Int64 : Type.GetTypeCode(nonNullableType));
		TypeCode typeCode2 = (nonNullableType2.GetTypeInfo().IsEnum ? TypeCode.Int64 : Type.GetTypeCode(nonNullableType2));
		switch (typeCode)
		{
		case TypeCode.SByte:
			switch (typeCode2)
			{
			case TypeCode.SByte:
			case TypeCode.Int16:
			case TypeCode.Int32:
			case TypeCode.Int64:
			case TypeCode.Single:
			case TypeCode.Double:
			case TypeCode.Decimal:
				return true;
			}
			break;
		case TypeCode.Byte:
			if ((uint)(typeCode2 - 6) <= 9u)
			{
				return true;
			}
			break;
		case TypeCode.Int16:
			switch (typeCode2)
			{
			case TypeCode.Int16:
			case TypeCode.Int32:
			case TypeCode.Int64:
			case TypeCode.Single:
			case TypeCode.Double:
			case TypeCode.Decimal:
				return true;
			}
			break;
		case TypeCode.UInt16:
			if ((uint)(typeCode2 - 8) <= 7u)
			{
				return true;
			}
			break;
		case TypeCode.Int32:
			switch (typeCode2)
			{
			case TypeCode.Int32:
			case TypeCode.Int64:
			case TypeCode.Single:
			case TypeCode.Double:
			case TypeCode.Decimal:
				return true;
			}
			break;
		case TypeCode.UInt32:
			if ((uint)(typeCode2 - 10) <= 5u)
			{
				return true;
			}
			break;
		case TypeCode.Int64:
			if (typeCode2 == TypeCode.Int64 || (uint)(typeCode2 - 13) <= 2u)
			{
				return true;
			}
			break;
		case TypeCode.UInt64:
			if ((uint)(typeCode2 - 12) <= 3u)
			{
				return true;
			}
			break;
		case TypeCode.Single:
			if ((uint)(typeCode2 - 13) <= 1u)
			{
				return true;
			}
			break;
		default:
			if (nonNullableType == nonNullableType2)
			{
				return true;
			}
			break;
		}
		return false;
	}

	public static bool IsClass(Type type)
	{
		bool result = false;
		if (type.GetTypeInfo().IsClass && type != typeof(Delegate))
		{
			result = true;
		}
		return result;
	}

	public static bool IsStruct(Type type)
	{
		Type nonNullableType = GetNonNullableType(type);
		if (nonNullableType.GetTypeInfo().IsValueType && !nonNullableType.GetTypeInfo().IsPrimitive && nonNullableType != typeof(decimal) && nonNullableType != typeof(DateTime) && nonNullableType != typeof(Guid) && !nonNullableType.GetTypeInfo().IsEnum)
		{
			return true;
		}
		return false;
	}

	public static bool IsEnumType(Type type)
	{
		return GetNonNullableType(type).GetTypeInfo().IsEnum;
	}

	public static bool IsNumericType(Type type)
	{
		return GetNumericTypeKind(type) != 0;
	}

	public static bool IsNullableType(Type type)
	{
		if (type.GetTypeInfo().IsGenericType)
		{
			return type.GetGenericTypeDefinition() == typeof(Nullable<>);
		}
		return false;
	}

	public static bool TypeCanBeNull(Type type)
	{
		if (type.GetTypeInfo().IsValueType)
		{
			return IsNullableType(type);
		}
		return true;
	}

	public static Type ToNullableType(Type type)
	{
		if (IsNullableType(type))
		{
			return type;
		}
		if (!type.GetTypeInfo().IsValueType)
		{
			return type;
		}
		return typeof(Nullable<>).MakeGenericType(type);
	}

	public static bool IsSignedIntegralType(Type type)
	{
		return GetNumericTypeKind(type) == 2;
	}

	public static bool IsUnsignedIntegralType(Type type)
	{
		return GetNumericTypeKind(type) == 3;
	}

	private static int GetNumericTypeKind(Type type)
	{
		type = GetNonNullableType(type);
		if (type.GetTypeInfo().IsEnum)
		{
			return 0;
		}
		switch (Type.GetTypeCode(type))
		{
		case TypeCode.Char:
		case TypeCode.Single:
		case TypeCode.Double:
		case TypeCode.Decimal:
			return 1;
		case TypeCode.SByte:
		case TypeCode.Int16:
		case TypeCode.Int32:
		case TypeCode.Int64:
			return 2;
		case TypeCode.Byte:
		case TypeCode.UInt16:
		case TypeCode.UInt32:
		case TypeCode.UInt64:
			return 3;
		default:
			return 0;
		}
	}

	public static string GetTypeName(Type? type)
	{
		if (type == null)
		{
			return "null";
		}
		Type nonNullableType = GetNonNullableType(type);
		string text = nonNullableType.Name;
		if (type != nonNullableType)
		{
			text += "?";
		}
		return text;
	}

	public static Type GetNullableType(Type type)
	{
		type = Nullable.GetUnderlyingType(type) ?? type;
		if (!type.GetTypeInfo().IsValueType)
		{
			return type;
		}
		return typeof(Nullable<>).MakeGenericType(type);
	}

	public static Type GetNonNullableType(Type type)
	{
		if (!IsNullableType(type))
		{
			return type;
		}
		return type.GetTypeInfo().GetGenericTypeArguments()[0];
	}

	public static Type GetUnderlyingType(Type type)
	{
		Type[] genericArguments = type.GetGenericArguments();
		if (genericArguments.Any())
		{
			Type underlyingType = GetUnderlyingType(genericArguments.LastOrDefault());
			if (!(Nullable.GetUnderlyingType(type) == underlyingType))
			{
				return underlyingType;
			}
			return type;
		}
		return type;
	}

	public static IList<Type> GetSelfAndBaseTypes(Type type, bool excludeObject = false)
	{
		if (type.GetTypeInfo().IsInterface)
		{
			List<Type> list = new List<Type>();
			AddInterface(list, type);
			return list;
		}
		return (from t in GetSelfAndBaseClasses(type)
			where !excludeObject || t != typeof(object)
			select t).ToList();
	}

	private static IEnumerable<Type> GetSelfAndBaseClasses(Type? type)
	{
		while (type != null)
		{
			yield return type;
			type = type.GetTypeInfo().BaseType;
		}
	}

	private static void AddInterface(ICollection<Type> types, Type type)
	{
		if (!types.Contains(type))
		{
			types.Add(type);
			Type[] interfaces = type.GetInterfaces();
			foreach (Type type2 in interfaces)
			{
				AddInterface(types, type2);
			}
		}
	}

	public static bool TryParseEnum(string value, Type? type, [_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ENotNullWhen(true)] out object? enumValue)
	{
		if (type != null && type.GetTypeInfo().IsEnum && Enum.IsDefined(type, value))
		{
			enumValue = Enum.Parse(type, value, ignoreCase: true);
			return true;
		}
		enumValue = null;
		return false;
	}

	public static bool IsDictionary(Type? type)
	{
		if (!TryFindGenericType(typeof(IDictionary<, >), type, out Type foundType))
		{
			return TryFindGenericType(typeof(IReadOnlyDictionary<, >), type, out foundType);
		}
		return true;
	}
}
