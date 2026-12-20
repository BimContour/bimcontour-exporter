using System;

namespace MahApps.Metro.Controls;

internal class ClosingWindowEventHandlerArgs : EventArgs
{
	public bool Cancelled { get; set; }
}
