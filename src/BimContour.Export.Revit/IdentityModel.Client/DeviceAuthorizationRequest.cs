namespace IdentityModel.Client;

internal class DeviceAuthorizationRequest : ProtocolRequest
{
	public string Scope { get; set; }
}
