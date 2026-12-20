using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq.Dynamic.Core.Validation;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace System.Linq.Dynamic.Core.Parser;

internal class ExpressionHelper : IExpressionHelper
{
	private readonly IConstantExpressionWrapper _constantExpressionWrapper = new ConstantExpressionWrapper();

	private readonly ParsingConfig _parsingConfig;

	internal ExpressionHelper(ParsingConfig parsingConfig)
	{
		_parsingConfig = Check.NotNull(parsingConfig, "parsingConfig");
	}

	public void WrapConstantExpression(ref Expression argument)
	{
		if (_parsingConfig.UseParameterizedNamesInDynamicQuery)
		{
			_constantExpressionWrapper.Wrap(ref argument);
		}
	}

	public bool TryUnwrapAsValue<TValue>(Expression? expression, [_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ENotNullWhen(true)] out TValue? value)
	{
		if (_parsingConfig.UseParameterizedNamesInDynamicQuery && _constantExpressionWrapper.TryUnwrapAsValue<TValue>(expression as MemberExpression, out value))
		{
			return true;
		}
		value = default;
		return false;
	}

	public bool TryUnwrapAsConstantExpression<TValue>(Expression? expression, [_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ENotNullWhen(true)] out ConstantExpression? value)
	{
		if (_parsingConfig.UseParameterizedNamesInDynamicQuery && _constantExpressionWrapper.TryUnwrapAsConstantExpression<TValue>(expression as MemberExpression, out value))
		{
			return true;
		}
		value = null;
		return false;
	}

	public bool TryUnwrapAsConstantExpression(Expression? expression, [_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ENotNullWhen(true)] out ConstantExpression? value)
	{
		if (!_parsingConfig.UseParameterizedNamesInDynamicQuery || !(expression is MemberExpression expression2))
		{
			value = null;
			return false;
		}
		if (_constantExpressionWrapper.TryUnwrapAsConstantExpression<string>(expression2, out value) || _constantExpressionWrapper.TryUnwrapAsConstantExpression<int>(expression2, out value) || _constantExpressionWrapper.TryUnwrapAsConstantExpression<long>(expression2, out value) || _constantExpressionWrapper.TryUnwrapAsConstantExpression<short>(expression2, out value))
		{
			return true;
		}
		value = null;
		return false;
	}

	public bool ConvertNumericTypeToBiggestCommonTypeForBinaryOperator(ref Expression left, ref Expression right)
	{
		if (left.Type == right.Type)
		{
			return true;
		}
		if (left.Type == typeof(ulong) || right.Type == typeof(ulong))
		{
			right = ((right.Type != typeof(ulong)) ? Expression.Convert(right, typeof(ulong)) : right);
			left = ((left.Type != typeof(ulong)) ? Expression.Convert(left, typeof(ulong)) : left);
		}
		else if (left.Type == typeof(long) || right.Type == typeof(long))
		{
			right = ((right.Type != typeof(long)) ? Expression.Convert(right, typeof(long)) : right);
			left = ((left.Type != typeof(long)) ? Expression.Convert(left, typeof(long)) : left);
		}
		else if (left.Type == typeof(uint) || right.Type == typeof(uint))
		{
			right = ((right.Type != typeof(uint)) ? Expression.Convert(right, typeof(uint)) : right);
			left = ((left.Type != typeof(uint)) ? Expression.Convert(left, typeof(uint)) : left);
		}
		else if (left.Type == typeof(int) || right.Type == typeof(int))
		{
			right = ((right.Type != typeof(int)) ? Expression.Convert(right, typeof(int)) : right);
			left = ((left.Type != typeof(int)) ? Expression.Convert(left, typeof(int)) : left);
		}
		else if (left.Type == typeof(ushort) || right.Type == typeof(ushort))
		{
			right = ((right.Type != typeof(ushort)) ? Expression.Convert(right, typeof(ushort)) : right);
			left = ((left.Type != typeof(ushort)) ? Expression.Convert(left, typeof(ushort)) : left);
		}
		else if (left.Type == typeof(short) || right.Type == typeof(short))
		{
			right = ((right.Type != typeof(short)) ? Expression.Convert(right, typeof(short)) : right);
			left = ((left.Type != typeof(short)) ? Expression.Convert(left, typeof(short)) : left);
		}
		else if (left.Type == typeof(byte) || right.Type == typeof(byte))
		{
			right = ((right.Type != typeof(byte)) ? Expression.Convert(right, typeof(byte)) : right);
			left = ((left.Type != typeof(byte)) ? Expression.Convert(left, typeof(byte)) : left);
		}
		return false;
	}

