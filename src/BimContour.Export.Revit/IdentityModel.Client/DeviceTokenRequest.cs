namespace IdentityModel.Client;

internal class DeviceTokenRequest : TokenRequest
{
	public string DeviceCode { get; set; }
}
