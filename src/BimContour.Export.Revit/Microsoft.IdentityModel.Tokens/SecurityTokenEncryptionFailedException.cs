using System;

namespace Microsoft.IdentityModel.Tokens;

internal class SecurityTokenEncryptionFailedException : SecurityTokenException
{
	public SecurityTokenEncryptionFailedException()
	{
	}

	public SecurityTokenEncryptionFailedException(string message)
		: base(message)
	{
	}

	public SecurityTokenEncryptionFailedException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
