using System;
using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace BimContour.Export.Revit.Utils;

internal static class SettingsTabControlHeightHelper
{
	private const string ContentScrollViewerName = "SettingsContentScrollViewer";

	public static void FitToTallestTab(TabControl tabControl)
	{
		if (tabControl == null)
		{
			return;
		}
		ApplyFit(tabControl);
		tabControl.Dispatcher.BeginInvoke((Action)(() =>
		{
			ApplyFit(tabControl);
			Window window = Window.GetWindow(tabControl);
			if (window != null)
			{
				window.SizeToContent = SizeToContent.Manual;
				window.SizeToContent = SizeToContent.Height;
			}
		}), DispatcherPriority.Loaded);
	}

	private static void ApplyFit(TabControl tabControl)
	{
		tabControl.ApplyTemplate();
		tabControl.UpdateLayout();
		if (!(tabControl.Template?.FindName("SettingsContentScrollViewer", tabControl) is ScrollViewer scrollViewer))
		{
			return;
		}
		double num = tabControl.ActualWidth;
		if (num <= 0.0)
		{
			num = scrollViewer.ActualWidth;
		}
		if (num <= 0.0)
		{
			num = 600.0;
		}
		Thickness padding = tabControl.Padding;
		double width = Math.Max(1.0, num - padding.Left - padding.Right);
		double num2 = 0.0;
		foreach (object item in (IEnumerable)tabControl.Items)
		{
			if (item is TabItem { Content: FrameworkElement content })
			{
				content.Measure(new Size(width, double.PositiveInfinity));
				num2 = Math.Max(num2, content.DesiredSize.Height);
			}
		}
		if (!(num2 <= 0.0))
		{
			double height = Math.Ceiling(num2 + padding.Top + padding.Bottom) + 1.0;
			scrollViewer.Height = height;
			scrollViewer.UpdateLayout();
			double num3 = scrollViewer.ExtentHeight - scrollViewer.ViewportHeight;
			if (num3 > 0.0)
			{
				scrollViewer.Height = Math.Ceiling(scrollViewer.Height + num3);
			}
		}
	}
}
