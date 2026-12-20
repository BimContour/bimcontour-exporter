using System;

namespace Microsoft.IdentityModel.Tokens;

internal class SecurityTokenInvalidIssuerException : SecurityTokenValidationException
{
	public string InvalidIssuer { get; set; }

	public SecurityTokenInvalidIssuerException()
	{
	}

	public SecurityTokenInvalidIssuerException(string message)
		: base(message)
	{
	}

	public SecurityTokenInvalidIssuerException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
