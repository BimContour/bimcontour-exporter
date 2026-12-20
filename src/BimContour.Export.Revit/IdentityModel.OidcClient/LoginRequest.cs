using System.Collections.Generic;
using IdentityModel.OidcClient.Browser;

namespace IdentityModel.OidcClient;

internal class LoginRequest
{
	public DisplayMode BrowserDisplayMode { get; set; }

	public int BrowserTimeout { get; set; } = 300;

	public IDictionary<string, string> FrontChannelExtraParameters { get; set; } = new Dictionary<string, string>();

	public IDictionary<string, string> BackChannelExtraParameters { get; set; } = new Dictionary<string, string>();
}
