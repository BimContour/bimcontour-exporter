using System;

namespace ControlzEx.Standard;

[Obsolete("Use this element with caution and only if you know what you are doing. It's only meant to be used internally by MahApps.Metro and Fluent.Ribbon. Breaking changes might occur anytime without prior warning.")]
internal struct RECT : IEquatable<RECT>
{
	public static readonly RECT Empty;

	public int Left { get; set; }

	public int Top { get; set; }

	public int Right { get; set; }

	public int Bottom { get; set; }

	public int Width => Right - Left;

	public int Height => Bottom - Top;

	public bool IsEmpty
	{
		get
		{
			if (Left < Right)
			{
				return Top >= Bottom;
			}
			return true;
		}
	}

	public RECT(int left, int top, int right, int bottom)
	{
		Left = left;
		Top = top;
		Right = right;
		Bottom = bottom;
	}

	public RECT(RECT rcSrc)
	{
		Left = rcSrc.Left;
		Top = rcSrc.Top;
		Right = rcSrc.Right;
		Bottom = rcSrc.Bottom;
	}

	public void Offset(int dx, int dy)
	{
		Left += dx;
		Top += dy;
		Right += dx;
		Bottom += dy;
	}

	public static RECT Union(RECT rect1, RECT rect2)
	{
		return new RECT
		{
			Left = Math.Min(rect1.Left, rect2.Left),
			Top = Math.Min(rect1.Top, rect2.Top),
			Right = Math.Max(rect1.Right, rect2.Right),
			Bottom = Math.Max(rect1.Bottom, rect2.Bottom)
		};
	}

	public override bool Equals(object obj)
	{
		if (obj is RECT other)
		{
			return Equals(other);
		}
		return false;
	}

	public bool Equals(RECT other)
	{
		if (other.Bottom == Bottom && other.Left == Left && other.Right == Right)
		{
			return other.Top == Top;
		}
		return false;
	}

	public override string ToString()
	{
		if (this == Empty)
		{
			return "RECT {Empty}";
		}
		return "RECT { left : " + Left + " / top : " + Top + " / right : " + Right + " / bottom : " + Bottom + " }";
	}

	public override int GetHashCode()
	{
		if (IsEmpty)
		{
			return 0;
		}
		return ((Left << 16) | Utility.LOWORD(Right)) ^ ((Top << 16) | Utility.LOWORD(Bottom));
	}

	public static bool operator ==(RECT rect1, RECT rect2)
	{
		return rect1.Equals(rect2);
	}

	public static bool operator !=(RECT rect1, RECT rect2)
	{
		return !rect1.Equals(rect2);
	}
}
