using System.Linq.Expressions;

namespace System.Linq;

internal static class PredicateBuilder
{
	private class RebindParameterVisitor : ExpressionVisitor
	{
		private readonly ParameterExpression _oldParameter;

		private readonly ParameterExpression _newParameter;

		public RebindParameterVisitor(ParameterExpression oldParameter, ParameterExpression newParameter)
		{
			_oldParameter = oldParameter;
			_newParameter = newParameter;
		}

		protected override Expression VisitParameter(ParameterExpression node)
		{
			if (node != _oldParameter)
			{
				return base.VisitParameter(node);
			}
			return _newParameter;
		}
	}

	public static ExpressionStarter<T> New<T>(Expression<Func<T, bool>>? expr = null)
	{
		return new ExpressionStarter<T>(expr);
	}

	public static ExpressionStarter<T> New<T>(bool defaultExpression)
	{
		return new ExpressionStarter<T>(defaultExpression);
	}

	public static Expression<Func<T, bool>> Or<T>(this Expression<Func<T, bool>> expr1, Expression<Func<T, bool>> expr2)
	{
		Expression right = new RebindParameterVisitor(expr2.Parameters[0], expr1.Parameters[0]).Visit(expr2.Body);
		return Expression.Lambda<Func<T, bool>>(Expression.OrElse(expr1.Body, right), expr1.Parameters);
	}

	public static Expression<Func<T, bool>> And<T>(this Expression<Func<T, bool>> expr1, Expression<Func<T, bool>> expr2)
	{
		Expression right = new RebindParameterVisitor(expr2.Parameters[0], expr1.Parameters[0]).Visit(expr2.Body);
		return Expression.Lambda<Func<T, bool>>(Expression.AndAlso(expr1.Body, right), expr1.Parameters);
	}

	public static Expression<Func<T, bool>> Extend<T>(this Expression<Func<T, bool>> first, Expression<Func<T, bool>> second, PredicateOperator @operator = PredicateOperator.Or)
	{
		if (@operator != PredicateOperator.Or)
		{
			return first.And(second);
		}
		return first.Or(second);
	}

	public static Expression<Func<T, bool>> Extend<T>(this ExpressionStarter<T> first, Expression<Func<T, bool>> second, PredicateOperator @operator = PredicateOperator.Or)
	{
		if (@operator != PredicateOperator.Or)
		{
			return first.And(second);
		}
		return first.Or(second);
	}
}
