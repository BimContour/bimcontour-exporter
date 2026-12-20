using System;

namespace Microsoft.IdentityModel.Tokens;

internal class SecurityTokenInvalidSignatureException : SecurityTokenValidationException
{
	public SecurityTokenInvalidSignatureException()
	{
	}

	public SecurityTokenInvalidSignatureException(string message)
		: base(message)
	{
	}

	public SecurityTokenInvalidSignatureException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
