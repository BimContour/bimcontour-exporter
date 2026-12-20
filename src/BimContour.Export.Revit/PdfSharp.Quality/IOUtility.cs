using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace PdfSharp.Quality;

internal static class IOUtility
{
	internal const char DirectorySeparatorChar = '\\';

	internal const char AltDirectorySeparatorChar = '/';

	private static string? _solutionRoot;

	private static string? _assetsPath;

	private static string? _tempPath;

	private const string AssetsVersionFileName = ".assets-version";

	private const string AssetsInfo = "Run '.\\dev\\download-assets.ps1' in solution root directory to download the assets for the repository in question. For more information see 'Download assets' https://docs.pdfsharp.net/link/download-assets.html";

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsDirectorySeparator(char ch)
	{
		if (ch == '/' || ch == '\\')
		{
			return true;
		}
		return false;
	}

	public static void NormalizeDirectorySeparators(ref string? path)
	{
		path = path?.Replace('\\', '/');
	}

	public static string? GetSolutionRoot()
	{
		if (_solutionRoot != null)
		{
			return _solutionRoot;
		}
		string text = Directory.GetCurrentDirectory();
		while (true)
		{
			if (Directory.GetFiles(text, "*.sln", SearchOption.TopDirectoryOnly).Length != 0)
			{
				return _solutionRoot = text;
			}
			DirectoryInfo parent = Directory.GetParent(text);
			if (parent == null)
			{
				break;
			}
			text = parent.FullName;
		}
		return null;
	}

	public static string? GetAssetsPath(string? relativePathOrFileInAsset = null)
	{
		if (_assetsPath == null)
		{
			string solutionRoot = GetSolutionRoot();
			if (solutionRoot == null)
			{
				return null;
			}
			_assetsPath = Path.Combine(solutionRoot, "assets" + Path.DirectorySeparatorChar);
		}
		if (string.IsNullOrEmpty(relativePathOrFileInAsset))
		{
			return _assetsPath;
		}
		return Path.Combine(_assetsPath, relativePathOrFileInAsset);
	}

