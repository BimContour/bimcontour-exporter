namespace BimContour.Domain.Shared.Settings;

public class Export
{
	public Revit Revit { get; set; } = new Revit();

	public Ifc Ifc { get; set; } = new Ifc();
}
