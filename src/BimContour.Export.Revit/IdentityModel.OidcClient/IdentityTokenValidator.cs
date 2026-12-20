using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using IdentityModel.Jwk;
using IdentityModel.OidcClient.Results;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

namespace IdentityModel.OidcClient;

internal class IdentityTokenValidator
{
	private readonly ILogger _logger;

	private readonly OidcClientOptions _options;

	private readonly Func<CancellationToken, Task> _refreshKeysAsync;

	public IdentityTokenValidator(OidcClientOptions options, Func<CancellationToken, Task> refreshKeysAsync)
	{
		_options = options;
		_logger = options.LoggerFactory.CreateLogger<IdentityTokenValidator>();
		_refreshKeysAsync = refreshKeysAsync;
	}

	public async Task<IdentityTokenValidationResult> ValidateAsync(string identityToken, CancellationToken cancellationToken = default(CancellationToken))
	{
		_logger.LogTrace("Validate");
		JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
		handler.InboundClaimTypeMap.Clear();
		TokenValidationParameters parameters = new TokenValidationParameters
		{
			ValidIssuer = _options.ProviderInformation.IssuerName,
			ValidAudience = _options.ClientId,
			ValidateIssuer = _options.Policy.ValidateTokenIssuerName,
			NameClaimType = "name",
			RoleClaimType = "role",
			ClockSkew = _options.ClockSkew
		};
		JwtSecurityToken jwtSecurityToken;
		try
		{
			jwtSecurityToken = handler.ReadJwtToken(identityToken);
		}
		catch (Exception ex)
		{
			return new IdentityTokenValidationResult
			{
				Error = "Error validating identity token: " + ex.ToString()
			};
		}
		string algorithm = jwtSecurityToken.Header.Alg;
		if (string.Equals(algorithm, "none"))
		{
			if (_options.Policy.RequireIdentityTokenSignature)
			{
				return new IdentityTokenValidationResult
				{
					Error = "Identity token is not singed. Signatures are required by policy"
				};
			}
			_logger.LogInformation("Identity token is not signed. This is allowed by configuration.");
			parameters.RequireSignedTokens = false;
		}
		else if (!_options.Policy.ValidSignatureAlgorithms.Contains(algorithm))
		{
			return new IdentityTokenValidationResult
			{
				Error = "Identity token uses invalid algorithm: " + algorithm
			};
		}
		ClaimsPrincipal user;
		try
		{
			user = ValidateSignature(identityToken, handler, parameters);
		}
		catch (SecurityTokenSignatureKeyNotFoundException ex2)
		{
			if (!_options.RefreshDiscoveryOnSignatureFailure)
			{
				return new IdentityTokenValidationResult
				{
					Error = "Error validating identity token: " + ex2.ToString()
				};
			}
			_logger.LogWarning("Key for validating token signature cannot be found. Refreshing keyset.");
			await _refreshKeysAsync(cancellationToken);
			try
			{
				user = ValidateSignature(identityToken, handler, parameters);
			}
			catch (Exception ex3)
			{
				return new IdentityTokenValidationResult
				{
					Error = "Error validating identity token: " + ex3.ToString()
				};
			}
		}
		catch (Exception ex4)
		{
			return new IdentityTokenValidationResult
			{
				Error = "Error validating identity token: " + ex4.ToString()
			};
		}
		string text = CheckRequiredClaim(user);
		if (text.IsPresent())
		{
			return new IdentityTokenValidationResult
			{
				Error = text
			};
		}
		return new IdentityTokenValidationResult
		{
			User = user,
			SignatureAlgorithm = algorithm
		};
	}

	private ClaimsPrincipal ValidateSignature(string identityToken, JwtSecurityTokenHandler handler, TokenValidationParameters parameters)
	{
		if (parameters.RequireSignedTokens)
		{
			List<SecurityKey> list = new List<SecurityKey>();
			foreach (IdentityModel.Jwk.JsonWebKey key in _options.ProviderInformation.KeySet.Keys)
			{
				if (key.E.IsPresent() && key.N.IsPresent())
				{
					if (key.Use == "sig" || key.Use == null)
					{
						byte[] exponent = Base64Url.Decode(key.E);
						byte[] modulus = Base64Url.Decode(key.N);
						RsaSecurityKey rsaSecurityKey = new RsaSecurityKey(new RSAParameters
						{
							Exponent = exponent,
							Modulus = modulus
						});
						rsaSecurityKey.KeyId = key.Kid;
						list.Add(rsaSecurityKey);
						_logger.LogDebug("Added signing key with kid: {kid}", rsaSecurityKey?.KeyId ?? "not set");
					}
				}
				else if (key.X.IsPresent() && key.Y.IsPresent() && key.Crv.IsPresent())
				{
					ECDsaSecurityKey eCDsaSecurityKey = new ECDsaSecurityKey(ECDsa.Create(new ECParameters
					{
						Curve = GetCurveFromCrvValue(key.Crv),
						Q = new ECPoint
						{
							X = Base64Url.Decode(key.X),
							Y = Base64Url.Decode(key.Y)
						}
					}));
					eCDsaSecurityKey.KeyId = key.Kid;
					list.Add(eCDsaSecurityKey);
				}
				else
				{
					_logger.LogDebug("Signing key with kid: {kid} currently not supported", key.Kid ?? "not set");
				}
			}
			parameters.IssuerSigningKeys = list;
		}
		SecurityToken validatedToken;
		return handler.ValidateToken(identityToken, parameters, out validatedToken);
	}

	private string CheckRequiredClaim(ClaimsPrincipal user)
	{
		foreach (string item in new List<string> { "iss", "sub", "iat", "aud", "exp" })
		{
			if (user.FindFirst(item) == null)
			{
				return item + " claim is missing";
			}
		}
		return null;
	}

	internal static ECCurve GetCurveFromCrvValue(string crv)
	{
		return crv switch
		{
			"P-256" => ECCurve.NamedCurves.nistP256, 
			"P-384" => ECCurve.NamedCurves.nistP384, 
			"P-521" => ECCurve.NamedCurves.nistP521, 
			_ => throw new InvalidOperationException("Unsupported curve type of " + crv), 
		};
	}
}
