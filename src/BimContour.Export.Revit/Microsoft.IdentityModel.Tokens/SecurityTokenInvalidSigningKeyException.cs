using System;

namespace Microsoft.IdentityModel.Tokens;

internal class SecurityTokenInvalidSigningKeyException : SecurityTokenValidationException
{
	public SecurityKey SigningKey { get; set; }

	public SecurityTokenInvalidSigningKeyException()
		: base("SecurityToken has invalid issuer signing key.")
	{
	}

	public SecurityTokenInvalidSigningKeyException(string message)
		: base(message)
	{
	}

	public SecurityTokenInvalidSigningKeyException(string message, Exception inner)
		: base(message, inner)
	{
	}
}
