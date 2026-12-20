using System;
using Microsoft.Extensions.FileSystemGlobbing.Abstractions;

namespace Microsoft.Extensions.FileSystemGlobbing.Internal.PatternContexts;

internal class PatternContextLinearInclude : PatternContextLinear
{
	public PatternContextLinearInclude(ILinearPattern pattern)
		: base(pattern)
	{
	}

	public override void Declare(Action<IPathSegment, bool> onDeclare)
	{
		if (IsStackEmpty())
		{
			throw new InvalidOperationException(_003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003ESR.CannotDeclarePathSegment);
		}
		if (!Frame.IsNotApplicable && Frame.SegmentIndex < Pattern.Segments.Count)
		{
			onDeclare(Pattern.Segments[Frame.SegmentIndex], IsLastSegment());
		}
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
		if (!IsLastSegment())
		{
			return TestMatchingSegment(directory.Name);
		}
		return false;
	}
}
