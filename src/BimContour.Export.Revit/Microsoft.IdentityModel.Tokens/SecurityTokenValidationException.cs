using System;

namespace Microsoft.IdentityModel.Tokens;

internal class SecurityTokenValidationException : SecurityTokenException
{
	public SecurityTokenValidationException()
	{
	}

	public SecurityTokenValidationException(string message)
		: base(message)
	{
	}

	public SecurityTokenValidationException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
