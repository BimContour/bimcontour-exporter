using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.IdentityModel.JsonWebTokens;

internal class JsonWebTokenHandler : TokenHandler
{
	private List<string> _defaultHeaderParameters = new List<string> { "alg", "kid", "x5t", "enc", "zip" };

	public const string Base64UrlEncodedUnsignedJWSHeader = "eyJhbGciOiJub25lIn0";

	public Type TokenType => typeof(JsonWebToken);

	public virtual bool CanValidateToken => true;

	public virtual bool CanReadToken(string token)
	{
		if (string.IsNullOrWhiteSpace(token))
		{
			return false;
		}
		if (token.Length > MaximumTokenSizeInBytes)
		{
			LogHelper.LogInformation("IDX10209: Token has length: '{0}' which is larger than the MaximumTokenSizeInBytes: '{1}'.", token.Length, MaximumTokenSizeInBytes);
			return false;
		}
		string[] array = token.Split(new char[1] { '.' }, 6);
		if (array.Length == 3)
		{
			return JwtTokenUtilities.RegexJws.IsMatch(token);
		}
		if (array.Length == 5)
		{
			return JwtTokenUtilities.RegexJwe.IsMatch(token);
		}
		LogHelper.LogInformation("IDX14107: Token string does not match the token formats: JWE (header.encryptedKey.iv.ciphertext.tag) or JWS (header.payload.signature)");
		return false;
	}

	private JObject CreateDefaultJWEHeader(EncryptingCredentials encryptingCredentials, string compressionAlgorithm)
	{
		JObject jObject = new JObject();
		jObject.Add("alg", encryptingCredentials.Alg);
		jObject.Add("enc", encryptingCredentials.Enc);
		if (!string.IsNullOrEmpty(encryptingCredentials.Key.KeyId))
		{
			jObject.Add("kid", encryptingCredentials.Key.KeyId);
		}
		if (!string.IsNullOrEmpty(compressionAlgorithm))
		{
			jObject.Add("zip", compressionAlgorithm);
		}
		jObject.Add("typ", "JWT");
		return jObject;
	}

	private JObject CreateDefaultJWSHeader(SigningCredentials signingCredentials)
	{
		JObject jObject = new JObject { { "alg", signingCredentials.Algorithm } };
		if (signingCredentials.Key.KeyId != null)
		{
			jObject.Add("kid", signingCredentials.Key.KeyId);
		}
		jObject.Add("typ", "JWT");
		if (signingCredentials.Key is X509SecurityKey x509SecurityKey)
		{
			jObject["x5t"] = x509SecurityKey.X5t;
		}
		return jObject;
	}

	public virtual string CreateToken(string payload)
	{
		if (string.IsNullOrEmpty(payload))
		{
			throw LogHelper.LogArgumentNullException("payload");
		}
		return CreateTokenPrivate(JObject.Parse(payload), null, null, null, null);
	}

	public virtual string CreateToken(string payload, IDictionary<string, object> additionalHeaderClaims)
	{
		if (string.IsNullOrEmpty(payload))
		{
			throw LogHelper.LogArgumentNullException("payload");
		}
		if (additionalHeaderClaims == null)
		{
			throw LogHelper.LogArgumentNullException("additionalHeaderClaims");
		}
		return CreateTokenPrivate(JObject.Parse(payload), null, null, null, additionalHeaderClaims);
	}

	public virtual string CreateToken(string payload, SigningCredentials signingCredentials)
	{
		if (string.IsNullOrEmpty(payload))
		{
			throw LogHelper.LogArgumentNullException("payload");
		}
		if (signingCredentials == null)
		{
			throw LogHelper.LogArgumentNullException("signingCredentials");
		}
		return CreateTokenPrivate(JObject.Parse(payload), signingCredentials, null, null, null);
	}

	public virtual string CreateToken(string payload, SigningCredentials signingCredentials, IDictionary<string, object> additionalHeaderClaims)
	{
		if (string.IsNullOrEmpty(payload))
		{
			throw LogHelper.LogArgumentNullException("payload");
		}
		if (signingCredentials == null)
		{
			throw LogHelper.LogArgumentNullException("signingCredentials");
		}
		if (additionalHeaderClaims == null)
		{
			throw LogHelper.LogArgumentNullException("additionalHeaderClaims");
		}
		return CreateTokenPrivate(JObject.Parse(payload), signingCredentials, null, null, additionalHeaderClaims);
	}

