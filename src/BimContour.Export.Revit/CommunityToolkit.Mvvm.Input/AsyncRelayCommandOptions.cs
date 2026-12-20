using System;

namespace CommunityToolkit.Mvvm.Input;

[Flags]
internal enum AsyncRelayCommandOptions
{
	None = 0,
	AllowConcurrentExecutions = 1,
	FlowExceptionsToTaskScheduler = 2
}
