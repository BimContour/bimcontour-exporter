using System.Windows;
using System.Windows.Controls.Primitives;

namespace MaterialDesignThemes.Wpf;

internal static class ComboBoxAssist
{
	public static readonly DependencyProperty ShowSelectedItemProperty = DependencyProperty.RegisterAttached("ShowSelectedItem", typeof(bool), typeof(ComboBoxAssist), new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty MaxLengthProperty = DependencyProperty.RegisterAttached("MaxLength", typeof(int), typeof(ComboBoxAssist), new FrameworkPropertyMetadata(0));

	public static readonly DependencyProperty CustomPopupPlacementCallbackProperty = DependencyProperty.RegisterAttached("CustomPopupPlacementCallback", typeof(CustomPopupPlacementCallback), typeof(ComboBoxAssist), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

	public static bool GetShowSelectedItem(DependencyObject element)
	{
		return (bool)element.GetValue(ShowSelectedItemProperty);
	}

	public static void SetShowSelectedItem(DependencyObject element, bool value)
	{
		element.SetValue(ShowSelectedItemProperty, value);
	}

	public static int GetMaxLength(DependencyObject element)
	{
		return (int)element.GetValue(MaxLengthProperty);
	}

	public static void SetMaxLength(DependencyObject element, int value)
	{
		element.SetValue(MaxLengthProperty, value);
	}

	public static void SetCustomPopupPlacementCallback(DependencyObject element, CustomPopupPlacementCallback value)
	{
		element.SetValue(CustomPopupPlacementCallbackProperty, value);
	}

	public static CustomPopupPlacementCallback GetCustomPopupPlacementCallback(DependencyObject element)
	{
		return (CustomPopupPlacementCallback)element.GetValue(CustomPopupPlacementCallbackProperty);
	}
}
