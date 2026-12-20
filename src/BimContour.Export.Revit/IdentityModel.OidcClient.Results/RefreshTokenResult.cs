using System;

namespace IdentityModel.OidcClient.Results;

internal class RefreshTokenResult : Result
{
	public virtual string IdentityToken { get; internal set; }

	public virtual string AccessToken { get; internal set; }

	public virtual string RefreshToken { get; internal set; }

	public virtual int ExpiresIn { get; internal set; }

	public virtual DateTime AccessTokenExpiration { get; internal set; }
}
