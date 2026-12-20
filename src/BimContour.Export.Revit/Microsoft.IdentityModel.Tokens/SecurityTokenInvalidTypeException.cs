using System;

namespace Microsoft.IdentityModel.Tokens;

internal class SecurityTokenInvalidTypeException : SecurityTokenValidationException
{
	public string InvalidType { get; set; }

	public SecurityTokenInvalidTypeException()
	{
	}

	public SecurityTokenInvalidTypeException(string message)
		: base(message)
	{
	}

	public SecurityTokenInvalidTypeException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
