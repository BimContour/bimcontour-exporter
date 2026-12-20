namespace BimContour.Export.Revit.Dtos.Analysis.MatrixColissionDto;

public class UserAttributeDto
{
	public string Id { get; set; }

	public string Name { get; set; }

	public string Value { get; set; }

	public UserAttributeDto(string name, string value)
	{
		Value = value;
		Name = name;
	}
}
