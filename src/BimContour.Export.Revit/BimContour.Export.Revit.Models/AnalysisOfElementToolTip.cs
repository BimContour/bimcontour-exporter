namespace BimContour.Export.Revit.Models;

public class AnalysisOfElementToolTip
{
	public string TestName { get; }

	public bool? Result { get; }

	public string Color { get; }

	public AnalysisOfElementToolTip(string testName, bool? result)
	{
		TestName = testName;
		Result = result;
		if (result.HasValue)
		{
			bool valueOrDefault = result == true;
			Color = (valueOrDefault ? "MediumSeaGreen" : "Red");
		}
		else
		{
			Color = "Yellow";
		}
	}
}
