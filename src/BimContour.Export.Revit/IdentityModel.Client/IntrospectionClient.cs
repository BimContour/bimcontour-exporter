using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace IdentityModel.Client;

internal class IntrospectionClient
{
	private readonly Func<HttpMessageInvoker> _client;

	private readonly IntrospectionClientOptions _options;

	public IntrospectionClient(HttpMessageInvoker client, IntrospectionClientOptions options)
		: this(() => client, options)
	{
	}

	public IntrospectionClient(Func<HttpMessageInvoker> client, IntrospectionClientOptions options)
	{
		_client = client ?? throw new ArgumentNullException("client");
		_options = options ?? throw new ArgumentNullException("options");
	}

	internal void ApplyRequestParameters(TokenIntrospectionRequest request, IDictionary<string, string> parameters)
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

	public Task<TokenIntrospectionResponse> Introspect(string token, string tokenTypeHint = null, IDictionary<string, string> parameters = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		TokenIntrospectionRequest request = new TokenIntrospectionRequest
		{
			Token = token,
			TokenTypeHint = tokenTypeHint
		};
		ApplyRequestParameters(request, parameters);
		return _client().IntrospectTokenAsync(request, cancellationToken);
	}
}
