using System;
using System.Windows;

namespace MahApps.Metro.Controls;

internal class RangeSelectionChangedEventArgs<T> : RoutedEventArgs
{
	public T OldLowerValue { get; }

	public T NewLowerValue { get; }

	public T OldUpperValue { get; }

	public T NewUpperValue { get; }

	public RangeSelectionChangedEventArgs(T oldLowerValue, T newLowerValue, T oldUpperValue, T newUpperValue)
	{
		OldLowerValue = oldLowerValue;
		NewLowerValue = newLowerValue;
		OldUpperValue = oldUpperValue;
		NewUpperValue = newUpperValue;
	}

	public RangeSelectionChangedEventArgs(T oldLowerValue, T newLowerValue, T oldUpperValue, T newUpperValue, RoutedEvent routedEvent)
		: this(oldLowerValue, newLowerValue, oldUpperValue, newUpperValue)
	{
		RoutedEvent = routedEvent;
	}

	protected override void InvokeEventHandler(Delegate genericHandler, object genericTarget)
	{
		RangeSelectionChangedEventHandler<T> rangeSelectionChangedEventHandler = (RangeSelectionChangedEventHandler<T>)genericHandler;
		rangeSelectionChangedEventHandler(genericTarget, this);
	}
}
