using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using IdentityModel.Internal;

namespace IdentityModel.Client;

internal static class HttpClientTokenIntrospectionExtensions
{
	public static async Task<TokenIntrospectionResponse> IntrospectTokenAsync(this HttpMessageInvoker client, TokenIntrospectionRequest request, CancellationToken cancellationToken = default(CancellationToken))
	{
		ProtocolRequest protocolRequest = request.Clone();
		protocolRequest.Method = HttpMethod.Post;
		protocolRequest.Parameters.AddRequired("token", request.Token);
		protocolRequest.Parameters.AddOptional("token_type_hint", request.TokenTypeHint);
		protocolRequest.Prepare();
		HttpResponseMessage httpResponse;
		try
		{
			httpResponse = await client.SendAsync(protocolRequest, cancellationToken).ConfigureAwait();
		}
		catch (Exception ex)
		{
			return ProtocolResponse.FromException<TokenIntrospectionResponse>(ex);
		}
		return await ProtocolResponse.FromHttpResponseAsync<TokenIntrospectionResponse>(httpResponse).ConfigureAwait();
	}
}
