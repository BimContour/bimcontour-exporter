using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;

namespace MahApps.Metro.Controls;

internal static class ColorEyePreview
{
	public static ToolTip GetPreviewToolTip(ColorEyeDropper target)
	{
		ToolTip toolTip = new ToolTip
		{
			PlacementTarget = target,
			Focusable = false,
			Placement = PlacementMode.Relative,
			StaysOpen = true,
			HorizontalOffset = -9999.0,
			VerticalOffset = -9999.0,
			IsHitTestVisible = false,
			AllowDrop = false,
			IsOpen = false,
			Visibility = Visibility.Collapsed,
			DataContext = target,
			Content = target.previewData
		};
		BindingOperations.SetBinding(toolTip, ContentControl.ContentTemplateProperty, new Binding
		{
			Path = new PropertyPath(ColorEyeDropper.PreviewContentTemplateProperty),
			Source = target
		});
		return toolTip;
	}

	public static void Show(this ToolTip toolTip)
	{
		toolTip.Visibility = Visibility.Visible;
		toolTip.IsOpen = true;
	}

	public static void Hide(this ToolTip toolTip)
	{
		toolTip.IsOpen = false;
		toolTip.Visibility = Visibility.Collapsed;
	}

	public static void Move(this ToolTip toolTip, Point point, Point offset)
	{
		double num = point.X + offset.X;
		double num2 = point.Y + offset.Y;
		toolTip.Placement = PlacementMode.Relative;
		toolTip.SetCurrentValue(ToolTip.HorizontalOffsetProperty, num);
		toolTip.SetCurrentValue(ToolTip.VerticalOffsetProperty, num2);
	}
}
