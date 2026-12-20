using System.Collections;
using System.Collections.Generic;
using System.Linq.Dynamic.Core.Validation;
using System.Reflection;

namespace System.Linq.Dynamic.Core;

internal static class DynamicEnumerableExtensions
{
	private static readonly MethodInfo ToDynamicArrayGenericMethod;

	static DynamicEnumerableExtensions()
	{
		ToDynamicArrayGenericMethod = typeof(DynamicEnumerableExtensions).GetTypeInfo().GetDeclaredMethods("ToDynamicArray").First((MethodInfo x) => x.IsGenericMethod);
	}

	public static dynamic[] ToDynamicArray(this IEnumerable source)
	{
		return CastToArray<object>(Check.NotNull(source, "source"));
	}

	public static T[] ToDynamicArray<T>(this IEnumerable source)
	{
		return CastToArray<T>(Check.NotNull(source, "source"));
	}

	public static dynamic[] ToDynamicArray(this IEnumerable source, Type type)
	{
		Check.NotNull(source, "source");
		Check.NotNull(type, "type");
		return CastToArray<object>((IEnumerable)ToDynamicArrayGenericMethod.MakeGenericMethod(type).Invoke(source, new object[1] { source }));
	}

	public static List<dynamic> ToDynamicList(this IEnumerable source)
	{
		return CastToList<object>(Check.NotNull(source, "source"));
	}

	public static List<dynamic> ToDynamicList(this IEnumerable source, Type type)
	{
		return Check.NotNull(source, "source").ToDynamicArray(Check.NotNull(type, "type")).ToList();
	}

	public static List<T> ToDynamicList<T>(this IEnumerable source)
	{
		return CastToList<T>(Check.NotNull(source, "source"));
	}

	internal static T[] CastToArray<T>(IEnumerable source)
	{
		return source.Cast<T>().ToArray();
	}

	internal static List<T> CastToList<T>(IEnumerable source)
	{
		return source.Cast<T>().ToList();
	}
}
