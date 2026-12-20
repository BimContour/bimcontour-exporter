using System;

namespace Microsoft.IdentityModel.Tokens;

internal class SecurityTokenKeyWrapException : SecurityTokenException
{
	public SecurityTokenKeyWrapException()
	{
	}

	public SecurityTokenKeyWrapException(string message)
		: base(message)
	{
	}

	public SecurityTokenKeyWrapException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
