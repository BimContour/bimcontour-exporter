using System;

namespace Microsoft.IdentityModel.Tokens;

internal class SecurityTokenExpiredException : SecurityTokenValidationException
{
	public DateTime Expires { get; set; }

	public SecurityTokenExpiredException()
		: base("SecurityToken has Expired")
	{
	}

	public SecurityTokenExpiredException(string message)
		: base(message)
	{
	}

	public SecurityTokenExpiredException(string message, Exception inner)
		: base(message, inner)
	{
	}
}
