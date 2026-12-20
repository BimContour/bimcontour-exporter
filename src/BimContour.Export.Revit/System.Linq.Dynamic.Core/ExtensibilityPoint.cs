using System.Linq.Expressions;

namespace System.Linq.Dynamic.Core;

internal class ExtensibilityPoint
{
	public static Func<Expression, Expression>? QueryOptimizer = (Expression e) => e;
}
