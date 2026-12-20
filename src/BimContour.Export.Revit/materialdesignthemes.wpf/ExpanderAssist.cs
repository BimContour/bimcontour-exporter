using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MaterialDesignThemes.Wpf;

internal static class ExpanderAssist
{
	private static readonly Thickness DefaultHorizontalHeaderPadding = new Thickness(24.0, 12.0, 24.0, 12.0);

	private static readonly Thickness DefaultVerticalHeaderPadding = new Thickness(12.0, 24.0, 12.0, 24.0);

	public static readonly DependencyProperty HorizontalHeaderPaddingProperty = DependencyProperty.RegisterAttached("HorizontalHeaderPadding", typeof(Thickness), typeof(ExpanderAssist), new FrameworkPropertyMetadata(DefaultHorizontalHeaderPadding, FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty VerticalHeaderPaddingProperty = DependencyProperty.RegisterAttached("VerticalHeaderPadding", typeof(Thickness), typeof(ExpanderAssist), new FrameworkPropertyMetadata(DefaultVerticalHeaderPadding, FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty HeaderFontSizeProperty = DependencyProperty.RegisterAttached("HeaderFontSize", typeof(double), typeof(ExpanderAssist), new FrameworkPropertyMetadata(15.0));

	public static readonly DependencyProperty HeaderBackgroundProperty = DependencyProperty.RegisterAttached("HeaderBackground", typeof(Brush), typeof(ExpanderAssist));

	public static readonly DependencyProperty ExpanderButtonContentProperty = DependencyProperty.RegisterAttached("ExpanderButtonContent", typeof(object), typeof(ExpanderAssist));

	public static readonly DependencyProperty ExpanderButtonPositionProperty = DependencyProperty.RegisterAttached("ExpanderButtonPosition", typeof(ExpanderButtonPosition), typeof(ExpanderAssist), new PropertyMetadata(ExpanderButtonPosition.Default));

	public static Thickness GetHorizontalHeaderPadding(Expander element)
	{
		return (Thickness)element.GetValue(HorizontalHeaderPaddingProperty);
	}

	public static void SetHorizontalHeaderPadding(Expander element, Thickness value)
	{
		element.SetValue(HorizontalHeaderPaddingProperty, value);
	}

	public static Thickness GetVerticalHeaderPadding(Expander element)
	{
		return (Thickness)element.GetValue(VerticalHeaderPaddingProperty);
	}

	public static void SetVerticalHeaderPadding(Expander element, Thickness value)
	{
		element.SetValue(VerticalHeaderPaddingProperty, value);
	}

	public static double GetHeaderFontSize(Expander element)
	{
		return (double)element.GetValue(HeaderFontSizeProperty);
	}

	public static void SetHeaderFontSize(Expander element, double value)
	{
		element.SetValue(HeaderFontSizeProperty, value);
	}

	public static Brush? GetHeaderBackground(Expander element)
	{
		return (Brush)element.GetValue(HeaderBackgroundProperty);
	}

	public static void SetHeaderBackground(Expander element, Brush? value)
	{
		element.SetValue(HeaderBackgroundProperty, value);
	}

	public static object? GetExpanderButtonContent(Expander element)
	{
		return element.GetValue(ExpanderButtonContentProperty);
	}

	public static void SetExpanderButtonContent(Expander element, object? value)
	{
		element.SetValue(ExpanderButtonContentProperty, value);
	}

	public static ExpanderButtonPosition GetExpanderButtonPosition(Expander element)
	{
		return (ExpanderButtonPosition)element.GetValue(ExpanderButtonPositionProperty);
	}

	public static void SetExpanderButtonPosition(Expander element, ExpanderButtonPosition value)
	{
		element.SetValue(ExpanderButtonPositionProperty, value);
	}
}
