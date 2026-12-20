using System;

namespace ControlzEx.Standard;

[Obsolete("Use this element with caution and only if you know what you are doing. It's only meant to be used internally by MahApps.Metro and Fluent.Ribbon. Breaking changes might occur anytime without prior warning.")]
internal struct WINDOWPOS : IEquatable<WINDOWPOS>
{
	public IntPtr hwnd;

	public IntPtr hwndInsertAfter;

	public int x;

	public int y;

	public int cx;

	public int cy;

	[CLSCompliant(false)]
	public SWP flags;

	public override string ToString()
	{
		return $"x: {x}; y: {y}; cx: {cx}; cy: {cy}; flags: {flags}";
	}

	public bool SizeAndPositionEquals(WINDOWPOS other)
	{
		if (x == other.x && y == other.y && cx == other.cx)
		{
			return cy == other.cy;
		}
		return false;
	}

	public bool IsEmpty()
	{
		if (x == 0 && y == 0 && cx == 0)
		{
			return cy == 0;
		}
		return false;
	}

	public bool Equals(WINDOWPOS other)
	{
		if (hwnd.Equals(other.hwnd) && hwndInsertAfter.Equals(other.hwndInsertAfter) && x == other.x && y == other.y && cx == other.cx && cy == other.cy)
		{
			return flags == other.flags;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is WINDOWPOS other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		int hashCode = hwnd.GetHashCode();
		hashCode = (hashCode * 397) ^ hwndInsertAfter.GetHashCode();
		hashCode = (hashCode * 397) ^ x;
		hashCode = (hashCode * 397) ^ y;
		hashCode = (hashCode * 397) ^ cx;
		hashCode = (hashCode * 397) ^ cy;
		return (hashCode * 397) ^ (int)flags;
	}

	public static bool operator ==(WINDOWPOS left, WINDOWPOS right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(WINDOWPOS left, WINDOWPOS right)
	{
		return !left.Equals(right);
	}
}
