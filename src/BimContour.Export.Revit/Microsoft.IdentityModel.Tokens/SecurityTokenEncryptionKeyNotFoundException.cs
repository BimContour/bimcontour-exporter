using System;

namespace Microsoft.IdentityModel.Tokens;

internal class SecurityTokenEncryptionKeyNotFoundException : SecurityTokenDecryptionFailedException
{
	public SecurityTokenEncryptionKeyNotFoundException()
	{
	}

	public SecurityTokenEncryptionKeyNotFoundException(string message)
		: base(message)
	{
	}

	public SecurityTokenEncryptionKeyNotFoundException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
