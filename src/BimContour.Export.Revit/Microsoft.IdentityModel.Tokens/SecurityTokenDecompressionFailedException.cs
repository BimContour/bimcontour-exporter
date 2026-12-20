using System;

namespace Microsoft.IdentityModel.Tokens;

internal class SecurityTokenDecompressionFailedException : SecurityTokenException
{
	public SecurityTokenDecompressionFailedException()
		: base("SecurityToken decompression failed.")
	{
	}

	public SecurityTokenDecompressionFailedException(string message)
		: base(message)
	{
	}

	public SecurityTokenDecompressionFailedException(string message, Exception inner)
		: base(message, inner)
	{
	}
}
