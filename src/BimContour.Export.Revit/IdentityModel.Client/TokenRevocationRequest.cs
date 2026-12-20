namespace IdentityModel.Client;

internal class TokenRevocationRequest : ProtocolRequest
{
	public string Token { get; set; }

	public string TokenTypeHint { get; set; }
}
