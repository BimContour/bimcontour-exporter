using System;
using System.Collections.Generic;
using System.Linq;

namespace Volo.Abp.VirtualFileSystem;

internal static class VirtualFilePathHelper
{
	public static string NormalizePath(string fullPath)
	{
		if (fullPath.Equals("/", StringComparison.Ordinal))
		{
			return string.Empty;
		}
		string text = fullPath;
		string text2 = "";
		if (text.Contains("."))
		{
			text2 = fullPath.Substring(text.LastIndexOf(".", StringComparison.Ordinal));
			if (text2.Contains("/"))
			{
				text2 = "";
			}
			else
			{
				text = fullPath.Substring(0, fullPath.Length - text2.Length);
			}
		}
		return NormalizeChars(text) + text2;
	}

	private static string NormalizeChars(string fileName)
	{
		string[] array = fileName.Replace(".", "/").Split("/");
		if (array.Length == 1)
		{
			return array[0];
		}
		return (from s in array.Take(array.Length - 1)
			select s.Replace("-", "_")).JoinAsString("/") + "/" + array.Last();
	}
}
