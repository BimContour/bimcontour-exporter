using System;

namespace Microsoft.Xaml.Behaviors;

internal class PreviewInvokeEventArgs : EventArgs
{
	public bool Cancelling { get; set; }
}
