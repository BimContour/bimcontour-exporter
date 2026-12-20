using System;

namespace Microsoft.Win32.TaskScheduler;

[Flags]
internal enum TaskSetSecurityOptions
{
	None = 0,
	DontAddPrincipalAce = 0x10
}
