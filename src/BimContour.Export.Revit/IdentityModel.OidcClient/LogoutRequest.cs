using IdentityModel.OidcClient.Browser;

namespace IdentityModel.OidcClient;

internal class LogoutRequest
{
	public DisplayMode BrowserDisplayMode { get; set; }

	public int BrowserTimeout { get; set; } = 300;

	public string IdTokenHint { get; set; }
}
