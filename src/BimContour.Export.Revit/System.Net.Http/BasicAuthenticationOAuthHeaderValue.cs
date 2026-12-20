using System.Net.Http.Headers;
using System.Text;

namespace System.Net.Http;

internal class BasicAuthenticationOAuthHeaderValue : AuthenticationHeaderValue
{
	public BasicAuthenticationOAuthHeaderValue(string userName, string password)
		: base("Basic", EncodeCredential(userName, password))
	{
	}

	public static string EncodeCredential(string userName, string password)
	{
		if (string.IsNullOrWhiteSpace(userName))
		{
			throw new ArgumentNullException("userName");
		}
		if (password == null)
		{
			password = "";
		}
		Encoding uTF = Encoding.UTF8;
		string s = UrlEncode(userName) + ":" + UrlEncode(password);
		return Convert.ToBase64String(uTF.GetBytes(s));
	}

	private static string UrlEncode(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return string.Empty;
		}
		return Uri.EscapeDataString(value).Replace("%20", "+");
	}
}
