using System.Linq.Dynamic.Core.Parser;
using System.Linq.Dynamic.Core.Util;
using System.Linq.Dynamic.Core.Validation;
using System.Linq.Expressions;

namespace System.Linq.Dynamic.Core;

internal static class DynamicExpressionParser
{
	public static LambdaExpression ParseLambda(ParsingConfig? parsingConfig, bool createParameterCtor, Type? resultType, string expression, params object?[] values)
	{
		Check.NotEmpty(expression, "expression");
		return Expression.Lambda(new ExpressionParser(new ParameterExpression[0], expression, values, parsingConfig).Parse(resultType, createParameterCtor));
	}

	public static LambdaExpression ParseLambda(Type delegateType, ParsingConfig? parsingConfig, bool createParameterCtor, Type? resultType, string expression, params object?[] values)
	{
		Check.NotEmpty(expression, "expression");
		ExpressionParser expressionParser = new ExpressionParser(new ParameterExpression[0], expression, values, parsingConfig);
		return Expression.Lambda(delegateType, expressionParser.Parse(resultType, createParameterCtor));
	}

	public static Expression<Func<TResult>> ParseLambda<TResult>(ParsingConfig? parsingConfig, bool createParameterCtor, string expression, params object?[] values)
	{
		return (Expression<Func<TResult>>)ParseLambda(parsingConfig, createParameterCtor, typeof(TResult), expression, values);
	}

	public static Expression<Func<TResult>> ParseLambda<TResult>(Type delegateType, ParsingConfig? parsingConfig, bool createParameterCtor, string expression, params object?[] values)
	{
		Check.NotNull(delegateType, "delegateType");
		return (Expression<Func<TResult>>)ParseLambda(delegateType, parsingConfig, createParameterCtor, typeof(TResult), expression, values);
	}

	public static LambdaExpression ParseLambda(ParsingConfig? parsingConfig, bool createParameterCtor, ParameterExpression[] parameters, Type? resultType, string expression, params object?[]? values)
	{
		return ParseLambda(null, parsingConfig, createParameterCtor, parameters, resultType, expression, values);
	}

	public static LambdaExpression ParseLambda(Type? delegateType, ParsingConfig? parsingConfig, bool createParameterCtor, ParameterExpression[] parameters, Type? resultType, string expression, params object?[]? values)
	{
		Check.HasNoNulls(parameters, "parameters");
		Check.NotEmpty(expression, "expression");
		ExpressionParser expressionParser = new ExpressionParser(parameters, expression, values, parsingConfig);
		Expression expression2 = expressionParser.Parse(resultType, createParameterCtor);
		if (expression2 is LambdaExpression result)
		{
			return result;
		}
		if (parsingConfig != null && parsingConfig.RenameParameterExpression && parameters.Length == 1)
		{
			expression2 = new ParameterExpressionRenamer(expressionParser.LastLambdaItName).Rename(expression2, out ParameterExpression parameterExpression);
			if (!(delegateType == null))
			{
				return Expression.Lambda(delegateType, expression2, parameterExpression);
			}
			return Expression.Lambda(expression2, parameterExpression);
		}
		if (!(delegateType == null))
		{
			return Expression.Lambda(delegateType, expression2, parameters);
		}
		return Expression.Lambda(expression2, parameters);
	}

	public static Expression<Func<TResult>> ParseLambda<TResult>(ParsingConfig? parsingConfig, bool createParameterCtor, ParameterExpression[] parameters, string expression, params object?[] values)
	{
		return (Expression<Func<TResult>>)ParseLambda(parsingConfig, createParameterCtor, parameters, typeof(TResult), expression, values);
	}

	public static Expression<Func<TResult>> ParseLambda<TResult>(Type delegateType, ParsingConfig? parsingConfig, bool createParameterCtor, ParameterExpression[] parameters, string expression, params object?[] values)
	{
		Check.NotNull(delegateType, "delegateType");
		return (Expression<Func<TResult>>)ParseLambda(delegateType, parsingConfig, createParameterCtor, parameters, typeof(TResult), expression, values);
	}

	public static LambdaExpression ParseLambda(bool createParameterCtor, Type itType, Type? resultType, string expression, params object?[] values)
	{
		Check.NotNull(itType, "itType");
		Check.NotEmpty(expression, "expression");
		return ParseLambda(createParameterCtor, new ParameterExpression[1] { ParameterExpressionHelper.CreateParameterExpression(itType, string.Empty) }, resultType, expression, values);
	}

	public static Expression<Func<T, TResult>> ParseLambda<T, TResult>(ParsingConfig? parsingConfig, bool createParameterCtor, string expression, params object?[] values)
	{
		Check.NotEmpty(expression, "expression");
		return (Expression<Func<T, TResult>>)ParseLambda(parsingConfig, createParameterCtor, new ParameterExpression[1] { ParameterExpressionHelper.CreateParameterExpression(typeof(T), string.Empty, parsingConfig?.RenameEmptyParameterExpressionNames ?? false) }, typeof(TResult), expression, values);
	}

