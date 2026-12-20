#define TRACE
using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using ControlzEx.Standard;

namespace ControlzEx;

internal static class ToolTipAssist
{
	public static readonly DependencyProperty AutoMoveProperty = DependencyProperty.RegisterAttached("AutoMove", typeof(bool), typeof(ToolTipAssist), new FrameworkPropertyMetadata(false, OnAutoMoveChanged));

	public static readonly DependencyProperty AutoMoveHorizontalOffsetProperty = DependencyProperty.RegisterAttached("AutoMoveHorizontalOffset", typeof(double), typeof(ToolTipAssist), new FrameworkPropertyMetadata(16.0));

	public static readonly DependencyProperty AutoMoveVerticalOffsetProperty = DependencyProperty.RegisterAttached("AutoMoveVerticalOffset", typeof(double), typeof(ToolTipAssist), new FrameworkPropertyMetadata(16.0));

	[AttachedPropertyBrowsableForType(typeof(ToolTip))]
	public static bool GetAutoMove(ToolTip element)
	{
		return (bool)element.GetValue(AutoMoveProperty);
	}

	[AttachedPropertyBrowsableForType(typeof(ToolTip))]
	public static void SetAutoMove(ToolTip element, bool value)
	{
		element.SetValue(AutoMoveProperty, value);
	}

	[AttachedPropertyBrowsableForType(typeof(ToolTip))]
	public static double GetAutoMoveHorizontalOffset(ToolTip element)
	{
		return (double)element.GetValue(AutoMoveHorizontalOffsetProperty);
	}

	[AttachedPropertyBrowsableForType(typeof(ToolTip))]
	public static void SetAutoMoveHorizontalOffset(ToolTip element, double value)
	{
		element.SetValue(AutoMoveHorizontalOffsetProperty, value);
	}

	[AttachedPropertyBrowsableForType(typeof(ToolTip))]
	public static double GetAutoMoveVerticalOffset(ToolTip element)
	{
		return (double)element.GetValue(AutoMoveVerticalOffsetProperty);
	}

	[AttachedPropertyBrowsableForType(typeof(ToolTip))]
	public static void SetAutoMoveVerticalOffset(ToolTip element, double value)
	{
		element.SetValue(AutoMoveVerticalOffsetProperty, value);
	}

	private static void OnAutoMoveChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs eventArgs)
	{
		ToolTip toolTip = (ToolTip)dependencyObject;
		if (eventArgs.OldValue != eventArgs.NewValue && eventArgs.NewValue != null)
		{
			if ((bool)eventArgs.NewValue)
			{
				toolTip.Opened += ToolTip_Opened;
				toolTip.Closed += ToolTip_Closed;
			}
			else
			{
				toolTip.Opened -= ToolTip_Opened;
				toolTip.Closed -= ToolTip_Closed;
			}
		}
	}

	private static void ToolTip_Opened(object sender, RoutedEventArgs e)
	{
		ToolTip toolTip = (ToolTip)sender;
		if (toolTip.PlacementTarget is FrameworkElement frameworkElement)
		{
			MoveToolTip(frameworkElement, toolTip);
			frameworkElement.MouseMove += ToolTipTargetPreviewMouseMove;
		}
	}

	private static void ToolTip_Closed(object sender, RoutedEventArgs e)
	{
		ToolTip toolTip = (ToolTip)sender;
		if (toolTip.PlacementTarget is FrameworkElement frameworkElement)
		{
			frameworkElement.MouseMove -= ToolTipTargetPreviewMouseMove;
		}
	}

	private static void ToolTipTargetPreviewMouseMove(object sender, MouseEventArgs e)
	{
		ToolTip toolTip = ((sender is FrameworkElement frameworkElement) ? frameworkElement.ToolTip : null) as ToolTip;
		MoveToolTip(sender as IInputElement, toolTip);
	}

	private static void MoveToolTip(IInputElement target, ToolTip toolTip)
	{
		if (toolTip == null || target == null || toolTip.PlacementTarget == null)
		{
			return;
		}
		toolTip.SetCurrentValue(ToolTip.PlacementProperty, PlacementMode.Relative);
		double autoMoveHorizontalOffset = GetAutoMoveHorizontalOffset(toolTip);
		double autoMoveVerticalOffset = GetAutoMoveVerticalOffset(toolTip);
		DpiScale dpi = toolTip.GetDpi();
		double num = DpiHelper.TransformToDeviceX(toolTip.PlacementTarget, autoMoveHorizontalOffset, dpi.DpiScaleX);
		double num2 = DpiHelper.TransformToDeviceY(toolTip.PlacementTarget, autoMoveVerticalOffset, dpi.DpiScaleY);
		Point position = Mouse.GetPosition(toolTip.PlacementTarget);
		double num3 = position.X + num;
		double num4 = position.Y + num2;
		Point point = toolTip.PlacementTarget.PointToScreen(new Point(0.0, 0.0));
		if (!MonitorHelper.TryGetMonitorInfoFromPoint(out var monitorInfo))
		{
			return;
		}
		int num5 = Math.Abs(monitorInfo.rcWork.Width);
		int num6 = Math.Abs(monitorInfo.rcWork.Height);
		if (num5 == 0 || num6 == 0)
		{
			Trace.TraceError("Got wrong monitor info values ({0})", monitorInfo.rcWork);
			return;
		}
		point.X = (double)(-monitorInfo.rcWork.Left) + point.X;
		point.Y = (double)(-monitorInfo.rcWork.Top) + point.Y;
		int num7 = (int)point.X % num5;
		int num8 = (int)point.Y % num6;
		double num9 = DpiHelper.TransformToDeviceX(toolTip.PlacementTarget, toolTip.RenderSize.Width, dpi.DpiScaleX);
		double num10 = (double)num7 + num3 + num9;
		if (num10 > (double)num5)
		{
			num3 = position.X - toolTip.RenderSize.Width - 0.5 * num;
		}
		double num11 = DpiHelper.TransformToDeviceY(toolTip.PlacementTarget, toolTip.RenderSize.Height, dpi.DpiScaleY);
		double num12 = (double)num8 + num4 + num11;
		if (num12 > (double)num6)
		{
			num4 = position.Y - toolTip.RenderSize.Height - 0.5 * num2;
		}
		toolTip.HorizontalOffset = num3;
		toolTip.VerticalOffset = num4;
	}
}
