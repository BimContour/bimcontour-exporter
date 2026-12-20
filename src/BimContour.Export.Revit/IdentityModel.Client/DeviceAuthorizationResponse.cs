namespace IdentityModel.Client;

internal class DeviceAuthorizationResponse : ProtocolResponse
{
	public string DeviceCode => Json.TryGetString("device_code");

	public string UserCode => Json.TryGetString("user_code");

	public string VerificationUri => Json.TryGetString("verification_uri");

	public string VerificationUriComplete => Json.TryGetString("verification_uri_complete");

	public int? ExpiresIn => Json.TryGetInt("expires_in");

	public int Interval => Json.TryGetInt("interval") ?? 5;

	public string ErrorDescription => Json.TryGetString("error_description");
}
