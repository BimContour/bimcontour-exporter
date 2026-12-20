using System.Windows;
using System.Windows.Controls.Primitives;

namespace MaterialDesignThemes.Wpf;

internal static class CustomPopupPlacementCallbackHelper
{
	public static readonly CustomPopupPlacementCallback LargePopupCallback;

	static CustomPopupPlacementCallbackHelper()
	{
		LargePopupCallback = (Size size, Size targetSize, Point offset) => new CustomPopupPlacement[1]
		{
			new CustomPopupPlacement(default, PopupPrimaryAxis.Horizontal)
		};
	}
}