	public static Expression<Func<T, TResult>> ParseLambda<T, TResult>(Type delegateType, ParsingConfig? parsingConfig, bool createParameterCtor, string expression, params object?[] values)
	{
		Check.NotNull(delegateType, "delegateType");
		Check.NotEmpty(expression, "expression");
		return (Expression<Func<T, TResult>>)ParseLambda(delegateType, parsingConfig, createParameterCtor, new ParameterExpression[1] { ParameterExpressionHelper.CreateParameterExpression(typeof(T), string.Empty, parsingConfig?.RenameEmptyParameterExpressionNames ?? false) }, typeof(TResult), expression, values);
	}

	public static LambdaExpression ParseLambda(ParsingConfig? parsingConfig, Type? resultType, string expression, params object?[] values)
	{
		return ParseLambda(parsingConfig, createParameterCtor: true, resultType, expression, values);
	}

	public static LambdaExpression ParseLambda(Type delegateType, ParsingConfig? parsingConfig, Type? resultType, string expression, params object?[] values)
	{
		Check.NotNull(delegateType, "delegateType");
		return ParseLambda(delegateType, parsingConfig, createParameterCtor: true, resultType, expression, values);
	}

	public static LambdaExpression ParseLambda(Type? resultType, string expression, params object?[] values)
	{
		Check.NotEmpty(expression, "expression");
		return ParseLambda(null, createParameterCtor: true, resultType, expression, values);
	}

	public static LambdaExpression ParseLambda(Type itType, Type? resultType, string expression, params object?[] values)
	{
		Check.NotNull(itType, "itType");
		return ParseLambda(createParameterCtor: true, itType, resultType, expression, values);
	}

	public static LambdaExpression ParseLambda(ParsingConfig? parsingConfig, Type itType, Type? resultType, string expression, params object?[] values)
	{
		Check.NotNull(itType, "itType");
		return ParseLambda(parsingConfig, createParameterCtor: true, itType, resultType, expression, values);
	}

	public static LambdaExpression ParseLambda(Type delegateType, ParsingConfig? parsingConfig, Type itType, Type? resultType, string expression, params object?[] values)
	{
		Check.NotNull(delegateType, "delegateType");
		Check.NotNull(itType, "itType");
		return ParseLambda(delegateType, parsingConfig, createParameterCtor: true, itType, resultType, expression, values);
	}

	public static LambdaExpression ParseLambda(ParsingConfig? parsingConfig, bool createParameterCtor, Type itType, Type? resultType, string expression, params object?[]? values)
	{
		Check.NotNull(itType, "itType");
		Check.NotEmpty(expression, "expression");
		return ParseLambda(parsingConfig, createParameterCtor, new ParameterExpression[1] { ParameterExpressionHelper.CreateParameterExpression(itType, string.Empty, parsingConfig?.RenameEmptyParameterExpressionNames ?? false) }, resultType, expression, values);
	}

	public static LambdaExpression ParseLambda(Type delegateType, ParsingConfig? parsingConfig, bool createParameterCtor, Type itType, Type? resultType, string expression, params object?[] values)
	{
		Check.NotNull(delegateType, "delegateType");
		Check.NotNull(itType, "itType");
		Check.NotEmpty(expression, "expression");
		return ParseLambda(delegateType, parsingConfig, createParameterCtor, new ParameterExpression[1] { ParameterExpressionHelper.CreateParameterExpression(itType, string.Empty, parsingConfig?.RenameEmptyParameterExpressionNames ?? false) }, resultType, expression, values);
	}

	public static LambdaExpression ParseLambda(ParameterExpression[] parameters, Type? resultType, string expression, params object?[] values)
	{
		return ParseLambda(null, createParameterCtor: true, parameters, resultType, expression, values);
	}

	public static LambdaExpression ParseLambda(Type delegateType, ParameterExpression[] parameters, Type? resultType, string expression, params object?[] values)
	{
		Check.NotNull(delegateType, "delegateType");
		return ParseLambda(delegateType, null, createParameterCtor: true, parameters, resultType, expression, values);
	}

	public static LambdaExpression ParseLambda(ParsingConfig? parsingConfig, ParameterExpression[] parameters, Type? resultType, string expression, params object?[] values)
	{
		return ParseLambda(parsingConfig, createParameterCtor: true, parameters, resultType, expression, values);
	}

	public static LambdaExpression ParseLambda(Type delegateType, ParsingConfig? parsingConfig, ParameterExpression[] parameters, Type? resultType, string expression, params object?[] values)
	{
		Check.NotNull(delegateType, "delegateType");
		return ParseLambda(delegateType, parsingConfig, createParameterCtor: true, parameters, resultType, expression, values);
	}

	public static LambdaExpression ParseLambda(bool createParameterCtor, ParameterExpression[] parameters, Type? resultType, string expression, params object?[] values)
	{
		return ParseLambda(null, createParameterCtor, parameters, resultType, expression, values);
	}
}
