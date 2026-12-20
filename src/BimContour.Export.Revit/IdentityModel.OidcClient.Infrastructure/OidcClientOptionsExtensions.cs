using System.Net.Http;

namespace IdentityModel.OidcClient.Infrastructure;

internal static class OidcClientOptionsExtensions
{
	public static HttpClient CreateClient(this OidcClientOptions options)
	{
		HttpClient httpClient = ((options.BackchannelHandler == null) ? new HttpClient() : new HttpClient(options.BackchannelHandler));
		httpClient.Timeout = options.BackchannelTimeout;
		return httpClient;
	}
}