	public virtual string CreateToken(SecurityTokenDescriptor tokenDescriptor)
	{
		if (tokenDescriptor == null)
		{
			throw LogHelper.LogArgumentNullException("tokenDescriptor");
		}
		if ((tokenDescriptor.Subject == null || !tokenDescriptor.Subject.Claims.Any()) && (tokenDescriptor.Claims == null || !tokenDescriptor.Claims.Any()))
		{
			LogHelper.LogWarning("IDX14114: Both '{0}.{1}' and '{0}.{2}' are null or empty.", "SecurityTokenDescriptor", "Subject", "Claims");
		}
		JObject jObject = ((tokenDescriptor.Subject == null) ? new JObject() : JObject.FromObject(JwtTokenUtilities.CreateDictionaryFromClaims(tokenDescriptor.Subject.Claims)));
		if (tokenDescriptor.Claims != null && tokenDescriptor.Claims.Count > 0)
		{
			jObject.Merge(JObject.FromObject(tokenDescriptor.Claims), new JsonMergeSettings
			{
				MergeArrayHandling = MergeArrayHandling.Replace
			});
		}
		if (tokenDescriptor.Audience != null)
		{
			if (jObject.Property("aud") != null)
			{
				LogHelper.LogInformation(LogHelper.FormatInvariant("IDX14113: A duplicate value for 'SecurityTokenDescriptor.{0}' exists in 'SecurityTokenDescriptor.Claims'. \nThe value of 'SecurityTokenDescriptor.{0}' is used.", "Audience"));
			}
			jObject["aud"] = tokenDescriptor.Audience;
		}
		if (tokenDescriptor.Expires.HasValue)
		{
			if (jObject.Property("exp") != null)
			{
				LogHelper.LogInformation(LogHelper.FormatInvariant("IDX14113: A duplicate value for 'SecurityTokenDescriptor.{0}' exists in 'SecurityTokenDescriptor.Claims'. \nThe value of 'SecurityTokenDescriptor.{0}' is used.", "Expires"));
			}
			jObject["exp"] = EpochTime.GetIntDate(tokenDescriptor.Expires.Value);
		}
		if (tokenDescriptor.Issuer != null)
		{
			if (jObject.Property("iss") != null)
			{
				LogHelper.LogInformation(LogHelper.FormatInvariant("IDX14113: A duplicate value for 'SecurityTokenDescriptor.{0}' exists in 'SecurityTokenDescriptor.Claims'. \nThe value of 'SecurityTokenDescriptor.{0}' is used.", "Issuer"));
			}
			jObject["iss"] = tokenDescriptor.Issuer;
		}
		if (tokenDescriptor.IssuedAt.HasValue)
		{
			if (jObject.Property("iat") != null)
			{
				LogHelper.LogInformation(LogHelper.FormatInvariant("IDX14113: A duplicate value for 'SecurityTokenDescriptor.{0}' exists in 'SecurityTokenDescriptor.Claims'. \nThe value of 'SecurityTokenDescriptor.{0}' is used.", "IssuedAt"));
			}
			jObject["iat"] = EpochTime.GetIntDate(tokenDescriptor.IssuedAt.Value);
		}
		if (tokenDescriptor.NotBefore.HasValue)
		{
			if (jObject.Property("nbf") != null)
			{
				LogHelper.LogInformation(LogHelper.FormatInvariant("IDX14113: A duplicate value for 'SecurityTokenDescriptor.{0}' exists in 'SecurityTokenDescriptor.Claims'. \nThe value of 'SecurityTokenDescriptor.{0}' is used.", "NotBefore"));
			}
			jObject["nbf"] = EpochTime.GetIntDate(tokenDescriptor.NotBefore.Value);
		}
		return CreateTokenPrivate(jObject, tokenDescriptor.SigningCredentials, tokenDescriptor.EncryptingCredentials, tokenDescriptor.CompressionAlgorithm, tokenDescriptor.AdditionalHeaderClaims);
	}

	public virtual string CreateToken(string payload, EncryptingCredentials encryptingCredentials)
	{
		if (string.IsNullOrEmpty(payload))
		{
			throw LogHelper.LogArgumentNullException("payload");
		}
		if (encryptingCredentials == null)
		{
			throw LogHelper.LogArgumentNullException("encryptingCredentials");
		}
		return CreateTokenPrivate(JObject.Parse(payload), null, encryptingCredentials, null, null);
	}

	public virtual string CreateToken(string payload, SigningCredentials signingCredentials, EncryptingCredentials encryptingCredentials)
	{
		if (string.IsNullOrEmpty(payload))
		{
			throw LogHelper.LogArgumentNullException("payload");
		}
		if (signingCredentials == null)
		{
			throw LogHelper.LogArgumentNullException("signingCredentials");
		}
		if (encryptingCredentials == null)
		{
			throw LogHelper.LogArgumentNullException("encryptingCredentials");
		}
		return CreateTokenPrivate(JObject.Parse(payload), signingCredentials, encryptingCredentials, null, null);
	}

	public virtual string CreateToken(string payload, SigningCredentials signingCredentials, EncryptingCredentials encryptingCredentials, IDictionary<string, object> additionalHeaderClaims)
	{
		if (string.IsNullOrEmpty(payload))
		{
			throw LogHelper.LogArgumentNullException("payload");
		}
		if (signingCredentials == null)
		{
			throw LogHelper.LogArgumentNullException("signingCredentials");
		}
		if (encryptingCredentials == null)
		{
			throw LogHelper.LogArgumentNullException("encryptingCredentials");
		}
		if (additionalHeaderClaims == null)
		{
			throw LogHelper.LogArgumentNullException("additionalHeaderClaims");
		}
		return CreateTokenPrivate(JObject.Parse(payload), signingCredentials, encryptingCredentials, null, additionalHeaderClaims);
	}

	public virtual string CreateToken(string payload, EncryptingCredentials encryptingCredentials, string compressionAlgorithm)
	{
		if (string.IsNullOrEmpty(payload))
		{
			throw LogHelper.LogArgumentNullException("payload");
		}
		if (encryptingCredentials == null)
		{
			throw LogHelper.LogArgumentNullException("encryptingCredentials");
		}
		if (string.IsNullOrEmpty(compressionAlgorithm))
		{
			throw LogHelper.LogArgumentNullException("compressionAlgorithm");
		}
		return CreateTokenPrivate(JObject.Parse(payload), null, encryptingCredentials, compressionAlgorithm, null);
	}

	public virtual string CreateToken(string payload, SigningCredentials signingCredentials, EncryptingCredentials encryptingCredentials, string compressionAlgorithm)
	{
		if (string.IsNullOrEmpty(payload))
		{
			throw LogHelper.LogArgumentNullException("payload");
		}
		if (signingCredentials == null)
		{
			throw LogHelper.LogArgumentNullException("signingCredentials");
		}
		if (encryptingCredentials == null)
		{
			throw LogHelper.LogArgumentNullException("encryptingCredentials");
		}
		if (string.IsNullOrEmpty(compressionAlgorithm))
		{
			throw LogHelper.LogArgumentNullException("compressionAlgorithm");
		}
		return CreateTokenPrivate(JObject.Parse(payload), signingCredentials, encryptingCredentials, compressionAlgorithm, null);
	}

	public virtual string CreateToken(string payload, SigningCredentials signingCredentials, EncryptingCredentials encryptingCredentials, string compressionAlgorithm, IDictionary<string, object> additionalHeaderClaims)
	{
		if (string.IsNullOrEmpty(payload))
		{
			throw LogHelper.LogArgumentNullException("payload");
		}
		if (signingCredentials == null)
		{
			throw LogHelper.LogArgumentNullException("signingCredentials");
		}
		if (encryptingCredentials == null)
		{
			throw LogHelper.LogArgumentNullException("encryptingCredentials");
		}
		if (string.IsNullOrEmpty(compressionAlgorithm))
		{
			throw LogHelper.LogArgumentNullException("compressionAlgorithm");
		}
		if (additionalHeaderClaims == null)
		{
			throw LogHelper.LogArgumentNullException("additionalHeaderClaims");
		}
		return CreateTokenPrivate(JObject.Parse(payload), signingCredentials, encryptingCredentials, compressionAlgorithm, additionalHeaderClaims);
	}

