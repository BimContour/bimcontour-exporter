using System;

namespace Microsoft.IdentityModel.Tokens;

internal class SecurityTokenSignatureKeyNotFoundException : SecurityTokenInvalidSignatureException
{
	public SecurityTokenSignatureKeyNotFoundException()
	{
	}

	public SecurityTokenSignatureKeyNotFoundException(string message)
		: base(message)
	{
	}

	public SecurityTokenSignatureKeyNotFoundException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
