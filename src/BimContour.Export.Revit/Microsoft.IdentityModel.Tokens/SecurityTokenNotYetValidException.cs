using System;

namespace Microsoft.IdentityModel.Tokens;

internal class SecurityTokenNotYetValidException : SecurityTokenValidationException
{
	public DateTime NotBefore { get; set; }

	public SecurityTokenNotYetValidException()
		: base("SecurityToken is not yet valid")
	{
	}

	public SecurityTokenNotYetValidException(string message)
		: base(message)
	{
	}

	public SecurityTokenNotYetValidException(string message, Exception inner)
		: base(message, inner)
	{
	}
}
