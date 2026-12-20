using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace MahApps.Metro.Controls;

internal static class TreeViewItemHelper
{
	public static readonly DependencyProperty ToggleButtonStyleProperty = DependencyProperty.RegisterAttached("ToggleButtonStyle", typeof(Style), typeof(TreeViewItemHelper), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static Style GetToggleButtonStyle(UIElement element)
	{
		return (Style)element.GetValue(ToggleButtonStyleProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(TreeViewItem))]
	public static void SetToggleButtonStyle(UIElement element, Style value)
	{
		element.SetValue(ToggleButtonStyleProperty, value);
	}
}
