namespace BimContour.Export.Revit.Models.AnalysisTree.MatrixCollision;

public class UserAttribute
{
	public string Name { get; set; }

	public string Value { get; set; }

	public UserAttribute(string name, string value)
	{
		Name = name;
		Value = value;
	}
}
