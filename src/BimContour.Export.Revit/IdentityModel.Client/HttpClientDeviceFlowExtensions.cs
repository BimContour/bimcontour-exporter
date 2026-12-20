using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using IdentityModel.Internal;

namespace IdentityModel.Client;

internal static class HttpClientDeviceFlowExtensions
{
	public static async Task<DeviceAuthorizationResponse> RequestDeviceAuthorizationAsync(this HttpMessageInvoker client, DeviceAuthorizationRequest request, CancellationToken cancellationToken = default(CancellationToken))
	{
		ProtocolRequest protocolRequest = request.Clone();
		protocolRequest.Parameters.AddOptional("scope", request.Scope);
		protocolRequest.Method = HttpMethod.Post;
		protocolRequest.Prepare();
		HttpResponseMessage httpResponse;
		try
		{
			httpResponse = await client.SendAsync(protocolRequest, cancellationToken).ConfigureAwait();
		}
		catch (Exception ex)
		{
			return ProtocolResponse.FromException<DeviceAuthorizationResponse>(ex);
		}
		return await ProtocolResponse.FromHttpResponseAsync<DeviceAuthorizationResponse>(httpResponse).ConfigureAwait();
	}
}
