using System.Collections.Generic;
using System.Reflection;

namespace System.Linq.Dynamic.Core.CustomTypeProviders;

internal interface IDynamicLinqCustomTypeProvider
{
	HashSet<Type> GetCustomTypes();

	Dictionary<Type, List<MethodInfo>> GetExtensionMethods();

	Type? ResolveType(string typeName);

	Type? ResolveTypeBySimpleName(string simpleTypeName);
}
