using System.Collections.Generic;
using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Xml;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;

namespace System.IdentityModel.Tokens.Jwt;

internal class JwtSecurityTokenHandler : SecurityTokenHandler
{
	private delegate bool CertMatcher(X509Certificate2 cert);

	private ISet<string> _inboundClaimFilter;

	private IDictionary<string, string> _inboundClaimTypeMap;

	private static string _jsonClaimType;

	private const string _namespace = "http://schemas.xmlsoap.org/ws/2005/05/identity/claimproperties";

	private IDictionary<string, string> _outboundClaimTypeMap;

	private IDictionary<string, string> _outboundAlgorithmMap;

	private static string _shortClaimType;

	private bool _mapInboundClaims = DefaultMapInboundClaims;

	public static IDictionary<string, string> DefaultInboundClaimTypeMap;

	public static bool DefaultMapInboundClaims;

	public static IDictionary<string, string> DefaultOutboundClaimTypeMap;

	public static ISet<string> DefaultInboundClaimFilter;

	public static IDictionary<string, string> DefaultOutboundAlgorithmMap;

	public bool MapInboundClaims
	{
		get
		{
			return _mapInboundClaims;
		}
		set
		{
			if ((!_mapInboundClaims & value) && _inboundClaimTypeMap.Count == 0)
			{
				_inboundClaimTypeMap = new Dictionary<string, string>(DefaultInboundClaimTypeMap);
			}
			_mapInboundClaims = value;
		}
	}

	public IDictionary<string, string> InboundClaimTypeMap
	{
		get
		{
			return _inboundClaimTypeMap;
		}
		set
		{
			_inboundClaimTypeMap = value ?? throw LogHelper.LogArgumentNullException("value");
		}
	}

	public IDictionary<string, string> OutboundClaimTypeMap
	{
		get
		{
			return _outboundClaimTypeMap;
		}
		set
		{
			if (value == null)
			{
				throw LogHelper.LogArgumentNullException("value");
			}
			_outboundClaimTypeMap = value;
		}
	}

	public IDictionary<string, string> OutboundAlgorithmMap => _outboundAlgorithmMap;

	public ISet<string> InboundClaimFilter
	{
		get
		{
			return _inboundClaimFilter;
		}
		set
		{
			if (value == null)
			{
				throw LogHelper.LogArgumentNullException("value");
			}
			_inboundClaimFilter = value;
		}
	}

