using System;
using IdentityModel.Internal;

namespace IdentityModel.Client;

internal class DiscoveryEndpoint
{
	public string Authority { get; }

	public string Url { get; }

	public static DiscoveryEndpoint ParseUrl(string input)
	{
		if (!Uri.TryCreate(input, UriKind.Absolute, out var result))
		{
			throw new InvalidOperationException("Malformed URL");
		}
		if (!IsValidScheme(result))
		{
			throw new InvalidOperationException("Malformed URL");
		}
		string text = input.RemoveTrailingSlash();
		if (text.EndsWith(".well-known/openid-configuration", StringComparison.OrdinalIgnoreCase))
		{
			return new DiscoveryEndpoint(text.Substring(0, text.Length - ".well-known/openid-configuration".Length - 1), text);
		}
		return new DiscoveryEndpoint(text, text.EnsureTrailingSlash() + ".well-known/openid-configuration");
	}

	public static bool IsValidScheme(Uri url)
	{
		if (string.Equals(url.Scheme, "http", StringComparison.OrdinalIgnoreCase) || string.Equals(url.Scheme, "https", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	public static bool IsSecureScheme(Uri url, DiscoveryPolicy policy)
	{
		if (policy.RequireHttps)
		{
			if (policy.AllowHttpOnLoopback)
			{
				string dnsSafeHost = url.DnsSafeHost;
				foreach (string loopbackAddress in policy.LoopbackAddresses)
				{
					if (string.Equals(dnsSafeHost, loopbackAddress, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
			}
			return string.Equals(url.Scheme, "https", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	public DiscoveryEndpoint(string authority, string url)
	{
		Authority = authority;
		Url = url;
	}
}
