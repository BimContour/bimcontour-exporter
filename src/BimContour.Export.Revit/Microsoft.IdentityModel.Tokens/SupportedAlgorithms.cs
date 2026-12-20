using System;
using System.Security.Cryptography;
using Microsoft.IdentityModel.Logging;

namespace Microsoft.IdentityModel.Tokens;

internal static class SupportedAlgorithms
{
	public static bool IsSupportedAlgorithm(string algorithm, SecurityKey key)
	{
		if (key is RsaSecurityKey)
		{
			return IsSupportedRsaAlgorithm(algorithm, key);
		}
		if (key is X509SecurityKey x509SecurityKey)
		{
			if (!(x509SecurityKey.PublicKey is RSA))
			{
				return false;
			}
			return IsSupportedRsaAlgorithm(algorithm, key);
		}
		if (key is JsonWebKey jsonWebKey)
		{
			if ("RSA".Equals(jsonWebKey.Kty, StringComparison.Ordinal))
			{
				return IsSupportedRsaAlgorithm(algorithm, key);
			}
			if ("EC".Equals(jsonWebKey.Kty, StringComparison.Ordinal))
			{
				return IsSupportedEcdsaAlgorithm(algorithm);
			}
			if ("oct".Equals(jsonWebKey.Kty, StringComparison.Ordinal))
			{
				return IsSupportedSymmetricAlgorithm(algorithm);
			}
			return false;
		}
		if (key is ECDsaSecurityKey)
		{
			return IsSupportedEcdsaAlgorithm(algorithm);
		}
		if (key is SymmetricSecurityKey)
		{
			return IsSupportedSymmetricAlgorithm(algorithm);
		}
		return false;
	}

	internal static bool IsSupportedAuthenticatedEncryptionAlgorithm(string algorithm, SecurityKey key)
	{
		if (key == null)
		{
			return false;
		}
		if (string.IsNullOrEmpty(algorithm))
		{
			return false;
		}
		if (!algorithm.Equals("A128CBC-HS256", StringComparison.Ordinal) && !algorithm.Equals("A192CBC-HS384", StringComparison.Ordinal) && !algorithm.Equals("A256CBC-HS512", StringComparison.Ordinal))
		{
			return false;
		}
		if (key is SymmetricSecurityKey)
		{
			return true;
		}
		if (key is JsonWebKey jsonWebKey)
		{
			if (jsonWebKey.K != null)
			{
				return jsonWebKey.Kty == "oct";
			}
			return false;
		}
		return false;
	}

	private static bool IsSupportedEcdsaAlgorithm(string algorithm)
	{
		switch (algorithm)
		{
		case "ES256":
		case "http://www.w3.org/2001/04/xmldsig-more#ecdsa-sha256":
		case "ES384":
		case "http://www.w3.org/2001/04/xmldsig-more#ecdsa-sha384":
		case "ES512":
		case "http://www.w3.org/2001/04/xmldsig-more#ecdsa-sha512":
			return true;
		default:
			return false;
		}
	}

	internal static bool IsSupportedHashAlgorithm(string algorithm)
	{
		switch (algorithm)
		{
		case "SHA256":
		case "http://www.w3.org/2001/04/xmlenc#sha256":
		case "SHA384":
		case "http://www.w3.org/2001/04/xmldsig-more#sha384":
		case "SHA512":
		case "http://www.w3.org/2001/04/xmlenc#sha512":
			return true;
		default:
			return false;
		}
	}

	internal static bool IsSupportedKeyWrapAlgorithm(string algorithm, SecurityKey key)
	{
		if (key == null)
		{
			return false;
		}
		if (string.IsNullOrEmpty(algorithm))
		{
			return false;
		}
		if (algorithm.Equals("RSA1_5", StringComparison.Ordinal) || algorithm.Equals("RSA-OAEP", StringComparison.Ordinal) || algorithm.Equals("http://www.w3.org/2001/04/xmlenc#rsa-oaep", StringComparison.Ordinal))
		{
			if (key is RsaSecurityKey)
			{
				return true;
			}
			if (key is X509SecurityKey)
			{
				return true;
			}
			if (key is JsonWebKey { Kty: "RSA" })
			{
				return true;
			}
		}
		return false;
	}

	internal static bool IsSupportedRsaAlgorithm(string algorithm, SecurityKey key)
	{
		switch (algorithm)
		{
		case "RS256":
		case "RS384":
		case "RS512":
		case "http://www.w3.org/2001/04/xmldsig-more#rsa-sha256":
		case "http://www.w3.org/2001/04/xmldsig-more#rsa-sha384":
		case "http://www.w3.org/2001/04/xmldsig-more#rsa-sha512":
		case "RSA-OAEP":
		case "RSA1_5":
		case "http://www.w3.org/2001/04/xmlenc#rsa-oaep":
			return true;
		case "PS256":
		case "PS384":
		case "PS512":
		case "http://www.w3.org/2007/05/xmldsig-more#sha256-rsa-MGF1":
		case "http://www.w3.org/2007/05/xmldsig-more#sha384-rsa-MGF1":
		case "http://www.w3.org/2007/05/xmldsig-more#sha512-rsa-MGF1":
			return IsSupportedRsaPss(key);
		default:
			return false;
		}
	}

	private static bool IsSupportedRsaPss(SecurityKey key)
	{
		if (key is RsaSecurityKey rsaSecurityKey && rsaSecurityKey.Rsa is RSACryptoServiceProvider)
		{
			LogHelper.LogInformation("IDX10693: RSACryptoServiceProvider doesn't support the RSASSA-PSS signature algorithm. The list of supported algorithms is available here: https://aka.ms/IdentityModel/supported-algorithms");
			return false;
		}
		if (key is X509SecurityKey x509SecurityKey && x509SecurityKey.PublicKey is RSACryptoServiceProvider)
		{
			LogHelper.LogInformation("IDX10693: RSACryptoServiceProvider doesn't support the RSASSA-PSS signature algorithm. The list of supported algorithms is available here: https://aka.ms/IdentityModel/supported-algorithms");
			return false;
		}
		return true;
	}

	internal static bool IsSupportedSymmetricAlgorithm(string algorithm)
	{
		switch (algorithm)
		{
		case "A128CBC-HS256":
		case "A192CBC-HS384":
		case "A256CBC-HS512":
		case "A128KW":
		case "A256KW":
		case "http://www.w3.org/2001/04/xmldsig-more#hmac-sha256":
		case "http://www.w3.org/2001/04/xmldsig-more#hmac-sha384":
		case "http://www.w3.org/2001/04/xmldsig-more#hmac-sha512":
		case "HS256":
		case "HS384":
		case "HS512":
			return true;
		default:
			return false;
		}
	}
}
