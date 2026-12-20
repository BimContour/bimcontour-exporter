using System;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization;

[_003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003ERequiresUnreferencedCode("Newtonsoft.Json relies on reflection over types that may be removed when trimming.")]
[_003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003ERequiresDynamicCode("Newtonsoft.Json relies on dynamically creating types that may not be available with Ahead of Time compilation.")]
internal static class CachedAttributeGetter<T> where T : Attribute
{
	private static readonly ThreadSafeStore<object, T?> TypeAttributeCache = new ThreadSafeStore<object, T>(JsonTypeReflector.GetAttribute<T>);

	public static T? GetAttribute(object type)
	{
		return TypeAttributeCache.Get(type);
	}
}
