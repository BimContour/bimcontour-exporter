using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Extensions.FileSystemGlobbing;

internal class PatternMatchingResult
{
	public IEnumerable<FilePatternMatch> Files { get; set; }

	public bool HasMatches { get; }

	public PatternMatchingResult(IEnumerable<FilePatternMatch> files)
		: this(files, files.Any())
	{
		Files = files;
	}

	public PatternMatchingResult(IEnumerable<FilePatternMatch> files, bool hasMatches)
	{
		_003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003EExceptionPolyfills.ThrowIfNull(files, "files");
		Files = files;
		HasMatches = hasMatches;
	}
}
