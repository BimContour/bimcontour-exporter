using System.Security.Claims;

namespace IdentityModel.OidcClient.Results;

internal class IdentityTokenValidationResult : Result
{
	public ClaimsPrincipal User { get; set; }

	public string SignatureAlgorithm { get; set; }
}
