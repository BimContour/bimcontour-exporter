using System.Windows;

namespace MahApps.Metro.Controls;

internal class ItemClickEventArgs : RoutedEventArgs
{
	public object ClickedItem { get; internal set; }

	public ItemClickEventArgs()
	{
	}

	public ItemClickEventArgs(RoutedEvent routedEvent)
		: base(routedEvent)
	{
	}

	public ItemClickEventArgs(RoutedEvent routedEvent, object source)
		: base(routedEvent, source)
	{
	}
}
