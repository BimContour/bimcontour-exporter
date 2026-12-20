using System;
using System.Collections.Generic;
using IdentityModel.Internal;

namespace IdentityModel.Client;

internal sealed class AuthorityUrlValidationStrategy : IAuthorityValidationStrategy
{
	public AuthorityValidationResult IsIssuerNameValid(string issuerName, string expectedAuthority)
	{
		if (!Uri.TryCreate(expectedAuthority.RemoveTrailingSlash(), UriKind.Absolute, out var result))
		{
			throw new ArgumentOutOfRangeException("Authority must be a valid URL.", "expectedAuthority");
		}
		if (string.IsNullOrWhiteSpace(issuerName))
		{
			return AuthorityValidationResult.CreateError("Issuer name is missing");
		}
		if (!Uri.TryCreate(issuerName.RemoveTrailingSlash(), UriKind.Absolute, out var result2))
		{
			return AuthorityValidationResult.CreateError("Issuer name is not a valid URL");
		}
		if (result.Equals(result2))
		{
			return AuthorityValidationResult.SuccessResult;
		}
		return AuthorityValidationResult.CreateError("Issuer name does not match authority: " + issuerName);
	}

	public AuthorityValidationResult IsEndpointValid(string endpoint, IEnumerable<string> allowedAuthorities)
	{
		if (string.IsNullOrEmpty(endpoint))
		{
			return AuthorityValidationResult.CreateError("endpoint is empty");
		}
		if (!Uri.TryCreate(endpoint.RemoveTrailingSlash(), UriKind.Absolute, out var result))
		{
			return AuthorityValidationResult.CreateError("Endpoint is not a valid URL");
		}
		foreach (string allowedAuthority in allowedAuthorities)
		{
			if (!Uri.TryCreate(allowedAuthority.RemoveTrailingSlash(), UriKind.Absolute, out var result2))
			{
				throw new ArgumentOutOfRangeException("Authority must be a URL.", "allowedAuthorities");
			}
			string value = result2.ToString();
			if (result.ToString().StartsWith(value, StringComparison.Ordinal))
			{
				return AuthorityValidationResult.SuccessResult;
			}
		}
		return AuthorityValidationResult.CreateError("Endpoint belongs to different authority: " + endpoint);
	}
}
