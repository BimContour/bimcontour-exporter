using System;

namespace Microsoft.IdentityModel.Tokens;

internal class SecurityTokenCompressionFailedException : SecurityTokenException
{
	public SecurityTokenCompressionFailedException()
		: base("SecurityToken compression failed.")
	{
	}

	public SecurityTokenCompressionFailedException(string message)
		: base(message)
	{
	}

	public SecurityTokenCompressionFailedException(string message, Exception inner)
		: base(message, inner)
	{
	}
}
