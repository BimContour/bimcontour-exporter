using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using IdentityModel.Client;
using IdentityModel.OidcClient.Infrastructure;
using IdentityModel.OidcClient.Results;
using Microsoft.Extensions.Logging;

namespace IdentityModel.OidcClient;

internal class ResponseProcessor
{
	private readonly OidcClientOptions _options;

	private ILogger<ResponseProcessor> _logger;

	private readonly IdentityTokenValidator _tokenValidator;

	private readonly CryptoHelper _crypto;

	private readonly Func<CancellationToken, Task> _refreshKeysAsync;

	public ResponseProcessor(OidcClientOptions options, Func<CancellationToken, Task> refreshKeysAsync)
	{
		_options = options;
		_refreshKeysAsync = refreshKeysAsync;
		_logger = options.LoggerFactory.CreateLogger<ResponseProcessor>();
		_tokenValidator = new IdentityTokenValidator(options, refreshKeysAsync);
		_crypto = new CryptoHelper(options);
	}

	public async Task<ResponseValidationResult> ProcessResponseAsync(AuthorizeResponse authorizeResponse, AuthorizeState state, IDictionary<string, string> extraParameters, CancellationToken cancellationToken = default(CancellationToken))
	{
		_logger.LogTrace("ProcessResponseAsync");
		if (string.IsNullOrEmpty(authorizeResponse.Code))
		{
			return new ResponseValidationResult("Missing authorization code.");
		}
		if (string.IsNullOrEmpty(authorizeResponse.State))
		{
			return new ResponseValidationResult("Missing state.");
		}
		if (!string.Equals(state.State, authorizeResponse.State, StringComparison.Ordinal))
		{
			return new ResponseValidationResult("Invalid state.");
		}
		return _options.Flow switch
		{
			OidcClientOptions.AuthenticationFlow.AuthorizationCode => await ProcessCodeFlowResponseAsync(authorizeResponse, state, extraParameters, cancellationToken), 
			OidcClientOptions.AuthenticationFlow.Hybrid => await ProcessHybridFlowResponseAsync(authorizeResponse, state, extraParameters, cancellationToken), 
			_ => throw new ArgumentOutOfRangeException("Flow", "Invalid authentication style."), 
		};
	}

	private async Task<ResponseValidationResult> ProcessHybridFlowResponseAsync(AuthorizeResponse authorizeResponse, AuthorizeState state, IDictionary<string, string> extraParameters, CancellationToken cancellationToken)
	{
		_logger.LogTrace("ProcessHybridFlowResponseAsync");
		if (authorizeResponse.IdentityToken.IsMissing())
		{
			return new ResponseValidationResult("Missing identity token.");
		}
		IdentityTokenValidationResult frontChannelValidationResult = await _tokenValidator.ValidateAsync(authorizeResponse.IdentityToken, cancellationToken);
		if (frontChannelValidationResult.IsError)
		{
			return new ResponseValidationResult(frontChannelValidationResult.Error ?? "Identity token validation error.");
		}
		if (!ValidateNonce(state.Nonce, frontChannelValidationResult.User))
		{
			return new ResponseValidationResult("Invalid nonce.");
		}
		Claim claim = frontChannelValidationResult.User.FindFirst("c_hash");
		if (claim == null)
		{
			if (_options.Policy.RequireAuthorizationCodeHash)
			{
				return new ResponseValidationResult("c_hash is missing.");
			}
		}
		else if (!_crypto.ValidateHash(authorizeResponse.Code, claim.Value, frontChannelValidationResult.SignatureAlgorithm))
		{
			return new ResponseValidationResult("Invalid c_hash.");
		}
		TokenResponse tokenResponse = await RedeemCodeAsync(authorizeResponse.Code, state, extraParameters, cancellationToken);
		if (tokenResponse.IsError)
		{
			return new ResponseValidationResult(tokenResponse.Error);
		}
		TokenResponseValidationResult tokenResponseValidationResult = await ValidateTokenResponseAsync(tokenResponse, state, requireIdentityToken: true, cancellationToken);
		if (tokenResponseValidationResult.IsError)
		{
			return new ResponseValidationResult(tokenResponseValidationResult.Error);
		}
		string value = frontChannelValidationResult.User.FindFirst("sub").Value;
		string value2 = tokenResponseValidationResult.IdentityTokenValidationResult.User.FindFirst("sub").Value;
		if (!string.Equals(value, value2, StringComparison.Ordinal))
		{
			return new ResponseValidationResult("Subject on front-channel (" + value + ") does not match subject on back-channel (" + value2 + ").");
		}
		return new ResponseValidationResult
		{
			AuthorizeResponse = authorizeResponse,
			TokenResponse = tokenResponse,
			User = tokenResponseValidationResult.IdentityTokenValidationResult.User
		};
	}

