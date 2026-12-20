using System.Collections.Generic;
using System.Linq.Dynamic.Core.Validation;
using System.Reflection;

namespace System.Linq.Dynamic.Core.Parser;

internal static class PredefinedMethodsHelper
{
	internal static readonly MethodInfo ObjectToString = typeof(object).GetMethod("ToString", BindingFlags.Instance | BindingFlags.Public, null, Type.EmptyTypes, null);

	internal static readonly MethodInfo ObjectInstanceEquals = typeof(object).GetMethod("Equals", BindingFlags.Instance | BindingFlags.Public, null, new Type[1] { typeof(object) }, null);

	internal static readonly MethodInfo ObjectStaticEquals = typeof(object).GetMethod("Equals", BindingFlags.Static | BindingFlags.Public, null, new Type[2]
	{
		typeof(object),
		typeof(object)
	}, null);

	internal static readonly MethodInfo ObjectStaticReferenceEquals = typeof(object).GetMethod("ReferenceEquals", BindingFlags.Static | BindingFlags.Public, null, new Type[2]
	{
		typeof(object),
		typeof(object)
	}, null);

	private static readonly HashSet<MemberInfo> ObjectToStringAndObjectEquals = new HashSet<MemberInfo> { ObjectToString, ObjectInstanceEquals, ObjectStaticEquals, ObjectStaticReferenceEquals };

	public static bool IsPredefinedMethod(ParsingConfig config, MemberInfo member)
	{
		Check.NotNull(config, "config");
		Check.NotNull(member, "member");
		if (config.AllowEqualsAndToStringMethodsOnObject)
		{
			return ObjectToStringAndObjectEquals.Contains(member);
		}
		return false;
	}
}
