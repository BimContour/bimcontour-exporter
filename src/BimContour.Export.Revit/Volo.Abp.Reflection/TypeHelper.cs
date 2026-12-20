using System;
using System.Collections;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Volo.Abp.Localization;

namespace Volo.Abp.Reflection;

internal static class TypeHelper
{
	private static readonly FrozenSet<Type> FloatingTypes = new HashSet<Type>
	{
		typeof(float),
		typeof(double),
		typeof(decimal)
	}.ToFrozenSet();

	private static readonly FrozenSet<Type> NonNullablePrimitiveTypes = new HashSet<Type>
	{
		typeof(byte),
		typeof(short),
		typeof(int),
		typeof(long),
		typeof(sbyte),
		typeof(ushort),
		typeof(uint),
		typeof(ulong),
		typeof(bool),
		typeof(float),
		typeof(decimal),
		typeof(DateTime),
		typeof(DateTimeOffset),
		typeof(TimeSpan),
		typeof(Guid)
	}.ToFrozenSet();

	public static bool IsNonNullablePrimitiveType(Type type)
	{
		return NonNullablePrimitiveTypes.Contains(type);
	}

	public static bool IsFunc(object? obj)
	{
		if (obj == null)
		{
			return false;
		}
		Type type = obj.GetType();
		if (!type.GetTypeInfo().IsGenericType)
		{
			return false;
		}
		return type.GetGenericTypeDefinition() == typeof(Func<>);
	}

	public static bool IsFunc<TReturn>(object? obj)
	{
		if (obj != null)
		{
			return obj.GetType() == typeof(Func<TReturn>);
		}
		return false;
	}

	public static bool IsPrimitiveExtended(Type type, bool includeNullables = true, bool includeEnums = false)
	{
		if (IsPrimitiveExtendedInternal(type, includeEnums))
		{
			return true;
		}
		if (includeNullables && IsNullable(type) && type.GenericTypeArguments.Any())
		{
			return IsPrimitiveExtendedInternal(type.GenericTypeArguments[0], includeEnums);
		}
		return false;
	}

	public static TProperty? ChangeTypePrimitiveExtended<TProperty>(object? value)
	{
		if (value == null)
		{
			return default;
		}
		if (IsPrimitiveExtended(typeof(TProperty), includeNullables: true, includeEnums: true))
		{
			Type type = typeof(TProperty);
			if (IsNullable(type))
			{
				type = type.GetFirstGenericArgumentIfNullable();
			}
			if (type == typeof(Guid))
			{
				return (TProperty)TypeDescriptor.GetConverter(type).ConvertFromInvariantString(value.ToString());
			}
			if (type.IsEnum)
			{
				return (TProperty)Enum.Parse(type, value.ToString());
			}
			return (TProperty)Convert.ChangeType(value, type, CultureInfo.InvariantCulture);
		}
		throw new AbpException("ChangeTypePrimitiveExtended<TProperty> does not support non-primitive types. Use non-generic GetProperty method and handle type casting manually.");
	}

	public static bool IsNullable(Type type)
	{
		if (type.IsGenericType)
		{
			return type.GetGenericTypeDefinition() == typeof(Nullable<>);
		}
		return false;
	}

