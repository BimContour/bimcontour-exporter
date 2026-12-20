using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace IdentityModel.Client;

internal class TokenClient
{
	private readonly Func<HttpMessageInvoker> _client;

	private readonly TokenClientOptions _options;

	public TokenClient(HttpMessageInvoker client, TokenClientOptions options)
		: this(() => client, options)
	{
	}

	public TokenClient(Func<HttpMessageInvoker> client, TokenClientOptions options)
	{
		_client = client ?? throw new ArgumentNullException("client");
		_options = options ?? throw new ArgumentNullException("options");
	}

	internal void ApplyRequestParameters(TokenRequest request, IDictionary<string, string> parameters)
	{
		request.Address = _options.Address;
		request.ClientId = _options.ClientId;
		request.ClientSecret = _options.ClientSecret;
		request.ClientAssertion = _options.ClientAssertion;
		request.ClientCredentialStyle = _options.ClientCredentialStyle;
		request.AuthorizationHeaderStyle = _options.AuthorizationHeaderStyle;
		request.Parameters = _options.Parameters;
		if (parameters == null)
		{
			return;
		}
		foreach (KeyValuePair<string, string> parameter in parameters)
		{
			request.Parameters.Add(parameter);
		}
	}

	public Task<TokenResponse> RequestClientCredentialsTokenAsync(string scope = null, IDictionary<string, string> parameters = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		ClientCredentialsTokenRequest request = new ClientCredentialsTokenRequest
		{
			Scope = scope
		};
		ApplyRequestParameters(request, parameters);
		return _client().RequestClientCredentialsTokenAsync(request, cancellationToken);
	}

	public Task<TokenResponse> RequestDeviceTokenAsync(string deviceCode, IDictionary<string, string> parameters = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		DeviceTokenRequest request = new DeviceTokenRequest
		{
			DeviceCode = deviceCode
		};
		ApplyRequestParameters(request, parameters);
		return _client().RequestDeviceTokenAsync(request, cancellationToken);
	}

	public Task<TokenResponse> RequestPasswordTokenAsync(string userName, string password = null, string scope = null, IDictionary<string, string> parameters = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		PasswordTokenRequest request = new PasswordTokenRequest
		{
			UserName = userName,
			Password = password,
			Scope = scope
		};
		ApplyRequestParameters(request, parameters);
		return _client().RequestPasswordTokenAsync(request, cancellationToken);
	}

	public Task<TokenResponse> RequestAuthorizationCodeTokenAsync(string code, string redirectUri, string codeVerifier = null, IDictionary<string, string> parameters = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		AuthorizationCodeTokenRequest request = new AuthorizationCodeTokenRequest
		{
			Code = code,
			RedirectUri = redirectUri,
			CodeVerifier = codeVerifier
		};
		ApplyRequestParameters(request, parameters);
		return _client().RequestAuthorizationCodeTokenAsync(request, cancellationToken);
	}

	public Task<TokenResponse> RequestRefreshTokenAsync(string refreshToken, string scope = null, IDictionary<string, string> parameters = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		RefreshTokenRequest request = new RefreshTokenRequest
		{
			RefreshToken = refreshToken,
			Scope = scope
		};
		ApplyRequestParameters(request, parameters);
		return _client().RequestRefreshTokenAsync(request, cancellationToken);
	}

	public Task<TokenResponse> RequestTokenAsync(string grantType, IDictionary<string, string> parameters = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		TokenRequest request = new TokenRequest
		{
			GrantType = grantType
		};
		ApplyRequestParameters(request, parameters);
		return _client().RequestTokenAsync(request, cancellationToken);
	}
}
