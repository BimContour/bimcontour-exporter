using System.Windows.Controls.Primitives;

namespace MahApps.Metro.Controls;

internal class MetroThumbContentControlDragCompletedEventArgs : DragCompletedEventArgs
{
	public MetroThumbContentControlDragCompletedEventArgs(double horizontalOffset, double verticalOffset, bool canceled)
		: base(horizontalOffset, verticalOffset, canceled)
	{
		RoutedEvent = MetroThumbContentControl.DragCompletedEvent;
	}
}
