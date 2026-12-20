using System;
using System.Collections.Generic;
using System.IO;

namespace PdfSharp.Quality;

internal static class AssetsHelper
{
	public static string? GetAssetsFolder(string? path = null)
	{
		if (path == null)
		{
			path = Directory.GetCurrentDirectory();
		}
		do
		{
			string text = Path.Combine(path, "assets");
			if (Directory.Exists(text))
			{
				return text;
			}
		}
		while (Directory.GetParent(path) != null);
		return null;
	}

	public static void EnsureAssets(string? path = null)
	{
		string assetsFolder = GetAssetsFolder(path);
		if (assetsFolder != null)
		{
			using IEnumerator<string> enumerator = Directory.EnumerateFileSystemEntries(assetsFolder).GetEnumerator();
			if (enumerator.MoveNext())
			{
				return;
			}
		}
		throw new InvalidOperationException("The assets folder does not exist or is empty. Maybe you missed to call '.\\dev\\download-assets.ps1' in the solution root folder.");
	}
}
