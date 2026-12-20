using System;
using System.Windows;

namespace MaterialDesignThemes.Wpf;

internal class DialogOpenedEventArgs : RoutedEventArgs
{
	public DialogSession Session { get; }

	public DialogOpenedEventArgs(DialogSession session, RoutedEvent routedEvent)
	{
		if (session == null)
		{
			throw new ArgumentNullException("session");
		}
		Session = session;
		RoutedEvent = routedEvent;
	}
}
