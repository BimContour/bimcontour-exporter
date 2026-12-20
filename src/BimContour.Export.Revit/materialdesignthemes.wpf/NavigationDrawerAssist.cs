using System.Windows;

namespace MaterialDesignThemes.Wpf;

internal static class NavigationDrawerAssist
{
	private static readonly CornerRadius DefaultCornerRadius = new CornerRadius(2.0);

	public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.RegisterAttached("CornerRadius", typeof(CornerRadius), typeof(NavigationDrawerAssist), new PropertyMetadata(DefaultCornerRadius));

	public static readonly DependencyProperty UnselectedIconProperty = DependencyProperty.RegisterAttached("UnselectedIcon", typeof(PackIconKind), typeof(NavigationDrawerAssist), new PropertyMetadata(PackIconKind.None));

	public static readonly DependencyProperty SelectedIconProperty = DependencyProperty.RegisterAttached("SelectedIcon", typeof(PackIconKind), typeof(NavigationDrawerAssist), new PropertyMetadata(PackIconKind.None));

	public static readonly DependencyProperty IconSizeProperty = DependencyProperty.RegisterAttached("IconSize", typeof(int), typeof(NavigationDrawerAssist), new PropertyMetadata(24));

	public static CornerRadius GetCornerRadius(DependencyObject element)
	{
		return (CornerRadius)element.GetValue(CornerRadiusProperty);
	}

	public static void SetCornerRadius(DependencyObject element, CornerRadius value)
	{
		element.SetValue(CornerRadiusProperty, value);
	}

	public static PackIconKind GetUnselectedIcon(DependencyObject element)
	{
		return (PackIconKind)element.GetValue(UnselectedIconProperty);
	}

	public static void SetUnselectedIcon(DependencyObject element, PackIconKind value)
	{
		element.SetValue(UnselectedIconProperty, value);
	}

	public static PackIconKind GetSelectedIcon(DependencyObject element)
	{
		return (PackIconKind)element.GetValue(SelectedIconProperty);
	}

	public static void SetSelectedIcon(DependencyObject element, PackIconKind value)
	{
		element.SetValue(SelectedIconProperty, value);
	}

	public static int GetIconSize(DependencyObject element)
	{
		return (int)element.GetValue(IconSizeProperty);
	}

	public static void SetIconSize(DependencyObject element, int value)
	{
		element.SetValue(IconSizeProperty, value);
	}
}
