using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using IdentityModel.Client;
using IdentityModel.Jwk;
using IdentityModel.OidcClient.Browser;
using IdentityModel.OidcClient.Infrastructure;
using IdentityModel.OidcClient.Results;
using Microsoft.Extensions.Logging;

namespace IdentityModel.OidcClient;

internal class OidcClient
{
	private readonly ILogger _logger;

	private readonly AuthorizeClient _authorizeClient;

	private readonly bool useDiscovery;

	private readonly ResponseProcessor _processor;

	public OidcClientOptions Options { get; private set; }

	public OidcClient(OidcClientOptions options)
	{
		if (options == null)
		{
			throw new ArgumentNullException("options");
		}
		if (options.ProviderInformation == null)
		{
			if (options.Authority.IsMissing())
			{
				throw new ArgumentException("No authority specified", "Authority");
			}
			useDiscovery = true;
		}
		Options = options;
		_logger = options.LoggerFactory.CreateLogger<OidcClient>();
		_authorizeClient = new AuthorizeClient(options);
		_processor = new ResponseProcessor(options, EnsureProviderInformationAsync);
	}

	public virtual async Task<LoginResult> LoginAsync(LoginRequest request = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		_logger.LogTrace("LoginAsync");
		_logger.LogInformation("Starting authentication request.");
		if (request == null)
		{
			request = new LoginRequest();
		}
		await EnsureConfigurationAsync(cancellationToken);
		AuthorizeResult authorizeResult = await _authorizeClient.AuthorizeAsync(new AuthorizeRequest
		{
			DisplayMode = request.BrowserDisplayMode,
			Timeout = request.BrowserTimeout,
			ExtraParameters = request.FrontChannelExtraParameters
		}, cancellationToken);
		if (authorizeResult.IsError)
		{
			return new LoginResult(authorizeResult.Error);
		}
		LoginResult loginResult = await ProcessResponseAsync(authorizeResult.Data, authorizeResult.State, request.BackChannelExtraParameters, cancellationToken);
		if (!loginResult.IsError)
		{
			_logger.LogInformation("Authentication request success.");
		}
		return loginResult;
	}

	public virtual async Task<string> PrepareLogoutAsync(LogoutRequest request = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		await EnsureConfigurationAsync(cancellationToken);
		string endSessionEndpoint = Options.ProviderInformation.EndSessionEndpoint;
		if (endSessionEndpoint.IsMissing())
		{
			throw new InvalidOperationException("Discovery document has no end session endpoint");
		}
		return _authorizeClient.CreateEndSessionUrl(endSessionEndpoint, request);
	}

	public virtual async Task<LogoutResult> LogoutAsync(LogoutRequest request = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (request == null)
		{
			request = new LogoutRequest();
		}
		await EnsureConfigurationAsync(cancellationToken);
		BrowserResult browserResult = await _authorizeClient.EndSessionAsync(request, cancellationToken);
		if (browserResult.ResultType != BrowserResultType.Success)
		{
			return new LogoutResult(browserResult.ResultType.ToString())
			{
				Response = browserResult.Response
			};
		}
		return new LogoutResult
		{
			Response = browserResult.Response
		};
	}

	public virtual async Task<AuthorizeState> PrepareLoginAsync(IDictionary<string, string> extraParameters = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		_logger.LogTrace("PrepareLoginAsync");
		await EnsureConfigurationAsync(cancellationToken);
		return _authorizeClient.CreateAuthorizeState(extraParameters);
	}

