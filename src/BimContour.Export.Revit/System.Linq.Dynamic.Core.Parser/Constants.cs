using System.Linq.Expressions;

namespace System.Linq.Dynamic.Core.Parser;

internal static class Constants
{
	public static bool IsNull(Expression exp)
	{
		if (exp is ConstantExpression constantExpression)
		{
			return constantExpression.Value == null;
		}
		return false;
	}
}
