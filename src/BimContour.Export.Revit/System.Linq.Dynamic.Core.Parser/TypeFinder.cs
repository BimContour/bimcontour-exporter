using System.Diagnostics.CodeAnalysis;
using System.Linq.Dynamic.Core.Validation;
using System.Linq.Expressions;
using AnyOfTypes;

namespace System.Linq.Dynamic.Core.Parser;

internal class TypeFinder : ITypeFinder
{
	private readonly IKeywordsHelper _keywordsHelper;

	private readonly ParsingConfig _parsingConfig;

	public TypeFinder(ParsingConfig parsingConfig, IKeywordsHelper keywordsHelper)
	{
		_parsingConfig = Check.NotNull(parsingConfig, "parsingConfig");
		_keywordsHelper = Check.NotNull(keywordsHelper, "keywordsHelper");
	}

	public bool TryFindTypeByName(string name, ParameterExpression?[]? expressions, bool forceUseCustomTypeProvider, [_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ENotNullWhen(true)] out Type? type)
	{
		Check.NotEmpty(name, "name");
		if (_keywordsHelper.TryGetValue(name, out AnyOf<string, Expression, Type> value) && value.IsThird)
		{
			type = value.Third;
			return true;
		}
		if (expressions != null && TryResolveTypeUsingExpressions(name, expressions, out type))
		{
			return true;
		}
		return TryResolveTypeByUsingCustomTypeProvider(name, forceUseCustomTypeProvider, out type);
	}

	private bool TryResolveTypeByUsingCustomTypeProvider(string name, bool forceUseCustomTypeProvider, [_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ENotNullWhen(true)] out Type? resolvedType)
	{
		resolvedType = null;
		if ((forceUseCustomTypeProvider || _parsingConfig.AllowNewToEvaluateAnyType) && _parsingConfig.CustomTypeProvider != null)
		{
			resolvedType = _parsingConfig.CustomTypeProvider.ResolveType(name);
			if (resolvedType != null)
			{
				return true;
			}
			if (_parsingConfig.ResolveTypesBySimpleName)
			{
				resolvedType = _parsingConfig.CustomTypeProvider.ResolveTypeBySimpleName(name);
				return resolvedType != null;
			}
		}
		return false;
	}

	private bool TryResolveTypeUsingExpressions(string name, ParameterExpression?[] expressions, [_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ENotNullWhen(true)] out Type? result)
	{
		foreach (Expression item in expressions.OfType<Expression>())
		{
			if (name == item.Type.Name)
			{
				result = item.Type;
				return true;
			}
			if (name == item.Type.Namespace + "." + item.Type.Name)
			{
				result = item.Type;
				return true;
			}
			ParsingConfig parsingConfig = _parsingConfig;
			if (parsingConfig != null && parsingConfig.ResolveTypesBySimpleName && parsingConfig.CustomTypeProvider != null)
			{
				string typeName = item.Type.Namespace + "." + name;
				Type type = _parsingConfig.CustomTypeProvider.ResolveType(typeName);
				if (type != null)
				{
					result = type;
					return true;
				}
			}
		}
		result = null;
		return false;
	}
}
