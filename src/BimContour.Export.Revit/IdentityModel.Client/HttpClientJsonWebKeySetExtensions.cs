using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using IdentityModel.Internal;

namespace IdentityModel.Client;

internal static class HttpClientJsonWebKeySetExtensions
{
	public static async Task<JsonWebKeySetResponse> GetJsonWebKeySetAsync(this HttpMessageInvoker client, string address = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		return await client.GetJsonWebKeySetAsync(new JsonWebKeySetRequest
		{
			Address = address
		}, cancellationToken).ConfigureAwait();
	}

	public static async Task<JsonWebKeySetResponse> GetJsonWebKeySetAsync(this HttpMessageInvoker client, JsonWebKeySetRequest request, CancellationToken cancellationToken = default(CancellationToken))
	{
		ProtocolRequest clone = request.Clone();
		clone.Method = HttpMethod.Get;
		clone.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/jwk-set+json"));
		clone.Prepare();
		HttpResponseMessage response;
		try
		{
			response = await client.SendAsync(clone, cancellationToken).ConfigureAwait();
			if (response.Content != null)
			{
				await response.Content.ReadAsStringAsync().ConfigureAwait();
			}
			if (!response.IsSuccessStatusCode)
			{
				return await ProtocolResponse.FromHttpResponseAsync<JsonWebKeySetResponse>(response, "Error connecting to " + clone.RequestUri.AbsoluteUri + ": " + response.ReasonPhrase).ConfigureAwait();
			}
		}
		catch (Exception ex)
		{
			return ProtocolResponse.FromException<JsonWebKeySetResponse>(ex, "Error connecting to " + clone.RequestUri.AbsoluteUri + ". " + ex.Message + ".");
		}
		return await ProtocolResponse.FromHttpResponseAsync<JsonWebKeySetResponse>(response).ConfigureAwait();
	}
}
