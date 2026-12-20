using System;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;

namespace Microsoft.IdentityModel.JsonWebTokens;

internal class TokenValidationResult
{
	public ClaimsIdentity ClaimsIdentity { get; set; }

	public Exception Exception { get; set; }

	public string Issuer { get; set; }

	public bool IsValid { get; set; }

	public SecurityToken SecurityToken { get; set; }

	public TokenContext TokenContext { get; set; }

	public string TokenType { get; set; }
}
