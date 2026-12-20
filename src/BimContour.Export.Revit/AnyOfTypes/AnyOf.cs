using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace AnyOfTypes;

[DebuggerDisplay("{_thisType}, AnyOfType = {_currentType}; Type = {_currentValueType?.Name}; Value = '{ToString()}'")]
internal struct AnyOf<TFirst, TSecond> : IEquatable<AnyOf<TFirst, TSecond>>
{
	private readonly int _numberOfTypes;

	private readonly object _currentValue;

	private readonly Type _currentValueType;

	private readonly AnyOfType _currentType;

	private readonly TFirst _first;

	private readonly TSecond _second;

	private readonly string _thisType => "AnyOf<" + typeof(TFirst).Name + ", " + typeof(TSecond).Name + ">";

	public readonly AnyOfType[] AnyOfTypes => new AnyOfType[2]
	{
		AnyOfType.First,
		AnyOfType.Second
	};

	public readonly Type[] Types => new Type[2]
	{
		typeof(TFirst),
		typeof(TSecond)
	};

	public bool IsUndefined => _currentType == AnyOfType.Undefined;

	public bool IsFirst => _currentType == AnyOfType.First;

	public bool IsSecond => _currentType == AnyOfType.Second;

	public TFirst First
	{
		get
		{
			Validate(AnyOfType.First);
			return _first;
		}
	}

	public TSecond Second
	{
		get
		{
			Validate(AnyOfType.Second);
			return _second;
		}
	}

	public AnyOfType CurrentType => _currentType;

	public object CurrentValue => _currentValue;

	public Type CurrentValueType => _currentValueType;

	public static implicit operator AnyOf<TFirst, TSecond>(TFirst value)
	{
		return new AnyOf<TFirst, TSecond>(value);
	}

	public static implicit operator TFirst(AnyOf<TFirst, TSecond> @this)
	{
		return @this.First;
	}

	public AnyOf(TFirst value)
	{
		_numberOfTypes = 2;
		_currentType = AnyOfType.First;
		_currentValue = value;
		_currentValueType = typeof(TFirst);
		_first = value;
		_second = default;
	}

	public static implicit operator AnyOf<TFirst, TSecond>(TSecond value)
	{
		return new AnyOf<TFirst, TSecond>(value);
	}

	public static implicit operator TSecond(AnyOf<TFirst, TSecond> @this)
	{
		return @this.Second;
	}

	public AnyOf(TSecond value)
	{
		_numberOfTypes = 2;
		_currentType = AnyOfType.Second;
		_currentValue = value;
		_currentValueType = typeof(TSecond);
		_second = value;
		_first = default;
	}

	private void Validate(AnyOfType desiredType)
	{
		if (desiredType != _currentType)
		{
			throw new InvalidOperationException($"Attempting to get {desiredType} when {_currentType} is set");
		}
	}

	public override int GetHashCode()
	{
		return HashCodeCalculator.GetHashCode(new object[7]
		{
			_numberOfTypes,
			_currentValue,
			_currentType,
			_first,
			_second,
			typeof(TFirst),
			typeof(TSecond)
		});
	}

	public bool Equals(AnyOf<TFirst, TSecond> other)
	{
		if (_currentType == other._currentType && _numberOfTypes == other._numberOfTypes && EqualityComparer<object>.Default.Equals(_currentValue, other._currentValue) && EqualityComparer<TFirst>.Default.Equals(_first, other._first))
		{
			return EqualityComparer<TSecond>.Default.Equals(_second, other._second);
		}
		return false;
	}

	public static bool operator ==(AnyOf<TFirst, TSecond> obj1, AnyOf<TFirst, TSecond> obj2)
	{
		return EqualityComparer<AnyOf<TFirst, TSecond>>.Default.Equals(obj1, obj2);
	}

	public static bool operator !=(AnyOf<TFirst, TSecond> obj1, AnyOf<TFirst, TSecond> obj2)
	{
		return !(obj1 == obj2);
	}

	public override bool Equals(object obj)
	{
		if (obj is AnyOf<TFirst, TSecond> other)
		{
			return Equals(other);
		}
		return false;
	}

	public override string ToString()
	{
		if (!IsUndefined)
		{
			return $"{_currentValue}";
		}
		return null;
	}
}
[DebuggerDisplay("{_thisType}, AnyOfType = {_currentType}; Type = {_currentValueType?.Name}; Value = '{ToString()}'")]
internal struct AnyOf<TFirst, TSecond, TThird> : IEquatable<AnyOf<TFirst, TSecond, TThird>>
{
	private readonly int _numberOfTypes;

	private readonly object _currentValue;

	private readonly Type _currentValueType;

	private readonly AnyOfType _currentType;

	private readonly TFirst _first;

	private readonly TSecond _second;

