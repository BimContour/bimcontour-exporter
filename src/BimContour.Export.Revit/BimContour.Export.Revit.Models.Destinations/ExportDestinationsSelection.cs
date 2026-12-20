namespace BimContour.Export.Revit.Models.Destinations;

public class ExportDestinationsSelection
{
	public ExportDestinationPath Value { get; set; } = ExportDestinationPath.Empty;

	public ExportDestinationPath Control { get; set; } = ExportDestinationPath.Empty;

	public bool HasAny
	{
		get
		{
			ExportDestinationPath value = Value;
			if (value == null || value.IsEmpty)
			{
				return !(Control?.IsEmpty ?? true);
			}
			return true;
		}
	}
}
