using System.Windows;

namespace MahApps.Metro.Controls;

internal class HamburgerMenuSeparatorItem : HamburgerMenuItemBase, IHamburgerMenuSeparatorItem
{
	protected override Freezable CreateInstanceCore()
	{
		return new HamburgerMenuSeparatorItem();
	}
}
