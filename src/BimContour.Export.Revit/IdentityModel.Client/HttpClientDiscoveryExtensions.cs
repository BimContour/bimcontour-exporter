using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using IdentityModel.Internal;

namespace IdentityModel.Client;

internal static class HttpClientDiscoveryExtensions
{
	public static async Task<DiscoveryDocumentResponse> GetDiscoveryDocumentAsync(this HttpClient client, string address = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		return await client.GetDiscoveryDocumentAsync(new DiscoveryDocumentRequest
		{
			Address = address
		}, cancellationToken).ConfigureAwait();
	}

	public static async Task<DiscoveryDocumentResponse> GetDiscoveryDocumentAsync(this HttpMessageInvoker client, DiscoveryDocumentRequest request, CancellationToken cancellationToken = default(CancellationToken))
	{
		string input;
		if (request.Address.IsPresent())
		{
			input = request.Address;
		}
		else
		{
			if (!(client is HttpClient))
			{
				throw new ArgumentException("An address is required.");
			}
			input = ((HttpClient)client).BaseAddress.AbsoluteUri;
		}
		DiscoveryEndpoint discoveryEndpoint = DiscoveryEndpoint.ParseUrl(input);
		string authority = discoveryEndpoint.Authority;
		string url = discoveryEndpoint.Url;
		if (request.Policy.Authority.IsMissing())
		{
			request.Policy.Authority = authority;
		}
		string jwkUrl = "";
		if (!DiscoveryEndpoint.IsSecureScheme(new Uri(url), request.Policy))
		{
			return ProtocolResponse.FromException<DiscoveryDocumentResponse>(new InvalidOperationException("HTTPS required"), "Error connecting to " + url + ". HTTPS required.");
		}
		try
		{
			ProtocolRequest protocolRequest = request.Clone();
			protocolRequest.Method = HttpMethod.Get;
			protocolRequest.Prepare();
			protocolRequest.RequestUri = new Uri(url);
			HttpResponseMessage response = await client.SendAsync(protocolRequest, cancellationToken).ConfigureAwait();
			if (response.Content != null)
			{
				await response.Content.ReadAsStringAsync().ConfigureAwait();
			}
			if (!response.IsSuccessStatusCode)
			{
				return await ProtocolResponse.FromHttpResponseAsync<DiscoveryDocumentResponse>(response, "Error connecting to " + url + ": " + response.ReasonPhrase).ConfigureAwait();
			}
			DiscoveryDocumentResponse disco = await ProtocolResponse.FromHttpResponseAsync<DiscoveryDocumentResponse>(response, request.Policy).ConfigureAwait();
			if (disco.IsError)
			{
				return disco;
			}
			try
			{
				jwkUrl = disco.JwksUri;
				if (jwkUrl != null)
				{
					JsonWebKeySetRequest jsonWebKeySetRequest = request.Clone<JsonWebKeySetRequest>();
					jsonWebKeySetRequest.Method = HttpMethod.Get;
					jsonWebKeySetRequest.Address = jwkUrl;
					jsonWebKeySetRequest.Prepare();
					JsonWebKeySetResponse jsonWebKeySetResponse = await client.GetJsonWebKeySetAsync(jsonWebKeySetRequest, cancellationToken).ConfigureAwait();
					if (jsonWebKeySetResponse.IsError)
					{
						return await ProtocolResponse.FromHttpResponseAsync<DiscoveryDocumentResponse>(jsonWebKeySetResponse.HttpResponse, "Error connecting to " + jwkUrl + ": " + jsonWebKeySetResponse.HttpErrorReason).ConfigureAwait();
					}
					disco.KeySet = jsonWebKeySetResponse.KeySet;
				}
				return disco;
			}
			catch (Exception ex)
			{
				return ProtocolResponse.FromException<DiscoveryDocumentResponse>(ex, "Error connecting to " + jwkUrl + ". " + ex.Message + ".");
			}
		}
		catch (Exception ex2)
		{
			return ProtocolResponse.FromException<DiscoveryDocumentResponse>(ex2, "Error connecting to " + url + ". " + ex2.Message + ".");
		}
	}
}
