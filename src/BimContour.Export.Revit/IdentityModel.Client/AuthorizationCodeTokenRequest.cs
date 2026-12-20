namespace IdentityModel.Client;

internal class AuthorizationCodeTokenRequest : TokenRequest
{
	public string Code { get; set; }

	public string RedirectUri { get; set; }

	public string CodeVerifier { get; set; }
}