	public virtual async Task<LoginResult> ProcessResponseAsync(string data, AuthorizeState state, IDictionary<string, string> extraParameters = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		_logger.LogTrace("ProcessResponseAsync");
		_logger.LogInformation("Processing response.");
		await EnsureConfigurationAsync(cancellationToken);
		_logger.LogDebug("Authorize response: {response}", data);
		AuthorizeResponse authorizeResponse = new AuthorizeResponse(data);
		if (authorizeResponse.IsError)
		{
			_logger.LogError(authorizeResponse.Error);
			return new LoginResult(authorizeResponse.Error);
		}
		ResponseValidationResult result = await _processor.ProcessResponseAsync(authorizeResponse, state, extraParameters, cancellationToken);
		if (result.IsError)
		{
			_logger.LogError(result.Error);
			return new LoginResult(result.Error);
		}
		IEnumerable<Claim> enumerable = Enumerable.Empty<Claim>();
		if (Options.LoadProfile)
		{
			UserInfoResult userInfoResult = await GetUserInfoAsync(result.TokenResponse.AccessToken, cancellationToken);
			if (userInfoResult.IsError)
			{
				string text = "Error contacting userinfo endpoint: " + userInfoResult.Error;
				_logger.LogError(text);
				return new LoginResult(text);
			}
			enumerable = userInfoResult.Claims;
			Claim claim = enumerable.FirstOrDefault((Claim c) => c.Type == "sub");
			if (claim == null)
			{
				string text2 = "sub claim is missing from userinfo endpoint";
				_logger.LogError(text2);
				return new LoginResult(text2);
			}
			if (!string.Equals(claim.Value, result.User.FindFirst("sub").Value))
			{
				string text3 = "sub claim from userinfo endpoint is different than sub claim from identity token.";
				_logger.LogError(text3);
				return new LoginResult(text3);
			}
		}
		ClaimsPrincipal user = ProcessClaims(result.User, enumerable);
		LoginResult loginResult = new LoginResult
		{
			User = user,
			AccessToken = result.TokenResponse.AccessToken,
			RefreshToken = result.TokenResponse.RefreshToken,
			AccessTokenExpiration = DateTime.Now.AddSeconds(result.TokenResponse.ExpiresIn),
			IdentityToken = result.TokenResponse.IdentityToken,
			AuthenticationTime = DateTime.Now,
			TokenResponse = result.TokenResponse
		};
		if (loginResult.RefreshToken.IsPresent())
		{
			loginResult.RefreshTokenHandler = new RefreshTokenDelegatingHandler(this, loginResult.AccessToken, loginResult.RefreshToken, Options.RefreshTokenInnerHttpHandler);
		}
		return loginResult;
	}

