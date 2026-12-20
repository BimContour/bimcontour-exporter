using System.Windows;
using System.Windows.Media;

namespace MaterialDesignThemes.Wpf;

internal static class CalendarAssist
{
	public static readonly DependencyProperty IsHeaderVisibleProperty = DependencyProperty.RegisterAttached("IsHeaderVisible", typeof(bool), typeof(CalendarAssist), new PropertyMetadata(true));

	public static readonly DependencyProperty HeaderBackgroundProperty = DependencyProperty.RegisterAttached("HeaderBackground", typeof(Brush), typeof(CalendarAssist), new FrameworkPropertyMetadata((object)null));

	public static readonly DependencyProperty HeaderForegroundProperty = DependencyProperty.RegisterAttached("HeaderForeground", typeof(Brush), typeof(CalendarAssist), new FrameworkPropertyMetadata((object)null));

	public static readonly DependencyProperty SelectionColorProperty = DependencyProperty.RegisterAttached("SelectionColor", typeof(Brush), typeof(CalendarAssist), new FrameworkPropertyMetadata((object)null));

	public static readonly DependencyProperty SelectionForegroundColorProperty = DependencyProperty.RegisterAttached("SelectionForegroundColor", typeof(Brush), typeof(CalendarAssist), new FrameworkPropertyMetadata((object)null));

	public static readonly DependencyProperty OrientationProperty = DependencyProperty.RegisterAttached("Orientation", typeof(CalendarOrientation), typeof(CalendarAssist), new FrameworkPropertyMetadata(CalendarOrientation.Vertical));

	public static bool GetIsHeaderVisible(DependencyObject element)
	{
		return (bool)element.GetValue(IsHeaderVisibleProperty);
	}

	public static void SetIsHeaderVisible(DependencyObject element, bool value)
	{
		element.SetValue(IsHeaderVisibleProperty, value);
	}

	public static Brush GetHeaderBackground(DependencyObject element)
	{
		return (Brush)element.GetValue(HeaderBackgroundProperty);
	}

	public static void SetHeaderBackground(DependencyObject element, Brush value)
	{
		element.SetValue(HeaderBackgroundProperty, value);
	}

	public static Brush GetHeaderForeground(DependencyObject element)
	{
		return (Brush)element.GetValue(HeaderForegroundProperty);
	}

	public static void SetHeaderForeground(DependencyObject element, Brush value)
	{
		element.SetValue(HeaderForegroundProperty, value);
	}

	public static Brush GetSelectionColor(DependencyObject element)
	{
		return (Brush)element.GetValue(SelectionColorProperty);
	}

	public static void SetSelectionColor(DependencyObject element, Brush value)
	{
		element.SetValue(SelectionColorProperty, value);
	}

	public static Brush GetSelectionForegroundColor(DependencyObject element)
	{
		return (Brush)element.GetValue(SelectionForegroundColorProperty);
	}

	public static void SetSelectionForegroundColor(DependencyObject element, Brush value)
	{
		element.SetValue(SelectionForegroundColorProperty, value);
	}

	public static CalendarOrientation GetOrientation(DependencyObject element)
	{
		return (CalendarOrientation)element.GetValue(OrientationProperty);
	}

	public static void SetOrientation(DependencyObject element, CalendarOrientation value)
	{
		element.SetValue(OrientationProperty, value);
	}
}
