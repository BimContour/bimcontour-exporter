using System;

namespace Microsoft.IdentityModel.Tokens;

internal class SecurityTokenNoExpirationException : SecurityTokenValidationException
{
	public SecurityTokenNoExpirationException()
	{
	}

	public SecurityTokenNoExpirationException(string message)
		: base(message)
	{
	}

	public SecurityTokenNoExpirationException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
