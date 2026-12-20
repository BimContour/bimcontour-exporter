using System.Windows;

namespace MahApps.Metro.Controls;

internal class HamburgerMenuItemCollection : FreezableCollection<HamburgerMenuItemBase>
{
	protected override Freezable CreateInstanceCore()
	{
		return new HamburgerMenuItemCollection();
	}
}