	private string CreateTokenPrivate(JObject payload, SigningCredentials signingCredentials, EncryptingCredentials encryptingCredentials, string compressionAlgorithm, IDictionary<string, object> additionalHeaderClaims)
	{
		if (additionalHeaderClaims != null && additionalHeaderClaims.Count > 0 && additionalHeaderClaims.Keys.Intersect(_defaultHeaderParameters, StringComparer.OrdinalIgnoreCase).Any())
		{
			throw LogHelper.LogExceptionMessage(new SecurityTokenException(LogHelper.FormatInvariant("IDX14116: ''{0}' cannot contain the following claims: '{1}'. These values are added by default (if necessary) during security token creation.", "additionalHeaderClaims", string.Join(", ", _defaultHeaderParameters))));
		}
		string value = "eyJhbGciOiJub25lIn0";
		if ((additionalHeaderClaims == null || additionalHeaderClaims.Count == 0) && signingCredentials != null && !JsonWebTokenManager.KeyToHeaderCache.TryGetValue(JsonWebTokenManager.GetHeaderCacheKey(signingCredentials), out value))
		{
			JObject jObject = CreateDefaultJWSHeader(signingCredentials);
			value = Base64UrlEncoder.Encode(Encoding.UTF8.GetBytes(jObject.ToString(Formatting.None, Array.Empty<JsonConverter>())));
			JsonWebTokenManager.KeyToHeaderCache.TryAdd(JsonWebTokenManager.GetHeaderCacheKey(signingCredentials), value);
		}
		else if (additionalHeaderClaims != null && additionalHeaderClaims.Count != 0)
		{
			JObject jObject2 = ((signingCredentials == null) ? new JObject { { "alg", "none" } } : CreateDefaultJWSHeader(signingCredentials));
			if (encryptingCredentials == null)
			{
				jObject2.Merge(JObject.FromObject(additionalHeaderClaims));
			}
			value = Base64UrlEncoder.Encode(Encoding.UTF8.GetBytes(jObject2.ToString(Formatting.None, Array.Empty<JsonConverter>())));
		}
		if (SetDefaultTimesOnTokenCreation)
		{
			long intDate = EpochTime.GetIntDate(DateTime.UtcNow);
			if (!payload.TryGetValue("exp", out JToken value2))
			{
				payload.Add("exp", (double)intDate + TimeSpan.FromMinutes(TokenLifetimeInMinutes).TotalSeconds);
			}
			if (!payload.TryGetValue("iat", out value2))
			{
				payload.Add("iat", intDate);
			}
			if (!payload.TryGetValue("nbf", out value2))
			{
				payload.Add("nbf", intDate);
			}
		}
		string text = Base64UrlEncoder.Encode(Encoding.UTF8.GetBytes(payload.ToString(Formatting.None, Array.Empty<JsonConverter>())));
		string text2 = value + "." + text;
		string text3 = ((signingCredentials == null) ? string.Empty : JwtTokenUtilities.CreateEncodedSignature(text2, signingCredentials));
		if (encryptingCredentials != null)
		{
			return EncryptTokenPrivate(text2 + "." + text3, encryptingCredentials, compressionAlgorithm, additionalHeaderClaims);
		}
		return text2 + "." + text3;
	}

	private byte[] CompressToken(string token, string compressionAlgorithm)
	{
		if (token == null)
		{
			throw LogHelper.LogArgumentNullException("token");
		}
		if (string.IsNullOrEmpty(compressionAlgorithm))
		{
			throw LogHelper.LogArgumentNullException("compressionAlgorithm");
		}
		if (!CompressionProviderFactory.Default.IsSupportedAlgorithm(compressionAlgorithm))
		{
			throw LogHelper.LogExceptionMessage(new NotSupportedException(LogHelper.FormatInvariant("IDX10682: Compression algorithm '{0}' is not supported.", compressionAlgorithm)));
		}
		return CompressionProviderFactory.Default.CreateCompressionProvider(compressionAlgorithm).Compress(Encoding.UTF8.GetBytes(token)) ?? throw LogHelper.LogExceptionMessage(new InvalidOperationException(LogHelper.FormatInvariant("IDX10680: Failed to compress using algorithm '{0}'.", compressionAlgorithm)));
	}

	protected virtual ClaimsIdentity CreateClaimsIdentity(JsonWebToken jwtToken, TokenValidationParameters validationParameters)
	{
		if (jwtToken == null)
		{
			throw LogHelper.LogArgumentNullException("jwtToken");
		}
		if (validationParameters == null)
		{
			throw LogHelper.LogArgumentNullException("validationParameters");
		}
		string text = jwtToken.Issuer;
		if (string.IsNullOrWhiteSpace(text))
		{
			LogHelper.LogVerbose("IDX10244: Issuer is null or empty. Using runtime default for creating claims '{0}'.", "LOCAL AUTHORITY");
			text = "LOCAL AUTHORITY";
		}
		return CreateClaimsIdentity(jwtToken, validationParameters, text);
	}

	private ClaimsIdentity CreateClaimsIdentity(JsonWebToken jwtToken, TokenValidationParameters validationParameters, string actualIssuer)
	{
		ClaimsIdentity claimsIdentity = validationParameters.CreateClaimsIdentity(jwtToken, actualIssuer);
		foreach (Claim claim2 in jwtToken.Claims)
		{
			string type = claim2.Type;
			if (type == "http://schemas.xmlsoap.org/ws/2009/09/identity/claims/actor")
			{
				if (claimsIdentity.Actor != null)
				{
					throw LogHelper.LogExceptionMessage(new InvalidOperationException(LogHelper.FormatInvariant("IDX14112: Only a single 'Actor' is supported. Found second claim of type: '{0}', value: '{1}'", "actort", claim2.Value)));
				}
				if (CanReadToken(claim2.Value))
				{
					JsonWebToken jwtToken2 = ReadToken(claim2.Value) as JsonWebToken;
					claimsIdentity.Actor = CreateClaimsIdentity(jwtToken2, validationParameters, actualIssuer);
				}
			}
			if (claim2.Properties.Count == 0)
			{
				claimsIdentity.AddClaim(new Claim(type, claim2.Value, claim2.ValueType, actualIssuer, actualIssuer, claimsIdentity));
				continue;
			}
			Claim claim = new Claim(type, claim2.Value, claim2.ValueType, actualIssuer, actualIssuer, claimsIdentity);
			foreach (KeyValuePair<string, string> property in claim2.Properties)
			{
				claim.Properties[property.Key] = property.Value;
			}
			claimsIdentity.AddClaim(claim);
		}
		return claimsIdentity;
	}

