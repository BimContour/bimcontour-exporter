using System;
using Volo.Abp.Security.Claims;

namespace Volo.Abp.Users;

internal static class CurrentUserExtensions
{
	public static string? FindClaimValue(this ICurrentUser currentUser, string claimType)
	{
		return currentUser.FindClaim(claimType)?.Value;
	}

	public static T FindClaimValue<T>(this ICurrentUser currentUser, string claimType) where T : struct
	{
		return currentUser.FindClaimValue(claimType)?.To<T>() ?? default(T);
	}

	public static Guid GetId(this ICurrentUser currentUser)
	{
		return currentUser.Id.Value;
	}

	public static Guid? FindImpersonatorTenantId(this ICurrentUser currentUser)
	{
		string text = currentUser.FindClaimValue(AbpClaimTypes.ImpersonatorTenantId);
		if (AbpStringExtensions.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		if (Guid.TryParse(text, out var result))
		{
			return result;
		}
		return null;
	}

	public static Guid? FindImpersonatorUserId(this ICurrentUser currentUser)
	{
		string text = currentUser.FindClaimValue(AbpClaimTypes.ImpersonatorUserId);
		if (AbpStringExtensions.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		if (Guid.TryParse(text, out var result))
		{
			return result;
		}
		return null;
	}

	public static string? FindImpersonatorTenantName(this ICurrentUser currentUser)
	{
		return currentUser.FindClaimValue(AbpClaimTypes.ImpersonatorTenantName);
	}

	public static string? FindImpersonatorUserName(this ICurrentUser currentUser)
	{
		return currentUser.FindClaimValue(AbpClaimTypes.ImpersonatorUserName);
	}

	public static string GetSessionId(this ICurrentUser currentUser)
	{
		return currentUser.FindSessionId();
	}

	public static string? FindSessionId(this ICurrentUser currentUser)
	{
		return currentUser.FindClaimValue(AbpClaimTypes.SessionId);
	}
}
