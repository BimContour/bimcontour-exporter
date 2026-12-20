using System.Windows;

namespace MaterialDesignThemes.Wpf;

internal class ClockChoiceMadeEventArgs : RoutedEventArgs
{
	private readonly ClockDisplayMode _displayMode;

	public ClockDisplayMode Mode => _displayMode;

	public ClockChoiceMadeEventArgs(ClockDisplayMode displayMode)
	{
		_displayMode = displayMode;
	}

	public ClockChoiceMadeEventArgs(ClockDisplayMode displayMode, RoutedEvent routedEvent)
		: base(routedEvent)
	{
		_displayMode = displayMode;
	}

	public ClockChoiceMadeEventArgs(ClockDisplayMode displayMode, RoutedEvent routedEvent, object source)
		: base(routedEvent, source)
	{
		_displayMode = displayMode;
	}
}
