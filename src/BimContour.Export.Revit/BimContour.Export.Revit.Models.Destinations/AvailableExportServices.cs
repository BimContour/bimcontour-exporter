namespace BimContour.Export.Revit.Models.Destinations;

public class AvailableExportServices
{
	public bool Value { get; set; }

	public bool Control { get; set; }

	public bool Any
	{
		get
		{
			if (!Value)
			{
				return Control;
			}
			return true;
		}
	}
}