	protected string DecryptToken(JsonWebToken jwtToken, TokenValidationParameters validationParameters)
	{
		if (jwtToken == null)
		{
			throw LogHelper.LogArgumentNullException("jwtToken");
		}
		if (validationParameters == null)
		{
			throw LogHelper.LogArgumentNullException("validationParameters");
		}
		if (string.IsNullOrEmpty(jwtToken.Enc))
		{
			throw LogHelper.LogExceptionMessage(new SecurityTokenException(LogHelper.FormatInvariant("IDX10612: Decryption failed. Header.Enc is null or empty, it must be specified.")));
		}
		IEnumerable<SecurityKey> contentEncryptionKeys = GetContentEncryptionKeys(jwtToken, validationParameters);
		bool flag = false;
		byte[] array = null;
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		foreach (SecurityKey item in contentEncryptionKeys)
		{
			CryptoProviderFactory cryptoProviderFactory = validationParameters.CryptoProviderFactory ?? item.CryptoProviderFactory;
			if (cryptoProviderFactory == null)
			{
				LogHelper.LogWarning("IDX10607: Decryption skipping key: '{0}', both validationParameters.CryptoProviderFactory and key.CryptoProviderFactory are null.", item);
				continue;
			}
			if (!cryptoProviderFactory.IsSupportedAlgorithm(jwtToken.Enc, item))
			{
				LogHelper.LogWarning("IDX10611: Decryption failed. Encryption is not supported for: Algorithm: '{0}', SecurityKey: '{1}'.", jwtToken.Enc, item);
				continue;
			}
			try
			{
				array = DecryptToken(jwtToken, cryptoProviderFactory, item);
				flag = true;
			}
			catch (Exception ex)
			{
				stringBuilder.AppendLine(ex.ToString());
				goto IL_00f2;
			}
			break;
			IL_00f2:
			if (item != null)
			{
				stringBuilder2.AppendLine(item.ToString());
			}
		}
		if (!flag && stringBuilder2.Length > 0)
		{
			throw LogHelper.LogExceptionMessage(new SecurityTokenDecryptionFailedException(LogHelper.FormatInvariant("IDX10603: Decryption failed. Keys tried: '{0}'.\nExceptions caught:\n '{1}'.\ntoken: '{2}'", stringBuilder2, stringBuilder, jwtToken.EncodedToken)));
		}
		if (!flag)
		{
			throw LogHelper.LogExceptionMessage(new SecurityTokenDecryptionFailedException(LogHelper.FormatInvariant("IDX10609: Decryption failed. No Keys tried: token: '{0}'.", jwtToken.EncodedToken)));
		}
		if (string.IsNullOrEmpty(jwtToken.Zip))
		{
			return Encoding.UTF8.GetString(array);
		}
		try
		{
			return JwtTokenUtilities.DecompressToken(array, jwtToken.Zip);
		}
		catch (Exception inner)
		{
			throw LogHelper.LogExceptionMessage(new SecurityTokenDecompressionFailedException(LogHelper.FormatInvariant("IDX10679: Failed to decompress using algorithm '{0}'.", jwtToken.Zip), inner));
		}
	}

	private byte[] DecryptToken(JsonWebToken jwtToken, CryptoProviderFactory cryptoProviderFactory, SecurityKey key)
	{
		AuthenticatedEncryptionProvider authenticatedEncryptionProvider = cryptoProviderFactory.CreateAuthenticatedEncryptionProvider(key, jwtToken.Enc);
		if (authenticatedEncryptionProvider == null)
		{
			throw LogHelper.LogExceptionMessage(new InvalidOperationException(LogHelper.FormatInvariant("IDX10610: Decryption failed. Could not create decryption provider. Key: '{0}', Algorithm: '{1}'.", key, jwtToken.Enc)));
		}
		return authenticatedEncryptionProvider.Decrypt(Base64UrlEncoder.DecodeBytes(jwtToken.Ciphertext), Encoding.ASCII.GetBytes(jwtToken.EncodedHeader), Base64UrlEncoder.DecodeBytes(jwtToken.InitializationVector), Base64UrlEncoder.DecodeBytes(jwtToken.AuthenticationTag));
	}

	public string EncryptToken(string innerJwt, EncryptingCredentials encryptingCredentials)
	{
		if (string.IsNullOrEmpty(innerJwt))
		{
			throw LogHelper.LogArgumentNullException("innerJwt");
		}
		if (encryptingCredentials == null)
		{
			throw LogHelper.LogArgumentNullException("encryptingCredentials");
		}
		return EncryptTokenPrivate(innerJwt, encryptingCredentials, null, null);
	}

	public string EncryptToken(string innerJwt, EncryptingCredentials encryptingCredentials, IDictionary<string, object> additionalHeaderClaims)
	{
		if (string.IsNullOrEmpty(innerJwt))
		{
			throw LogHelper.LogArgumentNullException("innerJwt");
		}
		if (encryptingCredentials == null)
		{
			throw LogHelper.LogArgumentNullException("encryptingCredentials");
		}
		if (additionalHeaderClaims == null)
		{
			throw LogHelper.LogArgumentNullException("additionalHeaderClaims");
		}
		return EncryptTokenPrivate(innerJwt, encryptingCredentials, null, additionalHeaderClaims);
	}

	public string EncryptToken(string innerJwt, EncryptingCredentials encryptingCredentials, string algorithm)
	{
		if (string.IsNullOrEmpty(innerJwt))
		{
			throw LogHelper.LogArgumentNullException("innerJwt");
		}
		if (encryptingCredentials == null)
		{
			throw LogHelper.LogArgumentNullException("encryptingCredentials");
		}
		if (string.IsNullOrEmpty(algorithm))
		{
			throw LogHelper.LogArgumentNullException("algorithm");
		}
		return EncryptTokenPrivate(innerJwt, encryptingCredentials, algorithm, null);
	}

