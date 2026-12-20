using System;
using System.Collections.Generic;
using System.Security.Claims;

namespace IdentityModel;

internal class ClaimComparer : EqualityComparer<Claim>
{
	public class Options
	{
		public bool IgnoreIssuer { get; set; }

		public bool IgnoreValueCase { get; set; }
	}

	private readonly Options _options = new Options();

	public ClaimComparer()
	{
	}

	public ClaimComparer(Options options)
	{
		_options = options ?? throw new ArgumentNullException("options");
	}

	public override bool Equals(Claim x, Claim y)
	{
		if (x == null && y == null)
		{
			return true;
		}
		if (x == null && y != null)
		{
			return false;
		}
		if (x != null && y == null)
		{
			return false;
		}
		StringComparison comparisonType = StringComparison.Ordinal;
		if (_options.IgnoreValueCase)
		{
			comparisonType = StringComparison.OrdinalIgnoreCase;
		}
		bool flag = string.Equals(x.Type, y.Type, StringComparison.OrdinalIgnoreCase) && string.Equals(x.Value, y.Value, comparisonType) && string.Equals(x.ValueType, y.ValueType, StringComparison.Ordinal);
		if (_options.IgnoreIssuer)
		{
			return flag;
		}
		if (flag)
		{
			return string.Equals(x.Issuer, y.Issuer, comparisonType);
		}
		return false;
	}

	public override int GetHashCode(Claim claim)
	{
		if (claim == null)
		{
			return 0;
		}
		int num = claim.Type?.ToLowerInvariant().GetHashCode() ?? (0 ^ claim.ValueType?.GetHashCode()).GetValueOrDefault();
		int num2;
		int num3;
		if (_options.IgnoreValueCase)
		{
			num2 = claim.Value?.ToLowerInvariant().GetHashCode() ?? 0;
			num3 = claim.Issuer?.ToLowerInvariant().GetHashCode() ?? 0;
		}
		else
		{
			num2 = claim.Value?.GetHashCode() ?? 0;
			num3 = claim.Issuer?.GetHashCode() ?? 0;
		}
		if (_options.IgnoreIssuer)
		{
			return num ^ num2;
		}
		return num ^ num2 ^ num3;
	}
}
