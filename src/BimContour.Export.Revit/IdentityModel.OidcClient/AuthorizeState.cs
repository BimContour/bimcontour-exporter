namespace IdentityModel.OidcClient;

internal class AuthorizeState
{
	public string StartUrl { get; set; }

	public string Nonce { get; set; }

	public string State { get; set; }

	public string CodeVerifier { get; set; }

	public string RedirectUri { get; set; }
}
