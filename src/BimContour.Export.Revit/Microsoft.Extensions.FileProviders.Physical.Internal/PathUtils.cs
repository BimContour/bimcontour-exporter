using System.IO;
using System.Linq;
using Microsoft.Extensions.Primitives;

namespace Microsoft.Extensions.FileProviders.Physical.Internal;

internal static class PathUtils
{
	private static readonly char[] _invalidFileNameChars = GetInvalidFileNameChars();

	private static readonly char[] _invalidFilterChars = GetInvalidFilterChars();

	private static readonly char[] _pathSeparators = new char[2]
	{
		Path.DirectorySeparatorChar,
		Path.AltDirectorySeparatorChar
	};

	private static char[] GetInvalidFileNameChars()
	{
		return (from c in Path.GetInvalidFileNameChars()
			where c != Path.DirectorySeparatorChar && c != Path.AltDirectorySeparatorChar
			select c).ToArray();
	}

	private static char[] GetInvalidFilterChars()
	{
		return (from c in GetInvalidFileNameChars()
			where c != '*' && c != '|' && c != '?'
			select c).ToArray();
	}

	internal static bool HasInvalidPathChars(string path)
	{
		return path.IndexOfAny(_invalidFileNameChars) >= 0;
	}

	internal static bool HasInvalidFilterChars(string path)
	{
		return path.IndexOfAny(_invalidFilterChars) >= 0;
	}

	internal static string EnsureTrailingSlash(string path)
	{
		if (!string.IsNullOrEmpty(path) && path[path.Length - 1] != Path.DirectorySeparatorChar)
		{
			return path + Path.DirectorySeparatorChar;
		}
		return path;
	}

	internal static bool PathNavigatesAboveRoot(string path)
	{
		StringTokenizer stringTokenizer = new StringTokenizer(path, _pathSeparators);
		int num = 0;
		foreach (StringSegment item in stringTokenizer)
		{
			if (item.Equals(".") || item.Equals(""))
			{
				continue;
			}
			if (item.Equals(".."))
			{
				num--;
				if (num == -1)
				{
					return true;
				}
			}
			else
			{
				num++;
			}
		}
		return false;
	}
}
