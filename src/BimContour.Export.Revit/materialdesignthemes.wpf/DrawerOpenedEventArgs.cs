using System.Windows;
using System.Windows.Controls;

namespace MaterialDesignThemes.Wpf;

internal class DrawerOpenedEventArgs : RoutedEventArgs
{
	public Dock Dock { get; }

	public DrawerOpenedEventArgs(Dock dock, RoutedEvent routedEvent)
		: base(routedEvent)
	{
		Dock = dock;
	}
}