	public static string ShortClaimTypeProperty
	{
		get
		{
			return _shortClaimType;
		}
		set
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				throw LogHelper.LogArgumentNullException("value");
			}
			_shortClaimType = value;
		}
	}

	public static string JsonClaimTypeProperty
	{
		get
		{
			return _jsonClaimType;
		}
		set
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				throw LogHelper.LogArgumentNullException("value");
			}
			_jsonClaimType = value;
		}
	}

	public override bool CanValidateToken => true;

	public override bool CanWriteToken => true;

	public override Type TokenType => typeof(JwtSecurityToken);

	static JwtSecurityTokenHandler()
	{
		_jsonClaimType = "http://schemas.xmlsoap.org/ws/2005/05/identity/claimproperties/json_type";
		_shortClaimType = "http://schemas.xmlsoap.org/ws/2005/05/identity/claimproperties/ShortTypeName";
		DefaultInboundClaimTypeMap = ClaimTypeMapping.InboundClaimTypeMap;
		DefaultMapInboundClaims = true;
		DefaultOutboundClaimTypeMap = ClaimTypeMapping.OutboundClaimTypeMap;
		DefaultInboundClaimFilter = ClaimTypeMapping.InboundClaimFilter;
		LogHelper.LogVerbose("Assembly version info: " + typeof(JwtSecurityTokenHandler).AssemblyQualifiedName);
		DefaultOutboundAlgorithmMap = new Dictionary<string, string>
		{
			{ "http://www.w3.org/2001/04/xmldsig-more#ecdsa-sha256", "ES256" },
			{ "http://www.w3.org/2001/04/xmldsig-more#ecdsa-sha384", "ES384" },
			{ "http://www.w3.org/2001/04/xmldsig-more#ecdsa-sha512", "ES512" },
			{ "http://www.w3.org/2001/04/xmldsig-more#hmac-sha256", "HS256" },
			{ "http://www.w3.org/2001/04/xmldsig-more#hmac-sha384", "HS384" },
			{ "http://www.w3.org/2001/04/xmldsig-more#hmac-sha512", "HS512" },
			{ "http://www.w3.org/2001/04/xmldsig-more#rsa-sha256", "RS256" },
			{ "http://www.w3.org/2001/04/xmldsig-more#rsa-sha384", "RS384" },
			{ "http://www.w3.org/2001/04/xmldsig-more#rsa-sha512", "RS512" }
		};
	}

	public JwtSecurityTokenHandler()
	{
		if (_mapInboundClaims)
		{
			_inboundClaimTypeMap = new Dictionary<string, string>(DefaultInboundClaimTypeMap);
		}
		else
		{
			_inboundClaimTypeMap = new Dictionary<string, string>();
		}
		_outboundClaimTypeMap = new Dictionary<string, string>(DefaultOutboundClaimTypeMap);
		_inboundClaimFilter = new HashSet<string>(DefaultInboundClaimFilter);
		_outboundAlgorithmMap = new Dictionary<string, string>(DefaultOutboundAlgorithmMap);
	}

	public override bool CanReadToken(string token)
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
		LogHelper.LogInformation("IDX12720: Token string does not match the token formats: JWE (header.encryptedKey.iv.ciphertext.tag) or JWS (header.payload.signature)");
		return false;
	}

	public virtual string CreateEncodedJwt(SecurityTokenDescriptor tokenDescriptor)
	{
		if (tokenDescriptor == null)
		{
			throw LogHelper.LogArgumentNullException("tokenDescriptor");
		}
		return CreateJwtSecurityToken(tokenDescriptor).RawData;
	}

	public virtual string CreateEncodedJwt(string issuer, string audience, ClaimsIdentity subject, DateTime? notBefore, DateTime? expires, DateTime? issuedAt, SigningCredentials signingCredentials)
	{
		return CreateJwtSecurityTokenPrivate(issuer, audience, subject, notBefore, expires, issuedAt, signingCredentials, null).RawData;
	}

	public virtual string CreateEncodedJwt(string issuer, string audience, ClaimsIdentity subject, DateTime? notBefore, DateTime? expires, DateTime? issuedAt, SigningCredentials signingCredentials, EncryptingCredentials encryptingCredentials)
	{
		return CreateJwtSecurityTokenPrivate(issuer, audience, subject, notBefore, expires, issuedAt, signingCredentials, encryptingCredentials).RawData;
	}

	public virtual JwtSecurityToken CreateJwtSecurityToken(SecurityTokenDescriptor tokenDescriptor)
	{
		if (tokenDescriptor == null)
		{
			throw LogHelper.LogArgumentNullException("tokenDescriptor");
		}
		return CreateJwtSecurityTokenPrivate(tokenDescriptor.Issuer, tokenDescriptor.Audience, tokenDescriptor.Subject, tokenDescriptor.NotBefore, tokenDescriptor.Expires, tokenDescriptor.IssuedAt, tokenDescriptor.SigningCredentials, tokenDescriptor.EncryptingCredentials);
	}

	public virtual JwtSecurityToken CreateJwtSecurityToken(string issuer, string audience, ClaimsIdentity subject, DateTime? notBefore, DateTime? expires, DateTime? issuedAt, SigningCredentials signingCredentials, EncryptingCredentials encryptingCredentials)
	{
		return CreateJwtSecurityTokenPrivate(issuer, audience, subject, notBefore, expires, issuedAt, signingCredentials, encryptingCredentials);
	}

	public virtual JwtSecurityToken CreateJwtSecurityToken(string issuer = null, string audience = null, ClaimsIdentity subject = null, DateTime? notBefore = null, DateTime? expires = null, DateTime? issuedAt = null, SigningCredentials signingCredentials = null)
	{
		return CreateJwtSecurityTokenPrivate(issuer, audience, subject, notBefore, expires, issuedAt, signingCredentials, null);
	}

	public override SecurityToken CreateToken(SecurityTokenDescriptor tokenDescriptor)
	{
		if (tokenDescriptor == null)
		{
			throw LogHelper.LogArgumentNullException("tokenDescriptor");
		}
		return CreateJwtSecurityTokenPrivate(tokenDescriptor.Issuer, tokenDescriptor.Audience, tokenDescriptor.Subject, tokenDescriptor.NotBefore, tokenDescriptor.Expires, tokenDescriptor.IssuedAt, tokenDescriptor.SigningCredentials, tokenDescriptor.EncryptingCredentials);
	}

	private JwtSecurityToken CreateJwtSecurityTokenPrivate(string issuer, string audience, ClaimsIdentity subject, DateTime? notBefore, DateTime? expires, DateTime? issuedAt, SigningCredentials signingCredentials, EncryptingCredentials encryptingCredentials)
	{
		if (SetDefaultTimesOnTokenCreation && (!expires.HasValue || !issuedAt.HasValue || !notBefore.HasValue))
		{
			DateTime utcNow = DateTime.UtcNow;
			if (!expires.HasValue)
			{
				expires = utcNow + TimeSpan.FromMinutes(TokenLifetimeInMinutes);
			}
			if (!issuedAt.HasValue)
			{
				issuedAt = utcNow;
			}
			if (!notBefore.HasValue)
			{
				notBefore = utcNow;
			}
		}
		LogHelper.LogVerbose("IDX12721: Creating JwtSecurityToken: Issuer: '{0}', Audience: '{1}'", audience ?? "null", issuer ?? "null");
		JwtPayload jwtPayload = new JwtPayload(issuer, audience, (subject == null) ? null : OutboundClaimTypeTransform(subject.Claims), notBefore, expires, issuedAt);
		JwtHeader jwtHeader = ((signingCredentials == null) ? new JwtHeader() : new JwtHeader(signingCredentials, OutboundAlgorithmMap));
		if (subject?.Actor != null)
		{
			jwtPayload.AddClaim(new Claim("actort", CreateActorValue(subject.Actor)));
		}
		string text = jwtHeader.Base64UrlEncode();
		string text2 = jwtPayload.Base64UrlEncode();
		string text3 = ((signingCredentials == null) ? string.Empty : JwtTokenUtilities.CreateEncodedSignature(text + "." + text2, signingCredentials));
		LogHelper.LogInformation("IDX12722: Creating security token from the header: '{0}', payload: '{1}' and raw signature: '{2}'.", text, text2, text3);
		if (encryptingCredentials != null)
		{
			return EncryptToken(new JwtSecurityToken(jwtHeader, jwtPayload, text, text2, text3), encryptingCredentials);
		}
		return new JwtSecurityToken(jwtHeader, jwtPayload, text, text2, text3);
	}

	private JwtSecurityToken EncryptToken(JwtSecurityToken innerJwt, EncryptingCredentials encryptingCredentials)
	{
		CryptoProviderFactory cryptoProviderFactory = encryptingCredentials.CryptoProviderFactory ?? encryptingCredentials.Key.CryptoProviderFactory;
		if (cryptoProviderFactory == null)
		{
			throw LogHelper.LogExceptionMessage(new ArgumentException("IDX12733: Unable to obtain a CryptoProviderFactory, both EncryptingCredentials.CryptoProviderFactory and EncryptingCredentials.Key.CrypoProviderFactory are both null."));
		}
		if (encryptingCredentials == null)
		{
			throw LogHelper.LogArgumentNullException("encryptingCredentials");
		}
		if ("dir".Equals(encryptingCredentials.Alg, StringComparison.Ordinal))
		{
			if (!cryptoProviderFactory.IsSupportedAlgorithm(encryptingCredentials.Enc, encryptingCredentials.Key))
			{
				throw LogHelper.LogExceptionMessage(new SecurityTokenEncryptionFailedException(LogHelper.FormatInvariant("IDX10615: Encryption failed. No support for: Algorithm: '{0}', SecurityKey: '{1}'.", encryptingCredentials.Enc, encryptingCredentials.Key)));
			}
			JwtHeader jwtHeader = new JwtHeader(encryptingCredentials, OutboundAlgorithmMap);
			AuthenticatedEncryptionProvider authenticatedEncryptionProvider = cryptoProviderFactory.CreateAuthenticatedEncryptionProvider(encryptingCredentials.Key, encryptingCredentials.Enc);
			if (authenticatedEncryptionProvider == null)
			{
				throw LogHelper.LogExceptionMessage(new SecurityTokenEncryptionFailedException("IDX12730: Failed to create the token encryption provider."));
			}
			try
			{
				AuthenticatedEncryptionResult authenticatedEncryptionResult = authenticatedEncryptionProvider.Encrypt(Encoding.UTF8.GetBytes(innerJwt.RawData), Encoding.ASCII.GetBytes(jwtHeader.Base64UrlEncode()));
				return new JwtSecurityToken(jwtHeader, innerJwt, jwtHeader.Base64UrlEncode(), string.Empty, Base64UrlEncoder.Encode(authenticatedEncryptionResult.IV), Base64UrlEncoder.Encode(authenticatedEncryptionResult.Ciphertext), Base64UrlEncoder.Encode(authenticatedEncryptionResult.AuthenticationTag));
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
			throw LogHelper.LogExceptionMessage(new SecurityTokenEncryptionFailedException("IDX12730: Failed to create the token encryption provider."));
		}
		try
		{
			JwtHeader jwtHeader2 = new JwtHeader(encryptingCredentials, OutboundAlgorithmMap);
			AuthenticatedEncryptionResult authenticatedEncryptionResult2 = authenticatedEncryptionProvider2.Encrypt(Encoding.UTF8.GetBytes(innerJwt.RawData), Encoding.ASCII.GetBytes(jwtHeader2.Base64UrlEncode()));
			return new JwtSecurityToken(jwtHeader2, innerJwt, jwtHeader2.Base64UrlEncode(), Base64UrlEncoder.Encode(inArray), Base64UrlEncoder.Encode(authenticatedEncryptionResult2.IV), Base64UrlEncoder.Encode(authenticatedEncryptionResult2.Ciphertext), Base64UrlEncoder.Encode(authenticatedEncryptionResult2.AuthenticationTag));
		}
		catch (Exception innerException2)
		{
			throw LogHelper.LogExceptionMessage(new SecurityTokenEncryptionFailedException(LogHelper.FormatInvariant("IDX10616: Encryption failed. EncryptionProvider failed for: Algorithm: '{0}', SecurityKey: '{1}'. See inner exception.", encryptingCredentials.Enc, encryptingCredentials.Key), innerException2));
		}
	}

	private IEnumerable<Claim> OutboundClaimTypeTransform(IEnumerable<Claim> claims)
	{
		foreach (Claim claim in claims)
		{
			string value = null;
			if (_outboundClaimTypeMap.TryGetValue(claim.Type, out value))
			{
				yield return new Claim(value, claim.Value, claim.ValueType, claim.Issuer, claim.OriginalIssuer, claim.Subject);
			}
			else
			{
				yield return claim;
			}
		}
	}

	public JwtSecurityToken ReadJwtToken(string token)
	{
		if (string.IsNullOrEmpty(token))
		{
			throw LogHelper.LogArgumentNullException("token");
		}
		if (token.Length > MaximumTokenSizeInBytes)
		{
			throw LogHelper.LogExceptionMessage(new ArgumentException(LogHelper.FormatInvariant("IDX10209: Token has length: '{0}' which is larger than the MaximumTokenSizeInBytes: '{1}'.", token.Length, MaximumTokenSizeInBytes)));
		}
		if (!CanReadToken(token))
		{
			throw LogHelper.LogExceptionMessage(new ArgumentException(LogHelper.FormatInvariant("IDX12709: CanReadToken() returned false. JWT is not well formed: '{0}'.\nThe token needs to be in JWS or JWE Compact Serialization Format. (JWS): 'EncodedHeader.EndcodedPayload.EncodedSignature'. (JWE): 'EncodedProtectedHeader.EncodedEncryptedKey.EncodedInitializationVector.EncodedCiphertext.EncodedAuthenticationTag'.", token)));
		}
		JwtSecurityToken jwtSecurityToken = new JwtSecurityToken();
		jwtSecurityToken.Decode(token.Split('.'), token);
		return jwtSecurityToken;
	}

	public override SecurityToken ReadToken(string token)
	{
		return ReadJwtToken(token);
	}

	public override SecurityToken ReadToken(XmlReader reader, TokenValidationParameters validationParameters)
	{
		throw new NotImplementedException();
	}

	public override ClaimsPrincipal ValidateToken(string token, TokenValidationParameters validationParameters, out SecurityToken validatedToken)
	{
		if (string.IsNullOrWhiteSpace(token))
		{
			throw LogHelper.LogArgumentNullException("token");
		}
		if (validationParameters == null)
		{
			throw LogHelper.LogArgumentNullException("validationParameters");
		}
		if (token.Length > MaximumTokenSizeInBytes)
		{
			throw LogHelper.LogExceptionMessage(new ArgumentException(LogHelper.FormatInvariant("IDX10209: Token has length: '{0}' which is larger than the MaximumTokenSizeInBytes: '{1}'.", token.Length, MaximumTokenSizeInBytes)));
		}
		string[] array = token.Split(new char[1] { '.' }, 6);
		if (array.Length != 3 && array.Length != 5)
		{
			throw LogHelper.LogExceptionMessage(new ArgumentException(LogHelper.FormatInvariant("IDX12741: JWT: '{0}' must have three segments (JWS) or five segments (JWE).", token)));
		}
		if (array.Length == 5)
		{
			JwtSecurityToken jwtSecurityToken = ReadJwtToken(token);
			string token2 = DecryptToken(jwtSecurityToken, validationParameters);
			JwtSecurityToken jwtToken = (jwtSecurityToken.InnerToken = ValidateSignature(token2, validationParameters));
			validatedToken = jwtSecurityToken;
			return ValidateTokenPayload(jwtToken, validationParameters);
		}
		validatedToken = ValidateSignature(token, validationParameters);
		return ValidateTokenPayload(validatedToken as JwtSecurityToken, validationParameters);
	}

	protected ClaimsPrincipal ValidateTokenPayload(JwtSecurityToken jwtToken, TokenValidationParameters validationParameters)
	{
		DateTime? expires = ((!jwtToken.Payload.Exp.HasValue) ? ((DateTime?)null) : new DateTime?(jwtToken.ValidTo));
		DateTime? notBefore = ((!jwtToken.Payload.Nbf.HasValue) ? ((DateTime?)null) : new DateTime?(jwtToken.ValidFrom));
		ValidateLifetime(notBefore, expires, jwtToken, validationParameters);
		ValidateAudience(jwtToken.Audiences, jwtToken, validationParameters);
		string issuer = ValidateIssuer(jwtToken.Issuer, jwtToken, validationParameters);
		ValidateTokenReplay(expires, jwtToken.RawData, validationParameters);
		if (validationParameters.ValidateActor && !string.IsNullOrWhiteSpace(jwtToken.Actor))
		{
			ValidateToken(jwtToken.Actor, validationParameters.ActorValidationParameters ?? validationParameters, out var _);
		}
		ValidateIssuerSecurityKey(jwtToken.SigningKey, jwtToken, validationParameters);
		JwtTokenUtilities.ValidateTokenType(jwtToken.Header.Typ, validationParameters);
		ClaimsIdentity claimsIdentity = CreateClaimsIdentity(jwtToken, issuer, validationParameters);
		if (validationParameters.SaveSigninToken)
		{
			claimsIdentity.BootstrapContext = jwtToken.RawData;
		}
		LogHelper.LogInformation("IDX10241: Security token validated. token: '{0}'.", jwtToken.RawData);
		return new ClaimsPrincipal(claimsIdentity);
	}

	public override string WriteToken(SecurityToken token)
	{
		if (token == null)
		{
			throw LogHelper.LogArgumentNullException("token");
		}
		if (!(token is JwtSecurityToken { EncodedPayload: var encodedPayload } jwtSecurityToken))
		{
			throw LogHelper.LogExceptionMessage(new ArgumentException(LogHelper.FormatInvariant("IDX12706: '{0}' can only write SecurityTokens of type: '{1}', 'token' type is: '{2}'.", GetType(), typeof(JwtSecurityToken), token.GetType()), "token"));
		}
		string text = string.Empty;
		string empty = string.Empty;
		if (jwtSecurityToken.InnerToken != null)
		{
			if (jwtSecurityToken.SigningCredentials != null)
			{
				throw LogHelper.LogExceptionMessage(new SecurityTokenEncryptionFailedException("IDX12736: JwtSecurityToken.SigningCredentials is not supported when JwtSecurityToken.InnerToken is set."));
			}
			if (jwtSecurityToken.InnerToken.Header.EncryptingCredentials != null)
			{
				throw LogHelper.LogExceptionMessage(new SecurityTokenEncryptionFailedException("IDX12737: EncryptingCredentials set on JwtSecurityToken.InnerToken is not supported."));
			}
			if (jwtSecurityToken.Header.EncryptingCredentials == null)
			{
				throw LogHelper.LogExceptionMessage(new SecurityTokenEncryptionFailedException("IDX12735: If JwtSecurityToken.InnerToken != null, then JwtSecurityToken.Header.EncryptingCredentials must be set."));
			}
			if (jwtSecurityToken.InnerToken.SigningCredentials != null)
			{
				text = JwtTokenUtilities.CreateEncodedSignature(jwtSecurityToken.InnerToken.EncodedHeader + "." + jwtSecurityToken.EncodedPayload, jwtSecurityToken.InnerToken.SigningCredentials);
			}
			return EncryptToken(new JwtSecurityToken(jwtSecurityToken.InnerToken.Header, jwtSecurityToken.InnerToken.Payload, jwtSecurityToken.InnerToken.EncodedHeader, encodedPayload, text), jwtSecurityToken.EncryptingCredentials).RawData;
		}
		JwtHeader jwtHeader = ((jwtSecurityToken.EncryptingCredentials == null) ? jwtSecurityToken.Header : new JwtHeader(jwtSecurityToken.SigningCredentials));
		empty = jwtHeader.Base64UrlEncode();
		if (jwtSecurityToken.SigningCredentials != null)
		{
			text = JwtTokenUtilities.CreateEncodedSignature(empty + "." + encodedPayload, jwtSecurityToken.SigningCredentials);
		}
		if (jwtSecurityToken.EncryptingCredentials != null)
		{
			return EncryptToken(new JwtSecurityToken(jwtHeader, jwtSecurityToken.Payload, empty, encodedPayload, text), jwtSecurityToken.EncryptingCredentials).RawData;
		}
		return empty + "." + encodedPayload + "." + text;
	}

	private bool ValidateSignature(byte[] encodedBytes, byte[] signature, SecurityKey key, string algorithm, TokenValidationParameters validationParameters)
	{
		CryptoProviderFactory cryptoProviderFactory = validationParameters.CryptoProviderFactory ?? key.CryptoProviderFactory;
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

	protected virtual JwtSecurityToken ValidateSignature(string token, TokenValidationParameters validationParameters)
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
			if (!(securityToken is JwtSecurityToken result))
			{
				throw LogHelper.LogExceptionMessage(new SecurityTokenInvalidSignatureException(LogHelper.FormatInvariant("IDX10506: Signature validation failed. The user defined 'Delegate' specified on TokenValidationParameters did not return a '{0}', but returned a '{1}' when validating token: '{2}'.", typeof(JwtSecurityToken), securityToken.GetType(), token)));
			}
			return result;
		}
		JwtSecurityToken jwtSecurityToken = null;
		if (validationParameters.TokenReader != null)
		{
			SecurityToken securityToken2 = validationParameters.TokenReader(token, validationParameters);
			if (securityToken2 == null)
			{
				throw LogHelper.LogExceptionMessage(new SecurityTokenInvalidSignatureException(LogHelper.FormatInvariant("IDX10510: Signature validation failed. The user defined 'Delegate' specified in TokenValidationParameters returned null when reading token: '{0}'.", token)));
			}
			jwtSecurityToken = securityToken2 as JwtSecurityToken;
			if (jwtSecurityToken == null)
			{
				throw LogHelper.LogExceptionMessage(new SecurityTokenInvalidSignatureException(LogHelper.FormatInvariant("IDX10509: Signature validation failed. The user defined 'Delegate' specified in TokenValidationParameters did not return a '{0}', but returned a '{1}' when reading token: '{2}'.", typeof(JwtSecurityToken), securityToken2.GetType(), token)));
			}
		}
		else
		{
			jwtSecurityToken = ReadJwtToken(token);
		}
		byte[] bytes = Encoding.UTF8.GetBytes(jwtSecurityToken.RawHeader + "." + jwtSecurityToken.RawPayload);
		if (string.IsNullOrEmpty(jwtSecurityToken.RawSignature))
		{
			if (validationParameters.RequireSignedTokens)
			{
				throw LogHelper.LogExceptionMessage(new SecurityTokenInvalidSignatureException(LogHelper.FormatInvariant("IDX10504: Unable to validate signature, token does not have a signature: '{0}'.", token)));
			}
			return jwtSecurityToken;
		}
		bool flag = false;
		IEnumerable<SecurityKey> enumerable = null;
		if (validationParameters.IssuerSigningKeyResolver != null)
		{
			enumerable = validationParameters.IssuerSigningKeyResolver(token, jwtSecurityToken, jwtSecurityToken.Header.Kid, validationParameters);
		}
		else
		{
			SecurityKey securityKey = ResolveIssuerSigningKey(token, jwtSecurityToken, validationParameters);
			if (securityKey != null)
			{
				flag = true;
				enumerable = new List<SecurityKey> { securityKey };
			}
		}
		if (enumerable == null)
		{
			enumerable = GetAllSigningKeys(token, jwtSecurityToken, jwtSecurityToken.Header.Kid, validationParameters);
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		bool flag2 = !string.IsNullOrEmpty(jwtSecurityToken.Header.Kid);
		byte[] signature;
		try
		{
			signature = Base64UrlEncoder.DecodeBytes(jwtSecurityToken.RawSignature);
		}
		catch (FormatException innerException)
		{
			throw new SecurityTokenInvalidSignatureException("IDX10508: Signature validation failed. Signature is improperly formatted.", innerException);
		}
		foreach (SecurityKey item in enumerable)
		{
			try
			{
				if (ValidateSignature(bytes, signature, item, jwtSecurityToken.Header.Alg, validationParameters))
				{
					LogHelper.LogInformation("IDX10242: Security token: '{0}' has a valid signature.", token);
					jwtSecurityToken.SigningKey = item;
					return jwtSecurityToken;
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
					flag = jwtSecurityToken.Header.Kid.Equals(item.KeyId, (item is X509SecurityKey) ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
				}
			}
		}
		if (flag2)
		{
			if (flag)
			{
				throw LogHelper.LogExceptionMessage(new SecurityTokenInvalidSignatureException(LogHelper.FormatInvariant("IDX10511: Signature validation failed. Keys tried: '{0}'. \nkid: '{1}'. \nExceptions caught:\n '{2}'.\ntoken: '{3}'.", stringBuilder2, jwtSecurityToken.Header.Kid, stringBuilder, jwtSecurityToken)));
			}
			throw LogHelper.LogExceptionMessage(new SecurityTokenSignatureKeyNotFoundException(LogHelper.FormatInvariant("IDX10501: Signature validation failed. Unable to match key: \nkid: '{0}'.\nExceptions caught:\n '{1}'. \ntoken: '{2}'.", jwtSecurityToken.Header.Kid, stringBuilder, jwtSecurityToken)));
		}
		if (stringBuilder2.Length > 0)
		{
			throw LogHelper.LogExceptionMessage(new SecurityTokenInvalidSignatureException(LogHelper.FormatInvariant("IDX10503: Signature validation failed. Keys tried: '{0}'.\nExceptions caught:\n '{1}'.\ntoken: '{2}'.", stringBuilder2, stringBuilder, jwtSecurityToken)));
		}
		throw LogHelper.LogExceptionMessage(new SecurityTokenSignatureKeyNotFoundException("IDX10500: Signature validation failed. No security keys were provided to validate the signature."));
	}

	private IEnumerable<SecurityKey> GetAllSigningKeys(string token, JwtSecurityToken securityToken, string kid, TokenValidationParameters validationParameters)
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

	private IEnumerable<SecurityKey> GetAllDecryptionKeys(TokenValidationParameters validationParameters)
	{
		if (validationParameters.TokenDecryptionKey != null)
		{
			yield return validationParameters.TokenDecryptionKey;
		}
		if (validationParameters.TokenDecryptionKeys == null)
		{
			yield break;
		}
		foreach (SecurityKey tokenDecryptionKey in validationParameters.TokenDecryptionKeys)
		{
			yield return tokenDecryptionKey;
		}
	}

	protected virtual ClaimsIdentity CreateClaimsIdentity(JwtSecurityToken jwtToken, string issuer, TokenValidationParameters validationParameters)
	{
		if (jwtToken == null)
		{
			throw LogHelper.LogArgumentNullException("jwtToken");
		}
		if (validationParameters == null)
		{
			throw LogHelper.LogArgumentNullException("validationParameters");
		}
		string actualIssuer = issuer;
		if (string.IsNullOrWhiteSpace(issuer))
		{
			LogHelper.LogVerbose("IDX10244: Issuer is null or empty. Using runtime default for creating claims '{0}'.", "LOCAL AUTHORITY");
			actualIssuer = "LOCAL AUTHORITY";
		}
		if (!MapInboundClaims)
		{
			return CreateClaimsIdentityWithoutMapping(jwtToken, actualIssuer, validationParameters);
		}
		return CreateClaimsIdentityWithMapping(jwtToken, actualIssuer, validationParameters);
	}

	private ClaimsIdentity CreateClaimsIdentityWithMapping(JwtSecurityToken jwtToken, string actualIssuer, TokenValidationParameters validationParameters)
	{
		ClaimsIdentity claimsIdentity = validationParameters.CreateClaimsIdentity(jwtToken, actualIssuer);
		foreach (Claim claim2 in jwtToken.Claims)
		{
			if (_inboundClaimFilter.Contains(claim2.Type))
			{
				continue;
			}
			bool flag = true;
			if (!_inboundClaimTypeMap.TryGetValue(claim2.Type, out var value))
			{
				value = claim2.Type;
				flag = false;
			}
			if (value == "http://schemas.xmlsoap.org/ws/2009/09/identity/claims/actor")
			{
				if (claimsIdentity.Actor != null)
				{
					throw LogHelper.LogExceptionMessage(new InvalidOperationException(LogHelper.FormatInvariant("IDX12710: Only a single 'Actor' is supported. Found second claim of type: '{0}', value: '{1}'", "actort", claim2.Value)));
				}
				if (CanReadToken(claim2.Value))
				{
					JwtSecurityToken jwtToken2 = ReadToken(claim2.Value) as JwtSecurityToken;
					claimsIdentity.Actor = CreateClaimsIdentity(jwtToken2, actualIssuer, validationParameters);
				}
			}
			Claim claim = new Claim(value, claim2.Value, claim2.ValueType, actualIssuer, actualIssuer, claimsIdentity);
			if (claim2.Properties.Count > 0)
			{
				foreach (KeyValuePair<string, string> property in claim2.Properties)
				{
					claim.Properties[property.Key] = property.Value;
				}
			}
			if (flag)
			{
				claim.Properties[ShortClaimTypeProperty] = claim2.Type;
			}
			claimsIdentity.AddClaim(claim);
		}
		return claimsIdentity;
	}

	private ClaimsIdentity CreateClaimsIdentityWithoutMapping(JwtSecurityToken jwtToken, string actualIssuer, TokenValidationParameters validationParameters)
	{
		ClaimsIdentity claimsIdentity = validationParameters.CreateClaimsIdentity(jwtToken, actualIssuer);
		foreach (Claim claim2 in jwtToken.Claims)
		{
			if (_inboundClaimFilter.Contains(claim2.Type))
			{
				continue;
			}
			string type = claim2.Type;
			if (type == "http://schemas.xmlsoap.org/ws/2009/09/identity/claims/actor")
			{
				if (claimsIdentity.Actor != null)
				{
					throw LogHelper.LogExceptionMessage(new InvalidOperationException(LogHelper.FormatInvariant("IDX12710: Only a single 'Actor' is supported. Found second claim of type: '{0}', value: '{1}'", "actort", claim2.Value)));
				}
				if (CanReadToken(claim2.Value))
				{
					JwtSecurityToken jwtToken2 = ReadToken(claim2.Value) as JwtSecurityToken;
					claimsIdentity.Actor = CreateClaimsIdentity(jwtToken2, actualIssuer, validationParameters);
				}
			}
			Claim claim = new Claim(type, claim2.Value, claim2.ValueType, actualIssuer, actualIssuer, claimsIdentity);
			if (claim2.Properties.Count > 0)
			{
				foreach (KeyValuePair<string, string> property in claim2.Properties)
				{
					claim.Properties[property.Key] = property.Value;
				}
			}
			claimsIdentity.AddClaim(claim);
		}
		return claimsIdentity;
	}

	protected virtual string CreateActorValue(ClaimsIdentity actor)
	{
		if (actor == null)
		{
			throw LogHelper.LogArgumentNullException("actor");
		}
		if (actor.BootstrapContext != null)
		{
			if (actor.BootstrapContext is string result)
			{
				LogHelper.LogVerbose("IDX12713: Creating actor value using actor.BootstrapContext(as string)");
				return result;
			}
			if (actor.BootstrapContext is JwtSecurityToken jwtSecurityToken)
			{
				if (jwtSecurityToken.RawData != null)
				{
					LogHelper.LogVerbose("IDX12714: Creating actor value using actor.BootstrapContext.rawData");
					return jwtSecurityToken.RawData;
				}
				LogHelper.LogVerbose("IDX12715: Creating actor value by writing the JwtSecurityToken created from actor.BootstrapContext");
				return WriteToken(jwtSecurityToken);
			}
			LogHelper.LogVerbose("IDX12711: actor.BootstrapContext is not a string AND actor.BootstrapContext is not a JWT");
		}
		LogHelper.LogVerbose("IDX12712: actor.BootstrapContext is null. Creating the token using actor.Claims.");
		return WriteToken(new JwtSecurityToken(null, null, actor.Claims));
	}

	protected virtual void ValidateAudience(IEnumerable<string> audiences, JwtSecurityToken jwtToken, TokenValidationParameters validationParameters)
	{
		Validators.ValidateAudience(audiences, jwtToken, validationParameters);
	}

	protected virtual void ValidateLifetime(DateTime? notBefore, DateTime? expires, JwtSecurityToken jwtToken, TokenValidationParameters validationParameters)
	{
		Validators.ValidateLifetime(notBefore, expires, jwtToken, validationParameters);
	}

	protected virtual string ValidateIssuer(string issuer, JwtSecurityToken jwtToken, TokenValidationParameters validationParameters)
	{
		return Validators.ValidateIssuer(issuer, jwtToken, validationParameters);
	}

	protected virtual void ValidateTokenReplay(DateTime? expires, string securityToken, TokenValidationParameters validationParameters)
	{
		Validators.ValidateTokenReplay(expires, securityToken, validationParameters);
	}

	protected virtual SecurityKey ResolveIssuerSigningKey(string token, JwtSecurityToken jwtToken, TokenValidationParameters validationParameters)
	{
		if (validationParameters == null)
		{
			throw LogHelper.LogArgumentNullException("validationParameters");
		}
		if (jwtToken == null)
		{
			throw LogHelper.LogArgumentNullException("jwtToken");
		}
		return JwtTokenUtilities.FindKeyMatch(jwtToken.Header.Kid, jwtToken.Header.X5t, validationParameters.IssuerSigningKey, validationParameters.IssuerSigningKeys);
	}

	protected virtual SecurityKey ResolveTokenDecryptionKey(string token, JwtSecurityToken jwtToken, TokenValidationParameters validationParameters)
	{
		if (jwtToken == null)
		{
			throw LogHelper.LogArgumentNullException("jwtToken");
		}
		if (validationParameters == null)
		{
			throw LogHelper.LogArgumentNullException("validationParameters");
		}
		return JwtTokenUtilities.FindKeyMatch(jwtToken.Header.Kid, jwtToken.Header.X5t, validationParameters.TokenDecryptionKey, validationParameters.TokenDecryptionKeys);
	}

	private byte[] DecryptToken(JwtSecurityToken jwtToken, CryptoProviderFactory cryptoProviderFactory, SecurityKey key)
	{
		AuthenticatedEncryptionProvider authenticatedEncryptionProvider = cryptoProviderFactory.CreateAuthenticatedEncryptionProvider(key, jwtToken.Header.Enc);
		if (authenticatedEncryptionProvider == null)
		{
			throw LogHelper.LogExceptionMessage(new InvalidOperationException(LogHelper.FormatInvariant("IDX10610: Decryption failed. Could not create decryption provider. Key: '{0}', Algorithm: '{1}'.", key, jwtToken.Header.Enc)));
		}
		return authenticatedEncryptionProvider.Decrypt(Base64UrlEncoder.DecodeBytes(jwtToken.RawCiphertext), Encoding.ASCII.GetBytes(jwtToken.RawHeader), Base64UrlEncoder.DecodeBytes(jwtToken.RawInitializationVector), Base64UrlEncoder.DecodeBytes(jwtToken.RawAuthenticationTag));
	}

	protected string DecryptToken(JwtSecurityToken jwtToken, TokenValidationParameters validationParameters)
	{
		if (jwtToken == null)
		{
			throw LogHelper.LogArgumentNullException("jwtToken");
		}
		if (validationParameters == null)
		{
			throw LogHelper.LogArgumentNullException("validationParameters");
		}
		if (string.IsNullOrEmpty(jwtToken.Header.Enc))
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
			if (!cryptoProviderFactory.IsSupportedAlgorithm(jwtToken.Header.Enc, item))
			{
				LogHelper.LogWarning("IDX10611: Decryption failed. Encryption is not supported for: Algorithm: '{0}', SecurityKey: '{1}'.", jwtToken.Header.Enc, item);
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
				goto IL_0101;
			}
			break;
			IL_0101:
			if (item != null)
			{
				stringBuilder2.AppendLine(item.ToString());
			}
		}
		if (!flag && stringBuilder2.Length > 0)
		{
			throw LogHelper.LogExceptionMessage(new SecurityTokenDecryptionFailedException(LogHelper.FormatInvariant("IDX10603: Decryption failed. Keys tried: '{0}'.\nExceptions caught:\n '{1}'.\ntoken: '{2}'", stringBuilder2, stringBuilder, jwtToken.RawData)));
		}
		if (!flag)
		{
			throw LogHelper.LogExceptionMessage(new SecurityTokenDecryptionFailedException(LogHelper.FormatInvariant("IDX10609: Decryption failed. No Keys tried: token: '{0}'.", jwtToken.RawData)));
		}
		if (string.IsNullOrEmpty(jwtToken.Header.Zip))
		{
			return Encoding.UTF8.GetString(array);
		}
		try
		{
			return JwtTokenUtilities.DecompressToken(array, jwtToken.Header.Zip);
		}
		catch (Exception inner)
		{
			throw LogHelper.LogExceptionMessage(new SecurityTokenDecompressionFailedException(LogHelper.FormatInvariant("IDX10679: Failed to decompress using algorithm '{0}'.", jwtToken.Header.Zip), inner));
		}
	}

	private IEnumerable<SecurityKey> GetContentEncryptionKeys(JwtSecurityToken jwtToken, TokenValidationParameters validationParameters)
	{
		IEnumerable<SecurityKey> enumerable = null;
		if (validationParameters.TokenDecryptionKeyResolver != null)
		{
			enumerable = validationParameters.TokenDecryptionKeyResolver(jwtToken.RawData, jwtToken, jwtToken.Header.Kid, validationParameters);
		}
		else
		{
			SecurityKey securityKey = ResolveTokenDecryptionKey(jwtToken.RawData, jwtToken, validationParameters);
			if (securityKey != null)
			{
				enumerable = new List<SecurityKey> { securityKey };
			}
		}
		if (enumerable == null)
		{
			enumerable = GetAllDecryptionKeys(validationParameters);
		}
		if (jwtToken.Header.Alg.Equals("dir", StringComparison.Ordinal))
		{
			return enumerable;
		}
		List<SecurityKey> list = new List<SecurityKey>();
		foreach (SecurityKey item in enumerable)
		{
			if (item.CryptoProviderFactory.IsSupportedAlgorithm(jwtToken.Header.Alg, item))
			{
				byte[] key = item.CryptoProviderFactory.CreateKeyWrapProviderForUnwrap(item, jwtToken.Header.Alg).UnwrapKey(Base64UrlEncoder.DecodeBytes(jwtToken.RawEncryptedKey));
				list.Add(new SymmetricSecurityKey(key));
			}
		}
		return list;
	}

	private byte[] GetSymmetricSecurityKey(SecurityKey key)
	{
		if (key == null)
		{
			throw LogHelper.LogArgumentNullException("key");
		}
		if (key is SymmetricSecurityKey symmetricSecurityKey)
		{
			return symmetricSecurityKey.Key;
		}
		if (key is JsonWebKey { K: not null } jsonWebKey)
		{
			return Base64UrlEncoder.DecodeBytes(jsonWebKey.K);
		}
		return null;
	}

	protected virtual void ValidateIssuerSecurityKey(SecurityKey key, JwtSecurityToken securityToken, TokenValidationParameters validationParameters)
	{
		Validators.ValidateIssuerSecurityKey(key, securityToken, validationParameters);
	}

	public override void WriteToken(XmlWriter writer, SecurityToken token)
	{
		throw new NotImplementedException();
	}
}
