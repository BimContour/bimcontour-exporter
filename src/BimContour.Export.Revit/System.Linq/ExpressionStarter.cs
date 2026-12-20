using System.Collections.ObjectModel;
using System.Linq.Expressions;

namespace System.Linq;

internal class ExpressionStarter<T>
{
	private Expression<Func<T, bool>>? _predicate;

	private Expression<Func<T, bool>> Predicate
	{
		get
		{
			if (!IsStarted && UseDefaultExpression)
			{
				return DefaultExpression;
			}
			return _predicate;
		}
	}

	public bool IsStarted => _predicate != null;

	public bool UseDefaultExpression => DefaultExpression != null;

	public Expression<Func<T, bool>>? DefaultExpression { get; set; }

	public Expression Body => Predicate.Body;

	public ExpressionType NodeType => Predicate.NodeType;

	public ReadOnlyCollection<ParameterExpression> Parameters => Predicate.Parameters;

	public Type Type => Predicate.Type;

	public string? Name => Predicate.Name;

	public Type ReturnType => Predicate.ReturnType;

	public bool TailCall => Predicate.TailCall;

	public virtual bool CanReduce => Predicate.CanReduce;

	public ExpressionStarter()
		: this(false)
	{
	}

	public ExpressionStarter(bool defaultExpression)
	{
		if (defaultExpression)
		{
			DefaultExpression = (T f) => true;
		}
		else
		{
			DefaultExpression = (T f) => false;
		}
	}

	public ExpressionStarter(Expression<Func<T, bool>>? exp)
		: this(false)
	{
		_predicate = exp;
	}

	public Expression<Func<T, bool>> Start(Expression<Func<T, bool>> exp)
	{
		if (IsStarted)
		{
			throw new Exception("Predicate cannot be started again.");
		}
		return _predicate = exp;
	}

	public Expression<Func<T, bool>> Or(Expression<Func<T, bool>> expr2)
	{
		if (!IsStarted)
		{
			return Start(expr2);
		}
		return _predicate = Predicate.Or(expr2);
	}

	public Expression<Func<T, bool>> And(Expression<Func<T, bool>> expr2)
	{
		if (!IsStarted)
		{
			return Start(expr2);
		}
		return _predicate = Predicate.And(expr2);
	}

	public override string? ToString()
	{
		return Predicate?.ToString();
	}

	public static implicit operator Expression<Func<T, bool>>?(ExpressionStarter<T>? right)
	{
		return right?.Predicate;
	}

	public static implicit operator Func<T, bool>?(ExpressionStarter<T>? right)
	{
		if (right != null)
		{
			if (!right.IsStarted && !right.UseDefaultExpression)
			{
				return null;
			}
			return right.Predicate.Compile();
		}
		return null;
	}

	public static implicit operator ExpressionStarter<T>?(Expression<Func<T, bool>>? right)
	{
		if (right != null)
		{
			return new ExpressionStarter<T>(right);
		}
		return null;
	}

	public Func<T, bool> Compile()
	{
		return Predicate.Compile();
	}
}
