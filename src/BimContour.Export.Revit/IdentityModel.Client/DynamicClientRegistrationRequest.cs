namespace IdentityModel.Client;

internal class DynamicClientRegistrationRequest : ProtocolRequest
{
	public string Token { get; set; }

	public DynamicClientRegistrationDocument Document { get; set; }
}
