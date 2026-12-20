namespace IdentityModel.OidcClient.Results;

internal class TokenResponseValidationResult : Result
{
	public virtual IdentityTokenValidationResult IdentityTokenValidationResult { get; set; }

	public TokenResponseValidationResult(string error)
	{
		Error = error;
	}

	public TokenResponseValidationResult(IdentityTokenValidationResult result)
	{
		IdentityTokenValidationResult = result;
	}
}
