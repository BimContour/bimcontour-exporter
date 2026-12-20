using System.Windows;

namespace MahApps.Metro.Controls;

internal class HamburgerMenuHeaderItem : HamburgerMenuItemBase, IHamburgerMenuHeaderItem
{
	public static readonly DependencyProperty LabelProperty = DependencyProperty.Register("Label", typeof(string), typeof(HamburgerMenuHeaderItem), new PropertyMetadata(null));

	public string Label
	{
		get
		{
			return (string)GetValue(LabelProperty);
		}
		set
		{
			SetValue(LabelProperty, value);
		}
	}

	protected override Freezable CreateInstanceCore()
	{
		return new HamburgerMenuHeaderItem();
	}
}
