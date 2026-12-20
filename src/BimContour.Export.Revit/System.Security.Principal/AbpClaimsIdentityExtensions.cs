using System.Linq;
using System.Security.Claims;
using Volo.Abp;
using Volo.Abp.Security.Claims;

namespace System.Security.Principal;

internal static class AbpClaimsIdentityExtensions
{
	public static Guid? FindUserId(this ClaimsPrincipal principal)
	{
		Check.NotNull(principal, "principal");
		Claim claim = principal.Claims?.FirstOrDefault((Claim c) => c.Type == AbpClaimTypes.UserId);
		if (claim == null || AbpStringExtensions.IsNullOrWhiteSpace(claim.Value))
		{
			return null;
		}
		if (Guid.TryParse(claim.Value, out var result))
		{
			return result;
		}
		return null;
	}

	public static Guid? FindUserId(this IIdentity identity)
	{
		Check.NotNull(identity, "identity");
		Claim claim = (identity as ClaimsIdentity)?.Claims?.FirstOrDefault((Claim c) => c.Type == AbpClaimTypes.UserId);
		if (claim == null || AbpStringExtensions.IsNullOrWhiteSpace(claim.Value))
		{
			return null;
		}
		if (Guid.TryParse(claim.Value, out var result))
		{
			return result;
		}
		return null;
	}

	public static Guid? FindTenantId(this ClaimsPrincipal principal)
	{
		Check.NotNull(principal, "principal");
		Claim claim = principal.Claims?.FirstOrDefault((Claim c) => c.Type == AbpClaimTypes.TenantId);
		if (claim == null || AbpStringExtensions.IsNullOrWhiteSpace(claim.Value))
		{
			return null;
		}
		if (Guid.TryParse(claim.Value, out var result))
		{
			return result;
		}
		return null;
	}

	public static Guid? FindTenantId(this IIdentity identity)
	{
		Check.NotNull(identity, "identity");
		Claim claim = (identity as ClaimsIdentity)?.Claims?.FirstOrDefault((Claim c) => c.Type == AbpClaimTypes.TenantId);
		if (claim == null || AbpStringExtensions.IsNullOrWhiteSpace(claim.Value))
		{
			return null;
		}
		if (Guid.TryParse(claim.Value, out var result))
		{
			return result;
		}
		return null;
	}

	public static string? FindClientId(this ClaimsPrincipal principal)
	{
		Check.NotNull(principal, "principal");
		Claim claim = principal.Claims?.FirstOrDefault((Claim c) => c.Type == AbpClaimTypes.ClientId);
		if (claim == null || AbpStringExtensions.IsNullOrWhiteSpace(claim.Value))
		{
			return null;
		}
		return claim.Value;
	}

	public static string? FindClientId(this IIdentity identity)
	{
		Check.NotNull(identity, "identity");
		Claim claim = (identity as ClaimsIdentity)?.Claims?.FirstOrDefault((Claim c) => c.Type == AbpClaimTypes.ClientId);
		if (claim == null || AbpStringExtensions.IsNullOrWhiteSpace(claim.Value))
		{
			return null;
		}
		return claim.Value;
	}

	public static Guid? FindEditionId(this ClaimsPrincipal principal)
	{
		Check.NotNull(principal, "principal");
		Claim claim = principal.Claims?.FirstOrDefault((Claim c) => c.Type == AbpClaimTypes.EditionId);
		if (claim == null || AbpStringExtensions.IsNullOrWhiteSpace(claim.Value))
		{
			return null;
		}
		if (Guid.TryParse(claim.Value, out var result))
		{
			return result;
		}
		return null;
	}

	public static Guid? FindEditionId(this IIdentity identity)
	{
		Check.NotNull(identity, "identity");
		Claim claim = (identity as ClaimsIdentity)?.Claims?.FirstOrDefault((Claim c) => c.Type == AbpClaimTypes.EditionId);
		if (claim == null || AbpStringExtensions.IsNullOrWhiteSpace(claim.Value))
		{
			return null;
		}
		if (Guid.TryParse(claim.Value, out var result))
		{
			return result;
		}
		return null;
	}

