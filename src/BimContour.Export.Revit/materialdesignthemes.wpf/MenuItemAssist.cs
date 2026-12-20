using System.Windows;
using System.Windows.Media;

namespace MaterialDesignThemes.Wpf;

internal static class MenuItemAssist
{
	public static readonly DependencyProperty HighlightedBackgroundProperty = DependencyProperty.RegisterAttached("HighlightedBackground", typeof(Brush), typeof(MenuItemAssist), new PropertyMetadata(null));

	public static Brush? GetHighlightedBackground(DependencyObject obj)
	{
		return (Brush)obj.GetValue(HighlightedBackgroundProperty);
	}

	public static void SetHighlightedBackground(DependencyObject obj, Brush? value)
	{
		obj.SetValue(HighlightedBackgroundProperty, value);
	}
}
