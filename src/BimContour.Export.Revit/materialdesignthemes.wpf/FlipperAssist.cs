using System.Windows;

namespace MaterialDesignThemes.Wpf;

internal static class FlipperAssist
{
	public static readonly DependencyProperty UniformCornerRadiusProperty = DependencyProperty.RegisterAttached("UniformCornerRadius", typeof(double), typeof(FlipperAssist), new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty CardStyleProperty = DependencyProperty.RegisterAttached("CardStyle", typeof(Style), typeof(FlipperAssist), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits, null, CoerceCardStyleCallback));

	public static void SetUniformCornerRadius(DependencyObject element, double value)
	{
		element.SetValue(UniformCornerRadiusProperty, value);
	}

	public static double GetUniformCornerRadius(DependencyObject element)
	{
		return (double)element.GetValue(UniformCornerRadiusProperty);
	}

	private static object? CoerceCardStyleCallback(DependencyObject d, object baseValue)
	{
		if (baseValue is Style style && !typeof(Card).IsAssignableFrom(style.TargetType))
		{
			return null;
		}
		return baseValue;
	}

	public static void SetCardStyle(DependencyObject element, Style value)
	{
		element.SetValue(CardStyleProperty, value);
	}

	public static Style GetCardStyle(DependencyObject element)
	{
		return (Style)element.GetValue(CardStyleProperty);
	}
}
