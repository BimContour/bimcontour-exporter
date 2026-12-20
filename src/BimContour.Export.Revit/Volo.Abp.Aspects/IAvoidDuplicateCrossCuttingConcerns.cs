using System.Collections.Generic;

namespace Volo.Abp.Aspects;

internal interface IAvoidDuplicateCrossCuttingConcerns
{
	List<string> AppliedCrossCuttingConcerns { get; }
}