	private async Task<ResponseValidationResult> ProcessCodeFlowResponseAsync(AuthorizeResponse authorizeResponse, AuthorizeState state, IDictionary<string, string> extraParameters, CancellationToken cancellationToken)
	{
		_logger.LogTrace("ProcessCodeFlowResponseAsync");
		TokenResponse tokenResponse = await RedeemCodeAsync(authorizeResponse.Code, state, extraParameters, cancellationToken);
		if (tokenResponse.IsError)
		{
			return new ResponseValidationResult("Error redeeming code: " + (tokenResponse.Error ?? "no error code") + " / " + (tokenResponse.ErrorDescription ?? "no description"));
		}
		TokenResponseValidationResult tokenResponseValidationResult = await ValidateTokenResponseAsync(tokenResponse, state, requireIdentityToken: true, cancellationToken);
		if (tokenResponseValidationResult.IsError)
		{
			return new ResponseValidationResult("Error validating token response: " + tokenResponseValidationResult.Error);
		}
		return new ResponseValidationResult
		{
			AuthorizeResponse = authorizeResponse,
			TokenResponse = tokenResponse,
			User = tokenResponseValidationResult.IdentityTokenValidationResult.User
		};
	}

	internal async Task<TokenResponseValidationResult> ValidateTokenResponseAsync(TokenResponse response, AuthorizeState state, bool requireIdentityToken = true, CancellationToken cancellationToken = default(CancellationToken))
	{
		_logger.LogTrace("ValidateTokenResponse");
		if (response.AccessToken.IsMissing())
		{
			return new TokenResponseValidationResult("Access token is missing on token response.");
		}
		if (requireIdentityToken && response.IdentityToken.IsMissing())
		{
			return new TokenResponseValidationResult("Identity token is missing on token response.");
		}
		if (response.IdentityToken.IsPresent())
		{
			IdentityTokenValidationResult identityTokenValidationResult = await _tokenValidator.ValidateAsync(response.IdentityToken, cancellationToken);
			if (identityTokenValidationResult.IsError)
			{
				return new TokenResponseValidationResult(identityTokenValidationResult.Error ?? "Identity token validation error");
			}
			if (state != null && !ValidateNonce(state.Nonce, identityTokenValidationResult.User))
			{
				return new TokenResponseValidationResult("Invalid nonce.");
			}
			Claim claim = identityTokenValidationResult.User.FindFirst("at_hash");
			if (claim == null)
			{
				if (_options.Policy.RequireAccessTokenHash)
				{
					return new TokenResponseValidationResult("at_hash is missing.");
				}
			}
			else if (!_crypto.ValidateHash(response.AccessToken, claim.Value, identityTokenValidationResult.SignatureAlgorithm))
			{
				return new TokenResponseValidationResult("Invalid access token hash.");
			}
			return new TokenResponseValidationResult(identityTokenValidationResult);
		}
		return new TokenResponseValidationResult((IdentityTokenValidationResult)null);
	}

	private bool ValidateNonce(string nonce, ClaimsPrincipal user)
	{
		_logger.LogTrace("ValidateNonce");
		string text = user.FindFirst("nonce")?.Value ?? "";
		bool flag = string.Equals(nonce, text, StringComparison.Ordinal);
		if (!flag)
		{
			_logger.LogError("nonce (" + nonce + ") does not match nonce from token (" + text + ")");
		}
		return flag;
	}

	private async Task<TokenResponse> RedeemCodeAsync(string code, AuthorizeState state, IDictionary<string, string> extraParameters, CancellationToken cancellationToken)
	{
		_logger.LogTrace("RedeemCodeAsync");
		return await _options.CreateClient().RequestAuthorizationCodeTokenAsync(new AuthorizationCodeTokenRequest
		{
			Address = _options.ProviderInformation.TokenEndpoint,
			ClientId = _options.ClientId,
			ClientSecret = _options.ClientSecret,
			ClientCredentialStyle = _options.TokenClientCredentialStyle,
			Code = code,
			RedirectUri = state.RedirectUri,
			CodeVerifier = state.CodeVerifier,
			Parameters = (extraParameters ?? new Dictionary<string, string>())
		}, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}
}
