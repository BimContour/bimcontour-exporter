using BimContourCore.Domain.Shared;
using BimContourCore.Storage.Shared;

namespace BimContour.Domain.Shared.Analysis;

internal class Node
{
	public bool IsEmpty { get; set; }

	[OmitWhenNull("BimContour.Value.")]
	public FailureStatus FailureStatus { get; set; }
}
