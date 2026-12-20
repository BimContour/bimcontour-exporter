using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace System.Linq.Dynamic.Core.Parser;

internal interface ITypeFinder
{
	bool TryFindTypeByName(string name, ParameterExpression?[]? expressions, bool forceUseCustomTypeProvider, [_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ENotNullWhen(true)] out Type? type);
}
