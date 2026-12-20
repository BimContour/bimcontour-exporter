namespace IdentityModel.Client;

internal class ClientCredentialsTokenRequest : TokenRequest
{
	public string Scope { get; set; }
}
