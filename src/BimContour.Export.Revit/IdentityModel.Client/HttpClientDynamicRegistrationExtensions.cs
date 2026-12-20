using System;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using IdentityModel.Internal;
using Newtonsoft.Json;

namespace IdentityModel.Client;

internal static class HttpClientDynamicRegistrationExtensions
{
	public static async Task<DynamicClientRegistrationResponse> RegisterClientAsync(this HttpMessageInvoker client, DynamicClientRegistrationRequest request, CancellationToken cancellationToken = default(CancellationToken))
	{
		ProtocolRequest protocolRequest = request.Clone();
		protocolRequest.Method = HttpMethod.Post;
		protocolRequest.Content = new StringContent(JsonConvert.SerializeObject(request.Document), Encoding.UTF8, "application/json");
		protocolRequest.Prepare();
		if (request.Token.IsPresent())
		{
			protocolRequest.SetBearerToken(request.Token);
		}
		HttpResponseMessage httpResponse;
		try
		{
			httpResponse = await client.SendAsync(protocolRequest, cancellationToken).ConfigureAwait();
		}
		catch (Exception ex)
		{
			return ProtocolResponse.FromException<DynamicClientRegistrationResponse>(ex);
		}
		return await ProtocolResponse.FromHttpResponseAsync<DynamicClientRegistrationResponse>(httpResponse).ConfigureAwait();
	}
}
