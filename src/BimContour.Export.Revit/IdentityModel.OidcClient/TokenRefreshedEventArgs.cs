using System;

namespace IdentityModel.OidcClient;

internal class TokenRefreshedEventArgs : EventArgs
{
	public string AccessToken { get; }

	public string RefreshToken { get; }

	public int ExpiresIn { get; }

	public TokenRefreshedEventArgs(string accessToken, string refreshToken, int expiresIn)
	{
		AccessToken = accessToken;
		RefreshToken = refreshToken;
		ExpiresIn = expiresIn;
	}
}
