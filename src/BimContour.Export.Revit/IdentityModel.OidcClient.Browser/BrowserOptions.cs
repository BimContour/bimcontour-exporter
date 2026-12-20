using System;

namespace IdentityModel.OidcClient.Browser;

internal class BrowserOptions
{
	public string StartUrl { get; }

	public string EndUrl { get; }

	public OidcClientOptions.AuthorizeResponseMode ResponseMode { get; set; }

	public DisplayMode DisplayMode { get; set; }

	public TimeSpan Timeout { get; set; } = TimeSpan.FromMinutes(5.0);

	public BrowserOptions(string startUrl, string endUrl)
	{
		StartUrl = startUrl;
		EndUrl = endUrl;
	}
}
