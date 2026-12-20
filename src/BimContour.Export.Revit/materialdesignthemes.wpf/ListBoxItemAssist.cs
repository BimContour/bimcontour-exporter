using System.Windows;
using System.Windows.Media;

namespace MaterialDesignThemes.Wpf;

internal static class ListBoxItemAssist
{
	private static readonly CornerRadius DefaultCornerRadius = new CornerRadius(2.0);

	public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.RegisterAttached("CornerRadius", typeof(CornerRadius), typeof(ListBoxItemAssist), new PropertyMetadata(DefaultCornerRadius));

	public static readonly DependencyProperty HoverBackgroundProperty = DependencyProperty.RegisterAttached("HoverBackground", typeof(Brush), typeof(ListBoxItemAssist), new PropertyMetadata(null));

	public static readonly DependencyProperty SelectedFocusedBackgroundProperty = DependencyProperty.RegisterAttached("SelectedFocusedBackground", typeof(Brush), typeof(ListBoxItemAssist), new PropertyMetadata(null));

	public static readonly DependencyProperty SelectedUnfocusedBackgroundProperty = DependencyProperty.RegisterAttached("SelectedUnfocusedBackground", typeof(Brush), typeof(ListBoxItemAssist), new PropertyMetadata(null));

	public static readonly DependencyProperty ShowSelectionProperty = DependencyProperty.RegisterAttached("ShowSelection", typeof(bool), typeof(ListBoxItemAssist), new PropertyMetadata(true));

	public static CornerRadius GetCornerRadius(DependencyObject element)
	{
		return (CornerRadius)element.GetValue(CornerRadiusProperty);
	}

	public static void SetCornerRadius(DependencyObject element, CornerRadius value)
	{
		element.SetValue(CornerRadiusProperty, value);
	}

	public static Brush? GetHoverBackground(DependencyObject obj)
	{
		return (Brush)obj.GetValue(HoverBackgroundProperty);
	}

	public static void SetHoverBackground(DependencyObject obj, Brush? value)
	{
		obj.SetValue(HoverBackgroundProperty, value);
	}

	public static Brush? GetSelectedFocusedBackground(DependencyObject obj)
	{
		return (Brush)obj.GetValue(SelectedFocusedBackgroundProperty);
	}

	public static void SetSelectedFocusedBackground(DependencyObject obj, Brush? value)
	{
		obj.SetValue(SelectedFocusedBackgroundProperty, value);
	}

	public static Brush? GetSelectedUnfocusedBackground(DependencyObject obj)
	{
		return (Brush)obj.GetValue(SelectedUnfocusedBackgroundProperty);
	}

	public static void SetSelectedUnfocusedBackground(DependencyObject obj, Brush? value)
	{
		obj.SetValue(SelectedUnfocusedBackgroundProperty, value);
	}

	public static bool GetShowSelection(DependencyObject element)
	{
		return (bool)element.GetValue(ShowSelectionProperty);
	}

	public static void SetShowSelection(DependencyObject element, bool value)
	{
		element.SetValue(ShowSelectionProperty, value);
	}
}
