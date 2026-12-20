using System;
using System.Collections.Generic;

namespace BimContourCore.Domain.Shared.Utils;

internal class GeneralPropertyComparer<T, TKey> : IEqualityComparer<T>
{
	private Func<T, TKey> Expr { get; set; }

	public GeneralPropertyComparer(Func<T, TKey> expr)
	{
		Expr = expr;
	}

	public bool Equals(T left, T right)
	{
		TKey val = Expr(left);
		TKey val2 = Expr(right);
		if (val == null && val2 == null)
		{
			return true;
		}
		if ((val == null) ^ (val2 == null))
		{
			return false;
		}
		return val.Equals(val2);
	}

	public int GetHashCode(T obj)
	{
		return Expr(obj)?.GetHashCode() ?? 0;
	}
}
