using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MahApps.Metro.Controls;

internal class ColorPalette : ListBox
{
	public static readonly DependencyProperty HeaderProperty;

	public static readonly DependencyProperty ColorNamesDictionaryProperty;

	public static readonly DependencyProperty HeaderTemplateProperty;

	public object Header
	{
		get
		{
			return GetValue(HeaderProperty);
		}
		set
		{
			SetValue(HeaderProperty, value);
		}
	}

	public DataTemplate HeaderTemplate
	{
		get
		{
			return (DataTemplate)GetValue(HeaderTemplateProperty);
		}
		set
		{
			SetValue(HeaderTemplateProperty, value);
		}
	}

	public Dictionary<Color?, string> ColorNamesDictionary
	{
		get
		{
			return (Dictionary<Color?, string>)GetValue(ColorNamesDictionaryProperty);
		}
		set
		{
			SetValue(ColorNamesDictionaryProperty, value);
		}
	}

	static ColorPalette()
	{
		HeaderProperty = DependencyProperty.Register("Header", typeof(object), typeof(ColorPalette), new PropertyMetadata(null));
		ColorNamesDictionaryProperty = DependencyProperty.Register("ColorNamesDictionary", typeof(Dictionary<Color?, string>), typeof(ColorPalette), new PropertyMetadata(null));
		HeaderTemplateProperty = DependencyProperty.Register("HeaderTemplate", typeof(DataTemplate), typeof(ColorPalette), new PropertyMetadata(null));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ColorPalette), new FrameworkPropertyMetadata(typeof(ColorPalette)));
	}

	internal bool FocusSelectedItem()
	{
		ListBoxItem listBoxItem = null;
		if (SelectedIndex >= 0)
		{
			listBoxItem = (ListBoxItem)ItemContainerGenerator.ContainerFromIndex(SelectedIndex);
		}
		else if (Items.Count > 0)
		{
			listBoxItem = (ListBoxItem)ItemContainerGenerator.ContainerFromItem(Items[0]);
		}
		if (listBoxItem != null)
		{
			listBoxItem.Focus();
			return true;
		}
		return false;
	}
}
