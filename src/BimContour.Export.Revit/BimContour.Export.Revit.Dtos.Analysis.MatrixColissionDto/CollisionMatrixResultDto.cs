using System.Collections.Generic;

namespace BimContour.Export.Revit.Dtos.Analysis.MatrixColissionDto;

public class CollisionMatrixResultDto
{
	public string MatrixName { get; set; }

	public string Name
	{
		get
		{
			return MatrixName;
		}
		set
		{
			MatrixName = value;
		}
	}

	public List<CollisionGroupResultDto> CollisionGroupResults { get; set; }
}
