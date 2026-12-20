using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace BimContour.Export.Revit.Utils;

public class CenterBelowToolTip : ToolTip
{
	public CenterBelowToolTip()
	{
		Placement = PlacementMode.Custom;
		CustomPopupPlacementCallback = PlaceCenterBelow;
	}

	private static CustomPopupPlacement[] PlaceCenterBelow(Size popupSize, Size targetSize, Point offset)
	{
		Point point = new Point((targetSize.Width - popupSize.Width) / 2.0, targetSize.Height + 5.0);
		return new CustomPopupPlacement[1]
		{
			new CustomPopupPlacement(point, PopupPrimaryAxis.Horizontal)
		};
	}
}
