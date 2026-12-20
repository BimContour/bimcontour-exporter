using System.Collections.Generic;

namespace IdentityModel.Client;

internal abstract class ClientOptions
{
	public string Address { get; set; }

	public string ClientId { get; set; }

	public string ClientSecret { get; set; }

	public ClientAssertion ClientAssertion { get; set; } = new ClientAssertion();

	public ClientCredentialStyle ClientCredentialStyle { get; set; } = ClientCredentialStyle.PostBody;

	public BasicAuthenticationHeaderStyle AuthorizationHeaderStyle { get; set; }

	public IDictionary<string, string> Parameters { get; set; } = new Dictionary<string, string>();
}
