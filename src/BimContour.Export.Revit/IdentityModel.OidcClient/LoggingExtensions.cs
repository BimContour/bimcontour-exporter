using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Claims;
using Microsoft.Extensions.Logging;

namespace IdentityModel.OidcClient;

internal static class LoggingExtensions
{
	[DebuggerStepThrough]
	public static void LogClaims(this ILogger logger, IEnumerable<Claim> claims)
	{
		foreach (Claim claim in claims)
		{
			logger.LogDebug("Claim: " + claim.Type + ": " + claim.Value);
		}
	}

	[DebuggerStepThrough]
	public static void LogClaims(this ILogger logger, ClaimsPrincipal user)
	{
		logger.LogClaims(user.Claims);
	}
}
