using System.Windows;

namespace MaterialDesignThemes.Wpf;

internal static class DatePickerAssist
{
	public static readonly DependencyProperty OutlinedBorderInactiveThicknessProperty = DependencyProperty.RegisterAttached("OutlinedBorderInactiveThickness", typeof(Thickness), typeof(DatePickerAssist), new FrameworkPropertyMetadata(DefaultOutlinedBorderInactiveThickness, FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty OutlinedBorderActiveThicknessProperty = DependencyProperty.RegisterAttached("OutlinedBorderActiveThickness", typeof(Thickness), typeof(DatePickerAssist), new FrameworkPropertyMetadata(DefaultOutlinedBorderActiveThickness, FrameworkPropertyMetadataOptions.Inherits));

	private static Thickness DefaultOutlinedBorderInactiveThickness { get; } = new Thickness(1.0);

	private static Thickness DefaultOutlinedBorderActiveThickness { get; } = new Thickness(2.0);

	public static void SetOutlinedBorderInactiveThickness(DependencyObject element, Thickness value)
	{
		element.SetValue(OutlinedBorderInactiveThicknessProperty, value);
	}

	public static Thickness GetOutlinedBorderInactiveThickness(DependencyObject element)
	{
		return (Thickness)element.GetValue(OutlinedBorderInactiveThicknessProperty);
	}

	public static void SetOutlinedBorderActiveThickness(DependencyObject element, Thickness value)
	{
		element.SetValue(OutlinedBorderActiveThicknessProperty, value);
	}

	public static Thickness GetOutlinedBorderActiveThickness(DependencyObject element)
	{
		return (Thickness)element.GetValue(OutlinedBorderActiveThicknessProperty);
	}
}
