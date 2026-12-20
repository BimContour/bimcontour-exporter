using System;

namespace Microsoft.IdentityModel.Tokens;

internal class SecurityTokenDecryptionFailedException : SecurityTokenException
{
	public SecurityTokenDecryptionFailedException()
	{
	}

	public SecurityTokenDecryptionFailedException(string message)
		: base(message)
	{
	}

	public SecurityTokenDecryptionFailedException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
