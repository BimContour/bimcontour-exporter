using System;

namespace Microsoft.IdentityModel.Tokens;

internal class SecurityTokenException : Exception
{
	public SecurityTokenException()
	{
	}

	public SecurityTokenException(string message)
		: base(message)
	{
	}

	public SecurityTokenException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
