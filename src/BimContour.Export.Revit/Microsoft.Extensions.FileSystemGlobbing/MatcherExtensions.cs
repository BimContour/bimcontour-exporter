using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Microsoft.Extensions.FileSystemGlobbing.Abstractions;

namespace Microsoft.Extensions.FileSystemGlobbing;

internal static class MatcherExtensions
{
	public static void AddExcludePatterns(this Matcher matcher, params IEnumerable<string>[] excludePatternsGroups)
	{
		for (int i = 0; i < excludePatternsGroups.Length; i++)
		{
			foreach (string item in excludePatternsGroups[i])
			{
				matcher.AddExclude(item);
			}
		}
	}

	public static void AddIncludePatterns(this Matcher matcher, params IEnumerable<string>[] includePatternsGroups)
	{
		for (int i = 0; i < includePatternsGroups.Length; i++)
		{
			foreach (string item in includePatternsGroups[i])
			{
				matcher.AddInclude(item);
			}
		}
	}

	public static IEnumerable<string> GetResultsInFullPath(this Matcher matcher, string directoryPath)
	{
		PatternMatchingResult patternMatchingResult = matcher.Execute(new DirectoryInfoWrapper(new DirectoryInfo(directoryPath)));
		if (!patternMatchingResult.HasMatches)
		{
			return Array.Empty<string>();
		}
		IEnumerable<FilePatternMatch> files = patternMatchingResult.Files;
		List<string> list = ((files is ICollection collection) ? new List<string>(collection.Count) : new List<string>());
		foreach (FilePatternMatch item in files)
		{
			list.Add(Path.GetFullPath(Path.Combine(directoryPath, item.Path)));
		}
		return list;
	}

	public static PatternMatchingResult Match(this Matcher matcher, string file)
	{
		return matcher.Match(Directory.GetCurrentDirectory(), new List<string> { file });
	}

	public static PatternMatchingResult Match(this Matcher matcher, string rootDir, string file)
	{
		return matcher.Match(rootDir, new List<string> { file });
	}

	public static PatternMatchingResult Match(this Matcher matcher, IEnumerable<string>? files)
	{
		return matcher.Match(Directory.GetCurrentDirectory(), files);
	}

	public static PatternMatchingResult Match(this Matcher matcher, string rootDir, IEnumerable<string>? files)
	{
		_003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003EExceptionPolyfills.ThrowIfNull(matcher, "matcher");
		return matcher.Execute(new InMemoryDirectoryInfo(rootDir, files));
	}
}
