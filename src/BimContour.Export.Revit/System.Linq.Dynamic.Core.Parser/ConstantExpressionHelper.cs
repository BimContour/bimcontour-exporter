using System.Diagnostics.CodeAnalysis;
using System.Linq.Dynamic.Core.Util.Cache;
using System.Linq.Dynamic.Core.Validation;
using System.Linq.Expressions;

namespace System.Linq.Dynamic.Core.Parser;

internal class ConstantExpressionHelper
{
	private readonly SlidingCache<object, Expression> _expressions;

	private readonly SlidingCache<Expression, string> _literals;

	public ConstantExpressionHelper(ParsingConfig config)
	{
		CacheConfig cacheConfig = Check.NotNull(config, "config").ConstantExpressionCacheConfig ?? new CacheConfig();
		_literals = new SlidingCache<Expression, string>(cacheConfig);
		_expressions = new SlidingCache<object, Expression>(cacheConfig);
	}

	public bool TryGetText(Expression expression, [_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ENotNullWhen(true)] out string? text)
	{
		return _literals.TryGetValue(expression, out text);
	}

	public Expression CreateLiteral(object value, string text)
	{
		if (_expressions.TryGetValue(value, out Expression value2))
		{
			return value2;
		}
		ConstantExpression constantExpression = Expression.Constant(value);
		_expressions.AddOrUpdate(value, constantExpression);
		_literals.AddOrUpdate(constantExpression, text);
		return constantExpression;
	}
}