	public static bool IsNullableEnum(Type type)
	{
		if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>) && type.GenericTypeArguments.Length == 1)
		{
			return type.GenericTypeArguments[0].IsEnum;
		}
		return false;
	}

	public static Type GetFirstGenericArgumentIfNullable(this Type t)
	{
		if (t.GetGenericArguments().Length != 0 && t.GetGenericTypeDefinition() == typeof(Nullable<>))
		{
			return t.GetGenericArguments().First();
		}
		return t;
	}

	public static bool IsEnumerable(Type type, out Type? itemType, bool includePrimitives = true)
	{
		if (!includePrimitives && IsPrimitiveExtended(type))
		{
			itemType = null;
			return false;
		}
		List<Type> implementedGenericTypes = ReflectionHelper.GetImplementedGenericTypes(type, typeof(IEnumerable<>));
		if (implementedGenericTypes.Count == 1)
		{
			itemType = implementedGenericTypes[0].GenericTypeArguments[0];
			return true;
		}
		if (typeof(IEnumerable).IsAssignableFrom(type))
		{
			itemType = typeof(object);
			return true;
		}
		itemType = null;
		return false;
	}

	public static bool IsDictionary(Type type, out Type? keyType, out Type? valueType)
	{
		Type[] array = new Type[3]
		{
			typeof(IDictionary<, >),
			typeof(IReadOnlyDictionary<, >),
			typeof(IImmutableDictionary<, >)
		};
		foreach (Type genericType in array)
		{
			List<Type> implementedGenericTypes = ReflectionHelper.GetImplementedGenericTypes(type, genericType);
			if (implementedGenericTypes.Count == 1)
			{
				keyType = implementedGenericTypes[0].GenericTypeArguments[0];
				valueType = implementedGenericTypes[0].GenericTypeArguments[1];
				return true;
			}
		}
		if (typeof(IDictionary).IsAssignableFrom(type))
		{
			keyType = typeof(object);
			valueType = typeof(object);
			return true;
		}
		keyType = null;
		valueType = null;
		return false;
	}

	private static bool IsPrimitiveExtendedInternal(Type type, bool includeEnums)
	{
		if (type.IsPrimitive)
		{
			return true;
		}
		if (includeEnums && type.IsEnum)
		{
			return true;
		}
		if (!(type == typeof(string)) && !(type == typeof(decimal)) && !(type == typeof(DateTime)) && !(type == typeof(DateTimeOffset)) && !(type == typeof(TimeSpan)))
		{
			return type == typeof(Guid);
		}
		return true;
	}

	public static T? GetDefaultValue<T>()
	{
		return default;
	}

	public static object? GetDefaultValue(Type type)
	{
		if (type.IsValueType)
		{
			return Activator.CreateInstance(type);
		}
		return null;
	}

	public static string GetFullNameHandlingNullableAndGenerics(Type type)
	{
		Check.NotNull(type, "type");
		if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
		{
			return type.GenericTypeArguments[0].FullName + "?";
		}
		if (type.IsGenericType)
		{
			string fullName = type.GetGenericTypeDefinition().FullName;
			return fullName.Left(fullName.IndexOf('`')) + "<" + type.GenericTypeArguments.Select(GetFullNameHandlingNullableAndGenerics).JoinAsString(",") + ">";
		}
		return type.FullName ?? type.Name;
	}

	public static string GetSimplifiedName(Type type)
	{
		Check.NotNull(type, "type");
		if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
		{
			return GetSimplifiedName(type.GenericTypeArguments[0]) + "?";
		}
		if (type.IsGenericType)
		{
			string fullName = type.GetGenericTypeDefinition().FullName;
			return fullName.Left(fullName.IndexOf('`')) + "<" + type.GenericTypeArguments.Select(GetSimplifiedName).JoinAsString(",") + ">";
		}
		if (type == typeof(string))
		{
			return "string";
		}
		if (type == typeof(int))
		{
			return "number";
		}
		if (type == typeof(long))
		{
			return "number";
		}
		if (type == typeof(bool))
		{
			return "boolean";
		}
		if (type == typeof(char))
		{
			return "string";
		}
		if (type == typeof(double))
		{
			return "number";
		}
		if (type == typeof(float))
		{
			return "number";
		}
		if (type == typeof(decimal))
		{
			return "number";
		}
		if (type == typeof(DateTime))
		{
			return "string";
		}
		if (type == typeof(DateTimeOffset))
		{
			return "string";
		}
		if (type.FullName == "System.DateOnly")
		{
			return "string";
		}
		if (type.FullName == "System.TimeOnly")
		{
			return "string";
		}
		if (type == typeof(TimeSpan))
		{
			return "string";
		}
		if (type == typeof(Guid))
		{
			return "string";
		}
		if (type == typeof(byte))
		{
			return "number";
		}
		if (type == typeof(sbyte))
		{
			return "number";
		}
		if (type == typeof(short))
		{
			return "number";
		}
		if (type == typeof(ushort))
		{
			return "number";
		}
		if (type == typeof(uint))
		{
			return "number";
		}
		if (type == typeof(ulong))
		{
			return "number";
		}
		if (type == typeof(IntPtr))
		{
			return "number";
		}
		if (type == typeof(UIntPtr))
		{
			return "number";
		}
		if (type == typeof(object))
		{
			return "object";
		}
		if (type.IsEnum)
		{
			return "enum";
		}
		return type.FullName ?? type.Name;
	}

	public static object? ConvertFromString<TTargetType>(string value)
	{
		return ConvertFromString(typeof(TTargetType), value);
	}

	public static object? ConvertFromString(Type targetType, string? value)
	{
		if (value == null)
		{
			return null;
		}
		TypeConverter converter = TypeDescriptor.GetConverter(targetType);
		if (IsFloatingType(targetType))
		{
			using (CultureHelper.Use(CultureInfo.InvariantCulture))
			{
				return converter.ConvertFromString(value.Replace(',', '.'));
			}
		}
		return converter.ConvertFromString(value);
	}

	public static bool IsFloatingType(Type type, bool includeNullable = true)
	{
		if (FloatingTypes.Contains(type))
		{
			return true;
		}
		if (includeNullable && IsNullable(type) && FloatingTypes.Contains(type.GenericTypeArguments[0]))
		{
			return true;
		}
		return false;
	}

	public static object ConvertFrom<TTargetType>(object value)
	{
		return ConvertFrom(typeof(TTargetType), value);
	}

	public static object ConvertFrom(Type targetType, object value)
	{
		return TypeDescriptor.GetConverter(targetType).ConvertFrom(value);
	}

	public static Type StripNullable(Type type)
	{
		if (!IsNullable(type))
		{
			return type;
		}
		return type.GenericTypeArguments[0];
	}

	public static bool IsDefaultValue(object? obj)
	{
		return obj?.Equals(GetDefaultValue(obj.GetType())) ?? true;
	}
}
