using System.Collections.Generic;

namespace System.Linq.Dynamic.Core.Parser;

internal class WrappedValue<TValue>
{
	public TValue Value { get; }

	public WrappedValue(TValue value)
	{
		Value = value;
	}

	public static bool operator ==(WrappedValue<TValue>? left, WrappedValue<TValue>? right)
	{
		if ((object)left == right)
		{
			return true;
		}
		if ((object)left == null || (object)right == null)
		{
			return false;
		}
		return EqualityComparer<TValue>.Default.Equals(left.Value, right.Value);
	}

	public static bool operator !=(WrappedValue<TValue>? left, WrappedValue<TValue>? right)
	{
		return !(left == right);
	}

	public static bool operator ==(WrappedValue<TValue>? left, TValue? right)
	{
		if ((object)left == null)
		{
			return false;
		}
		return EqualityComparer<TValue>.Default.Equals(left.Value, right);
	}

	public static bool operator !=(WrappedValue<TValue>? left, TValue? right)
	{
		return !(left == right);
	}

	public static bool operator ==(TValue? left, WrappedValue<TValue>? right)
	{
		if ((object)right == null)
		{
			return false;
		}
		return EqualityComparer<TValue>.Default.Equals(left, right.Value);
	}

	public static bool operator !=(TValue? left, WrappedValue<TValue>? right)
	{
		return !(left == right);
	}

	public override bool Equals(object? obj)
	{
		if (this == obj)
		{
			return true;
		}
		if (!(obj is WrappedValue<TValue> wrappedValue))
		{
			return false;
		}
		return EqualityComparer<TValue>.Default.Equals(Value, wrappedValue.Value);
	}

	public override int GetHashCode()
	{
		TValue value = Value;
		if (value == null)
		{
			return 0;
		}
		return value.GetHashCode();
	}
}
