using System;
using System.Collections.Generic;
using System.Linq;

namespace CSharpFunctionalExtensions;

[Serializable]
internal abstract class ValueObject<T> where T : ValueObject<T>
{
	private int? _cachedHashCode;

	public override bool Equals(object obj)
	{
		if (!(obj is T other))
		{
			return false;
		}
		if (ValueObject.GetUnproxiedType(this) != ValueObject.GetUnproxiedType(obj))
		{
			return false;
		}
		return EqualsCore(other);
	}

	protected abstract bool EqualsCore(T other);

	public override int GetHashCode()
	{
		if (!_cachedHashCode.HasValue)
		{
			_cachedHashCode = GetHashCodeCore();
		}
		return _cachedHashCode.Value;
	}

	protected abstract int GetHashCodeCore();

	public static bool operator ==(ValueObject<T> a, ValueObject<T> b)
	{
		if ((object)a == null && (object)b == null)
		{
			return true;
		}
		if ((object)a == null || (object)b == null)
		{
			return false;
		}
		return a.Equals(b);
	}

	public static bool operator !=(ValueObject<T> a, ValueObject<T> b)
	{
		return !(a == b);
	}
}
[Serializable]
internal abstract class ValueObject : IComparable, IComparable<ValueObject>
{
	private int? _cachedHashCode;

	protected abstract IEnumerable<object> GetEqualityComponents();

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (GetUnproxiedType(this) != GetUnproxiedType(obj))
		{
			return false;
		}
		ValueObject valueObject = (ValueObject)obj;
		return GetEqualityComponents().SequenceEqual(valueObject.GetEqualityComponents());
	}

	public override int GetHashCode()
	{
		if (!_cachedHashCode.HasValue)
		{
			_cachedHashCode = GetEqualityComponents().Aggregate(1, (int current, object obj) => current * 23 + (obj?.GetHashCode() ?? 0));
		}
		return _cachedHashCode.Value;
	}

	public virtual int CompareTo(object obj)
	{
		Type unproxiedType = GetUnproxiedType(this);
		Type unproxiedType2 = GetUnproxiedType(obj);
		if (unproxiedType != unproxiedType2)
		{
			return string.Compare(unproxiedType.ToString(), unproxiedType2.ToString(), StringComparison.Ordinal);
		}
		ValueObject valueObject = (ValueObject)obj;
		object[] array = GetEqualityComponents().ToArray();
		object[] array2 = valueObject.GetEqualityComponents().ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			int num = CompareComponents(array[i], array2[i]);
			if (num != 0)
			{
				return num;
			}
		}
		return 0;
	}

	private int CompareComponents(object object1, object object2)
	{
		if (object1 == null && object2 == null)
		{
			return 0;
		}
		if (object1 == null)
		{
			return -1;
		}
		if (object2 == null)
		{
			return 1;
		}
		if (object1 is IComparable comparable && object2 is IComparable obj)
		{
			return comparable.CompareTo(obj);
		}
		return (!object1.Equals(object2)) ? (-1) : 0;
	}

	public virtual int CompareTo(ValueObject other)
	{
		return CompareTo((object)other);
	}

	public static bool operator ==(ValueObject a, ValueObject b)
	{
		if ((object)a == null && (object)b == null)
		{
			return true;
		}
		if ((object)a == null || (object)b == null)
		{
			return false;
		}
		return a.Equals(b);
	}

	public static bool operator !=(ValueObject a, ValueObject b)
	{
		return !(a == b);
	}

	internal static Type GetUnproxiedType(object obj)
	{
		Type type = obj.GetType();
		string text = type.ToString();
		if (text.Contains("Castle.Proxies.") || text.EndsWith("Proxy"))
		{
			return type.BaseType;
		}
		return type;
	}
}
