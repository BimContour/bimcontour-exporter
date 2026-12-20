using System.Text;
using Newtonsoft.Json;

namespace IdentityModel.Jwk;

internal static class JsonWebKeyExtensions
{
	public static string ToJwkString(this JsonWebKey key)
	{
		string s = JsonConvert.SerializeObject(key);
		return Base64Url.Encode(Encoding.UTF8.GetBytes(s));
	}
}
