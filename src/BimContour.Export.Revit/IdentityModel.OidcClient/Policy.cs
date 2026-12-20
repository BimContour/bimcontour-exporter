using System.Collections.Generic;
using IdentityModel.Client;

namespace IdentityModel.OidcClient;

internal class Policy
{
	public DiscoveryPolicy Discovery { get; set; } = new DiscoveryPolicy();

	public bool RequireAuthorizationCodeHash { get; set; } = true;

	public bool RequireAccessTokenHash { get; set; }

	public bool RequireIdentityTokenOnRefreshTokenResponse { get; set; }

	public bool RequireIdentityTokenSignature { get; set; } = true;

	public bool ValidateTokenIssuerName { get; set; } = true;

	public ICollection<string> ValidSignatureAlgorithms { get; set; } = new HashSet<string> { "RS256", "RS384", "RS512", "PS256", "PS384", "PS512", "ES256", "PS384", "PS512" };
}
