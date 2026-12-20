using System;
using System.Globalization;

namespace Microsoft.Net.Http.Server;

internal class UrlPrefix
{
	public bool IsHttps { get; private set; }

	public string Scheme { get; private set; }

	public string Host { get; private set; }

	public string Port { get; private set; }

	public int PortValue { get; private set; }

	public string Path { get; private set; }

	public string FullPrefix { get; private set; }

	private UrlPrefix(bool isHttps, string scheme, string host, string port, int portValue, string path)
	{
		IsHttps = isHttps;
		Scheme = scheme;
		Host = host;
		Port = port;
		PortValue = portValue;
		Path = path;
		FullPrefix = string.Format(CultureInfo.InvariantCulture, "{0}://{1}:{2}{3}", Scheme, Host, Port, Path);
	}

	public static UrlPrefix Create(string scheme, string host, string port, string path)
	{
		int? portValue = null;
		if (!string.IsNullOrWhiteSpace(port))
		{
			portValue = int.Parse(port, NumberStyles.None, CultureInfo.InvariantCulture);
		}
		return Create(scheme, host, portValue, path);
	}

	public static UrlPrefix Create(string scheme, string host, int? portValue, string path)
	{
		bool flag;
		if (string.Equals("http", scheme, StringComparison.OrdinalIgnoreCase))
		{
			scheme = "http";
			flag = false;
		}
		else
		{
			if (!string.Equals("https", scheme, StringComparison.OrdinalIgnoreCase))
			{
				throw new ArgumentOutOfRangeException("scheme", scheme, Resources.Exception_UnsupportedScheme);
			}
			scheme = "https";
			flag = true;
		}
		if (string.IsNullOrWhiteSpace(host))
		{
			throw new ArgumentNullException("host");
		}
		string port;
		if (!portValue.HasValue)
		{
			port = (flag ? "443" : "80");
			portValue = (flag ? 443 : 80);
		}
		else
		{
			port = portValue.Value.ToString(CultureInfo.InvariantCulture);
		}
		if (string.IsNullOrWhiteSpace(path))
		{
			path = "/";
		}
		else if (!path.EndsWith("/", StringComparison.Ordinal))
		{
			path += "/";
		}
		return new UrlPrefix(flag, scheme, host, port, portValue.Value, path);
	}

	public static UrlPrefix Create(string prefix)
	{
		string text = null;
		string text2 = null;
		int? portValue = null;
		string text3 = null;
		string text4 = prefix ?? string.Empty;
		int num = text4.IndexOf("://", StringComparison.Ordinal);
		if (num < 0)
		{
			throw new FormatException("Invalid prefix, missing scheme separator: " + prefix);
		}
		int num2 = num + "://".Length;
		int num3 = text4.IndexOf("/", num2, StringComparison.Ordinal);
		if (num3 < 0)
		{
			num3 = text4.Length;
		}
		int num4 = text4.LastIndexOf(":", num3 - 1, num3 - num2, StringComparison.Ordinal);
		if (num4 < 0)
		{
			num4 = num3;
		}
		text = text4.Substring(0, num);
		string text5 = text4.Substring(num4, num3 - num4);
		if (!string.IsNullOrEmpty(text5))
		{
			if (!int.TryParse(text5.Substring(1), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				throw new FormatException("Invalid prefix, invalid port specified: " + prefix);
			}
			text2 = text4.Substring(num2, num4 - num2);
			portValue = result;
		}
		else
		{
			text2 = text4.Substring(num2, num3 - num2);
		}
		text3 = text4.Substring(num3);
		return Create(text, text2, portValue, text3);
	}

	public override bool Equals(object obj)
	{
		return string.Equals(FullPrefix, Convert.ToString(obj), StringComparison.OrdinalIgnoreCase);
	}

	public override int GetHashCode()
	{
		return StringComparer.OrdinalIgnoreCase.GetHashCode(FullPrefix);
	}

	public override string ToString()
	{
		return FullPrefix;
	}
}
