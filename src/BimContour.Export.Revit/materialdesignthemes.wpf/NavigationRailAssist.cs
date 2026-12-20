using System.Windows;

namespace MaterialDesignThemes.Wpf;

internal static class NavigationRailAssist
{
	private static readonly CornerRadius DefaultCornerRadius = new CornerRadius(2.0);

	public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.RegisterAttached("CornerRadius", typeof(CornerRadius), typeof(NavigationRailAssist), new PropertyMetadata(DefaultCornerRadius));

	public static readonly DependencyProperty FloatingContentProperty = DependencyProperty.RegisterAttached("FloatingContent", typeof(object), typeof(NavigationRailAssist), new PropertyMetadata(null));

	public static readonly DependencyProperty ShowSelectionBackgroundProperty = DependencyProperty.RegisterAttached("ShowSelectionBackground", typeof(bool), typeof(NavigationRailAssist), new PropertyMetadata(false));

	public static readonly DependencyProperty SelectionCornerRadiusProperty = DependencyProperty.RegisterAttached("SelectionCornerRadius", typeof(CornerRadius), typeof(NavigationRailAssist), new PropertyMetadata(default(CornerRadius)));

	public static readonly DependencyProperty SelectionHeightProperty = DependencyProperty.RegisterAttached("SelectionHeight", typeof(int), typeof(NavigationRailAssist), new PropertyMetadata(0));

	public static readonly DependencyProperty SelectionWidthProperty = DependencyProperty.RegisterAttached("SelectionWidth", typeof(int), typeof(NavigationRailAssist), new PropertyMetadata(0));

	public static readonly DependencyProperty UnselectedIconProperty = DependencyProperty.RegisterAttached("UnselectedIcon", typeof(PackIconKind), typeof(NavigationRailAssist), new PropertyMetadata(PackIconKind.None));

	public static readonly DependencyProperty SelectedIconProperty = DependencyProperty.RegisterAttached("SelectedIcon", typeof(PackIconKind), typeof(NavigationRailAssist), new PropertyMetadata(PackIconKind.None));

	public static readonly DependencyProperty IconSizeProperty = DependencyProperty.RegisterAttached("IconSize", typeof(int), typeof(NavigationRailAssist), new PropertyMetadata(24));

	public static readonly DependencyProperty IsTextVisibleProperty = DependencyProperty.RegisterAttached("IsTextVisible", typeof(bool), typeof(NavigationRailAssist), new PropertyMetadata(true));

	public static CornerRadius GetCornerRadius(DependencyObject element)
	{
		return (CornerRadius)element.GetValue(CornerRadiusProperty);
	}

	public static void SetCornerRadius(DependencyObject element, CornerRadius value)
	{
		element.SetValue(CornerRadiusProperty, value);
	}

	public static object GetFloatingContent(DependencyObject element)
	{
		return element.GetValue(FloatingContentProperty);
	}

	public static void SetFloatingContent(DependencyObject element, object value)
	{
		element.SetValue(FloatingContentProperty, value);
	}

	public static object GetShowSelectionBackground(DependencyObject element)
	{
		return (bool)element.GetValue(ShowSelectionBackgroundProperty);
	}

	public static void SetShowSelectionBackground(DependencyObject element, bool value)
	{
		element.SetValue(ShowSelectionBackgroundProperty, value);
	}

	public static object GetSelectionCornerRadius(DependencyObject element)
	{
		return (CornerRadius)element.GetValue(SelectionCornerRadiusProperty);
	}

	public static void SetSelectionCornerRadius(DependencyObject element, CornerRadius value)
	{
		element.SetValue(SelectionCornerRadiusProperty, value);
	}

	public static int GetSelectionHeight(DependencyObject element)
	{
		return (int)element.GetValue(SelectionHeightProperty);
	}

	public static void SetSelectionHeight(DependencyObject element, int value)
	{
		element.SetValue(SelectionHeightProperty, value);
	}

	public static int GetSelectionWidth(DependencyObject element)
	{
		return (int)element.GetValue(SelectionWidthProperty);
	}

	public static void SetSelectionWidth(DependencyObject element, int value)
	{
		element.SetValue(SelectionWidthProperty, value);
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

	public static bool GetIsTextVisible(DependencyObject element)
	{
		return (bool)element.GetValue(IsTextVisibleProperty);
	}

	public static void SetIsTextVisible(DependencyObject element, bool value)
	{
		element.SetValue(IsTextVisibleProperty, value);
	}
}
