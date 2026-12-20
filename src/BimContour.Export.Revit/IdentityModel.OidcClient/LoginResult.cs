using System;
using System.Net.Http;
using System.Security.Claims;
using IdentityModel.Client;

namespace IdentityModel.OidcClient;

internal class LoginResult : Result
{
	public virtual ClaimsPrincipal User { get; internal set; }

	public virtual string AccessToken { get; internal set; }

	public virtual string IdentityToken { get; internal set; }

	public virtual string RefreshToken { get; internal set; }

	public virtual DateTime AccessTokenExpiration { get; internal set; }

	public virtual DateTime AuthenticationTime { get; internal set; }

	public virtual DelegatingHandler RefreshTokenHandler { get; internal set; }

	public TokenResponse TokenResponse { get; internal set; }

	public LoginResult()
	{
	}

	public LoginResult(string error)
	{
		Error = error;
	}
}
