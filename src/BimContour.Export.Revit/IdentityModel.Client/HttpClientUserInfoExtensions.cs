using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using IdentityModel.Internal;

namespace IdentityModel.Client;

internal static class HttpClientUserInfoExtensions
{
	public static async Task<UserInfoResponse> GetUserInfoAsync(this HttpMessageInvoker client, UserInfoRequest request, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (request.Token.IsMissing())
		{
			throw new ArgumentNullException("Token");
		}
		ProtocolRequest protocolRequest = request.Clone();
		protocolRequest.Method = HttpMethod.Get;
		protocolRequest.SetBearerToken(request.Token);
		protocolRequest.Prepare();
		HttpResponseMessage httpResponse;
		try
		{
			httpResponse = await client.SendAsync(protocolRequest, cancellationToken).ConfigureAwait();
		}
		catch (Exception ex)
		{
			return ProtocolResponse.FromException<UserInfoResponse>(ex);
		}
		return await ProtocolResponse.FromHttpResponseAsync<UserInfoResponse>(httpResponse).ConfigureAwait();
	}
}
