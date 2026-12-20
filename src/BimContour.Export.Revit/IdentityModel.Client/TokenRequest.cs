namespace IdentityModel.Client;

internal class TokenRequest : ProtocolRequest
{
	public string GrantType { get; set; }
}
