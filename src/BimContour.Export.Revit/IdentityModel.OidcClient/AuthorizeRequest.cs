using System.Collections.Generic;
using IdentityModel.OidcClient.Browser;

namespace IdentityModel.OidcClient;

internal class AuthorizeRequest
{
	public IDictionary<string, string> ExtraParameters = new Dictionary<string, string>();

	public DisplayMode DisplayMode { get; set; }

	public int Timeout { get; set; } = 300;
}