	public string EncryptToken(string innerJwt, EncryptingCredentials encryptingCredentials, string algorithm, IDictionary<string, object> additionalHeaderClaims)
	{
		if (string.IsNullOrEmpty(innerJwt))
		{
			throw LogHelper.LogArgumentNullException("innerJwt");
		}
		if (encryptingCredentials == null)
		{
			throw LogHelper.LogArgumentNullException("encryptingCredentials");
		}
		if (string.IsNullOrEmpty(algorithm))
		{
			throw LogHelper.LogArgumentNullException("algorithm");
		}
		if (additionalHeaderClaims == null)
		{
			throw LogHelper.LogArgumentNullException("additionalHeaderClaims");
		}
		return EncryptTokenPrivate(innerJwt, encryptingCredentials, algorithm, additionalHeaderClaims);
	}

	private string EncryptTokenPrivate(string innerJwt, EncryptingCredentials encryptingCredentials, string compressionAlgorithm, IDictionary<string, object> additionalHeaderClaims)
	{
		CryptoProviderFactory cryptoProviderFactory = encryptingCredentials.CryptoProviderFactory ?? encryptingCredentials.Key.CryptoProviderFactory;
		if (cryptoProviderFactory == null)
		{
			throw LogHelper.LogExceptionMessage(new ArgumentException("IDX14104: Unable to obtain a CryptoProviderFactory, EncryptingCredentials.CryptoProviderFactory and EncryptingCredentials.Key.CrypoProviderFactory are both null."));
		}
		if ("dir".Equals(encryptingCredentials.Alg, StringComparison.Ordinal))
		{
			if (!cryptoProviderFactory.IsSupportedAlgorithm(encryptingCredentials.Enc, encryptingCredentials.Key))
			{
				throw LogHelper.LogExceptionMessage(new SecurityTokenEncryptionFailedException(LogHelper.FormatInvariant("IDX10615: Encryption failed. No support for: Algorithm: '{0}', SecurityKey: '{1}'.", encryptingCredentials.Enc, encryptingCredentials.Key)));
			}
			JObject jObject = CreateDefaultJWEHeader(encryptingCredentials, compressionAlgorithm);
			if (additionalHeaderClaims != null)
			{
				jObject.Merge(JObject.FromObject(additionalHeaderClaims));
			}
			AuthenticatedEncryptionProvider authenticatedEncryptionProvider = cryptoProviderFactory.CreateAuthenticatedEncryptionProvider(encryptingCredentials.Key, encryptingCredentials.Enc);
			if (authenticatedEncryptionProvider == null)
			{
				throw LogHelper.LogExceptionMessage(new SecurityTokenEncryptionFailedException("IDX14103: Failed to create the token encryption provider."));
			}
			byte[] plaintext;
			if (!string.IsNullOrEmpty(compressionAlgorithm))
			{
				try
				{
					plaintext = CompressToken(innerJwt, compressionAlgorithm);
				}
				catch (Exception inner)
				{
					throw LogHelper.LogExceptionMessage(new SecurityTokenCompressionFailedException(LogHelper.FormatInvariant("IDX10680: Failed to compress using algorithm '{0}'.", compressionAlgorithm), inner));
				}
			}
			else
			{
				plaintext = Encoding.UTF8.GetBytes(innerJwt);
			}
			try
			{
				string text = Base64UrlEncoder.Encode(Encoding.UTF8.GetBytes(jObject.ToString(Formatting.None, Array.Empty<JsonConverter>())));
				AuthenticatedEncryptionResult authenticatedEncryptionResult = authenticatedEncryptionProvider.Encrypt(plaintext, Encoding.ASCII.GetBytes(text));
				return string.Join(".", text, string.Empty, Base64UrlEncoder.Encode(authenticatedEncryptionResult.IV), Base64UrlEncoder.Encode(authenticatedEncryptionResult.Ciphertext), Base64UrlEncoder.Encode(authenticatedEncryptionResult.AuthenticationTag));
			}
			catch (Exception innerException)
			{
				throw LogHelper.LogExceptionMessage(new SecurityTokenEncryptionFailedException(LogHelper.FormatInvariant("IDX10616: Encryption failed. EncryptionProvider failed for: Algorithm: '{0}', SecurityKey: '{1}'. See inner exception.", encryptingCredentials.Enc, encryptingCredentials.Key), innerException));
			}
		}
		if (!cryptoProviderFactory.IsSupportedAlgorithm(encryptingCredentials.Alg, encryptingCredentials.Key))
		{
			throw LogHelper.LogExceptionMessage(new SecurityTokenEncryptionFailedException(LogHelper.FormatInvariant("IDX10615: Encryption failed. No support for: Algorithm: '{0}', SecurityKey: '{1}'.", encryptingCredentials.Alg, encryptingCredentials.Key)));
		}
		SymmetricSecurityKey symmetricSecurityKey = null;
		if ("A128CBC-HS256".Equals(encryptingCredentials.Enc, StringComparison.Ordinal))
		{
			symmetricSecurityKey = new SymmetricSecurityKey(JwtTokenUtilities.GenerateKeyBytes(256));
		}
		else if ("A192CBC-HS384".Equals(encryptingCredentials.Enc, StringComparison.Ordinal))
		{
			symmetricSecurityKey = new SymmetricSecurityKey(JwtTokenUtilities.GenerateKeyBytes(384));
		}
		else
		{
			if (!"A256CBC-HS512".Equals(encryptingCredentials.Enc, StringComparison.Ordinal))
			{
				throw LogHelper.LogExceptionMessage(new SecurityTokenEncryptionFailedException(LogHelper.FormatInvariant("IDX10617: Encryption failed. Keywrap is only supported for: '{0}', '{1}' and '{2}'. The content encryption specified is: '{3}'.", "A128CBC-HS256", "A192CBC-HS384", "A256CBC-HS512", encryptingCredentials.Enc)));
			}
			symmetricSecurityKey = new SymmetricSecurityKey(JwtTokenUtilities.GenerateKeyBytes(512));
		}
		byte[] inArray = cryptoProviderFactory.CreateKeyWrapProvider(encryptingCredentials.Key, encryptingCredentials.Alg).WrapKey(symmetricSecurityKey.Key);
		AuthenticatedEncryptionProvider authenticatedEncryptionProvider2 = cryptoProviderFactory.CreateAuthenticatedEncryptionProvider(symmetricSecurityKey, encryptingCredentials.Enc);
		if (authenticatedEncryptionProvider2 == null)
		{
			throw LogHelper.LogExceptionMessage(new SecurityTokenEncryptionFailedException("IDX14103: Failed to create the token encryption provider."));
		}
		JObject jObject2 = CreateDefaultJWEHeader(encryptingCredentials, compressionAlgorithm);
		if (additionalHeaderClaims != null)
		{
			jObject2.Merge(JObject.FromObject(additionalHeaderClaims));
		}
		byte[] plaintext2;
		if (!string.IsNullOrEmpty(compressionAlgorithm))
		{
			try
			{
				plaintext2 = CompressToken(innerJwt, compressionAlgorithm);
			}
			catch (Exception inner2)
			{
				throw LogHelper.LogExceptionMessage(new SecurityTokenCompressionFailedException(LogHelper.FormatInvariant("IDX10680: Failed to compress using algorithm '{0}'.", compressionAlgorithm), inner2));
			}
		}
		else
		{
			plaintext2 = Encoding.UTF8.GetBytes(innerJwt);
		}
		try
		{
			string text2 = Base64UrlEncoder.Encode(Encoding.UTF8.GetBytes(jObject2.ToString(Formatting.None, Array.Empty<JsonConverter>())));
			AuthenticatedEncryptionResult authenticatedEncryptionResult2 = authenticatedEncryptionProvider2.Encrypt(plaintext2, Encoding.ASCII.GetBytes(text2));
			return string.Join(".", text2, Base64UrlEncoder.Encode(inArray), Base64UrlEncoder.Encode(authenticatedEncryptionResult2.IV), Base64UrlEncoder.Encode(authenticatedEncryptionResult2.Ciphertext), Base64UrlEncoder.Encode(authenticatedEncryptionResult2.AuthenticationTag));
		}
		catch (Exception innerException2)
		{
			throw LogHelper.LogExceptionMessage(new SecurityTokenEncryptionFailedException(LogHelper.FormatInvariant("IDX10616: Encryption failed. EncryptionProvider failed for: Algorithm: '{0}', SecurityKey: '{1}'. See inner exception.", encryptingCredentials.Enc, encryptingCredentials.Key), innerException2));
		}
	}

