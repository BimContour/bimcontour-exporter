using System.Net.Http.Headers;
using System.Text;

namespace System.Net.Http;

internal class BasicAuthenticationHeaderValue : AuthenticationHeaderValue
{
	public BasicAuthenticationHeaderValue(string userName, string password)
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
		string s = $"{userName}:{password}";
		return Convert.ToBase64String(uTF.GetBytes(s));
	}
}