	public static string? GetTempPath(string? relativeDirectoryInTemp = null)
	{
		if (_tempPath == null)
		{
			_tempPath = GetAssetsPath() + "temp" + Path.DirectorySeparatorChar;
			if (!Directory.Exists(_tempPath))
			{
				Directory.CreateDirectory(_tempPath);
			}
		}
		if (string.IsNullOrEmpty(relativeDirectoryInTemp))
		{
			return _tempPath;
		}
		string text = Path.Combine(_tempPath, relativeDirectoryInTemp);
		string text2 = text;
		switch (text2[text2.Length - 1])
		{
		case '\\':
			if (Path.DirectorySeparatorChar != '\\')
			{
				string text3 = text;
				text = text3.Substring(0, text3.Length - 1) + Path.DirectorySeparatorChar;
			}
			break;
		default:
			text += Path.DirectorySeparatorChar;
			break;
		case '/':
			break;
		}
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	public static string GetViewerWatchDirectory()
	{
		if (Capabilities.OperatingSystem.IsWindows)
		{
			return "c:\\PDFsharpViewer";
		}
		return "/mnt/c/PDFsharpViewer";
	}

	public static string GetTempFileName(string? namePrefix, string? extension, bool addInfo = true)
	{
		string text = Guid.NewGuid().ToString("N").Substring(0, 10)
			.ToUpperInvariant();
		string oSAbbreviation = Capabilities.OperatingSystem.OSAbbreviation;
		string buildName = Capabilities.Build.BuildName;
		string framework = Capabilities.Build.Framework;
		string text2 = oSAbbreviation + "-" + buildName + "-" + framework;
		string text3;
		if (string.IsNullOrEmpty(namePrefix))
		{
			text3 = (addInfo ? (text2 + "-" + text + "_temp") : (text + "_temp"));
		}
		else
		{
			text3 = (addInfo ? (namePrefix + "-" + text2 + "-" + text + "_temp") : (namePrefix + "-" + text + "_temp"));
		}
		if (!string.IsNullOrEmpty(extension))
		{
			text3 = text3 + "." + extension;
		}
		return text3;
	}

	public static string GetTempFullFileName(string? namePrefix, string? extension, bool addOS = true)
	{
		string text = null;
		string namePrefix2 = null;
		int num = namePrefix?.Length ?? 0;
		if (num > 0 && namePrefix != null)
		{
			int num2 = num - 1;
			while (num2 >= 0 && !IsDirectorySeparator(namePrefix[num2]))
			{
				num2--;
			}
			if (num2 > 0)
			{
				text = namePrefix.Substring(0, num2);
			}
			if (num2 < num - 1)
			{
				int num3 = num2 + 1;
				namePrefix2 = namePrefix.Substring(num3, namePrefix.Length - num3);
			}
		}
		string text2 = GetTempPath() ?? throw new IOException("Cannot localize temp directory. Your current directory may not be part of a solution.");
		if (text != null)
		{
			text2 = Path.Combine(text2, text);
			if (!Directory.Exists(text2))
			{
				Directory.CreateDirectory(text2);
			}
		}
		int num4 = 3;
		while (true)
		{
			string tempFileName = GetTempFileName(namePrefix2, extension, addOS);
			tempFileName = Path.Combine(text2, tempFileName);
			try
			{
				using FileStream fileStream = new FileStream(tempFileName, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None);
				fileStream.Close();
				return tempFileName;
			}
			catch
			{
				if (num4-- > 0)
				{
					continue;
				}
				throw;
			}
		}
	}

	public static string? FindLatestTempFile(string? namePrefix, string path, string extension = "tmp", bool recursive = false)
	{
		string searchPattern = (string.IsNullOrEmpty(namePrefix) ? ("*_temp." + extension) : (namePrefix + "*_temp." + extension));
		(string, DateTime?) result = default;
		FindFile(searchPattern, ref result, path, recursive);
		return result.Item1;
		static void FindFile(string searchPattern2, ref (string? FileName, DateTime? LastWrite) reference, string directory, bool flag)
		{
			string[] files = Directory.GetFiles(directory, searchPattern2);
			foreach (string text in files)
			{
				DateTime lastAccessTime = File.GetLastAccessTime(text);
				if (reference.LastWrite.HasValue)
				{
					DateTime value = lastAccessTime;
					DateTime? item = reference.LastWrite;
					if (!(value > item))
					{
						continue;
					}
				}
				reference.FileName = text;
				reference.LastWrite = lastAccessTime;
			}
			if (flag)
			{
				files = Directory.GetDirectories(directory);
				foreach (string directory2 in files)
				{
					FindFile(searchPattern2, ref reference, directory2, flag);
				}
			}
		}
	}

	public static void EnsureAssets(string? relativeFileOrDirectory = null, int? requiredAssetsVersion = null)
	{
		string assetsPath = GetAssetsPath();
		if (assetsPath != null && Directory.Exists(assetsPath))
		{
			if (!Directory.Exists(assetsPath + "temp"))
			{
				Directory.CreateDirectory(assetsPath + "temp");
			}
			if (requiredAssetsVersion.HasValue)
			{
				EnsureAssetsVersion(requiredAssetsVersion.Value);
			}
			if (relativeFileOrDirectory != null)
			{
				relativeFileOrDirectory = Path.Combine(assetsPath, relativeFileOrDirectory);
				string text = "file";
				string? text2 = relativeFileOrDirectory;
				char c = text2[text2.Length - 1];
				if ((c == '/' || c == '\\') ? true : false)
				{
					text = "directory";
					if (!Directory.Exists(relativeFileOrDirectory))
					{
						throw new IOException("The " + text + " '" + relativeFileOrDirectory + "' does not exist in the assets folder. Run '.\\dev\\download-assets.ps1' in solution root directory to download the assets for the repository in question. For more information see 'Download assets' https://docs.pdfsharp.net/link/download-assets.html");
					}
				}
				else if (!File.Exists(relativeFileOrDirectory))
				{
					throw new IOException("The " + text + " '" + relativeFileOrDirectory + "' does not exist in the assets folder. Run '.\\dev\\download-assets.ps1' in solution root directory to download the assets for the repository in question. For more information see 'Download assets' https://docs.pdfsharp.net/link/download-assets.html");
				}
			}
			else if (Directory.GetDirectories(assetsPath).Length == 0 || !File.Exists(assetsPath + ".assets-version"))
			{
				throw new IOException("The assets folder is not yet downloaded. Run '.\\dev\\download-assets.ps1' in solution root directory to download the assets for the repository in question. For more information see 'Download assets' https://docs.pdfsharp.net/link/download-assets.html");
			}
			return;
		}
		throw new IOException("The assets folder does not exist. Run '.\\dev\\download-assets.ps1' in solution root directory to download the assets for the repository in question. For more information see 'Download assets' https://docs.pdfsharp.net/link/download-assets.html");
	}

	public static void EnsureAssetsVersion(int requiredAssetsVersion)
	{
		string assetsPath = GetAssetsPath();
		if (assetsPath != null && Directory.Exists(assetsPath))
		{
			string path = Path.Combine(assetsPath, ".assets-version");
			if (File.Exists(path) && int.TryParse(File.ReadAllText(path), out var result))
			{
				if (result >= requiredAssetsVersion)
				{
					return;
				}
				throw new IOException(FormattableString.Invariant($"The required assets version is {requiredAssetsVersion}, but the current version is just {result}. ") + "Run '.\\dev\\download-assets.ps1' in solution root directory to download the assets for the repository in question. For more information see 'Download assets' https://docs.pdfsharp.net/link/download-assets.html");
			}
			throw new IOException("The assets version file '.assets-version' does not exist in the assets folder. Run '.\\dev\\download-assets.ps1' in solution root directory to download the assets for the repository in question. For more information see 'Download assets' https://docs.pdfsharp.net/link/download-assets.html");
		}
		throw new IOException("The assets folder does not exist. Run '.\\dev\\download-assets.ps1' in solution root directory to download the assets for the repository in question. For more information see 'Download assets' https://docs.pdfsharp.net/link/download-assets.html");
	}
}
