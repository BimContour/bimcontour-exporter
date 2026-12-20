using System;
using System.IO;
using System.Text.RegularExpressions;

namespace Volo.Abp.Bundling.Styles;

internal static class CssRelativePath
{
	private static readonly Regex RxUrl = new Regex("url\\s*\\(\\s*([\"']?)([^:)]+)\\1\\s*\\)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private const string Protocol = "file:///";

	public static string Adjust(string cssFileContents, string absoluteInputFilePath, string absoluteOutputPath)
	{
		MatchCollection matchCollection = RxUrl.Matches(cssFileContents);
		if (matchCollection.Count <= 0)
		{
			return cssFileContents;
		}
		string directoryName = Path.GetDirectoryName(absoluteInputFilePath);
		foreach (Match item in matchCollection)
		{
			string value = item.Groups[1].Value;
			string value2 = item.Groups[2].Value;
			if (!value2.StartsWith("/", StringComparison.Ordinal))
			{
				string[] array = value2.Split(new char[1] { '?' }, 2, StringSplitOptions.RemoveEmptyEntries);
				string pathOnly = array[0];
				string text = ((array.Length == 2) ? array[1] : string.Empty);
				string absolutePath = GetAbsolutePath(directoryName, pathOnly);
				string text2 = MakeRelative(absoluteOutputPath, absolutePath);
				if (!string.IsNullOrEmpty(text))
				{
					text2 = text2 + "?" + text;
				}
				string newValue = string.Format("url({0}{1}{0})", value, text2);
				cssFileContents = cssFileContents.Replace(item.Groups[0].Value, newValue);
			}
		}
		return cssFileContents;
	}

	private static string GetAbsolutePath(string cssFilePath, string pathOnly)
	{
		return Path.GetFullPath(Path.Combine(cssFilePath, pathOnly));
	}

	private static string MakeRelative(string baseFile, string file)
	{
		if (string.IsNullOrEmpty(file))
		{
			return file;
		}
		Uri uri = new Uri("file:///" + baseFile, UriKind.RelativeOrAbsolute);
		Uri uri2 = new Uri("file:///" + file, UriKind.RelativeOrAbsolute);
		if (!uri.IsAbsoluteUri)
		{
			return uri.ToString();
		}
		return Uri.UnescapeDataString(uri.MakeRelativeUri(uri2).ToString());
	}
}
