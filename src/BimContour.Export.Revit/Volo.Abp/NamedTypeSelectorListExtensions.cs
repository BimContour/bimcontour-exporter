using System;
using System.Collections.Generic;
using System.Linq;

namespace Volo.Abp;

internal static class NamedTypeSelectorListExtensions
{
	public static void Add(this IList<NamedTypeSelector> list, string name, params Type[] types)
	{
		Check.NotNull(list, "list");
		Check.NotNull<string>(name, "name");
		Check.NotNull(types, "types");
		list.Add(new NamedTypeSelector(name, (Type type) => types.Any(type.IsAssignableFrom)));
	}
}