	public virtual async Task<UserInfoResult> GetUserInfoAsync(string accessToken, CancellationToken cancellationToken = default(CancellationToken))
	{
		_logger.LogTrace("GetUserInfoAsync");
		await EnsureConfigurationAsync(cancellationToken);
		if (accessToken.IsMissing())
		{
			throw new ArgumentNullException("accessToken");
		}
		if (!Options.ProviderInformation.SupportsUserInfo)
		{
			throw new InvalidOperationException("No userinfo endpoint specified");
		}
		UserInfoResponse userInfoResponse = await Options.CreateClient().GetUserInfoAsync(new UserInfoRequest
		{
			Address = Options.ProviderInformation.UserInfoEndpoint,
			Token = accessToken
		}, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (userInfoResponse.IsError)
		{
			return new UserInfoResult
			{
				Error = userInfoResponse.Error
			};
		}
		return new UserInfoResult
		{
			Claims = userInfoResponse.Claims
		};
	}

	public virtual async Task<RefreshTokenResult> RefreshTokenAsync(string refreshToken, IDictionary<string, string> extraParameters = null, CancellationToken cancellationToken = default(CancellationToken))
	{
		_logger.LogTrace("RefreshTokenAsync");
		await EnsureConfigurationAsync(cancellationToken);
		TokenResponse response = await Options.CreateClient().RequestRefreshTokenAsync(new RefreshTokenRequest
		{
			Address = Options.ProviderInformation.TokenEndpoint,
			ClientId = Options.ClientId,
			ClientSecret = Options.ClientSecret,
			ClientCredentialStyle = Options.TokenClientCredentialStyle,
			RefreshToken = refreshToken,
			Parameters = (extraParameters ?? new Dictionary<string, string>())
		}, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (response.IsError)
		{
			return new RefreshTokenResult
			{
				Error = response.Error
			};
		}
		TokenResponseValidationResult tokenResponseValidationResult = await _processor.ValidateTokenResponseAsync(response, null, Options.Policy.RequireIdentityTokenOnRefreshTokenResponse, cancellationToken);
		if (tokenResponseValidationResult.IsError)
		{
			return new RefreshTokenResult
			{
				Error = tokenResponseValidationResult.Error
			};
		}
		return new RefreshTokenResult
		{
			IdentityToken = response.IdentityToken,
			AccessToken = response.AccessToken,
			RefreshToken = response.RefreshToken,
			ExpiresIn = response.ExpiresIn,
			AccessTokenExpiration = DateTime.Now.AddSeconds(response.ExpiresIn)
		};
	}

	internal async Task EnsureConfigurationAsync(CancellationToken cancellationToken)
	{
		if (Options.Flow == OidcClientOptions.AuthenticationFlow.Hybrid && !Options.Policy.RequireIdentityTokenSignature)
		{
			string message = "Allowing unsigned identity tokens is not allowed for hybrid flow";
			_logger.LogError(message);
			throw new InvalidOperationException(message);
		}
		await EnsureProviderInformationAsync(cancellationToken);
		_logger.LogTrace("Effective options:");
		_logger.LogTrace(LogSerializer.Serialize(Options));
	}

	internal async Task EnsureProviderInformationAsync(CancellationToken cancellationToken)
	{
		_logger.LogTrace("EnsureProviderInformation");
		if (useDiscovery)
		{
			if (!Options.RefreshDiscoveryDocumentForLogin && Options.ProviderInformation != null)
			{
				_logger.LogDebug("Skipping refresh of discovery document.");
				return;
			}
			DiscoveryDocumentResponse discoveryDocumentResponse = await Options.CreateClient().GetDiscoveryDocumentAsync(new DiscoveryDocumentRequest
			{
				Address = Options.Authority,
				Policy = Options.Policy.Discovery
			}, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (discoveryDocumentResponse.IsError)
			{
				_logger.LogError("Error loading discovery document: {errorType} - {error}", discoveryDocumentResponse.ErrorType.ToString(), discoveryDocumentResponse.Error);
				if (discoveryDocumentResponse.ErrorType == ResponseErrorType.Exception)
				{
					throw new InvalidOperationException("Error loading discovery document: " + discoveryDocumentResponse.Error, discoveryDocumentResponse.Exception);
				}
				throw new InvalidOperationException("Error loading discovery document: " + discoveryDocumentResponse.Error);
			}
			_logger.LogDebug("Successfully loaded discovery document");
			_logger.LogDebug("Loaded keyset from {jwks_uri}", discoveryDocumentResponse.JwksUri);
			_logger.LogDebug("Keyset contains the following kids: {kids}", discoveryDocumentResponse.KeySet.Keys.Select((JsonWebKey k) => k.Kid ?? "unspecified"));
			Options.ProviderInformation = new ProviderInformation
			{
				IssuerName = discoveryDocumentResponse.Issuer,
				KeySet = discoveryDocumentResponse.KeySet,
				AuthorizeEndpoint = discoveryDocumentResponse.AuthorizeEndpoint,
				TokenEndpoint = discoveryDocumentResponse.TokenEndpoint,
				EndSessionEndpoint = discoveryDocumentResponse.EndSessionEndpoint,
				UserInfoEndpoint = discoveryDocumentResponse.UserInfoEndpoint,
				TokenEndPointAuthenticationMethods = discoveryDocumentResponse.TokenEndpointAuthenticationMethodsSupported
			};
		}
		if (Options.ProviderInformation.IssuerName.IsMissing())
		{
			string message = "Issuer name is missing in provider information";
			_logger.LogError(message);
			throw new InvalidOperationException(message);
		}
		if (Options.ProviderInformation.AuthorizeEndpoint.IsMissing())
		{
			string message2 = "Authorize endpoint is missing in provider information";
			_logger.LogError(message2);
			throw new InvalidOperationException(message2);
		}
		if (Options.ProviderInformation.TokenEndpoint.IsMissing())
		{
			string message3 = "Token endpoint is missing in provider information";
			_logger.LogError(message3);
			throw new InvalidOperationException(message3);
		}
		if (Options.ProviderInformation.KeySet == null)
		{
			string message4 = "Key set is missing in provider information";
			_logger.LogError(message4);
			throw new InvalidOperationException(message4);
		}
	}

	internal ClaimsPrincipal ProcessClaims(ClaimsPrincipal user, IEnumerable<Claim> userInfoClaims)
	{
		_logger.LogTrace("ProcessClaims");
		HashSet<Claim> combinedClaims = new HashSet<Claim>(new ClaimComparer(new ClaimComparer.Options
		{
			IgnoreIssuer = true
		}));
		user.Claims.ToList().ForEach((Claim c) =>
		{
			combinedClaims.Add(c);
		});
		userInfoClaims.ToList().ForEach((Claim c) =>
		{
			combinedClaims.Add(c);
		});
		List<Claim> list = new List<Claim>();
		list = ((!Options.FilterClaims) ? combinedClaims.ToList() : combinedClaims.Where((Claim c) => !Options.FilteredClaims.Contains(c.Type)).ToList());
		return new ClaimsPrincipal(new ClaimsIdentity(list, user.Identity.AuthenticationType, user.Identities.First().NameClaimType, user.Identities.First().RoleClaimType));
	}
}
