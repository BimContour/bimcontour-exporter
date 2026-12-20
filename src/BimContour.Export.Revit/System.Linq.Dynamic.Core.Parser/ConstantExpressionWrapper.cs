using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace System.Linq.Dynamic.Core.Parser;

internal class ConstantExpressionWrapper : IConstantExpressionWrapper
{
	public void Wrap(ref Expression expression)
	{
		if (expression is ConstantExpression constantExpression)
		{
			if (constantExpression.Type == typeof(bool))
			{
				expression = Wrap((bool)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(bool?))
			{
				expression = Wrap((bool?)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(char))
			{
				expression = Wrap((char)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(char?))
			{
				expression = Wrap((char?)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(byte))
			{
				expression = Wrap((byte)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(byte?))
			{
				expression = Wrap((byte?)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(sbyte))
			{
				expression = Wrap((sbyte)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(sbyte?))
			{
				expression = Wrap((sbyte?)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(string))
			{
				expression = Wrap((string)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(float))
			{
				expression = Wrap((float)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(float?))
			{
				expression = Wrap((float?)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(decimal))
			{
				expression = Wrap((decimal)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(decimal?))
			{
				expression = Wrap((decimal?)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(double))
			{
				expression = Wrap((double)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(double?))
			{
				expression = Wrap((double?)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(long))
			{
				expression = Wrap((long)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(long?))
			{
				expression = Wrap((long?)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(ulong))
			{
				expression = Wrap((ulong)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(ulong?))
			{
				expression = Wrap((ulong?)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(int))
			{
				expression = Wrap((int)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(int?))
			{
				expression = Wrap((int?)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(uint))
			{
				expression = Wrap((uint)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(uint?))
			{
				expression = Wrap((uint?)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(short))
			{
				expression = Wrap((short)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(short?))
			{
				expression = Wrap((short?)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(ushort))
			{
				expression = Wrap((ushort)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(ushort?))
			{
				expression = Wrap((ushort?)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(Guid))
			{
				expression = Wrap((Guid)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(Guid?))
			{
				expression = Wrap((Guid?)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(DateTime))
			{
				expression = Wrap((DateTime)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(DateTime?))
			{
				expression = Wrap((DateTime?)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(DateTimeOffset))
			{
				expression = Wrap((DateTimeOffset)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(DateTimeOffset?))
			{
				expression = Wrap((DateTimeOffset?)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(TimeSpan))
			{
				expression = Wrap((TimeSpan)constantExpression.Value);
			}
			else if (constantExpression.Type == typeof(TimeSpan?))
			{
				expression = Wrap((TimeSpan?)constantExpression.Value);
			}
		}
		else if (expression is NewExpression newExpression)
		{
			if (newExpression.Type == typeof(Guid))
			{
				expression = Wrap(Expression.Lambda<Func<Guid>>(newExpression, Array.Empty<ParameterExpression>()).Compile()());
			}
			else if (newExpression.Type == typeof(Guid?))
			{
				expression = Wrap(Expression.Lambda<Func<Guid?>>(newExpression, Array.Empty<ParameterExpression>()).Compile()());
			}
			else if (newExpression.Type == typeof(DateTime))
			{
				expression = Wrap(Expression.Lambda<Func<DateTime>>(newExpression, Array.Empty<ParameterExpression>()).Compile()());
			}
			else if (newExpression.Type == typeof(DateTime?))
			{
				expression = Wrap(Expression.Lambda<Func<DateTime?>>(newExpression, Array.Empty<ParameterExpression>()).Compile()());
			}
			else if (newExpression.Type == typeof(DateTimeOffset))
			{
				expression = Wrap(Expression.Lambda<Func<DateTimeOffset>>(newExpression, Array.Empty<ParameterExpression>()).Compile()());
			}
			else if (newExpression.Type == typeof(DateTimeOffset?))
			{
				expression = Wrap(Expression.Lambda<Func<DateTimeOffset?>>(newExpression, Array.Empty<ParameterExpression>()).Compile()());
			}
			else if (newExpression.Type == typeof(TimeSpan))
			{
				expression = Wrap(Expression.Lambda<Func<TimeSpan>>(newExpression, Array.Empty<ParameterExpression>()).Compile()());
			}
			else if (newExpression.Type == typeof(TimeSpan?))
			{
				expression = Wrap(Expression.Lambda<Func<TimeSpan?>>(newExpression, Array.Empty<ParameterExpression>()).Compile()());
			}
		}
	}

	public bool TryUnwrapAsValue<TValue>(MemberExpression? expression, [_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ENotNullWhen(true)] out TValue? value)
	{
		if (expression?.Expression is ConstantExpression { Value: WrappedValue<TValue> value2 })
		{
			value = value2.Value;
			return true;
		}
		value = default;
		return false;
	}

	public bool TryUnwrapAsConstantExpression<TValue>(MemberExpression? expression, [_003Ccbb5345e_002Dab4e_002D44de_002Db9ce_002D35d4e4c2be92_003ENotNullWhen(true)] out ConstantExpression? value)
	{
		if (TryUnwrapAsValue<TValue>(expression, out TValue value2))
		{
			value = Expression.Constant(value2);
			return true;
		}
		value = null;
		return false;
	}

	private static MemberExpression Wrap<TValue>(TValue value)
	{
		return Expression.Property(Expression.Constant(new WrappedValue<TValue>(value)), typeof(WrappedValue<TValue>).GetProperty("Value"));
	}
}