	private IEnumerable<SecurityKey> GetAllSigningKeys(string token, TokenValidationParameters validationParameters)
	{
		LogHelper.LogInformation("IDX10243: Reading issuer signing keys from validation parameters.");
		if (validationParameters.IssuerSigningKey != null)
		{
			yield return validationParameters.IssuerSigningKey;
		}
		if (validationParameters.IssuerSigningKeys == null)
		{
			yield break;
		}
		foreach (SecurityKey issuerSigningKey in validationParameters.IssuerSigningKeys)
		{
			yield return issuerSigningKey;
		}
	}

	private IEnumerable<SecurityKey> GetContentEncryptionKeys(JsonWebToken jwtToken, TokenValidationParameters validationParameters)
	{
		IEnumerable<SecurityKey> enumerable = null;
		if (validationParameters.TokenDecryptionKeyResolver != null)
		{
			enumerable = validationParameters.TokenDecryptionKeyResolver(jwtToken.EncodedToken, jwtToken, jwtToken.Kid, validationParameters);
		}
		else
		{
			SecurityKey securityKey = ResolveTokenDecryptionKey(jwtToken.EncodedToken, jwtToken, validationParameters);
			if (securityKey != null)
			{
				enumerable = new List<SecurityKey> { securityKey };
			}
		}
		if (enumerable == null)
		{
			enumerable = JwtTokenUtilities.GetAllDecryptionKeys(validationParameters);
		}
		if (jwtToken.Alg.Equals("dir", StringComparison.Ordinal))
		{
			return enumerable;
		}
		List<SecurityKey> list = new List<SecurityKey>();
		foreach (SecurityKey item in enumerable)
		{
			if (item.CryptoProviderFactory.IsSupportedAlgorithm(jwtToken.Alg, item))
			{
				byte[] key = item.CryptoProviderFactory.CreateKeyWrapProviderForUnwrap(item, jwtToken.Alg).UnwrapKey(Base64UrlEncoder.DecodeBytes(jwtToken.EncryptedKey));
				list.Add(new SymmetricSecurityKey(key));
			}
		}
		return list;
	}

	internal virtual SecurityKey ResolveIssuerSigningKey(JsonWebToken jwtToken, TokenValidationParameters validationParameters)
	{
		if (validationParameters == null)
		{
			throw LogHelper.LogArgumentNullException("validationParameters");
		}
		if (jwtToken == null)
		{
			throw LogHelper.LogArgumentNullException("jwtToken");
		}
		if (!string.IsNullOrEmpty(jwtToken.Kid))
		{
			string kid = jwtToken.Kid;
			if (validationParameters.IssuerSigningKey != null && string.Equals(validationParameters.IssuerSigningKey.KeyId, kid, (validationParameters.IssuerSigningKey is X509SecurityKey) ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))
			{
				return validationParameters.IssuerSigningKey;
			}
			if (validationParameters.IssuerSigningKeys != null)
			{
				foreach (SecurityKey issuerSigningKey in validationParameters.IssuerSigningKeys)
				{
					if (issuerSigningKey != null && string.Equals(issuerSigningKey.KeyId, kid, (issuerSigningKey is X509SecurityKey) ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))
					{
						return issuerSigningKey;
					}
				}
			}
		}
		if (!string.IsNullOrEmpty(jwtToken.X5t))
		{
			string x5t = jwtToken.X5t;
			if (validationParameters.IssuerSigningKey != null)
			{
				if (string.Equals(validationParameters.IssuerSigningKey.KeyId, x5t, (validationParameters.IssuerSigningKey is X509SecurityKey) ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))
				{
					return validationParameters.IssuerSigningKey;
				}
				if (validationParameters.IssuerSigningKey is X509SecurityKey x509SecurityKey && string.Equals(x509SecurityKey.X5t, x5t, StringComparison.OrdinalIgnoreCase))
				{
					return validationParameters.IssuerSigningKey;
				}
			}
			if (validationParameters.IssuerSigningKeys != null)
			{
				foreach (SecurityKey issuerSigningKey2 in validationParameters.IssuerSigningKeys)
				{
					if (issuerSigningKey2 != null && string.Equals(issuerSigningKey2.KeyId, x5t, (issuerSigningKey2 is X509SecurityKey) ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))
					{
						return issuerSigningKey2;
					}
				}
			}
		}
		return null;
	}

