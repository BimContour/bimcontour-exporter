using System.Runtime.CompilerServices;

namespace System;

internal readonly struct _003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003ERange : IEquatable<_003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003ERange>
{
	public _003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003EIndex Start { get; }

	public _003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003EIndex End { get; }

	public static _003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003ERange All => new _003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003ERange(_003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003EIndex.Start, _003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003EIndex.End);

	public _003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003ERange(_003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003EIndex start, _003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003EIndex end)
	{
		Start = start;
		End = end;
	}

	public override bool Equals(object? value)
	{
		if (value is _003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003ERange { Start: var start } obj && start.Equals(Start))
		{
			return obj.End.Equals(End);
		}
		return false;
	}

	public bool Equals(_003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003ERange other)
	{
		if (other.Start.Equals(Start))
		{
			return other.End.Equals(End);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Start.GetHashCode() * 31 + End.GetHashCode();
	}

	public override string ToString()
	{
		return Start.ToString() + ".." + End;
	}

	public static _003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003ERange StartAt(_003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003EIndex start)
	{
		return new _003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003ERange(start, _003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003EIndex.End);
	}

	public static _003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003ERange EndAt(_003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003EIndex end)
	{
		return new _003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003ERange(_003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003EIndex.Start, end);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public (int Offset, int Length) GetOffsetAndLength(int length)
	{
		_003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003EIndex start = Start;
		int num = ((!start.IsFromEnd) ? start.Value : (length - start.Value));
		_003C3c8a5bbf_002Da9d8_002D4abd_002Da294_002D9432b28bf26b_003EIndex end = End;
		int num2 = ((!end.IsFromEnd) ? end.Value : (length - end.Value));
		if ((uint)num2 > (uint)length || (uint)num > (uint)num2)
		{
			throw new ArgumentOutOfRangeException("length");
		}
		return (Offset: num, Length: num2 - num);
	}
}
