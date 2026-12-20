using System;
using System.Linq.Expressions;

namespace Volo.Abp.EventBus.Distributed;

internal static class InboxOutboxFilterExpressionTransformer
{
	private class ParameterReplacer : ExpressionVisitor
	{
		private readonly ParameterExpression _oldParam;

		private readonly ParameterExpression _newParam;

		public ParameterReplacer(ParameterExpression oldParam, ParameterExpression newParam)
		{
			_oldParam = oldParam;
			_newParam = newParam;
		}

		protected override Expression VisitParameter(ParameterExpression node)
		{
			if (node != _oldParam)
			{
				return base.VisitParameter(node);
			}
			return _newParam;
		}
	}

	public static Expression<Func<TTarget, bool>> Transform<TOriginal, TTarget>(Expression<Func<TOriginal, bool>> originalExpression)
	{
		ParameterExpression parameterExpression = originalExpression.Parameters[0];
		ParameterExpression parameterExpression2 = Expression.Parameter(typeof(TTarget), parameterExpression.Name);
		return Expression.Lambda<Func<TTarget, bool>>(ReplaceParameter(originalExpression.Body, parameterExpression, parameterExpression2), new ParameterExpression[1] { parameterExpression2 });
	}

	private static Expression ReplaceParameter(Expression body, ParameterExpression oldParam, ParameterExpression newParam)
	{
		return new ParameterReplacer(oldParam, newParam).Visit(body);
	}
}
