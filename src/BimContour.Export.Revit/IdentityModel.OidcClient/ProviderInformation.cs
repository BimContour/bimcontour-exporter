using System.Collections.Generic;
using IdentityModel.Jwk;

namespace IdentityModel.OidcClient;

internal class ProviderInformation
{
	public string IssuerName { get; set; }

	public JsonWebKeySet KeySet { get; set; }

	public string TokenEndpoint { get; set; }

	public string AuthorizeEndpoint { get; set; }

	public string EndSessionEndpoint { get; set; }

	public string UserInfoEndpoint { get; set; }

	public IEnumerable<string> TokenEndPointAuthenticationMethods { get; set; } = new string[0];

	public bool SupportsUserInfo => UserInfoEndpoint.IsPresent();

	public bool SupportsEndSession => EndSessionEndpoint.IsPresent();
}
