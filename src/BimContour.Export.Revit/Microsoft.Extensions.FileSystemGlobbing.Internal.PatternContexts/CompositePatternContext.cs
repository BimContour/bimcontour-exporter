using System;
using Microsoft.Extensions.FileSystemGlobbing.Abstractions;

namespace Microsoft.Extensions.FileSystemGlobbing.Internal.PatternContexts;

internal abstract class CompositePatternContext : IPatternContext
{
	public abstract void Declare(Action<IPathSegment, bool> onDeclare);

	public abstract void PopDirectory();

	public abstract void PushDirectory(DirectoryInfoBase directory);

	protected internal abstract PatternTestResult MatchPatternContexts<TFileInfoBase>(TFileInfoBase fileInfo, Func<IPatternContext, TFileInfoBase, PatternTestResult> test);

	public bool Test(DirectoryInfoBase directory)
	{
		return MatchPatternContexts(directory, (IPatternContext context, DirectoryInfoBase dir) => (!context.Test(dir)) ? PatternTestResult.Failed : PatternTestResult.Success(string.Empty)).IsSuccessful;
	}

	public PatternTestResult Test(FileInfoBase file)
	{
		return MatchPatternContexts(file, (IPatternContext context, FileInfoBase fileInfo) => context.Test(fileInfo));
	}
}
