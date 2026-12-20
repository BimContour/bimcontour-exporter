using System;
using System.Collections.Generic;
using System.Text;

namespace Volo.Abp;

internal static class KeyedObjectHelper
{
	public static string EncodeCompositeKey(params object?[] keys)
	{
		string s = keys.JoinAsString("||");
		return Convert.ToBase64String(Encoding.UTF8.GetBytes(s)).Replace("+", "-").Replace("/", "_")
			.TrimEnd('=');
	}

	public static string DecodeCompositeKey(string encoded)
	{
		string text = encoded.Replace("-", "+").Replace("_", "/");
		switch (encoded.Length % 4)
		{
		case 2:
			text += "==";
			break;
		case 3:
			text += "=";
			break;
		}
		byte[] bytes = Convert.FromBase64String(text);
		return Encoding.UTF8.GetString(bytes);
	}
}
