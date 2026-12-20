using System.Linq.Expressions;

namespace System.Linq.Dynamic.Core.Parser;

internal interface IExpressionPromoter
{
	Expression? Promote(Expression sourceExpression, Type type, bool exact, bool convertExpression);
}
