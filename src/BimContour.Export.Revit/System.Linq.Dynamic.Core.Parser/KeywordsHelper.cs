using System.Collections.Generic;
using System.Linq.Dynamic.Core.Validation;
using System.Linq.Expressions;
using AnyOfTypes;

namespace System.Linq.Dynamic.Core.Parser;

internal class KeywordsHelper : IKeywordsHelper
{
	public const string KEYWORD_IT = "it";

	public const string KEYWORD_PARENT = "parent";

	public const string KEYWORD_ROOT = "root";

	public const string SYMBOL_IT = "$";

	public const string SYMBOL_PARENT = "^";

	public const string SYMBOL_ROOT = "~";

	public const string FUNCTION_AS = "as";

	public const string FUNCTION_CAST = "cast";

	public const string FUNCTION_IIF = "iif";

	public const string FUNCTION_IS = "is";

	public const string FUNCTION_ISNULL = "isnull";

	public const string FUNCTION_NEW = "new";

	public const string FUNCTION_NULLPROPAGATION = "np";

	private readonly ParsingConfig _config;

	private readonly Dictionary<string, AnyOf<string, Expression, Type>> _mappings;

	private static readonly Dictionary<string, Type> PreDefinedTypeMapping;

	private readonly Dictionary<string, Type> _customTypeMapping = new Dictionary<string, Type>();

	static KeywordsHelper()
	{
		PreDefinedTypeMapping = new Dictionary<string, Type>();
		foreach (Type item in from kvp in PredefinedTypesHelper.PredefinedTypes
			orderby kvp.Value
			select kvp.Key)
		{
			PreDefinedTypeMapping[item.FullName] = item;
			PreDefinedTypeMapping[item.Name] = item;
		}
	}

	public KeywordsHelper(ParsingConfig config)
	{
		_config = Check.NotNull(config, "config");
		_mappings = new Dictionary<string, AnyOf<string, Expression, Type>>(config.IsCaseSensitive ? StringComparer.Ordinal : StringComparer.OrdinalIgnoreCase)
		{
			{
				"true",
				Expression.Constant(true)
			},
			{
				"false",
				Expression.Constant(false)
			},
			{
				"null",
				Expression.Constant(null)
			},
			{ "$", "$" },
			{ "^", "^" },
			{ "~", "~" },
			{ "iif", "iif" },
			{ "isnull", "isnull" },
			{ "new", "new" },
			{ "np", "np" },
			{ "is", "is" },
			{ "as", "as" },
			{ "cast", "cast" }
		};
		if (config.AreContextKeywordsEnabled)
		{
			_mappings.Add("it", "it");
			_mappings.Add("parent", "parent");
			_mappings.Add("root", "root");
		}
		if (config.CustomTypeProvider == null)
		{
			return;
		}
		foreach (Type customType in config.CustomTypeProvider.GetCustomTypes())
		{
			_customTypeMapping[customType.FullName] = customType;
			_customTypeMapping[customType.Name] = customType;
		}
	}

	public bool IsItOrRootOrParent(AnyOf<string, Expression, Type> value)
	{
		if (value.IsFirst)
		{
			switch (value.First)
			{
			case "it":
			case "root":
			case "parent":
			case "$":
			case "^":
			case "~":
				return true;
			default:
				return false;
			}
		}
		return false;
	}

	public bool TryGetValue(string text, out AnyOf<string, Expression, Type> value)
	{
		if (_mappings.TryGetValue(text, out AnyOf<string, Expression, Type> value2))
		{
			value = value2;
			return true;
		}
		if (PredefinedTypesHelper.PredefinedTypesShorthands.TryGetValue(text, out Type value3))
		{
			value = value3;
			return true;
		}
		if (PreDefinedTypeMapping.TryGetValue(text, out Type value4))
		{
			value = value4;
			return true;
		}
		if (_config.SupportEnumerationsFromSystemNamespace && EnumerationsFromMscorlib.PredefinedEnumerationTypes.TryGetValue(text, out Type value5))
		{
			value = value5;
			return true;
		}
		if (_customTypeMapping.TryGetValue(text, out Type value6))
		{
			value = value6;
			return true;
		}
		value = default;
		return false;
	}
}
