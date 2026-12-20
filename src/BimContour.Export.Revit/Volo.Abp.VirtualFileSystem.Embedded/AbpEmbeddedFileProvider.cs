using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.Extensions.FileProviders;

namespace Volo.Abp.VirtualFileSystem.Embedded;

internal class AbpEmbeddedFileProvider : DictionaryBasedFileProvider
{
	private readonly Lazy<Dictionary<string, IFileInfo>> _files;

	public Assembly Assembly { get; }

	public string? BaseNamespace { get; }

	protected override IDictionary<string, IFileInfo> Files => _files.Value;

	public AbpEmbeddedFileProvider(Assembly assembly, string? baseNamespace = null)
	{
		Check.NotNull(assembly, "assembly");
		Assembly = assembly;
		BaseNamespace = baseNamespace;
		_files = new Lazy<Dictionary<string, IFileInfo>>(CreateFiles, isThreadSafe: true);
	}

	public void AddFiles(Dictionary<string, IFileInfo> files)
	{
		DateTimeOffset lastModificationTime = GetLastModificationTime();
		string[] manifestResourceNames = Assembly.GetManifestResourceNames();
		foreach (string text in manifestResourceNames)
		{
			if (BaseNamespace.IsNullOrEmpty() || text.StartsWith(BaseNamespace))
			{
				string text2 = ConvertToRelativePath(text).EnsureStartsWith('/');
				if (text2.Contains("/"))
				{
					AddDirectoriesRecursively(files, text2.Substring(0, text2.LastIndexOf('/')), lastModificationTime);
				}
				files[text2] = new EmbeddedResourceFileInfo(Assembly, text, text2, CalculateFileName(text2), lastModificationTime);
			}
		}
	}

	private static void AddDirectoriesRecursively(Dictionary<string, IFileInfo> files, string directoryPath, DateTimeOffset lastModificationTime)
	{
		if (!files.ContainsKey(directoryPath))
		{
			files[directoryPath] = new VirtualDirectoryFileInfo(directoryPath, CalculateFileName(directoryPath), lastModificationTime);
			if (directoryPath.Contains("/"))
			{
				AddDirectoriesRecursively(files, directoryPath.Substring(0, directoryPath.LastIndexOf('/')), lastModificationTime);
			}
		}
	}

	private DateTimeOffset GetLastModificationTime()
	{
		DateTimeOffset result = DateTimeOffset.UtcNow;
		if (!string.IsNullOrEmpty(Assembly.Location))
		{
			try
			{
				result = File.GetLastWriteTimeUtc(Assembly.Location);
			}
			catch (PathTooLongException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
		}
		return result;
	}

	private string ConvertToRelativePath(string resourceName)
	{
		if (!BaseNamespace.IsNullOrEmpty())
		{
			resourceName = resourceName.Substring(BaseNamespace.Length + 1);
		}
		string[] array = resourceName.Split('.');
		if (array.Length <= 2)
		{
			return resourceName;
		}
		string text = array.Take(array.Length - 2).JoinAsString("/");
		string text2 = array[^2] + "." + array[^1];
		return text + "/" + text2;
	}

	private static string CalculateFileName(string filePath)
	{
		if (!filePath.Contains("/"))
		{
			return filePath;
		}
		return filePath.Substring(filePath.LastIndexOf("/", StringComparison.Ordinal) + 1);
	}

	protected override string NormalizePath(string subpath)
	{
		return VirtualFilePathHelper.NormalizePath(subpath);
	}

	private Dictionary<string, IFileInfo> CreateFiles()
	{
		Dictionary<string, IFileInfo> dictionary = new Dictionary<string, IFileInfo>(StringComparer.OrdinalIgnoreCase);
		AddFiles(dictionary);
		return dictionary;
	}
}
