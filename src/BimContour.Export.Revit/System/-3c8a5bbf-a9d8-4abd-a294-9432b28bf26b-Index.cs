using System.Runtime.CompilerServices;

namespace System;

internal readonly struct _003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003EIndex : IEquatable<_003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003EIndex>
{
	private readonly int _value;

	public static _003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003EIndex Start => new _003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003EIndex(0);

	public static _003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003EIndex End => new _003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003EIndex(-1);

	public int Value
	{
		get
		{
			if (_value < 0)
			{
				return ~_value;
			}
			return _value;
		}
	}

	public bool IsFromEnd => _value < 0;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public _003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003EIndex(int value, bool fromEnd = false)
	{
		if (value < 0)
		{
			throw new ArgumentOutOfRangeException("value", "value must be non-negative");
		}
		if (fromEnd)
		{
			_value = ~value;
		}
		else
		{
			_value = value;
		}
	}

	private _003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003EIndex(int value)
	{
		_value = value;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static _003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003EIndex FromStart(int value)
	{
		if (value < 0)
		{
			throw new ArgumentOutOfRangeException("value", "value must be non-negative");
		}
		return new _003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003EIndex(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static _003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003EIndex FromEnd(int value)
	{
		if (value < 0)
		{
			throw new ArgumentOutOfRangeException("value", "value must be non-negative");
		}
		return new _003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003EIndex(~value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int GetOffset(int length)
	{
		int num = _value;
		if (IsFromEnd)
		{
			num += length + 1;
		}
		return num;
	}

	public override bool Equals(object? value)
	{
		if (value is _003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003EIndex)
		{
			return _value == ((_003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003EIndex)value)._value;
		}
		return false;
	}

	public bool Equals(_003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003EIndex other)
	{
		return _value == other._value;
	}

	public override int GetHashCode()
	{
		return _value;
	}

	public static implicit operator _003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003EIndex(int value)
	{
		return FromStart(value);
	}

	public override string ToString()
	{
		if (IsFromEnd)
		{
			return "^" + (uint)Value;
		}
		return ((uint)Value).ToString();
	}
}
