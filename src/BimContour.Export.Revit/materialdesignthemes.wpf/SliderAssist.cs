using System.Windows;
using System.Windows.Controls.Primitives;

namespace MaterialDesignThemes.Wpf;

internal static class SliderAssist
{
	public static readonly DependencyProperty HideActiveTrackProperty = DependencyProperty.RegisterAttached("HideActiveTrack", typeof(bool), typeof(SliderAssist), new PropertyMetadata(false));

	public static readonly DependencyProperty OnlyShowFocusVisualWhileDraggingProperty = DependencyProperty.RegisterAttached("OnlyShowFocusVisualWhileDragging", typeof(bool), typeof(SliderAssist), new PropertyMetadata(false));

	public static readonly DependencyProperty ToolTipFormatProperty = DependencyProperty.RegisterAttached("ToolTipFormat", typeof(string), typeof(SliderAssist), new PropertyMetadata(null));

	public static bool GetHideActiveTrack(DependencyObject element)
	{
		return (bool)element.GetValue(HideActiveTrackProperty);
	}

	public static void SetHideActiveTrack(DependencyObject element, bool value)
	{
		element.SetValue(HideActiveTrackProperty, value);
	}

	public static void SetOnlyShowFocusVisualWhileDragging(RangeBase element, bool value)
	{
		element.SetValue(OnlyShowFocusVisualWhileDraggingProperty, value);
	}

	public static bool GetOnlyShowFocusVisualWhileDragging(RangeBase element)
	{
		return (bool)element.GetValue(OnlyShowFocusVisualWhileDraggingProperty);
	}

	public static void SetToolTipFormat(RangeBase element, string value)
	{
		element.SetValue(ToolTipFormatProperty, value);
	}

	public static string GetToolTipFormat(RangeBase element)
	{
		return (string)element.GetValue(ToolTipFormatProperty);
	}
}
