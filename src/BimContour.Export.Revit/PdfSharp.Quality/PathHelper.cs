using System;
using System.IO;

namespace PdfSharp.Quality;

internal static class PathHelper
{
	public static string FindPath(string folderName, string subPath)
	{
		string currentDirectory = Directory.GetCurrentDirectory();
		int num = currentDirectory.IndexOf("\\" + folderName + "\\", StringComparison.OrdinalIgnoreCase);
		_ = folderName.Length;
		Path.Combine(currentDirectory.Substring(0, num + folderName.Length + 1), subPath);
		return Path.Combine(currentDirectory.Substring(0, num + folderName.Length + 1), subPath);
	}
}
