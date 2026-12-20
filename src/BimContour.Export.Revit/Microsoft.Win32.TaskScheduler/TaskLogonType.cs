using System.ComponentModel;

namespace Microsoft.Win32.TaskScheduler;

[DefaultValue(TaskLogonType.S4U)]
internal enum TaskLogonType
{
	None,
	Password,
	S4U,
	InteractiveToken,
	Group,
	ServiceAccount,
	InteractiveTokenOrPassword
}
