using System.Collections.Generic;

namespace BimContour.Export.Revit.Dtos.Analysis.MatrixColissionDto;

public class CollisionElementDto
{
	public int Id { get; set; }

	public string Name { get; set; }

	public int ElNum { get; set; }

	public List<UserAttributeDto> UserAttributes { get; set; } = new List<UserAttributeDto>();
}
