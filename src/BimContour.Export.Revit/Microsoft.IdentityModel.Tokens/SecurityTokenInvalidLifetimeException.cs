using System;

namespace Microsoft.IdentityModel.Tokens;

internal class SecurityTokenInvalidLifetimeException : SecurityTokenValidationException
{
	public DateTime? NotBefore { get; set; }

	public DateTime? Expires { get; set; }

	public SecurityTokenInvalidLifetimeException()
	{
	}

	public SecurityTokenInvalidLifetimeException(string message)
		: base(message)
	{
	}

	public SecurityTokenInvalidLifetimeException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
