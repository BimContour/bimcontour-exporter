using System.Collections.Generic;

namespace IdentityModel.Client;

internal interface IAuthorityValidationStrategy
{
	AuthorityValidationResult IsIssuerNameValid(string issuerName, string expectedAuthority);

	AuthorityValidationResult IsEndpointValid(string endpoint, IEnumerable<string> expectedAuthority);
}
