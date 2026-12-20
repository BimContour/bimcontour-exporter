using System.Windows.Controls.Primitives;

namespace MahApps.Metro.Controls;

internal class MetroThumbContentControlDragStartedEventArgs : DragStartedEventArgs
{
	public MetroThumbContentControlDragStartedEventArgs(double horizontalOffset, double verticalOffset)
		: base(horizontalOffset, verticalOffset)
	{
		RoutedEvent = MetroThumbContentControl.DragStartedEvent;
	}
}
