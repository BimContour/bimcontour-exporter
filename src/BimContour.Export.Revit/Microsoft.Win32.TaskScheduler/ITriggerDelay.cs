using System;

namespace Microsoft.Win32.TaskScheduler;

internal interface ITriggerDelay
{
	TimeSpan Delay { get; set; }
}
