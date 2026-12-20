using System;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Shared;
using Microsoft.Extensions.Primitives;

namespace Microsoft.Extensions.FileProviders.Embedded.Manifest;

internal sealed class EmbeddedFilesManifest
{
	private static readonly char[] _invalidFileNameChars = (from c in Path.GetInvalidFileNameChars()
		where c != Path.DirectorySeparatorChar && c != Path.AltDirectorySeparatorChar
		select c).ToArray();

	private static readonly char[] _separators = new char[2]
	{
		Path.DirectorySeparatorChar,
		Path.AltDirectorySeparatorChar
	};

	private readonly ManifestDirectory _rootDirectory;

	internal EmbeddedFilesManifest(ManifestDirectory rootDirectory)
	{
		_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EArgumentNullThrowHelper.ThrowIfNull(rootDirectory, "rootDirectory");
		_rootDirectory = rootDirectory;
	}

	internal ManifestEntry? ResolveEntry(string path)
	{
		if (string.IsNullOrEmpty(path) || HasInvalidPathChars(path))
		{
			return null;
		}
		StringSegment value = RemoveLeadingAndTrailingDirectorySeparators(path);
		if (value.Length == 0)
		{
			return _rootDirectory;
		}
		StringTokenizer stringTokenizer = new StringTokenizer(value, _separators);
		ManifestEntry manifestEntry = _rootDirectory;
		foreach (StringSegment item in stringTokenizer)
		{
			if (item.Equals(""))
			{
				return null;
			}
			manifestEntry = manifestEntry.Traverse(item);
		}
		return manifestEntry;
	}

	private static StringSegment RemoveLeadingAndTrailingDirectorySeparators(string path)
	{
		int num = ((Array.IndexOf(_separators, path[0]) != -1) ? 1 : 0);
		if (num == path.Length)
		{
			return StringSegment.Empty;
		}
		int num2 = ((Array.IndexOf(_separators, path[path.Length - 1]) == -1) ? path.Length : (path.Length - 1));
		return new StringSegment(path, num, num2 - num);
	}

	internal EmbeddedFilesManifest Scope(string path)
	{
		if (ResolveEntry(path) is ManifestDirectory manifestDirectory && manifestDirectory != ManifestEntry.UnknownPath)
		{
			return new EmbeddedFilesManifest(manifestDirectory.ToRootDirectory());
		}
		throw new InvalidOperationException("Invalid path: '" + path + "'");
	}

	private static bool HasInvalidPathChars(string path)
	{
		return path.IndexOfAny(_invalidFileNameChars) != -1;
	}
}
