using System.Collections.Generic;

namespace BimContour.Export.Revit.Dtos.Analysis.MatrixColissionDto;

public class CollisionGroupResultDto
{
	public string GroupName { get; set; }

	public string FirstSetName { get; set; }

	public string SecondSetName { get; set; }

	public List<CollisionPairResultDto> CollisionPairResults { get; set; }

	public int CountCollisionPair => CollisionPairResults.Count;

	public CollisionOptionsDto CollisionOptions { get; set; }
}
