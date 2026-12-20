using System.Windows;
using System.Windows.Controls;

namespace MaterialDesignThemes.Wpf;

internal class DrawerClosingEventArgs : RoutedEventArgs
{
	public bool IsCancelled { get; private set; }

	public Dock Dock { get; }

	public DrawerClosingEventArgs(Dock dock, RoutedEvent routedEvent)
		: base(routedEvent)
	{
		Dock = dock;
	}

	public void Cancel()
	{
		IsCancelled = true;
	}
}
