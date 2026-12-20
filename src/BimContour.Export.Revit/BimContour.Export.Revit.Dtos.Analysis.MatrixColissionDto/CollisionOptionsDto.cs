namespace BimContour.Export.Revit.Dtos.Analysis.MatrixColissionDto;

public class CollisionOptionsDto
{
	public string Type { get; set; }

	public IntersectionOptionsDto IntersectionOptions { get; set; }

	public ProjectionOptionsDto ProjectionOptions { get; set; }

	public double Gap
	{
		get
		{
			if (!(Type == "Intersection"))
			{
				return ProjectionOptions.Gap;
			}
			return IntersectionOptions.Gap;
		}
	}
}
