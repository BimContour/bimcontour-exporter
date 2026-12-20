using System.Windows;
using System.Windows.Media;

namespace MaterialDesignThemes.Wpf;

internal static class HintAssist
{
	private const double DefaultFloatingScale = 0.74;

	private const double DefaultHintOpacity = 0.56;

	internal static readonly Point DefaultFloatingOffset = new Point(0.0, -16.0);

	internal static readonly Brush DefaultBackground = new SolidColorBrush(Colors.Transparent);

	private static readonly double DefaultHelperTextFontSize = 10.0;

	public static readonly DependencyProperty IsFloatingProperty = DependencyProperty.RegisterAttached("IsFloating", typeof(bool), typeof(HintAssist), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty FloatingScaleProperty = DependencyProperty.RegisterAttached("FloatingScale", typeof(double), typeof(HintAssist), new FrameworkPropertyMetadata(0.74, FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty FloatingOffsetProperty = DependencyProperty.RegisterAttached("FloatingOffset", typeof(Point), typeof(HintAssist), new FrameworkPropertyMetadata(DefaultFloatingOffset, FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty HintProperty = DependencyProperty.RegisterAttached("Hint", typeof(object), typeof(HintAssist), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty HintOpacityProperty = DependencyProperty.RegisterAttached("HintOpacity", typeof(double), typeof(HintAssist), new PropertyMetadata(0.56));

	public static readonly DependencyProperty FloatingHintHorizontalAlignmentProperty = DependencyProperty.RegisterAttached("FloatingHintHorizontalAlignment", typeof(FloatingHintHorizontalAlignment), typeof(HintAssist), new FrameworkPropertyMetadata(FloatingHintHorizontalAlignment.Inherit, FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty FontFamilyProperty = DependencyProperty.RegisterAttached("FontFamily", typeof(FontFamily), typeof(HintAssist), new PropertyMetadata(null));

	public static readonly DependencyProperty ForegroundProperty = DependencyProperty.RegisterAttached("Foreground", typeof(Brush), typeof(HintAssist), new PropertyMetadata((object)null));

	public static readonly DependencyProperty BackgroundProperty = DependencyProperty.RegisterAttached("Background", typeof(Brush), typeof(HintAssist), new PropertyMetadata(DefaultBackground));

	public static readonly DependencyProperty HelperTextProperty = DependencyProperty.RegisterAttached("HelperText", typeof(string), typeof(HintAssist), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty HelperTextFontSizeProperty = DependencyProperty.RegisterAttached("HelperTextFontSize", typeof(double), typeof(HintAssist), new FrameworkPropertyMetadata(DefaultHelperTextFontSize, FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty HelperTextStyleProperty = DependencyProperty.RegisterAttached("HelperTextStyle", typeof(Style), typeof(HintAssist), new PropertyMetadata(null));

	public static bool GetIsFloating(DependencyObject element)
	{
		return (bool)element.GetValue(IsFloatingProperty);
	}

	public static void SetIsFloating(DependencyObject element, bool value)
	{
		element.SetValue(IsFloatingProperty, value);
	}

	public static double GetFloatingScale(DependencyObject element)
	{
		return (double)element.GetValue(FloatingScaleProperty);
	}

	public static void SetFloatingScale(DependencyObject element, double value)
	{
		element.SetValue(FloatingScaleProperty, value);
	}

	public static Point GetFloatingOffset(DependencyObject element)
	{
		return (Point)element.GetValue(FloatingOffsetProperty);
	}

	public static void SetFloatingOffset(DependencyObject element, Point value)
	{
		element.SetValue(FloatingOffsetProperty, value);
	}

	public static object GetHint(DependencyObject element)
	{
		return element.GetValue(HintProperty);
	}

	public static void SetHint(DependencyObject element, object value)
	{
		element.SetValue(HintProperty, value);
	}

	public static double GetHintOpacityProperty(DependencyObject element)
	{
		return (double)element.GetValue(HintOpacityProperty);
	}

	public static void SetHintOpacity(DependencyObject element, double value)
	{
		element.SetValue(HintOpacityProperty, value);
	}

	public static void SetFloatingHintHorizontalAlignment(DependencyObject element, FloatingHintHorizontalAlignment value)
	{
		element.SetValue(FloatingHintHorizontalAlignmentProperty, value);
	}

	public static FloatingHintHorizontalAlignment GetFloatingHintHorizontalAlignment(DependencyObject element)
	{
		return (FloatingHintHorizontalAlignment)element.GetValue(FloatingHintHorizontalAlignmentProperty);
	}

	public static FontFamily GetFontFamily(DependencyObject element)
	{
		return (FontFamily)element.GetValue(FontFamilyProperty);
	}

	public static void SetFontFamily(DependencyObject element, FontFamily value)
	{
		element.SetValue(FontFamilyProperty, value);
	}

	public static Brush GetForeground(DependencyObject element)
	{
		return (Brush)element.GetValue(ForegroundProperty);
	}

	public static void SetForeground(DependencyObject element, Brush value)
	{
		element.SetValue(ForegroundProperty, value);
	}

	public static Brush GetBackground(DependencyObject element)
	{
		return (Brush)element.GetValue(BackgroundProperty);
	}

	public static void SetBackground(DependencyObject element, Brush value)
	{
		element.SetValue(BackgroundProperty, value);
	}

	public static object GetHelperText(DependencyObject element)
	{
		return element.GetValue(HelperTextProperty);
	}

	public static void SetHelperText(DependencyObject element, object value)
	{
		element.SetValue(HelperTextProperty, value);
	}

	public static double GetHelperTextFontSize(DependencyObject element)
	{
		return (double)element.GetValue(HelperTextFontSizeProperty);
	}

	public static void SetHelperTextFontSize(DependencyObject element, double value)
	{
		element.SetValue(HelperTextFontSizeProperty, value);
	}

	public static Style? GetHelperTextStyle(DependencyObject element)
	{
		return (Style)element.GetValue(HelperTextStyleProperty);
	}

	public static void SetHelperTextStyle(DependencyObject element, Style? value)
	{
		element.SetValue(HelperTextStyleProperty, value);
	}
}
