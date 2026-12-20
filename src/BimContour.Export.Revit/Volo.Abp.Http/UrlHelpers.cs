using System;

namespace Volo.Abp.Http;

internal static class UrlHelpers
{
	private const string WildcardSubdomain = "*.";

	public static bool IsSubdomainOf(string subdomain, string domain)
	{
		if (Uri.TryCreate(subdomain, UriKind.Absolute, out var result) && Uri.TryCreate(domain.Replace("*.", string.Empty), UriKind.Absolute, out var result2))
		{
			if (!(result2 == result))
			{
				return IsSubdomainOf(result, result2);
			}
			return true;
		}
		return false;
	}

	public static bool IsSubdomainOf(Uri subdomain, Uri domain)
	{
		if (subdomain.IsAbsoluteUri && domain.IsAbsoluteUri && subdomain.Scheme == domain.Scheme && subdomain.Port == domain.Port)
		{
			return subdomain.Host.EndsWith("." + domain.Host, StringComparison.Ordinal);
		}
		return false;
	}
}