	public Expression GenerateAdd(Expression left, Expression right)
	{
		return Expression.Add(left, right);
	}

	public Expression GenerateStringConcat(Expression left, Expression right)
	{
		return GenerateStaticMethodCall("Concat", left, right);
	}

	public Expression GenerateSubtract(Expression left, Expression right)
	{
		return Expression.Subtract(left, right);
	}

	public Expression GenerateEqual(Expression left, Expression right)
	{
		OptimizeForEqualityIfPossible(ref left, ref right);
		TryConvertTypes(ref left, ref right);
		WrapConstantExpressions(ref left, ref right);
		return Expression.Equal(left, right);
	}

	public Expression GenerateNotEqual(Expression left, Expression right)
	{
		OptimizeForEqualityIfPossible(ref left, ref right);
		TryConvertTypes(ref left, ref right);
		WrapConstantExpressions(ref left, ref right);
		return Expression.NotEqual(left, right);
	}

	public Expression GenerateGreaterThan(Expression left, Expression right)
	{
		TryConvertTypes(ref left, ref right);
		if (left.Type == typeof(string))
		{
			return Expression.GreaterThan(GenerateStaticMethodCall("Compare", left, right), Expression.Constant(0));
		}
		if (left.Type.GetTypeInfo().IsEnum || right.Type.GetTypeInfo().IsEnum)
		{
			Expression left2 = (left.Type.GetTypeInfo().IsEnum ? Expression.Convert(left, Enum.GetUnderlyingType(left.Type)) : left);
			Expression right2 = (right.Type.GetTypeInfo().IsEnum ? Expression.Convert(right, Enum.GetUnderlyingType(right.Type)) : right);
			return Expression.GreaterThan(left2, right2);
		}
		WrapConstantExpressions(ref left, ref right);
		return Expression.GreaterThan(left, right);
	}

	public Expression GenerateGreaterThanEqual(Expression left, Expression right)
	{
		TryConvertTypes(ref left, ref right);
		if (left.Type == typeof(string))
		{
			return Expression.GreaterThanOrEqual(GenerateStaticMethodCall("Compare", left, right), Expression.Constant(0));
		}
		if (left.Type.GetTypeInfo().IsEnum || right.Type.GetTypeInfo().IsEnum)
		{
			return Expression.GreaterThanOrEqual(left.Type.GetTypeInfo().IsEnum ? Expression.Convert(left, Enum.GetUnderlyingType(left.Type)) : left, right.Type.GetTypeInfo().IsEnum ? Expression.Convert(right, Enum.GetUnderlyingType(right.Type)) : right);
		}
		WrapConstantExpressions(ref left, ref right);
		return Expression.GreaterThanOrEqual(left, right);
	}

	public Expression GenerateLessThan(Expression left, Expression right)
	{
		TryConvertTypes(ref left, ref right);
		if (left.Type == typeof(string))
		{
			return Expression.LessThan(GenerateStaticMethodCall("Compare", left, right), Expression.Constant(0));
		}
		if (left.Type.GetTypeInfo().IsEnum || right.Type.GetTypeInfo().IsEnum)
		{
			return Expression.LessThan(left.Type.GetTypeInfo().IsEnum ? Expression.Convert(left, Enum.GetUnderlyingType(left.Type)) : left, right.Type.GetTypeInfo().IsEnum ? Expression.Convert(right, Enum.GetUnderlyingType(right.Type)) : right);
		}
		WrapConstantExpressions(ref left, ref right);
		return Expression.LessThan(left, right);
	}

