using System;
using Microsoft.Extensions.FileSystemGlobbing.Abstractions;

namespace Microsoft.Extensions.FileSystemGlobbing.Internal.PatternContexts;

internal sealed class IncludesFirstCompositePatternContext : CompositePatternContext
{
	private readonly IPatternContext[] _includePatternContexts;

	private readonly IPatternContext[] _excludePatternContexts;

	internal IncludesFirstCompositePatternContext(IPatternContext[] includePatternContexts, IPatternContext[] excludePatternContexts)
	{
		_includePatternContexts = includePatternContexts;
		_excludePatternContexts = excludePatternContexts;
	}

	public override void Declare(Action<IPathSegment, bool> onDeclare)
	{
		IPatternContext[] includePatternContexts = _includePatternContexts;
		for (int i = 0; i < includePatternContexts.Length; i++)
		{
			includePatternContexts[i].Declare(onDeclare);
		}
	}

	protected internal override PatternTestResult MatchPatternContexts<TFileInfoBase>(TFileInfoBase fileInfo, Func<IPatternContext, TFileInfoBase, PatternTestResult> test)
	{
		PatternTestResult result = PatternTestResult.Failed;
		IPatternContext[] includePatternContexts = _includePatternContexts;
		foreach (IPatternContext arg in includePatternContexts)
		{
			PatternTestResult patternTestResult = test(arg, fileInfo);
			if (patternTestResult.IsSuccessful)
			{
				result = patternTestResult;
				break;
			}
		}
		if (!result.IsSuccessful)
		{
			return PatternTestResult.Failed;
		}
		includePatternContexts = _excludePatternContexts;
		foreach (IPatternContext arg2 in includePatternContexts)
		{
			if (test(arg2, fileInfo).IsSuccessful)
			{
				return PatternTestResult.Failed;
			}
		}
		return result;
	}

	public override void PopDirectory()
	{
		IPatternContext[] excludePatternContexts = _excludePatternContexts;
		for (int i = 0; i < excludePatternContexts.Length; i++)
		{
			excludePatternContexts[i].PopDirectory();
		}
		excludePatternContexts = _includePatternContexts;
		for (int i = 0; i < excludePatternContexts.Length; i++)
		{
			excludePatternContexts[i].PopDirectory();
		}
	}

	public override void PushDirectory(DirectoryInfoBase directory)
	{
		IPatternContext[] includePatternContexts = _includePatternContexts;
		for (int i = 0; i < includePatternContexts.Length; i++)
		{
			includePatternContexts[i].PushDirectory(directory);
		}
		includePatternContexts = _excludePatternContexts;
		for (int i = 0; i < includePatternContexts.Length; i++)
		{
			includePatternContexts[i].PushDirectory(directory);
		}
	}
}
