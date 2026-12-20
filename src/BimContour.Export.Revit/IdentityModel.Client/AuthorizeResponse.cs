using System;
using System.Collections.Generic;
using System.Net;
using IdentityModel.Internal;

namespace IdentityModel.Client;

internal class AuthorizeResponse
{
	public string Raw { get; }

	public Dictionary<string, string> Values { get; } = new Dictionary<string, string>();

	public string Code => TryGet("code");

	public string AccessToken => TryGet("access_token");

	public string IdentityToken => TryGet("id_token");

	public string Error => TryGet("error");

	public string Scope => TryGet("scope");

	public string TokenType => TryGet("token_type");

	public string State => TryGet("state");

	public string ErrorDescription => TryGet("error_description");

	public bool IsError => Error.IsPresent();

	public int ExpiresIn
	{
		get
		{
			int.TryParse(TryGet("expires_in"), out var result);
			return result;
		}
	}

	public AuthorizeResponse(string raw)
	{
		Raw = raw;
		ParseRaw();
	}

	private void ParseRaw()
	{
		string[] array;
		if (!Raw.Contains("?"))
		{
			array = ((!Raw.Contains("#")) ? new string[2] { "", Raw } : Raw.Split('#'));
		}
		else
		{
			array = Raw.Split('?');
			int num = array[1].IndexOf('#');
			if (num >= 0)
			{
				array[1] = array[1].Substring(0, num);
			}
		}
		string[] array2 = array[1].Split('&');
		for (int i = 0; i < array2.Length; i++)
		{
			string[] array3 = array2[i].Split('=');
			if (array3.Length == 2)
			{
				Values.Add(array3[0], array3[1]);
				continue;
			}
			throw new InvalidOperationException("Malformed callback URL.");
		}
	}

	public string TryGet(string type)
	{
		if (Values.TryGetValue(type, out var value))
		{
			return WebUtility.UrlDecode(value);
		}
		return null;
	}
}
