using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace System.Linq.Dynamic.Core.Parser;

internal interface IExpressionHelper
{
	bool ConvertNumericTypeToBiggestCommonTypeForBinaryOperator(ref Expression left, ref Expression right);

	Expression GenerateAdd(Expression left, Expression right);

	Expression GenerateEqual(Expression left, Expression right);

	Expression GenerateGreaterThan(Expression left, Expression right);

	Expression GenerateGreaterThanEqual(Expression left, Expression right);

	Expression GenerateLessThan(Expression left, Expression right);

	Expression GenerateLessThanEqual(Expression left, Expression right);

	Expression GenerateNotEqual(Expression left, Expression right);

	Expression GenerateStringConcat(Expression left, Expression right);

	Expression GenerateSubtract(Expression left, Expression right);

	void OptimizeForEqualityIfPossible(ref Expression left, ref Expression right);

	Expression? OptimizeStringForEqualityIfPossible(string text, Type type);

	bool TryGenerateAndAlsoNotNullExpression(Expression sourceExpression, bool addSelf, out Expression generatedExpression);

	bool ExpressionQualifiesForNullPropagation(Expression expression);

	void WrapConstantExpression(ref Expression argument);

	bool TryUnwrapAsValue<TValue>(Expression? expression, [_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ENotNullWhen(true)] out TValue? value);

	bool TryUnwrapAsConstantExpression<TValue>(Expression? expression, [_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ENotNullWhen(true)] out ConstantExpression? value);

	bool TryUnwrapAsConstantExpression(Expression? expression, [_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ENotNullWhen(true)] out ConstantExpression? value);

	bool MemberExpressionIsDynamic(Expression expression);

	Expression ConvertToExpandoObjectAndCreateDynamicExpression(Expression expression, Type type, string propertyName);

	Expression GenerateDefaultExpression(Type type);

	Expression ConvertAnyArrayToObjectArray(Expression arrayExpression);

	bool TryConvertTypes(ref Expression left, ref Expression right);
}
