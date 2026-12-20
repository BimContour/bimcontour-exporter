using System;

namespace Microsoft.IdentityModel.Tokens;

internal class SecurityTokenReplayAddFailedException : SecurityTokenValidationException
{
	public SecurityTokenReplayAddFailedException()
	{
	}

	public SecurityTokenReplayAddFailedException(string message)
		: base(message)
	{
	}

	public SecurityTokenReplayAddFailedException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
