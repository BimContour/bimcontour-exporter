using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using IdentityModel.Client;
using IdentityModel.OidcClient.Browser;
using IdentityModel.OidcClient.Infrastructure;
using IdentityModel.OidcClient.Results;
using Microsoft.Extensions.Logging;

namespace IdentityModel.OidcClient;

internal class AuthorizeClient
{
	private readonly CryptoHelper _crypto;

	private readonly ILogger<AuthorizeClient> _logger;

	private readonly OidcClientOptions _options;

	public AuthorizeClient(OidcClientOptions options)
	{
		_options = options;
		_logger = options.LoggerFactory.CreateLogger<AuthorizeClient>();
		_crypto = new CryptoHelper(options);
	}

	public async Task<AuthorizeResult> AuthorizeAsync(AuthorizeRequest request, CancellationToken cancellationToken = default(CancellationToken))
	{
		_logger.LogTrace("AuthorizeAsync");
		if (_options.Browser == null)
		{
			throw new InvalidOperationException("No browser configured.");
		}
		AuthorizeResult result = new AuthorizeResult
		{
			State = CreateAuthorizeState(request.ExtraParameters)
		};
		BrowserOptions browserOptions = new BrowserOptions(result.State.StartUrl, _options.RedirectUri)
		{
			Timeout = TimeSpan.FromSeconds(request.Timeout),
			DisplayMode = request.DisplayMode
		};
		if (_options.ResponseMode == OidcClientOptions.AuthorizeResponseMode.FormPost)
		{
			browserOptions.ResponseMode = OidcClientOptions.AuthorizeResponseMode.FormPost;
		}
		else
		{
			browserOptions.ResponseMode = OidcClientOptions.AuthorizeResponseMode.Redirect;
		}
		BrowserResult browserResult = await _options.Browser.InvokeAsync(browserOptions, cancellationToken);
		if (browserResult.ResultType == BrowserResultType.Success)
		{
			result.Data = browserResult.Response;
			return result;
		}
		result.Error = browserResult.Error ?? browserResult.ResultType.ToString();
		return result;
	}

	public async Task<BrowserResult> EndSessionAsync(LogoutRequest request, CancellationToken cancellationToken = default(CancellationToken))
	{
		string endSessionEndpoint = _options.ProviderInformation.EndSessionEndpoint;
		if (endSessionEndpoint.IsMissing())
		{
			throw new InvalidOperationException("Discovery document has no end session endpoint");
		}
		BrowserOptions options = new BrowserOptions(CreateEndSessionUrl(endSessionEndpoint, request), _options.PostLogoutRedirectUri ?? string.Empty)
		{
			Timeout = TimeSpan.FromSeconds(request.BrowserTimeout),
			DisplayMode = request.BrowserDisplayMode
		};
		return await _options.Browser.InvokeAsync(options, cancellationToken);
	}

	public AuthorizeState CreateAuthorizeState(IDictionary<string, string> extraParameters = null)
	{
		_logger.LogTrace("CreateAuthorizeStateAsync");
		CryptoHelper.Pkce pkce = _crypto.CreatePkceData();
		AuthorizeState authorizeState = new AuthorizeState
		{
			Nonce = _crypto.CreateNonce(),
			State = _crypto.CreateState(),
			RedirectUri = _options.RedirectUri,
			CodeVerifier = pkce.CodeVerifier
		};
		authorizeState.StartUrl = CreateAuthorizeUrl(authorizeState.State, authorizeState.Nonce, pkce.CodeChallenge, extraParameters);
		_logger.LogDebug(LogSerializer.Serialize(authorizeState));
		return authorizeState;
	}

	internal string CreateAuthorizeUrl(string state, string nonce, string codeChallenge, IDictionary<string, string> extraParameters)
	{
		_logger.LogTrace("CreateAuthorizeUrl");
		Dictionary<string, string> values = CreateAuthorizeParameters(state, nonce, codeChallenge, extraParameters);
		return new RequestUrl(_options.ProviderInformation.AuthorizeEndpoint).Create(values);
	}

	internal string CreateEndSessionUrl(string endpoint, LogoutRequest request)
	{
		_logger.LogTrace("CreateEndSessionUrl");
		return new RequestUrl(endpoint).CreateEndSessionUrl(request.IdTokenHint, _options.PostLogoutRedirectUri);
	}

	internal Dictionary<string, string> CreateAuthorizeParameters(string state, string nonce, string codeChallenge, IDictionary<string, string> extraParameters)
	{
		_logger.LogTrace("CreateAuthorizeParameters");
		string text = null;
		text = _options.Flow switch
		{
			OidcClientOptions.AuthenticationFlow.AuthorizationCode => "code", 
			OidcClientOptions.AuthenticationFlow.Hybrid => "code id_token", 
			_ => throw new ArgumentOutOfRangeException("Flow", "Unsupported authentication flow"), 
		};
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			{ "response_type", text },
			{ "nonce", nonce },
			{ "state", state },
			{ "code_challenge", codeChallenge },
			{ "code_challenge_method", "S256" }
		};
		if (_options.ClientId.IsPresent())
		{
			dictionary.Add("client_id", _options.ClientId);
		}
		if (_options.Scope.IsPresent())
		{
			dictionary.Add("scope", _options.Scope);
		}
		if (_options.RedirectUri.IsPresent())
		{
			dictionary.Add("redirect_uri", _options.RedirectUri);
		}
		if (_options.ResponseMode == OidcClientOptions.AuthorizeResponseMode.FormPost)
		{
			dictionary.Add("response_mode", "form_post");
		}
		if (extraParameters != null)
		{
			foreach (KeyValuePair<string, string> extraParameter in extraParameters)
			{
				if (!string.IsNullOrWhiteSpace(extraParameter.Value))
				{
					if (dictionary.ContainsKey(extraParameter.Key))
					{
						dictionary[extraParameter.Key] = extraParameter.Value;
					}
					else
					{
						dictionary.Add(extraParameter.Key, extraParameter.Value);
					}
				}
			}
		}
		return dictionary;
	}
}