	private readonly TThird _third;

	private readonly string _thisType => "AnyOf<" + typeof(TFirst).Name + ", " + typeof(TSecond).Name + ", " + typeof(TThird).Name + ">";

	public readonly AnyOfType[] AnyOfTypes => new AnyOfType[3]
	{
		AnyOfType.First,
		AnyOfType.Second,
		AnyOfType.Third
	};

	public readonly Type[] Types => new Type[3]
	{
		typeof(TFirst),
		typeof(TSecond),
		typeof(TThird)
	};

	public bool IsUndefined => _currentType == AnyOfType.Undefined;

	public bool IsFirst => _currentType == AnyOfType.First;

	public bool IsSecond => _currentType == AnyOfType.Second;

	public bool IsThird => _currentType == AnyOfType.Third;

	public TFirst First
	{
		get
		{
			Validate(AnyOfType.First);
			return _first;
		}
	}

	public TSecond Second
	{
		get
		{
			Validate(AnyOfType.Second);
			return _second;
		}
	}

	public TThird Third
	{
		get
		{
			Validate(AnyOfType.Third);
			return _third;
		}
	}

	public AnyOfType CurrentType => _currentType;

	public object CurrentValue => _currentValue;

	public Type CurrentValueType => _currentValueType;

	public static implicit operator AnyOf<TFirst, TSecond, TThird>(TFirst value)
	{
		return new AnyOf<TFirst, TSecond, TThird>(value);
	}

	public static implicit operator TFirst(AnyOf<TFirst, TSecond, TThird> @this)
	{
		return @this.First;
	}

	public AnyOf(TFirst value)
	{
		_numberOfTypes = 3;
		_currentType = AnyOfType.First;
		_currentValue = value;
		_currentValueType = typeof(TFirst);
		_first = value;
		_second = default;
		_third = default;
	}

	public static implicit operator AnyOf<TFirst, TSecond, TThird>(TSecond value)
	{
		return new AnyOf<TFirst, TSecond, TThird>(value);
	}

	public static implicit operator TSecond(AnyOf<TFirst, TSecond, TThird> @this)
	{
		return @this.Second;
	}

	public AnyOf(TSecond value)
	{
		_numberOfTypes = 3;
		_currentType = AnyOfType.Second;
		_currentValue = value;
		_currentValueType = typeof(TSecond);
		_second = value;
		_first = default;
		_third = default;
	}

	public static implicit operator AnyOf<TFirst, TSecond, TThird>(TThird value)
	{
		return new AnyOf<TFirst, TSecond, TThird>(value);
	}

	public static implicit operator TThird(AnyOf<TFirst, TSecond, TThird> @this)
	{
		return @this.Third;
	}

	public AnyOf(TThird value)
	{
		_numberOfTypes = 3;
		_currentType = AnyOfType.Third;
		_currentValue = value;
		_currentValueType = typeof(TThird);
		_third = value;
		_first = default;
		_second = default;
	}

	private void Validate(AnyOfType desiredType)
	{
		if (desiredType != _currentType)
		{
			throw new InvalidOperationException($"Attempting to get {desiredType} when {_currentType} is set");
		}
	}

	public override int GetHashCode()
	{
		return HashCodeCalculator.GetHashCode(new object[9]
		{
			_numberOfTypes,
			_currentValue,
			_currentType,
			_first,
			_second,
			_third,
			typeof(TFirst),
			typeof(TSecond),
			typeof(TThird)
		});
	}

	public bool Equals(AnyOf<TFirst, TSecond, TThird> other)
	{
		if (_currentType == other._currentType && _numberOfTypes == other._numberOfTypes && EqualityComparer<object>.Default.Equals(_currentValue, other._currentValue) && EqualityComparer<TFirst>.Default.Equals(_first, other._first) && EqualityComparer<TSecond>.Default.Equals(_second, other._second))
		{
			return EqualityComparer<TThird>.Default.Equals(_third, other._third);
		}
		return false;
	}

	public static bool operator ==(AnyOf<TFirst, TSecond, TThird> obj1, AnyOf<TFirst, TSecond, TThird> obj2)
	{
		return EqualityComparer<AnyOf<TFirst, TSecond, TThird>>.Default.Equals(obj1, obj2);
	}

	public static bool operator !=(AnyOf<TFirst, TSecond, TThird> obj1, AnyOf<TFirst, TSecond, TThird> obj2)
	{
		return !(obj1 == obj2);
	}

	public override bool Equals(object obj)
	{
		if (obj is AnyOf<TFirst, TSecond, TThird> other)
		{
			return Equals(other);
		}
		return false;
	}

	public override string ToString()
	{
		if (!IsUndefined)
		{
			return $"{_currentValue}";
		}
		return null;
	}
}
