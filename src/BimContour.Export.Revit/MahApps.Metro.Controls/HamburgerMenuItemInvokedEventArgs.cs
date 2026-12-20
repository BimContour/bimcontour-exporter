using System.Windows;

namespace MahApps.Metro.Controls;

internal class HamburgerMenuItemInvokedEventArgs : RoutedEventArgs
{
	public object InvokedItem { get; internal set; }

	public bool IsItemOptions { get; internal set; }

	public HamburgerMenuItemInvokedEventArgs()
	{
	}

	public HamburgerMenuItemInvokedEventArgs(RoutedEvent routedEvent)
		: base(routedEvent)
	{
	}

	public HamburgerMenuItemInvokedEventArgs(RoutedEvent routedEvent, object source)
		: base(routedEvent, source)
	{
	}
}
