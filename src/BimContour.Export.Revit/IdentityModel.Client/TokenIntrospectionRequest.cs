namespace IdentityModel.Client;

internal class TokenIntrospectionRequest : ProtocolRequest
{
	public string Token { get; set; }

	public string TokenTypeHint { get; set; }
}
