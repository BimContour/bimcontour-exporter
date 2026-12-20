using System.Windows;
using System.Windows.Controls;

namespace MaterialDesignThemes.Wpf;

internal static class TabAssist
{
	public static readonly DependencyProperty HasFilledTabProperty = DependencyProperty.RegisterAttached("HasFilledTab", typeof(bool), typeof(TabAssist), new PropertyMetadata(false));

	public static readonly DependencyProperty HasUniformTabWidthProperty = DependencyProperty.RegisterAttached("HasUniformTabWidth", typeof(bool), typeof(TabAssist), new PropertyMetadata(false));

	internal static readonly DependencyProperty BindableIsItemsHostProperty = DependencyProperty.RegisterAttached("BindableIsItemsHost", typeof(Visibility), typeof(TabAssist), new PropertyMetadata(Visibility.Collapsed, OnBindableIsItemsHostChanged));

	public static void SetHasFilledTab(DependencyObject element, bool value)
	{
		element.SetValue(HasFilledTabProperty, value);
	}

	public static bool GetHasFilledTab(DependencyObject element)
	{
		return (bool)element.GetValue(HasFilledTabProperty);
	}

	public static void SetHasUniformTabWidth(DependencyObject element, bool value)
	{
		element.SetValue(HasUniformTabWidthProperty, value);
	}

	public static bool GetHasUniformTabWidth(DependencyObject element)
	{
		return (bool)element.GetValue(HasUniformTabWidthProperty);
	}

	internal static Visibility GetBindableIsItemsHost(DependencyObject obj)
	{
		return (Visibility)obj.GetValue(BindableIsItemsHostProperty);
	}

	internal static void SetBindableIsItemsHost(DependencyObject obj, Visibility value)
	{
		obj.SetValue(BindableIsItemsHostProperty, value);
	}

	private static void OnBindableIsItemsHostChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is Panel panel)
		{
			panel.IsItemsHost = (Visibility)e.NewValue == Visibility.Visible;
		}
	}
}
