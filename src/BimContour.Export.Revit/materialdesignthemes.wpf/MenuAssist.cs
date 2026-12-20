using System.Windows;

namespace MaterialDesignThemes.Wpf;

internal static class MenuAssist
{
	public static readonly DependencyProperty TopLevelMenuItemHeightProperty = DependencyProperty.RegisterAttached("TopLevelMenuItemHeight", typeof(double), typeof(MenuAssist));

	public static double GetTopLevelMenuItemHeight(DependencyObject element)
	{
		return (double)element.GetValue(TopLevelMenuItemHeightProperty);
	}

	public static void SetTopLevelMenuItemHeight(DependencyObject element, double value)
	{
		element.SetValue(TopLevelMenuItemHeightProperty, value);
	}
}
