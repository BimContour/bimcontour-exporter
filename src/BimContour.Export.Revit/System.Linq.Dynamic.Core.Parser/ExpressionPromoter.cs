using System.Linq.Expressions;
using System.Reflection;

namespace System.Linq.Dynamic.Core.Parser;

internal class ExpressionPromoter : IExpressionPromoter
{
	private readonly NumberParser _numberParser;

	private readonly ConstantExpressionHelper _constantExpressionHelper;

	public ExpressionPromoter(ParsingConfig config)
	{
		_numberParser = new NumberParser(config);
		_constantExpressionHelper = ConstantExpressionHelperFactory.GetInstance(config);
	}

	public virtual Expression? Promote(Expression sourceExpression, Type type, bool exact, bool convertExpression)
	{
		Type type2 = ((!(sourceExpression is LambdaExpression lambdaExpression)) ? sourceExpression.Type : lambdaExpression.GetReturnType());
		if (type2 == type || type.IsGenericParameter)
		{
			return sourceExpression;
		}
		if (sourceExpression is ConstantExpression constantExpression)
		{
			if (Constants.IsNull(constantExpression))
			{
				if (!type.GetTypeInfo().IsValueType || TypeHelper.IsNullableType(type))
				{
					return Expression.Constant(null, type);
				}
			}
			else
			{
				if (!_constantExpressionHelper.TryGetText(constantExpression, out string text))
				{
					text = constantExpression.Value?.ToString();
				}
				if (text != null)
				{
					Type nonNullableType = TypeHelper.GetNonNullableType(type);
					object enumValue = null;
					switch (Type.GetTypeCode(constantExpression.Type))
					{
					case TypeCode.Int32:
					case TypeCode.UInt32:
					case TypeCode.Int64:
					case TypeCode.UInt64:
						enumValue = _numberParser.ParseNumber(text, nonNullableType);
						if (nonNullableType.IsEnum)
						{
							TypeHelper.TryParseEnum(text, nonNullableType, out enumValue);
						}
						break;
					case TypeCode.Double:
						if (nonNullableType == typeof(decimal) || nonNullableType == typeof(double))
						{
							enumValue = _numberParser.ParseNumber(text, nonNullableType);
						}
						break;
					case TypeCode.String:
						TypeHelper.TryParseEnum(text, nonNullableType, out enumValue);
						break;
					}
					if (enumValue != null)
					{
						return Expression.Constant(enumValue, type);
					}
				}
			}
		}
		if (TypeHelper.IsCompatibleWith(type2, type))
		{
			if (type == typeof(decimal) && TypeHelper.IsEnumType(sourceExpression.Type))
			{
				return Expression.Convert(Expression.Convert(sourceExpression, Enum.GetUnderlyingType(sourceExpression.Type)), type);
			}
			if ((type.GetTypeInfo().IsValueType | exact) || (sourceExpression.Type.GetTypeInfo().IsValueType & convertExpression))
			{
				return Expression.Convert(sourceExpression, type);
			}
			return sourceExpression;
		}
		return null;
	}
}
