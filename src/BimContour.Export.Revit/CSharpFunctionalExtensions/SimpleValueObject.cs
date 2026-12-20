using System;
using System.Collections.Generic;

namespace CSharpFunctionalExtensions;

[Serializable]
internal abstract class SimpleValueObject<T> : ValueObject
{
	public T Value { get; }

	protected SimpleValueObject(T value)
	{
		Value = value;
	}

	protected override IEnumerable<object> GetEqualityComponents()
	{
		yield return Value;
	}

	public override string ToString()
	{
		T value = Value;
		return (value != null) ? value.ToString() : null;
	}

	public static implicit operator T(SimpleValueObject<T> valueObject)
	{
		return (valueObject == null) ? default(T) : valueObject.Value;
	}
}
