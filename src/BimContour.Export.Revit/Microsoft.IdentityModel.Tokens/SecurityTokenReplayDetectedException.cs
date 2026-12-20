using System;

namespace Microsoft.IdentityModel.Tokens;

internal class SecurityTokenReplayDetectedException : SecurityTokenValidationException
{
	public SecurityTokenReplayDetectedException()
		: base("SecurityToken replay detected")
	{
	}

	public SecurityTokenReplayDetectedException(string message)
		: base(message)
	{
	}

	public SecurityTokenReplayDetectedException(string message, Exception inner)
		: base(message, inner)
	{
	}
}