	public Expression GenerateLessThanEqual(Expression left, Expression right)
	{
		TryConvertTypes(ref left, ref right);
		if (left.Type == typeof(string))
		{
			return Expression.LessThanOrEqual(GenerateStaticMethodCall("Compare", left, right), Expression.Constant(0));
		}
		if (left.Type.GetTypeInfo().IsEnum || right.Type.GetTypeInfo().IsEnum)
		{
			return Expression.LessThanOrEqual(left.Type.GetTypeInfo().IsEnum ? Expression.Convert(left, Enum.GetUnderlyingType(left.Type)) : left, right.Type.GetTypeInfo().IsEnum ? Expression.Convert(right, Enum.GetUnderlyingType(right.Type)) : right);
		}
		WrapConstantExpressions(ref left, ref right);
		return Expression.LessThanOrEqual(left, right);
	}

	public void OptimizeForEqualityIfPossible(ref Expression left, ref Expression right)
	{
		Type type = left.Type;
		Type type2 = right.Type;
		if (type2 == typeof(string) && right.NodeType == ExpressionType.Constant)
		{
			right = OptimizeStringForEqualityIfPossible((string)((ConstantExpression)right).Value, type) ?? right;
		}
		if (type == typeof(string) && left.NodeType == ExpressionType.Constant)
		{
			left = OptimizeStringForEqualityIfPossible((string)((ConstantExpression)left).Value, type2) ?? left;
		}
	}