	protected virtual SecurityKey ResolveTokenDecryptionKey(string token, JsonWebToken jwtToken, TokenValidationParameters validationParameters)
	{
		if (jwtToken == null)
		{
			throw LogHelper.LogArgumentNullException("jwtToken");
		}
		if (validationParameters == null)
		{
			throw LogHelper.LogArgumentNullException("validationParameters");
		}
		return JwtTokenUtilities.FindKeyMatch(jwtToken.Kid, jwtToken.X5t, validationParameters.TokenDecryptionKey, validationParameters.TokenDecryptionKeys);
	}

	public virtual JsonWebToken ReadJsonWebToken(string token)
	{
		if (string.IsNullOrEmpty(token))
		{
			throw LogHelper.LogArgumentNullException("token");
		}
		if (token.Length > MaximumTokenSizeInBytes)
		{
			throw LogHelper.LogExceptionMessage(new ArgumentException(LogHelper.FormatInvariant("IDX10209: Token has length: '{0}' which is larger than the MaximumTokenSizeInBytes: '{1}'.", token.Length, MaximumTokenSizeInBytes)));
		}
		return new JsonWebToken(token);
	}

	public virtual SecurityToken ReadToken(string token)
	{
		return ReadJsonWebToken(token);
	}

	public virtual TokenValidationResult ValidateToken(string token, TokenValidationParameters validationParameters)
	{
		if (string.IsNullOrEmpty(token))
		{
			return new TokenValidationResult
			{
				Exception = LogHelper.LogArgumentNullException("token")
			};
		}
		if (validationParameters == null)
		{
			return new TokenValidationResult
			{
				Exception = LogHelper.LogArgumentNullException("validationParameters")
			};
		}
		if (token.Length > MaximumTokenSizeInBytes)
		{
			TokenValidationResult tokenValidationResult = new TokenValidationResult();
			tokenValidationResult.Exception = LogHelper.LogExceptionMessage(new ArgumentException(LogHelper.FormatInvariant("IDX10209: Token has length: '{0}' which is larger than the MaximumTokenSizeInBytes: '{1}'.", token.Length, MaximumTokenSizeInBytes)));
			return tokenValidationResult;
		}
		string[] array = token.Split(new char[1] { '.' }, 6);
		if (array.Length != 3 && array.Length != 5)
		{
			TokenValidationResult tokenValidationResult = new TokenValidationResult();
			tokenValidationResult.Exception = LogHelper.LogExceptionMessage(new ArgumentException(LogHelper.FormatInvariant("IDX14111: JWT: '{0}' must have three segments (JWS) or five segments (JWE).", token)));
			return tokenValidationResult;
		}
		try
		{
			if (array.Length == 5)
			{
				JsonWebToken jsonWebToken = new JsonWebToken(token);
				string token2 = DecryptToken(jsonWebToken, validationParameters);
				JsonWebToken jsonWebToken2 = (jsonWebToken.InnerToken = ValidateSignature(token2, validationParameters));
				TokenValidationResult tokenValidationResult2 = ValidateTokenPayload(jsonWebToken2, validationParameters);
				return new TokenValidationResult
				{
					SecurityToken = jsonWebToken,
					ClaimsIdentity = tokenValidationResult2.ClaimsIdentity,
					IsValid = true
				};
			}
			JsonWebToken jsonWebToken4 = ValidateSignature(token, validationParameters);
			return ValidateTokenPayload(jsonWebToken4, validationParameters);
		}
		catch (Exception exception)
		{
			return new TokenValidationResult
			{
				Exception = exception
			};
		}
	}

	private TokenValidationResult ValidateTokenPayload(JsonWebToken jsonWebToken, TokenValidationParameters validationParameters)
	{
		_ = jsonWebToken.ValidTo;
		DateTime? dateTime = jsonWebToken.ValidTo;
		_ = jsonWebToken.ValidFrom;
		Validators.ValidateLifetime(jsonWebToken.ValidFrom, dateTime, jsonWebToken, validationParameters);
		Validators.ValidateAudience(jsonWebToken.Audiences, jsonWebToken, validationParameters);
		string actualIssuer = Validators.ValidateIssuer(jsonWebToken.Issuer, jsonWebToken, validationParameters);
		Validators.ValidateTokenReplay(dateTime, jsonWebToken.EncodedToken, validationParameters);
		if (validationParameters.ValidateActor && !string.IsNullOrWhiteSpace(jsonWebToken.Actor))
		{
			ValidateToken(jsonWebToken.Actor, validationParameters.ActorValidationParameters ?? validationParameters);
		}
		Validators.ValidateIssuerSecurityKey(jsonWebToken.SigningKey, jsonWebToken, validationParameters);
		JwtTokenUtilities.ValidateTokenType(jsonWebToken.Typ, validationParameters);
		return new TokenValidationResult
		{
			SecurityToken = jsonWebToken,
			ClaimsIdentity = CreateClaimsIdentity(jsonWebToken, validationParameters, actualIssuer),
			IsValid = true
		};
	}

