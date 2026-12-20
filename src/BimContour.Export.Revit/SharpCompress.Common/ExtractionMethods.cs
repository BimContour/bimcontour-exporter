using System;
using System.IO;

namespace SharpCompress.Common;

internal static class ExtractionMethods
{
	public static void WriteEntryToDirectory(IEntry entry, string destinationDirectory, ExtractionOptions options, Action<string, ExtractionOptions> write)
	{
		string fileName = Path.GetFileName(entry.Key);
		string fullPath = Path.GetFullPath(destinationDirectory);
		options = options ?? new ExtractionOptions
		{
			Overwrite = true
		};
		string path;
		if (options.ExtractFullPath)
		{
			string directoryName = Path.GetDirectoryName(entry.Key);
			string fullPath2 = Path.GetFullPath(Path.Combine(fullPath, directoryName));
			if (!Directory.Exists(fullPath2))
			{
				if (!fullPath2.StartsWith(fullPath))
				{
					throw new ExtractionException("Entry is trying to create a directory outside of the destination directory.");
				}
				Directory.CreateDirectory(fullPath2);
			}
			path = Path.Combine(fullPath2, fileName);
		}
		else
		{
			path = Path.Combine(fullPath, fileName);
		}
		if (!entry.IsDirectory)
		{
			path = Path.GetFullPath(path);
			if (!path.StartsWith(fullPath))
			{
				throw new ExtractionException("Entry is trying to write a file outside of the destination directory.");
			}
			write(path, options);
		}
		else if (options.ExtractFullPath && !Directory.Exists(path))
		{
			Directory.CreateDirectory(path);
		}
	}

	public static void WriteEntryToFile(IEntry entry, string destinationFileName, ExtractionOptions options, Action<string, FileMode> openAndWrite)
	{
		if (entry.LinkTarget != null)
		{
			if (options.WriteSymbolicLink == null)
			{
				throw new ExtractionException("Entry is a symbolic link but ExtractionOptions.WriteSymbolicLink delegate is null");
			}
			options.WriteSymbolicLink(destinationFileName, entry.LinkTarget);
			return;
		}
		FileMode arg = FileMode.Create;
		options = options ?? new ExtractionOptions
		{
			Overwrite = true
		};
		if (!options.Overwrite)
		{
			arg = FileMode.CreateNew;
		}
		openAndWrite(destinationFileName, arg);
		entry.PreserveExtractionOptions(destinationFileName, options);
	}
}
