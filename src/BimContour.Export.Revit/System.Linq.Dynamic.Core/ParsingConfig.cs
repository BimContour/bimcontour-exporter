using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq.Dynamic.Core.Config;
using System.Linq.Dynamic.Core.CustomTypeProviders;
using System.Linq.Dynamic.Core.Parser;
using System.Linq.Dynamic.Core.Util.Cache;

namespace System.Linq.Dynamic.Core;

internal class ParsingConfig
{
	private IDynamicLinqCustomTypeProvider? _customTypeProvider;

	private IExpressionPromoter? _expressionPromoter;

	private IQueryableAnalyzer? _queryableAnalyzer;

	public static ParsingConfig Default { get; } = new ParsingConfig();

	public static ParsingConfig DefaultEFCore21 { get; } = new ParsingConfig
	{
		EvaluateGroupByAtDatabase = true
	};

	public static ParsingConfig DefaultCosmosDb { get; } = new ParsingConfig
	{
		RenameEmptyParameterExpressionNames = true
	};

	public bool IsCaseSensitive { get; set; }

	public IDynamicLinqCustomTypeProvider? CustomTypeProvider
	{
		get
		{
			return _customTypeProvider ?? (_customTypeProvider = new DefaultDynamicLinqCustomTypeProvider(this));
		}
		set
		{
			_customTypeProvider = value;
		}
	}

	public bool LoadAdditionalAssembliesFromCurrentDomainBaseDirectory { get; set; }

	public IExpressionPromoter ExpressionPromoter
	{
		get
		{
			return _expressionPromoter ?? (_expressionPromoter = new ExpressionPromoter(this));
		}
		set
		{
			if (_expressionPromoter != value)
			{
				_expressionPromoter = value;
			}
		}
	}

	public IQueryableAnalyzer QueryableAnalyzer
	{
		get
		{
			return _queryableAnalyzer ?? (_queryableAnalyzer = new DefaultQueryableAnalyzer());
		}
		set
		{
			if (_queryableAnalyzer != value)
			{
				_queryableAnalyzer = value;
			}
		}
	}

	public bool AreContextKeywordsEnabled { get; set; } = true;

	public bool EvaluateGroupByAtDatabase { get; set; }

	public bool UseParameterizedNamesInDynamicQuery { get; set; }

	public bool AllowNewToEvaluateAnyType { get; set; }

	public bool RenameParameterExpression { get; set; }

	public bool RenameEmptyParameterExpressionNames { get; set; }

	public bool DisableMemberAccessToIndexAccessorFallback { get; set; }

	public bool ResolveTypesBySimpleName { get; set; }

	public bool SupportEnumerationsFromSystemNamespace { get; set; } = true;

	public bool DateTimeIsParsedAsUTC { get; set; }

	public CultureInfo? NumberParseCulture { get; set; } = CultureInfo.InvariantCulture;

	public IDictionary<Type, TypeConverter>? TypeConverters { get; set; }

	public bool NullPropagatingUseDefaultValueForNonNullableValueTypes { get; set; }

	public bool SupportCastingToFullyQualifiedTypeAsString { get; set; } = true;

	public bool PrioritizePropertyOrFieldOverTheType { get; set; } = true;

	public bool SupportDotInPropertyNames { get; set; }

	public bool DisallowNewKeyword { get; set; }

	public CacheConfig? ConstantExpressionCacheConfig { get; set; }

	public bool ConvertObjectToSupportComparison { get; set; }

	public StringLiteralParsingType StringLiteralParsing { get; set; }

	public bool RestrictOrderByToPropertyOrField { get; set; } = true;

	public bool AllowEqualsAndToStringMethodsOnObject { get; set; }

	public void UseDefaultDynamicLinqCustomTypeProvider(bool cacheCustomTypes = true)
	{
		_customTypeProvider = new DefaultDynamicLinqCustomTypeProvider(this, cacheCustomTypes);
	}

	public void UseDefaultDynamicLinqCustomTypeProvider(IList<Type> additionalTypes, bool cacheCustomTypes = true)
	{
		_customTypeProvider = new DefaultDynamicLinqCustomTypeProvider(this, additionalTypes, cacheCustomTypes);
	}
}
