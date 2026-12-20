using System;
using System.Windows;

namespace MaterialDesignThemes.Wpf;

internal class DialogClosedEventArgs : RoutedEventArgs
{
	public object? Parameter => Session.CloseParameter;

	public DialogSession Session { get; }

	public DialogClosedEventArgs(DialogSession session, RoutedEvent routedEvent)
		: base(routedEvent)
	{
		Session = session ?? throw new ArgumentNullException("session");
	}
}
