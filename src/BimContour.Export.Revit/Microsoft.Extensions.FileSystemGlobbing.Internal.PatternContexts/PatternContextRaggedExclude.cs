using System;
using Microsoft.Extensions.FileSystemGlobbing.Abstractions;

namespace Microsoft.Extensions.FileSystemGlobbing.Internal.PatternContexts;

internal class PatternContextRaggedExclude : PatternContextRagged
{
	public PatternContextRaggedExclude(IRaggedPattern pattern)
		: base(pattern)
	{
	}

	public override bool Test(DirectoryInfoBase directory)
	{
		if (IsStackEmpty())
		{
			throw new InvalidOperationException(_003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003ESR.CannotTestDirectory);
		}
		if (Frame.IsNotApplicable)
		{
			return false;
		}
		if (IsEndingGroup() && TestMatchingGroup(directory))
		{
			return true;
		}
		if (Pattern.EndsWith.Count == 0 && Frame.SegmentGroupIndex == Pattern.Contains.Count - 1 && TestMatchingGroup(directory))
		{
			return true;
		}
		return false;
	}
}