	public static Guid? FindImpersonatorTenantId(this ClaimsPrincipal principal)
	{
		Check.NotNull(principal, "principal");
		Claim claim = principal.Claims?.FirstOrDefault((Claim c) => c.Type == AbpClaimTypes.ImpersonatorTenantId);
		if (claim == null || AbpStringExtensions.IsNullOrWhiteSpace(claim.Value))
		{
			return null;
		}
		if (Guid.TryParse(claim.Value, out var result))
		{
			return result;
		}
		return null;
	}

	public static Guid? FindImpersonatorTenantId(this IIdentity identity)
	{
		Check.NotNull(identity, "identity");
		Claim claim = (identity as ClaimsIdentity)?.Claims?.FirstOrDefault((Claim c) => c.Type == AbpClaimTypes.ImpersonatorTenantId);
		if (claim == null || AbpStringExtensions.IsNullOrWhiteSpace(claim.Value))
		{
			return null;
		}
		if (Guid.TryParse(claim.Value, out var result))
		{
			return result;
		}
		return null;
	}

	public static Guid? FindImpersonatorUserId(this ClaimsPrincipal principal)
	{
		Check.NotNull(principal, "principal");
		Claim claim = principal.Claims?.FirstOrDefault((Claim c) => c.Type == AbpClaimTypes.ImpersonatorUserId);
		if (claim == null || AbpStringExtensions.IsNullOrWhiteSpace(claim.Value))
		{
			return null;
		}
		if (Guid.TryParse(claim.Value, out var result))
		{
			return result;
		}
		return null;
	}

	public static Guid? FindImpersonatorUserId(this IIdentity identity)
	{
		Check.NotNull(identity, "identity");
		Claim claim = (identity as ClaimsIdentity)?.Claims?.FirstOrDefault((Claim c) => c.Type == AbpClaimTypes.ImpersonatorUserId);
		if (claim == null || AbpStringExtensions.IsNullOrWhiteSpace(claim.Value))
		{
			return null;
		}
		if (Guid.TryParse(claim.Value, out var result))
		{
			return result;
		}
		return null;
	}

	public static ClaimsIdentity AddIfNotContains(this ClaimsIdentity claimsIdentity, Claim claim)
	{
		Check.NotNull(claimsIdentity, "claimsIdentity");
		if (!claimsIdentity.Claims.Any((Claim x) => string.Equals(x.Type, claim.Type, StringComparison.OrdinalIgnoreCase)))
		{
			claimsIdentity.AddClaim(claim);
		}
		return claimsIdentity;
	}

	public static ClaimsIdentity RemoveAll(this ClaimsIdentity claimsIdentity, string claimType)
	{
		Check.NotNull(claimsIdentity, "claimsIdentity");
		foreach (Claim item in claimsIdentity.FindAll(claimType).ToList())
		{
			claimsIdentity.RemoveClaim(item);
		}
		return claimsIdentity;
	}

	public static ClaimsIdentity AddOrReplace(this ClaimsIdentity claimsIdentity, Claim claim)
	{
		Check.NotNull(claimsIdentity, "claimsIdentity");
		foreach (Claim item in claimsIdentity.FindAll(claim.Type).ToList())
		{
			claimsIdentity.RemoveClaim(item);
		}
		claimsIdentity.AddClaim(claim);
		return claimsIdentity;
	}

	public static ClaimsPrincipal AddIdentityIfNotContains(this ClaimsPrincipal principal, ClaimsIdentity identity)
	{
		Check.NotNull(principal, "principal");
		if (!principal.Identities.Any((ClaimsIdentity x) => string.Equals(x.AuthenticationType, identity.AuthenticationType, StringComparison.OrdinalIgnoreCase)))
		{
			principal.AddIdentity(identity);
		}
		return principal;
	}

	public static string? FindSessionId(this IIdentity identity)
	{
		Check.NotNull(identity, "identity");
		Claim claim = (identity as ClaimsIdentity)?.Claims?.FirstOrDefault((Claim c) => c.Type == AbpClaimTypes.SessionId);
		if (claim == null || AbpStringExtensions.IsNullOrWhiteSpace(claim.Value))
		{
			return null;
		}
		return claim.Value;
	}

	public static string? FindSessionId(this ClaimsPrincipal principal)
	{
		Check.NotNull(principal, "principal");
		Claim claim = principal.Claims?.FirstOrDefault((Claim c) => c.Type == AbpClaimTypes.SessionId);
		if (claim == null || AbpStringExtensions.IsNullOrWhiteSpace(claim.Value))
		{
			return null;
		}
		return claim.Value;
	}
}