	public Expression? OptimizeStringForEqualityIfPossible(string? text, Type type)
	{
		if (type == typeof(DateTime) && DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
		{
			return Expression.Constant(result, typeof(DateTime));
		}
		if (type == typeof(Guid) && Guid.TryParse(text, out var result2))
		{
			return Expression.Constant(result2, typeof(Guid));
		}
		return null;
	}

	public bool MemberExpressionIsDynamic(Expression expression)
	{
		if (expression is MemberExpression memberExpression)
		{
			return memberExpression.Member.GetCustomAttribute<DynamicAttribute>() != null;
		}
		return false;
	}

	public Expression ConvertToExpandoObjectAndCreateDynamicExpression(Expression expression, Type type, string propertyName)
	{
		return Expression.Dynamic(new DynamicGetMemberBinder(propertyName, _parsingConfig), type, expression);
	}

	private void WrapConstantExpressions(ref Expression left, ref Expression right)
	{
		if (_parsingConfig.UseParameterizedNamesInDynamicQuery)
		{
			_constantExpressionWrapper.Wrap(ref left);
			_constantExpressionWrapper.Wrap(ref right);
		}
	}

	public bool TryGenerateAndAlsoNotNullExpression(Expression sourceExpression, bool addSelf, out Expression generatedExpression)
	{
		List<Expression> list = CollectExpressions(addSelf, sourceExpression);
		if (list.Count == 1 && !(list[0] is MethodCallExpression))
		{
			generatedExpression = sourceExpression;
			return false;
		}
		list.Reverse();
		BinaryExpression[] array = (from expression in list
			where TypeHelper.TypeCanBeNull(expression.Type)
			select Expression.NotEqual(expression, Expression.Constant(null))).ToArray();
		generatedExpression = array[0];
		for (int num = 1; num < array.Length; num++)
		{
			generatedExpression = Expression.AndAlso(generatedExpression, array[num]);
		}
		return true;
	}

	public bool ExpressionQualifiesForNullPropagation(Expression? expression)
	{
		if (expression is MemberExpression || expression is ParameterExpression || expression is MethodCallExpression || expression is UnaryExpression)
		{
			return true;
		}
		return false;
	}

	public Expression GenerateDefaultExpression(Type type)
	{
		return Expression.Default(type);
	}

	public Expression ConvertAnyArrayToObjectArray(Expression arrayExpression)
	{
		Check.NotNull(arrayExpression, "arrayExpression");
		return Expression.Call(null, typeof(ExpressionHelper).GetMethod("ConvertIfIEnumerableHasValues", BindingFlags.Static | BindingFlags.NonPublic), arrayExpression);
	}

	public bool TryConvertTypes(ref Expression left, ref Expression right)
	{
		if (!_parsingConfig.ConvertObjectToSupportComparison || left.Type == right.Type || Constants.IsNull(left) || Constants.IsNull(right))
		{
			return false;
		}
		if (left.Type == typeof(object))
		{
			left = Expression.Convert(left, right.Type);
		}
		else if (right.Type == typeof(object))
		{
			right = Expression.Convert(right, left.Type);
		}
		return true;
	}

	private Expression? GetMemberExpression(Expression? expression)
	{
		if (ExpressionQualifiesForNullPropagation(expression))
		{
			return expression;
		}
		if (expression is LambdaExpression lambdaExpression)
		{
			if (lambdaExpression.Body is MemberExpression result)
			{
				return result;
			}
			if (lambdaExpression.Body is UnaryExpression unaryExpression)
			{
				return unaryExpression.Operand;
			}
		}
		return null;
	}

	private List<Expression> CollectExpressions(bool addSelf, Expression sourceExpression)
	{
		Expression expression = GetMemberExpression(sourceExpression);
		List<Expression> list = new List<Expression>();
		if (addSelf && expression is MemberExpression)
		{
			list.Add(sourceExpression);
		}
		bool flag;
		do
		{
			if (!(expression is MemberExpression memberExpression))
			{
				if (!(expression is MethodCallExpression methodCallExpression))
				{
					if (expression is UnaryExpression unaryExpression)
					{
						expression = GetUnaryExpression(unaryExpression);
						flag = expression != null;
					}
					else
					{
						flag = false;
					}
				}
				else
				{
					expression = GetMethodCallExpression(methodCallExpression);
					flag = expression != null;
				}
			}
			else
			{
				expression = GetMemberExpression(memberExpression.Expression);
				flag = expression != null;
			}
			if (flag && ExpressionQualifiesForNullPropagation(expression))
			{
				list.Add(expression);
			}
		}
		while (flag);
		return list;
	}

	private static Expression GenerateStaticMethodCall(string methodName, Expression left, Expression right)
	{
		if (!TryGetStaticMethod(methodName, left, right, out MethodInfo methodInfo))
		{
			throw new ArgumentException($"Method '{methodName}' not found on type '{left.Type}' or '{right.Type}'");
		}
		ParameterInfo[] parameters = methodInfo.GetParameters();
		Type parameterType = parameters[0].ParameterType;
		Type parameterType2 = parameters[1].ParameterType;
		if (parameterType != left.Type && !Constants.IsNull(left))
		{
			left = Expression.Convert(left, parameterType);
		}
		if (parameterType2 != right.Type && !Constants.IsNull(right))
		{
			right = Expression.Convert(right, parameterType2);
		}
		return Expression.Call(null, methodInfo, new Expression[2] { left, right });
	}

	private static bool TryGetStaticMethod(string methodName, Expression left, Expression right, [_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ENotNullWhen(true)] out MethodInfo? methodInfo)
	{
		methodInfo = left.Type.GetMethod(methodName, new Type[2] { left.Type, right.Type }) ?? right.Type.GetMethod(methodName, new Type[2] { left.Type, right.Type });
		return methodInfo != null;
	}

	private static Expression? GetMethodCallExpression(MethodCallExpression methodCallExpression)
	{
		if (methodCallExpression.Object != null)
		{
			return methodCallExpression.Object;
		}
		return methodCallExpression.Arguments.FirstOrDefault();
	}

	private static Expression? GetUnaryExpression(UnaryExpression? unaryExpression)
	{
		return unaryExpression?.Operand;
	}

	private static object[] ConvertIfIEnumerableHasValues(IEnumerable? input)
	{
		if (input != null && input.Cast<object>().Any())
		{
			return input.Cast<object>().ToArray();
		}
		return new object[0];
	}
}
