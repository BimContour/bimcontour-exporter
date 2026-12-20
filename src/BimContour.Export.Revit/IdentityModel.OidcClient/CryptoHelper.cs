using System;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Logging;

namespace IdentityModel.OidcClient;

internal class CryptoHelper
{
	internal class Pkce
	{
		public string CodeVerifier { get; set; }

		public string CodeChallenge { get; set; }
	}

	private readonly ILogger _logger;

	private readonly OidcClientOptions _options;

	public CryptoHelper(OidcClientOptions options)
	{
		_options = options;
		_logger = options.LoggerFactory.CreateLogger<CryptoHelper>();
	}

	public HashAlgorithm GetMatchingHashAlgorithm(string signatureAlgorithm)
	{
		_logger.LogTrace("GetMatchingHashAlgorithm");
		_logger.LogDebug("Determining matching hash algorithm for {signatureAlgorithm}", signatureAlgorithm);
		switch (int.Parse(signatureAlgorithm.Substring(signatureAlgorithm.Length - 3)))
		{
		case 256:
			_logger.LogDebug("SHA256");
			return SHA256.Create();
		case 384:
			_logger.LogDebug("SHA384");
			return SHA384.Create();
		case 512:
			_logger.LogDebug("SHA512");
			return SHA512.Create();
		default:
			return null;
		}
	}

	public bool ValidateHash(string data, string hashedData, string signatureAlgorithm)
	{
		_logger.LogTrace("ValidateHash");
		HashAlgorithm matchingHashAlgorithm = GetMatchingHashAlgorithm(signatureAlgorithm);
		if (matchingHashAlgorithm == null)
		{
			_logger.LogError("No appropriate hashing algorithm found.");
		}
		using (matchingHashAlgorithm)
		{
			byte[] sourceArray = matchingHashAlgorithm.ComputeHash(Encoding.ASCII.GetBytes(data));
			int num = matchingHashAlgorithm.HashSize / 8 / 2;
			byte[] array = new byte[matchingHashAlgorithm.HashSize / num];
			Array.Copy(sourceArray, array, matchingHashAlgorithm.HashSize / num);
			string text = Base64Url.Encode(array);
			bool flag = text.Equals(hashedData);
			if (!flag)
			{
				_logger.LogError("data (" + text + ") does not match hash from token (" + hashedData + ")");
			}
			return flag;
		}
	}

	public string CreateState()
	{
		_logger.LogTrace("CreateState");
		return CryptoRandom.CreateUniqueId(16);
	}

	public string CreateNonce()
	{
		_logger.LogTrace("CreateNonce");
		return CryptoRandom.CreateUniqueId(16);
	}

	public Pkce CreatePkceData()
	{
		_logger.LogTrace("CreatePkceData");
		Pkce pkce = new Pkce
		{
			CodeVerifier = CryptoRandom.CreateUniqueId()
		};
		using SHA256 sHA = SHA256.Create();
		byte[] arg = sHA.ComputeHash(Encoding.UTF8.GetBytes(pkce.CodeVerifier));
		pkce.CodeChallenge = Base64Url.Encode(arg);
		return pkce;
	}
}
