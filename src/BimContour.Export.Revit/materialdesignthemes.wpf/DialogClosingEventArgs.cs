using System;
using System.Windows;

namespace MaterialDesignThemes.Wpf;

internal class DialogClosingEventArgs : RoutedEventArgs
{
	public bool IsCancelled { get; private set; }

	public object? Parameter => Session.CloseParameter;

	public DialogSession Session { get; }

	public DialogClosingEventArgs(DialogSession session, RoutedEvent routedEvent)
		: base(routedEvent)
	{
		Session = session ?? throw new ArgumentNullException("session");
	}

	public void Cancel()
	{
		IsCancelled = true;
	}
}
