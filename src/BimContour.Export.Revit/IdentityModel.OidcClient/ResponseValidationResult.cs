using System.Security.Claims;
using IdentityModel.Client;

namespace IdentityModel.OidcClient;

internal class ResponseValidationResult : Result
{
	public virtual AuthorizeResponse AuthorizeResponse { get; set; }

	public virtual TokenResponse TokenResponse { get; set; }

	public virtual ClaimsPrincipal User { get; set; }

	public ResponseValidationResult()
	{
	}

	public ResponseValidationResult(string error)
	{
		Error = error;
	}
}
