using System;

namespace Microsoft.IdentityModel.Tokens;

internal class SecurityTokenInvalidAudienceException : SecurityTokenValidationException
{
	public string InvalidAudience { get; set; }

	public SecurityTokenInvalidAudienceException()
	{
	}

	public SecurityTokenInvalidAudienceException(string message)
		: base(message)
	{
	}

	public SecurityTokenInvalidAudienceException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
