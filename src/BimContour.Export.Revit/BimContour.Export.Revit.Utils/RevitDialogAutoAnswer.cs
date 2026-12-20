using Autodesk.Revit.UI.Events;

namespace BimContour.Export.Revit.Utils;

public static class RevitDialogAutoAnswer
{
	private const int IdOk = 1;

	private const int IdYes = 6;

	public static void OnDialogBoxShowing(object sender, DialogBoxShowingEventArgs e)
	{
		if ((e is MessageBoxShowingEventArgs || e is TaskDialogShowingEventArgs) && !e.OverrideResult(6))
		{
			e.OverrideResult(1);
		}
	}
}
