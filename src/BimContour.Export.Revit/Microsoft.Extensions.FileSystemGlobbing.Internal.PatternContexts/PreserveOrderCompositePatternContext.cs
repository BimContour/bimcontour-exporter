using System;
using Microsoft.Extensions.FileSystemGlobbing.Abstractions;

namespace Microsoft.Extensions.FileSystemGlobbing.Internal.PatternContexts;

internal sealed class PreserveOrderCompositePatternContext : CompositePatternContext
{
	private readonly IncludeOrExcludeValue<IPatternContext>[] _includeOrExcludePatternContexts;

	internal PreserveOrderCompositePatternContext(IncludeOrExcludeValue<IPatternContext>[] includeOrExcludePatternContexts)
	{
		_includeOrExcludePatternContexts = includeOrExcludePatternContexts;
	}

	public override void Declare(Action<IPathSegment, bool> onDeclare)
	{
		IncludeOrExcludeValue<IPatternContext>[] includeOrExcludePatternContexts = _includeOrExcludePatternContexts;
		for (int i = 0; i < includeOrExcludePatternContexts.Length; i++)
		{
			IncludeOrExcludeValue<IPatternContext> includeOrExcludeValue = includeOrExcludePatternContexts[i];
			if (includeOrExcludeValue.IsInclude)
			{
				includeOrExcludeValue.Value.Declare(onDeclare);
			}
		}
	}

	protected internal override PatternTestResult MatchPatternContexts<TFileInfoBase>(TFileInfoBase fileInfo, Func<IPatternContext, TFileInfoBase, PatternTestResult> test)
	{
		PatternTestResult result = PatternTestResult.Failed;
		IncludeOrExcludeValue<IPatternContext>[] includeOrExcludePatternContexts = _includeOrExcludePatternContexts;
		for (int i = 0; i < includeOrExcludePatternContexts.Length; i++)
		{
			IncludeOrExcludeValue<IPatternContext> includeOrExcludeValue = includeOrExcludePatternContexts[i];
			if (result.IsSuccessful != includeOrExcludeValue.IsInclude)
			{
				PatternTestResult patternTestResult = test(includeOrExcludeValue.Value, fileInfo);
				if (patternTestResult.IsSuccessful)
				{
					result = (includeOrExcludeValue.IsInclude ? patternTestResult : PatternTestResult.Failed);
				}
			}
		}
		return result;
	}

	public override void PopDirectory()
	{
		IncludeOrExcludeValue<IPatternContext>[] includeOrExcludePatternContexts = _includeOrExcludePatternContexts;
		for (int i = 0; i < includeOrExcludePatternContexts.Length; i++)
		{
			includeOrExcludePatternContexts[i].Value.PopDirectory();
		}
	}

	public override void PushDirectory(DirectoryInfoBase directory)
	{
		IncludeOrExcludeValue<IPatternContext>[] includeOrExcludePatternContexts = _includeOrExcludePatternContexts;
		for (int i = 0; i < includeOrExcludePatternContexts.Length; i++)
		{
			includeOrExcludePatternContexts[i].Value.PushDirectory(directory);
		}
	}
}
