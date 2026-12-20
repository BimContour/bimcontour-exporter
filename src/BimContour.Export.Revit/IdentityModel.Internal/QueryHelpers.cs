using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Encodings.Web;

namespace IdentityModel.Internal;

internal static class QueryHelpers
{
	public static string AddQueryString(string uri, string name, string value)
	{
		if (uri == null)
		{
			throw new ArgumentNullException("uri");
		}
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		return AddQueryString(uri, new KeyValuePair<string, string>[1]
		{
			new KeyValuePair<string, string>(name, value)
		});
	}

	public static string AddQueryString(string uri, IDictionary<string, string> queryString)
	{
		if (uri == null)
		{
			throw new ArgumentNullException("uri");
		}
		if (queryString == null)
		{
			throw new ArgumentNullException("queryString");
		}
		return AddQueryString(uri, (IEnumerable<KeyValuePair<string, string>>)queryString);
	}

	private static string AddQueryString(string uri, IEnumerable<KeyValuePair<string, string>> queryString)
	{
		if (uri == null)
		{
			throw new ArgumentNullException("uri");
		}
		if (queryString == null)
		{
			throw new ArgumentNullException("queryString");
		}
		int num = uri.IndexOf('#');
		string text = uri;
		string value = "";
		if (num != -1)
		{
			value = uri.Substring(num);
			text = uri.Substring(0, num);
		}
		bool flag = text.IndexOf('?') != -1;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(text);
		foreach (KeyValuePair<string, string> item in queryString)
		{
			if (item.Value != null)
			{
				stringBuilder.Append(flag ? '&' : '?');
				stringBuilder.Append(UrlEncoder.Default.Encode(item.Key));
				stringBuilder.Append('=');
				stringBuilder.Append(UrlEncoder.Default.Encode(item.Value));
				flag = true;
			}
		}
		stringBuilder.Append(value);
		return stringBuilder.ToString();
	}
}
