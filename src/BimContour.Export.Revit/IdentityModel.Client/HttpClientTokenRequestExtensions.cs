using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using IdentityModel.Internal;

namespace IdentityModel.Client;

internal static class HttpClientTokenRequestExtensions
{
	public static async Task<TokenResponse> RequestClientCredentialsTokenAsync(this HttpMessageInvoker client, ClientCredentialsTokenRequest request, CancellationToken cancellationToken = default(CancellationToken))
	{
		ProtocolRequest protocolRequest = request.Clone();
		protocolRequest.Parameters.AddRequired("grant_type", "client_credentials");
		protocolRequest.Parameters.AddOptional("scope", request.Scope);
		return await client.RequestTokenAsync(protocolRequest, cancellationToken).ConfigureAwait();
	}

	public static async Task<TokenResponse> RequestDeviceTokenAsync(this HttpMessageInvoker client, DeviceTokenRequest request, CancellationToken cancellationToken = default(CancellationToken))
	{
		ProtocolRequest protocolRequest = request.Clone();
		protocolRequest.Parameters.AddRequired("grant_type", "urn:ietf:params:oauth:grant-type:device_code");
		protocolRequest.Parameters.AddRequired("device_code", request.DeviceCode);
		return await client.RequestTokenAsync(protocolRequest, cancellationToken).ConfigureAwait();
	}

	public static async Task<TokenResponse> RequestPasswordTokenAsync(this HttpMessageInvoker client, PasswordTokenRequest request, CancellationToken cancellationToken = default(CancellationToken))
	{
		ProtocolRequest protocolRequest = request.Clone();
		protocolRequest.Parameters.AddRequired("grant_type", "password");
		protocolRequest.Parameters.AddRequired("username", request.UserName);
		protocolRequest.Parameters.AddRequired("password", request.Password, allowEmpty: true);
		protocolRequest.Parameters.AddOptional("scope", request.Scope);
		return await client.RequestTokenAsync(protocolRequest, cancellationToken).ConfigureAwait();
	}

	public static async Task<TokenResponse> RequestAuthorizationCodeTokenAsync(this HttpMessageInvoker client, AuthorizationCodeTokenRequest request, CancellationToken cancellationToken = default(CancellationToken))
	{
		ProtocolRequest protocolRequest = request.Clone();
		protocolRequest.Parameters.AddRequired("grant_type", "authorization_code");
		protocolRequest.Parameters.AddRequired("code", request.Code);
		protocolRequest.Parameters.AddRequired("redirect_uri", request.RedirectUri);
		protocolRequest.Parameters.AddOptional("code_verifier", request.CodeVerifier);
		return await client.RequestTokenAsync(protocolRequest, cancellationToken).ConfigureAwait();
	}

	public static async Task<TokenResponse> RequestRefreshTokenAsync(this HttpMessageInvoker client, RefreshTokenRequest request, CancellationToken cancellationToken = default(CancellationToken))
	{
		ProtocolRequest protocolRequest = request.Clone();
		protocolRequest.Parameters.AddRequired("grant_type", "refresh_token");
		protocolRequest.Parameters.AddRequired("refresh_token", request.RefreshToken);
		protocolRequest.Parameters.AddOptional("scope", request.Scope);
		return await client.RequestTokenAsync(protocolRequest, cancellationToken).ConfigureAwait();
	}

	public static async Task<TokenResponse> RequestTokenAsync(this HttpMessageInvoker client, TokenRequest request, CancellationToken cancellationToken = default(CancellationToken))
	{
		ProtocolRequest protocolRequest = request.Clone();
		if (!protocolRequest.Parameters.ContainsKey("grant_type"))
		{
			protocolRequest.Parameters.AddRequired("grant_type", request.GrantType);
		}
		return await client.RequestTokenAsync(protocolRequest, cancellationToken).ConfigureAwait();
	}

	public static async Task<TokenResponse> RequestTokenRawAsync(this HttpMessageInvoker client, string address, IDictionary<string, string> parameters, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		TokenRequest request = new TokenRequest
		{
			Address = address,
			Parameters = parameters
		};
		return await client.RequestTokenAsync(request, cancellationToken).ConfigureAwait();
	}

	internal static async Task<TokenResponse> RequestTokenAsync(this HttpMessageInvoker client, ProtocolRequest request, CancellationToken cancellationToken = default(CancellationToken))
	{
		request.Prepare();
		request.Method = HttpMethod.Post;
		HttpResponseMessage httpResponse;
		try
		{
			httpResponse = await client.SendAsync(request, cancellationToken).ConfigureAwait();
		}
		catch (Exception ex)
		{
			return ProtocolResponse.FromException<TokenResponse>(ex);
		}
		return await ProtocolResponse.FromHttpResponseAsync<TokenResponse>(httpResponse).ConfigureAwait();
	}
}
