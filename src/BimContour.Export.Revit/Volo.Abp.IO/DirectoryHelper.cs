using System;
using System.IO;

namespace Volo.Abp.IO;

internal static class DirectoryHelper
{
	public static void CreateIfNotExists(string directory)
	{
		if (!Directory.Exists(directory))
		{
			Directory.CreateDirectory(directory);
		}
	}

	public static void DeleteIfExists(string directory)
	{
		if (Directory.Exists(directory))
		{
			Directory.Delete(directory);
		}
	}

	public static void DeleteIfExists(string directory, bool recursive)
	{
		if (Directory.Exists(directory))
		{
			Directory.Delete(directory, recursive);
		}
	}

	public static void CreateIfNotExists(DirectoryInfo directory)
	{
		if (!directory.Exists)
		{
			directory.Create();
		}
	}

	public static bool IsSubDirectoryOf(string parentDirectoryPath, string childDirectoryPath)
	{
		Check.NotNull<string>(parentDirectoryPath, "parentDirectoryPath");
		Check.NotNull<string>(childDirectoryPath, "childDirectoryPath");
		return IsSubDirectoryOf(new DirectoryInfo(parentDirectoryPath), new DirectoryInfo(childDirectoryPath));
	}

	public static bool IsSubDirectoryOf(DirectoryInfo parentDirectory, DirectoryInfo childDirectory)
	{
		Check.NotNull(parentDirectory, "parentDirectory");
		Check.NotNull(childDirectory, "childDirectory");
		if (parentDirectory.FullName == childDirectory.FullName)
		{
			return true;
		}
		DirectoryInfo parent = childDirectory.Parent;
		if (parent == null)
		{
			return false;
		}
		return IsSubDirectoryOf(parentDirectory, parent);
	}

	public static IDisposable ChangeCurrentDirectory(string targetDirectory)
	{
		string currentDirectory = Directory.GetCurrentDirectory();
		if (currentDirectory.Equals(targetDirectory, StringComparison.OrdinalIgnoreCase))
		{
			return NullDisposable.Instance;
		}
		Directory.SetCurrentDirectory(targetDirectory);
		return new DisposeAction<string>(Directory.SetCurrentDirectory, currentDirectory);
	}
}
