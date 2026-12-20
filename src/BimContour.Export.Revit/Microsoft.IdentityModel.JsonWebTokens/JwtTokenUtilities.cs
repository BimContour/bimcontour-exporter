using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json.Linq;

namespace Microsoft.IdentityModel.JsonWebTokens;

internal class JwtTokenUtilities
{
	public static Regex RegexJws = new Regex("^[A-Za-z0-9-_]+\\.[A-Za-z0-9-_]+\\.[A-Za-z0-9-_]*$", RegexOptions.Compiled | RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100.0));

	public static Regex RegexJwe = new Regex("^[A-Za-z0-9-_]+\\.[A-Za-z0-9-_]*\\.[A-Za-z0-9-_]+\\.[A-Za-z0-9-_]+\\.[A-Za-z0-9-_]+$", RegexOptions.Compiled | RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100.0));

	internal static Dictionary<string, object> CreateDictionaryFromClaims(IEnumerable<Claim> claims)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		if (claims == null)
		{
			return dictionary;
		}
		foreach (Claim claim in claims)
		{
			if (claim == null)
			{
				continue;
			}
			string type = claim.Type;
			object obj = (claim.ValueType.Equals("http://www.w3.org/2001/XMLSchema#string", StringComparison.Ordinal) ? claim.Value : GetClaimValueUsingValueType(claim));
			if (dictionary.TryGetValue(type, out var value))
			{
				IList<object> list = value as IList<object>;
				if (list == null)
				{
					list = new List<object>();
					list.Add(value);
					dictionary[type] = list;
				}
				list.Add(obj);
			}
			else
			{
				dictionary[type] = obj;
			}
		}
		return dictionary;
	}

	public static string CreateEncodedSignature(string input, SigningCredentials signingCredentials)
	{
		if (input == null)
		{
			throw LogHelper.LogArgumentNullException("input");
		}
		if (signingCredentials == null)
		{
			throw LogHelper.LogArgumentNullException("signingCredentials");
		}
		CryptoProviderFactory cryptoProviderFactory = signingCredentials.CryptoProviderFactory ?? signingCredentials.Key.CryptoProviderFactory;
		SignatureProvider signatureProvider = cryptoProviderFactory.CreateForSigning(signingCredentials.Key, signingCredentials.Algorithm);
		if (signatureProvider == null)
		{
			throw LogHelper.LogExceptionMessage(new InvalidOperationException(LogHelper.FormatInvariant("IDX10636: CryptoProviderFactory.CreateForVerifying returned null for key: '{0}', signatureAlgorithm: '{1}'.", (signingCredentials.Key == null) ? "Null" : signingCredentials.Key.ToString(), signingCredentials.Algorithm ?? "Null")));
		}
		try
		{
			LogHelper.LogVerbose("IDX14200: Creating raw signature using the signature credentials.");
			return Base64UrlEncoder.Encode(signatureProvider.Sign(Encoding.UTF8.GetBytes(input)));
		}
		finally
		{
			cryptoProviderFactory.ReleaseSignatureProvider(signatureProvider);
		}
	}

	internal static string DecompressToken(byte[] tokenBytes, string algorithm)
	{
		if (tokenBytes == null)
		{
			throw LogHelper.LogArgumentNullException("tokenBytes");
		}
		if (string.IsNullOrEmpty(algorithm))
		{
			throw LogHelper.LogArgumentNullException("algorithm");
		}
		if (!CompressionProviderFactory.Default.IsSupportedAlgorithm(algorithm))
		{
			throw LogHelper.LogExceptionMessage(new NotSupportedException(LogHelper.FormatInvariant("IDX10682: Compression algorithm '{0}' is not supported.", algorithm)));
		}
		byte[] array = CompressionProviderFactory.Default.CreateCompressionProvider(algorithm).Decompress(tokenBytes);
		if (array == null)
		{
			throw LogHelper.LogExceptionMessage(new SecurityTokenDecompressionFailedException(LogHelper.FormatInvariant("IDX10679: Failed to decompress using algorithm '{0}'.", algorithm)));
		}
		return Encoding.UTF8.GetString(array);
	}

	internal static SecurityKey FindKeyMatch(string kid, string x5t, SecurityKey securityKey, IEnumerable<SecurityKey> keys)
	{
		if (keys == null && securityKey == null)
		{
			return null;
		}
		if (securityKey is X509SecurityKey x509SecurityKey)
		{
			if (string.Equals(x5t, x509SecurityKey.X5t, StringComparison.OrdinalIgnoreCase) || string.Equals(x5t, x509SecurityKey.KeyId, StringComparison.OrdinalIgnoreCase) || string.Equals(kid, x509SecurityKey.X5t, StringComparison.OrdinalIgnoreCase) || string.Equals(kid, x509SecurityKey.KeyId, StringComparison.OrdinalIgnoreCase))
			{
				return securityKey;
			}
		}
		else if (string.Equals(securityKey?.KeyId, kid, StringComparison.Ordinal))
		{
			return securityKey;
		}
		if (keys != null)
		{
			foreach (SecurityKey key in keys)
			{
				if (key is X509SecurityKey x509SecurityKey2)
				{
					if (string.Equals(x5t, x509SecurityKey2.X5t, StringComparison.OrdinalIgnoreCase) || string.Equals(x5t, x509SecurityKey2.KeyId, StringComparison.OrdinalIgnoreCase) || string.Equals(kid, x509SecurityKey2.X5t, StringComparison.OrdinalIgnoreCase) || string.Equals(kid, x509SecurityKey2.KeyId, StringComparison.OrdinalIgnoreCase))
					{
						return key;
					}
				}
				else if (string.Equals(key?.KeyId, kid, StringComparison.Ordinal))
				{
					return key;
				}
			}
		}
		return null;
	}

	public static byte[] GenerateKeyBytes(int sizeInBits)
	{
		byte[] array = null;
		if (sizeInBits != 256 && sizeInBits != 384 && sizeInBits != 512)
		{
			throw LogHelper.LogExceptionMessage(new ArgumentException("IDX10401: Invalid requested key size. Valid key sizes are: 256, 384, and 512.", "sizeInBits"));
		}
		Aes aes = Aes.Create();
		int num = sizeInBits >> 4;
		array = new byte[num << 1];
		aes.KeySize = sizeInBits >> 1;
		aes.GenerateKey();
		Array.Copy(aes.Key, array, num);
		aes.GenerateKey();
		Array.Copy(aes.Key, 0, array, num, num);
		return array;
	}

	public static IEnumerable<SecurityKey> GetAllDecryptionKeys(TokenValidationParameters validationParameters)
	{
		Collection<SecurityKey> collection = new Collection<SecurityKey>();
		if (validationParameters.TokenDecryptionKey != null)
		{
			collection.Add(validationParameters.TokenDecryptionKey);
		}
		if (validationParameters.TokenDecryptionKeys != null)
		{
			foreach (SecurityKey tokenDecryptionKey in validationParameters.TokenDecryptionKeys)
			{
				collection.Add(tokenDecryptionKey);
			}
		}
		return collection;
	}

	internal static object GetClaimValueUsingValueType(Claim claim)
	{
		if (claim.ValueType == "http://www.w3.org/2001/XMLSchema#boolean" && bool.TryParse(claim.Value, out var result))
		{
			return result;
		}
		if (claim.ValueType == "http://www.w3.org/2001/XMLSchema#double" && double.TryParse(claim.Value, out var result2))
		{
			return result2;
		}
		if ((claim.ValueType == "http://www.w3.org/2001/XMLSchema#integer" || claim.ValueType == "http://www.w3.org/2001/XMLSchema#integer32") && int.TryParse(claim.Value, out var result3))
		{
			return result3;
		}
		if (claim.ValueType == "http://www.w3.org/2001/XMLSchema#integer64" && long.TryParse(claim.Value, out var result4))
		{
			return result4;
		}
		if (claim.ValueType == "http://www.w3.org/2001/XMLSchema#dateTime" && DateTime.TryParse(claim.Value, out var result5))
		{
			return result5;
		}
		if (claim.ValueType == "JSON")
		{
			return JObject.Parse(claim.Value);
		}
		if (claim.ValueType == "JSON_ARRAY")
		{
			return JArray.Parse(claim.Value);
		}
		if (claim.ValueType == "JSON_NULL")
		{
			return string.Empty;
		}
		return claim.Value;
	}

	internal static DateTime GetDateTime(string key, JObject payload)
	{
		if (!payload.TryGetValue(key, out JToken value))
		{
			return DateTime.MinValue;
		}
		return EpochTime.DateTime(Convert.ToInt64(Math.Truncate(Convert.ToDouble(ParseTimeValue(value, key), CultureInfo.InvariantCulture))));
	}

	private static long ParseTimeValue(JToken jToken, string claimName)
	{
		if (jToken.Type == JTokenType.Integer || jToken.Type == JTokenType.Float)
		{
			return (long)jToken;
		}
		if (jToken.Type == JTokenType.String)
		{
			if (long.TryParse((string?)jToken, out var result))
			{
				return result;
			}
			if (float.TryParse((string?)jToken, out var result2))
			{
				return (long)result2;
			}
			if (double.TryParse((string?)jToken, out var result3))
			{
				return (long)result3;
			}
		}
		throw LogHelper.LogExceptionMessage(new FormatException(LogHelper.FormatInvariant("IDX14300: Could not parse '{0}' : '{1}' as a '{2}'.", claimName, jToken.ToString(), typeof(long))));
	}

	internal static void ValidateTokenType(string type, TokenValidationParameters validationParameters)
	{
		if (validationParameters == null)
		{
			throw LogHelper.LogArgumentNullException("validationParameters");
		}
		if (validationParameters.ValidTypes == null || validationParameters.ValidTypes.Count() == 0)
		{
			LogHelper.LogInformation("IDX10255: ValidTypes property on ValidationParameters is either null or empty. Exiting without validating the token type.");
			return;
		}
		if (string.IsNullOrEmpty(type))
		{
			throw LogHelper.LogExceptionMessage(new SecurityTokenInvalidTypeException("IDX10256: Unable to validate the token type. TokenValidationParameters.ValidTypes is set, but the 'typ' header claim is null or empty.")
			{
				InvalidType = null
			});
		}
		if (!validationParameters.ValidTypes.Contains(type, StringComparer.Ordinal))
		{
			throw LogHelper.LogExceptionMessage(new SecurityTokenInvalidTypeException(LogHelper.FormatInvariant("IDX10257: Token type validation failed. Type: '{0}'. Did not match: validationParameters.TokenTypes: '{1}'.", type, Utility.SerializeAsSingleCommaDelimitedString(validationParameters.ValidTypes)))
			{
				InvalidType = type
			});
		}
		LogHelper.LogInformation("IDX10258: Token type validated. Type: '{0}'.", type);
	}
}
