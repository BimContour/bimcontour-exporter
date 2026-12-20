using System;
using System.Collections.Generic;
using IdentityModel.Internal;

namespace IdentityModel.Client;

internal sealed class StringComparisonAuthorityValidationStrategy : IAuthorityValidationStrategy
{
	private readonly StringComparison _stringComparison;

	public StringComparisonAuthorityValidationStrategy(StringComparison stringComparison = StringComparison.Ordinal)
	{
		_stringComparison = stringComparison;
	}

	public AuthorityValidationResult IsIssuerNameValid(string issuerName, string expectedAuthority)
	{
		if (string.IsNullOrWhiteSpace(issuerName))
		{
			return AuthorityValidationResult.CreateError("Issuer name is missing");
		}
		if (string.Equals(issuerName.RemoveTrailingSlash(), expectedAuthority.RemoveTrailingSlash(), _stringComparison))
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
		foreach (string allowedAuthority in allowedAuthorities)
		{
			if (endpoint.StartsWith(allowedAuthority, _stringComparison))
			{
				return AuthorityValidationResult.SuccessResult;
			}
		}
		return AuthorityValidationResult.CreateError("Endpoint belongs to different authority: " + endpoint);
	}
}
