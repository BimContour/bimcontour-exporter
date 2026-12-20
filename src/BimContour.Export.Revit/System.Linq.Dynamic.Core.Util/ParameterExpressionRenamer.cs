using System.Linq.Dynamic.Core.Validation;
using System.Linq.Expressions;

namespace System.Linq.Dynamic.Core.Util;

internal class ParameterExpressionRenamer : ExpressionVisitor
{
	private readonly string _newName;

	private readonly string _oldName;

	private ParameterExpression? _parameterExpression;

	public ParameterExpressionRenamer(string newName)
		: this(string.Empty, newName)
	{
	}

	public ParameterExpressionRenamer(string oldName, string newName)
	{
		_oldName = Check.NotNull(oldName, "oldName");
		_newName = Check.NotEmpty(newName, "newName");
	}

	public Expression Rename(Expression expression, out ParameterExpression? parameterExpression)
	{
		Expression result = Visit(expression);
		parameterExpression = _parameterExpression;
		return result;
	}

	protected override Expression VisitParameter(ParameterExpression node)
	{
		if (string.Equals(_oldName, node.Name, StringComparison.Ordinal))
		{
			if (_parameterExpression == null)
			{
				_parameterExpression = ParameterExpressionHelper.CreateParameterExpression(node.Type, _newName);
			}
			return _parameterExpression;
		}
		return node;
	}
}
