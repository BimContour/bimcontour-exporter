using System;
using System.Diagnostics.CodeAnalysis;
using System.Numerics.Hashing;

namespace Microsoft.Extensions.FileSystemGlobbing;

internal struct FilePatternMatch : IEquatable<FilePatternMatch>
{
	public string Path { get; }

	public string Stem { get; }

	public FilePatternMatch(string path, string stem)
	{
		_003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003EExceptionPolyfills.ThrowIfNull(path, "path");
		_003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003EExceptionPolyfills.ThrowIfNull(stem, "stem");
		Path = path;
		Stem = stem;
	}

	public bool Equals(FilePatternMatch other)
	{
		if (string.Equals(other.Path, Path, StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(other.Stem, Stem, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public override bool Equals([_003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003ENotNullWhen(true)] object? obj)
	{
		if (obj is FilePatternMatch other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003EHashHelpers.Combine(GetHashCode(Path), GetHashCode(Stem));
	}

	private static int GetHashCode(string value)
	{
		if (value == null)
		{
			return 0;
		}
		return StringComparer.OrdinalIgnoreCase.GetHashCode(value);
	}
}
