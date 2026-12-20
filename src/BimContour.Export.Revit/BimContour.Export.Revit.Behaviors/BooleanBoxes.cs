namespace BimContour.Export.Revit.Behaviors;

public static class BooleanBoxes
{
	public static readonly object TrueBox = true;

	public static readonly object FalseBox = false;

	public static object Box(bool value)
	{
		if (!value)
		{
			return FalseBox;
		}
		return TrueBox;
	}
}
