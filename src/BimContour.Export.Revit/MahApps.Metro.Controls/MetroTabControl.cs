using System.Windows;
using MahApps.Metro.ValueBoxes;

namespace MahApps.Metro.Controls;

internal class MetroTabControl : BaseMetroTabControl
{
	public static readonly DependencyProperty KeepVisualTreeInMemoryWhenChangingTabsProperty;

	public bool KeepVisualTreeInMemoryWhenChangingTabs
	{
		get
		{
			return (bool)GetValue(KeepVisualTreeInMemoryWhenChangingTabsProperty);
		}
		set
		{
			SetValue(KeepVisualTreeInMemoryWhenChangingTabsProperty, BooleanBoxes.Box(value));
		}
	}

	static MetroTabControl()
	{
		KeepVisualTreeInMemoryWhenChangingTabsProperty = DependencyProperty.Register("KeepVisualTreeInMemoryWhenChangingTabs", typeof(bool), typeof(MetroTabControl), new PropertyMetadata(BooleanBoxes.FalseBox));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(MetroTabControl), new FrameworkPropertyMetadata(typeof(MetroTabControl)));
	}
}
