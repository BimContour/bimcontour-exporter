using System.Collections.Concurrent;
using System.Globalization;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json.Linq;

namespace Microsoft.IdentityModel.JsonWebTokens;

internal static class JsonWebTokenManager
{
	internal static ConcurrentDictionary<string, string> KeyToHeaderCache = new ConcurrentDictionary<string, string>();

	internal static ConcurrentDictionary<string, JObject> RawHeaderToJObjectCache = new ConcurrentDictionary<string, JObject>();

	internal static string GetHeaderCacheKey(SecurityKey securityKey, string algorithm)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}-{1}-{2}", securityKey.GetType(), securityKey.KeyId, algorithm);
	}

	internal static string GetHeaderCacheKey(SigningCredentials signingCredentials)
	{
		if (signingCredentials == null)
		{
			throw LogHelper.LogArgumentNullException("signingCredentials");
		}
		return GetHeaderCacheKey(signingCredentials.Key, signingCredentials.Algorithm);
	}
}
