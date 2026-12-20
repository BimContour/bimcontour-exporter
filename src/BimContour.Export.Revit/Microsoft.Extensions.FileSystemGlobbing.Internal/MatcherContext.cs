using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.FileSystemGlobbing.Abstractions;
using Microsoft.Extensions.FileSystemGlobbing.Internal.PathSegments;
using Microsoft.Extensions.FileSystemGlobbing.Internal.PatternContexts;
using Microsoft.Extensions.FileSystemGlobbing.Util;

namespace Microsoft.Extensions.FileSystemGlobbing.Internal;

internal class MatcherContext
{
	private readonly DirectoryInfoBase _root;

	private readonly IPatternContext _patternContext;

	private readonly List<FilePatternMatch> _files;

	private readonly HashSet<string> _declaredLiteralFolderSegmentInString;

	private readonly HashSet<LiteralPathSegment> _declaredLiteralFileSegments = new HashSet<LiteralPathSegment>();

	private bool _declaredParentPathSegment;

	private bool _declaredWildcardPathSegment;

	public MatcherContext(IEnumerable<IPattern> includePatterns, IEnumerable<IPattern> excludePatterns, DirectoryInfoBase directoryInfo, StringComparison comparison)
	{
		_root = directoryInfo;
		_files = new List<FilePatternMatch>();
		_declaredLiteralFolderSegmentInString = new HashSet<string>(StringComparisonHelper.GetStringComparer(comparison));
		IPatternContext[] includePatternContexts = includePatterns.Select((IPattern pattern) => pattern.CreatePatternContextForInclude()).ToArray();
		IPatternContext[] excludePatternContexts = excludePatterns.Select((IPattern pattern) => pattern.CreatePatternContextForExclude()).ToArray();
		_patternContext = new IncludesFirstCompositePatternContext(includePatternContexts, excludePatternContexts);
	}

	internal MatcherContext(List<IncludeOrExcludeValue<IPattern>> orderedPatterns, DirectoryInfoBase directoryInfo, StringComparison comparison)
	{
		_root = directoryInfo;
		_files = new List<FilePatternMatch>();
		_declaredLiteralFolderSegmentInString = new HashSet<string>(StringComparisonHelper.GetStringComparer(comparison));
		IncludeOrExcludeValue<IPatternContext>[] includeOrExcludePatternContexts = orderedPatterns.Select((IncludeOrExcludeValue<IPattern> item) => new IncludeOrExcludeValue<IPatternContext>
		{
			Value = (item.IsInclude ? item.Value.CreatePatternContextForInclude() : item.Value.CreatePatternContextForExclude()),
			IsInclude = item.IsInclude
		}).ToArray();
		_patternContext = new PreserveOrderCompositePatternContext(includeOrExcludePatternContexts);
	}

	public PatternMatchingResult Execute()
	{
		_files.Clear();
		Match(_root, null);
		return new PatternMatchingResult(_files, _files.Count > 0);
	}

	private void Match(DirectoryInfoBase directory, string parentRelativePath)
	{
		_patternContext.PushDirectory(directory);
		Declare();
		List<FileSystemInfoBase> list = new List<FileSystemInfoBase>();
		if (_declaredWildcardPathSegment || _declaredLiteralFileSegments.Count != 0)
		{
			list.AddRange(directory.EnumerateFileSystemInfos());
		}
		else
		{
			foreach (FileSystemInfoBase item in directory.EnumerateFileSystemInfos())
			{
				if (item is DirectoryInfoBase && _declaredLiteralFolderSegmentInString.Contains(item.Name))
				{
					list.Add(item);
				}
			}
		}
		if (_declaredParentPathSegment)
		{
			list.Add(directory.GetDirectory(".."));
		}
		List<DirectoryInfoBase> list2 = new List<DirectoryInfoBase>();
		foreach (FileSystemInfoBase item2 in list)
		{
			if (item2 is FileInfoBase fileInfoBase)
			{
				PatternTestResult patternTestResult = _patternContext.Test(fileInfoBase);
				if (patternTestResult.IsSuccessful)
				{
					_files.Add(new FilePatternMatch(CombinePath(parentRelativePath, fileInfoBase.Name), patternTestResult.Stem));
				}
			}
			else if (item2 is DirectoryInfoBase directoryInfoBase && _patternContext.Test(directoryInfoBase))
			{
				list2.Add(directoryInfoBase);
			}
		}
		foreach (DirectoryInfoBase item3 in list2)
		{
			string parentRelativePath2 = CombinePath(parentRelativePath, item3.Name);
			Match(item3, parentRelativePath2);
		}
		_patternContext.PopDirectory();
	}

	private void Declare()
	{
		_declaredLiteralFileSegments.Clear();
		_declaredParentPathSegment = false;
		_declaredWildcardPathSegment = false;
		_patternContext.Declare(DeclareInclude);
	}

	private void DeclareInclude(IPathSegment patternSegment, bool isLastSegment)
	{
		if (patternSegment is LiteralPathSegment literalPathSegment)
		{
			if (isLastSegment)
			{
				_declaredLiteralFileSegments.Add(literalPathSegment);
			}
			else
			{
				_declaredLiteralFolderSegmentInString.Add(literalPathSegment.Value);
			}
		}
		else if (patternSegment is ParentPathSegment)
		{
			_declaredParentPathSegment = true;
		}
		else if (patternSegment is WildcardPathSegment)
		{
			_declaredWildcardPathSegment = true;
		}
	}

	internal static string CombinePath(string? left, string right)
	{
		if (string.IsNullOrEmpty(left))
		{
			return right;
		}
		return left + "/" + right;
	}
}
