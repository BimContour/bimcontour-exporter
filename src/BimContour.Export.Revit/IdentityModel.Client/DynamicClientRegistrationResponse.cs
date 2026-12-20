namespace IdentityModel.Client;

internal class DynamicClientRegistrationResponse : ProtocolResponse
{
	public string ErrorDescription => Json.TryGetString("error_description");

	public string ClientId => Json.TryGetString("client_id");

	public string ClientSecret => Json.TryGetString("client_secret");

	public string RegistrationAccessToken => Json.TryGetString("registration_access_token");

	public string RegistrationClientUri => Json.TryGetString("registration_client_uri");

	public int? ClientIdIssuedAt => Json.TryGetInt("client_id_issued_at");

	public int? ClientSecretExpiresAt => Json.TryGetInt("client_secret_expires_at");
}
