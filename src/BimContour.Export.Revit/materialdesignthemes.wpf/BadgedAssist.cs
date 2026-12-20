using System.Windows;
using System.Windows.Media;

namespace MaterialDesignThemes.Wpf;

internal static class BadgedAssist
{
	public static readonly DependencyProperty BadgeProperty = DependencyProperty.RegisterAttached("Badge", typeof(object), typeof(BadgedAssist), new PropertyMetadata((object)null));

	public static readonly DependencyProperty BadgeBackgroundProperty = DependencyProperty.RegisterAttached("BadgeBackground", typeof(Brush), typeof(BadgedAssist), new PropertyMetadata((object)null));

	public static readonly DependencyProperty BadgeForegroundProperty = DependencyProperty.RegisterAttached("BadgeForeground", typeof(Brush), typeof(BadgedAssist), new PropertyMetadata((object)null));

	public static readonly DependencyProperty BadgePlacementModeProperty = DependencyProperty.RegisterAttached("BadgePlacementMode", typeof(BadgePlacementMode), typeof(BadgedAssist), new PropertyMetadata(BadgePlacementMode.TopLeft));

	public static readonly DependencyProperty IsMiniBadgeProperty = DependencyProperty.RegisterAttached("IsMiniBadge", typeof(bool), typeof(BadgedAssist), new PropertyMetadata(false));

	public static object? GetBadge(DependencyObject element)
	{
		return element.GetValue(BadgeProperty);
	}

	public static void SetBadge(DependencyObject element, object? value)
	{
		element.SetValue(BadgeProperty, value);
	}

	public static Brush? GetBadgeBackground(DependencyObject element)
	{
		return (Brush)element.GetValue(BadgeBackgroundProperty);
	}

	public static void SetBadgeBackground(DependencyObject element, Brush? value)
	{
		element.SetValue(BadgeBackgroundProperty, value);
	}

	public static Brush? GetBadgeForeground(DependencyObject element)
	{
		return (Brush)element.GetValue(BadgeForegroundProperty);
	}

	public static void SetBadgeForeground(DependencyObject element, Brush? value)
	{
		element.SetValue(BadgeForegroundProperty, value);
	}

	public static BadgePlacementMode GetBadgePlacementMode(DependencyObject element)
	{
		return (BadgePlacementMode)element.GetValue(BadgePlacementModeProperty);
	}

	public static void SetBadgePlacementMode(DependencyObject element, BadgePlacementMode value)
	{
		element.SetValue(BadgePlacementModeProperty, value);
	}

	public static bool GetIsMiniBadge(DependencyObject element)
	{
		return (bool)element.GetValue(IsMiniBadgeProperty);
	}

	public static void SetIsMiniBadge(DependencyObject element, bool value)
	{
		element.SetValue(IsMiniBadgeProperty, value);
	}
}
