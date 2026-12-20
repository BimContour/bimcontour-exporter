using System;

namespace Microsoft.Win32.TaskScheduler;

[Flags]
internal enum PowerShellActionPlatformOption
{
	Never = 0,
	Version1 = 1,
	Version2 = 2,
	All = Version1 | Version2
}
