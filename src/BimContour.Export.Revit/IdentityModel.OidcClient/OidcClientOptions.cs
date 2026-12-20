using System;
using System.Collections.Generic;
using System.Net.Http;
using IdentityModel.Client;
using IdentityModel.OidcClient.Browser;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace IdentityModel.OidcClient;

internal class OidcClientOptions
{
	public enum AuthenticationFlow
	{
		AuthorizationCode,
		Hybrid
	}

	public enum AuthorizeResponseMode
	{
		FormPost,
		Redirect
	}

	public string Authority { get; set; }

	public ProviderInformation ProviderInformation { get; set; }

	public string ClientId { get; set; }

	public string ClientSecret { get; set; }

	public string Scope { get; set; }

	public string RedirectUri { get; set; }

	public string PostLogoutRedirectUri { get; set; }

	[JsonIgnore]
	public IBrowser Browser { get; set; }

	public TimeSpan BrowserTimeout { get; set; }

	public TimeSpan ClockSkew { get; set; } = TimeSpan.FromMinutes(5.0);

	public bool RefreshDiscoveryDocumentForLogin { get; set; } = true;

	public bool RefreshDiscoveryOnSignatureFailure { get; set; }

	public AuthorizeResponseMode ResponseMode { get; set; } = AuthorizeResponseMode.Redirect;

	public bool LoadProfile { get; set; } = true;

	public bool FilterClaims { get; set; } = true;

	public AuthenticationFlow Flow { get; set; }

	[JsonIgnore]
	public HttpMessageHandler RefreshTokenInnerHttpHandler { get; set; }

	[JsonIgnore]
	public HttpMessageHandler BackchannelHandler { get; set; }

	public TimeSpan BackchannelTimeout { get; set; } = TimeSpan.FromSeconds(30.0);

	public ClientCredentialStyle TokenClientCredentialStyle { get; set; } = ClientCredentialStyle.PostBody;

	public Policy Policy { get; set; } = new Policy();

	[JsonIgnore]
	public ILoggerFactory LoggerFactory { get; } = new LoggerFactory();

	public ICollection<string> FilteredClaims { get; set; } = new HashSet<string> { "iss", "exp", "nbf", "aud", "nonce", "iat", "auth_time", "c_hash", "at_hash" };
}
