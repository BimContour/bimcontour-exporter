namespace IdentityModel.Client;

internal class RefreshTokenRequest : TokenRequest
{
	public string RefreshToken { get; set; }

	public string Scope { get; set; }
}
