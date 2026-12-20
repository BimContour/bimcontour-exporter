using System.Net.Http;
using System.Net.Http.Headers;

namespace IdentityModel.Client;

internal static class AuthorizationHeaderExtensions
{
	public static void SetBasicAuthentication(this HttpClient client, string userName, string password)
	{
		client.DefaultRequestHeaders.Authorization = new BasicAuthenticationHeaderValue(userName, password);
	}

	public static void SetBasicAuthenticationOAuth(this HttpClient client, string userName, string password)
	{
		client.DefaultRequestHeaders.Authorization = new BasicAuthenticationOAuthHeaderValue(userName, password);
	}

	public static void SetToken(this HttpClient client, string scheme, string token)
	{
		client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(scheme, token);
	}

	public static void SetBearerToken(this HttpClient client, string token)
	{
		client.SetToken("Bearer", token);
	}

	public static void SetBasicAuthentication(this HttpRequestMessage request, string userName, string password)
	{
		request.Headers.Authorization = new BasicAuthenticationHeaderValue(userName, password);
	}

	public static void SetBasicAuthenticationOAuth(this HttpRequestMessage request, string userName, string password)
	{
		request.Headers.Authorization = new BasicAuthenticationOAuthHeaderValue(userName, password);
	}

	public static void SetToken(this HttpRequestMessage request, string scheme, string token)
	{
		request.Headers.Authorization = new AuthenticationHeaderValue(scheme, token);
	}

	public static void SetBearerToken(this HttpRequestMessage request, string token)
	{
		request.SetToken("Bearer", token);
	}
}