	private JsonWebToken ValidateSignature(string token, TokenValidationParameters validationParameters)
	{
		if (string.IsNullOrWhiteSpace(token))
		{
			throw LogHelper.LogArgumentNullException("token");
		}
		if (validationParameters == null)
		{
			throw LogHelper.LogArgumentNullException("validationParameters");
		}
		if (validationParameters.SignatureValidator != null)
		{
			SecurityToken securityToken = validationParameters.SignatureValidator(token, validationParameters);
			if (securityToken == null)
			{
				throw LogHelper.LogExceptionMessage(new SecurityTokenInvalidSignatureException(LogHelper.FormatInvariant("IDX10505: Signature validation failed. The user defined 'Delegate' specified on TokenValidationParameters returned null when validating token: '{0}'.", token)));
			}
			JsonWebToken jsonWebToken = securityToken as JsonWebToken;
			if (jsonWebToken == null)
			{
				throw LogHelper.LogExceptionMessage(new SecurityTokenInvalidSignatureException(LogHelper.FormatInvariant("IDX10506: Signature validation failed. The user defined 'Delegate' specified on TokenValidationParameters did not return a '{0}', but returned a '{1}' when validating token: '{2}'.", typeof(JsonWebToken), jsonWebToken.GetType(), token)));
			}
			return jsonWebToken;
		}
		JsonWebToken jsonWebToken2 = null;
		if (validationParameters.TokenReader != null)
		{
			SecurityToken securityToken2 = validationParameters.TokenReader(token, validationParameters);
			if (securityToken2 == null)
			{
				throw LogHelper.LogExceptionMessage(new SecurityTokenInvalidSignatureException(LogHelper.FormatInvariant("IDX10510: Signature validation failed. The user defined 'Delegate' specified in TokenValidationParameters returned null when reading token: '{0}'.", token)));
			}
			jsonWebToken2 = securityToken2 as JsonWebToken;
			if (jsonWebToken2 == null)
			{
				throw LogHelper.LogExceptionMessage(new SecurityTokenInvalidSignatureException(LogHelper.FormatInvariant("IDX10509: Signature validation failed. The user defined 'Delegate' specified in TokenValidationParameters did not return a '{0}', but returned a '{1}' when reading token: '{2}'.", typeof(JsonWebToken), securityToken2.GetType(), token)));
			}
		}
		else
		{
			jsonWebToken2 = new JsonWebToken(token);
		}
		byte[] bytes = Encoding.UTF8.GetBytes(jsonWebToken2.EncodedHeader + "." + jsonWebToken2.EncodedPayload);
		if (string.IsNullOrEmpty(jsonWebToken2.EncodedSignature))
		{
			if (validationParameters.RequireSignedTokens)
			{
				throw LogHelper.LogExceptionMessage(new SecurityTokenInvalidSignatureException(LogHelper.FormatInvariant("IDX10504: Unable to validate signature, token does not have a signature: '{0}'.", token)));
			}
			return jsonWebToken2;
		}
		bool flag = false;
		IEnumerable<SecurityKey> enumerable = null;
		if (validationParameters.IssuerSigningKeyResolver != null)
		{
			enumerable = validationParameters.IssuerSigningKeyResolver(token, jsonWebToken2, jsonWebToken2.Kid, validationParameters);
		}
		else
		{
			SecurityKey securityKey = ResolveIssuerSigningKey(jsonWebToken2, validationParameters);
			if (securityKey != null)
			{
				flag = true;
				enumerable = new List<SecurityKey> { securityKey };
			}
		}
		if (enumerable == null)
		{
			enumerable = GetAllSigningKeys(token, validationParameters);
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		bool flag2 = !string.IsNullOrEmpty(jsonWebToken2.Kid);
		byte[] signature;
		try
		{
			signature = Base64UrlEncoder.DecodeBytes(jsonWebToken2.EncodedSignature);
		}
		catch (FormatException innerException)
		{
			throw new SecurityTokenInvalidSignatureException("IDX10508: Signature validation failed. Signature is improperly formatted.", innerException);
		}
		foreach (SecurityKey item in enumerable)
		{
			try
			{
				if (ValidateSignature(bytes, signature, item, jsonWebToken2.Alg, validationParameters))
				{
					LogHelper.LogInformation("IDX10242: Security token: '{0}' has a valid signature.", token);
					jsonWebToken2.SigningKey = item;
					return jsonWebToken2;
				}
			}
			catch (Exception ex)
			{
				stringBuilder.AppendLine(ex.ToString());
			}
			if (item != null)
			{
				stringBuilder2.AppendLine(item.ToString() + " , KeyId: " + item.KeyId);
				if (flag2 && !flag && item.KeyId != null)
				{
					flag = jsonWebToken2.Kid.Equals(item.KeyId, (item is X509SecurityKey) ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
				}
			}
		}
		if (flag2)
		{
			if (flag)
			{
				throw LogHelper.LogExceptionMessage(new SecurityTokenInvalidSignatureException(LogHelper.FormatInvariant("IDX10511: Signature validation failed. Keys tried: '{0}'. \nkid: '{1}'. \nExceptions caught:\n '{2}'.\ntoken: '{3}'.", stringBuilder2, jsonWebToken2.Kid, stringBuilder, jsonWebToken2)));
			}
			throw LogHelper.LogExceptionMessage(new SecurityTokenSignatureKeyNotFoundException(LogHelper.FormatInvariant("IDX10501: Signature validation failed. Unable to match key: \nkid: '{0}'.\nExceptions caught:\n '{1}'. \ntoken: '{2}'.", jsonWebToken2.Kid, stringBuilder, jsonWebToken2)));
		}
		if (stringBuilder2.Length > 0)
		{
			throw LogHelper.LogExceptionMessage(new SecurityTokenInvalidSignatureException(LogHelper.FormatInvariant("IDX10503: Signature validation failed. Keys tried: '{0}'.\nExceptions caught:\n '{1}'.\ntoken: '{2}'.", stringBuilder2, stringBuilder, jsonWebToken2)));
		}
		throw LogHelper.LogExceptionMessage(new SecurityTokenSignatureKeyNotFoundException("IDX10500: Signature validation failed. No security keys were provided to validate the signature."));
	}

	private bool ValidateSignature(byte[] encodedBytes, byte[] signature, SecurityKey key, string algorithm, TokenValidationParameters validationParameters)
	{
		CryptoProviderFactory cryptoProviderFactory = validationParameters.CryptoProviderFactory ?? key.CryptoProviderFactory;
		if (!cryptoProviderFactory.IsSupportedAlgorithm(algorithm, key))
		{
			LogHelper.LogInformation("IDX14000: Signing JWT is not supported for: Algorithm: '{0}', SecurityKey: '{1}'.", algorithm, key);
			return false;
		}
		SignatureProvider signatureProvider = cryptoProviderFactory.CreateForVerifying(key, algorithm);
		if (signatureProvider == null)
		{
			throw LogHelper.LogExceptionMessage(new InvalidOperationException(LogHelper.FormatInvariant("IDX10647: A CustomCryptoProvider was set and returned 'true' for IsSupportedAlgorithm(Algorithm: '{0}'), but Create.(algorithm, args) as '{1}' == NULL.", (key == null) ? "Null" : key.ToString(), (algorithm == null) ? "Null" : algorithm)));
		}
		try
		{
			return signatureProvider.Verify(encodedBytes, signature);
		}
		finally
		{
			cryptoProviderFactory.ReleaseSignatureProvider(signatureProvider);
		}
	}
}
