using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Extensions.Configuration;

internal static class ConfigurationPath
{
	public static readonly string KeyDelimiter = ":";

	public static string Combine(params string[] pathSegments)
	{
		_003C664721e2_002D88b8_002D4e7e_002Da33a_002Dd2f811d5f27b_003EExceptionPolyfills.ThrowIfNull(pathSegments, "pathSegments");
		return string.Join(KeyDelimiter, pathSegments);
	}

	public static string Combine(IEnumerable<string> pathSegments)
	{
		_003C664721e2_002D88b8_002D4e7e_002Da33a_002Dd2f811d5f27b_003EExceptionPolyfills.ThrowIfNull(pathSegments, "pathSegments");
		return string.Join(KeyDelimiter, pathSegments);
	}

	[return: _003C664721e2_002D88b8_002D4e7e_002Da33a_002Dd2f811d5f27b_003ENotNullIfNotNull("path")]
	public static string? GetSectionKey(string? path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return path;
		}
		int num = path.LastIndexOf(':');
		if (num >= 0)
		{
			return path.Substring(num + 1);
		}
		return path;
	}

	public static string? GetParentPath(string? path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return null;
		}
		int num = path.LastIndexOf(':');
		if (num >= 0)
		{
			return path.Substring(0, num);
		}
		return null;
	}
}
