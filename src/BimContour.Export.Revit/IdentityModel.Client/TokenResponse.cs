namespace IdentityModel.Client;

internal class TokenResponse : ProtocolResponse
{
	public string AccessToken => TryGet("access_token");

	public string IdentityToken => TryGet("id_token");

	public string TokenType => TryGet("token_type");

	public string RefreshToken => TryGet("refresh_token");

	public string ErrorDescription => TryGet("error_description");

	public int ExpiresIn
	{
		get
		{
			string text = TryGet("expires_in");
			if (text != null && int.TryParse(text, out var result))
			{
				return result;
			}
			return 0;
		}
	}
}
