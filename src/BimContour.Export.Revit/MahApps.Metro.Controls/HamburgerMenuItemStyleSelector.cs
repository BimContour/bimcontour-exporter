using System.Windows;
using System.Windows.Controls;

namespace MahApps.Metro.Controls;

internal class HamburgerMenuItemStyleSelector : StyleSelector
{
	public bool IsItemOptions { get; set; }

	public override Style SelectStyle(object item, DependencyObject container)
	{
		if (container != null)
		{
			HamburgerMenu hamburgerMenu = ItemsControl.ItemsControlFromItemContainer(container)?.TryFindParent<HamburgerMenu>();
			if (hamburgerMenu != null)
			{
				if (item is IHamburgerMenuHeaderItem)
				{
					if (hamburgerMenu.HeaderItemContainerStyle != null)
					{
						return hamburgerMenu.HeaderItemContainerStyle;
					}
				}
				else if (item is IHamburgerMenuSeparatorItem)
				{
					if (hamburgerMenu.SeparatorItemContainerStyle != null)
					{
						return hamburgerMenu.SeparatorItemContainerStyle;
					}
				}
				else
				{
					Style style = (IsItemOptions ? hamburgerMenu.OptionsItemContainerStyle : hamburgerMenu.ItemContainerStyle);
					if (style != null)
					{
						return style;
					}
				}
			}
		}
		return base.SelectStyle(item, container);
	}
}
