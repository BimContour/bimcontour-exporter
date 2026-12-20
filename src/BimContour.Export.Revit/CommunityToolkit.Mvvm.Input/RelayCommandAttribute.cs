using System;

namespace CommunityToolkit.Mvvm.Input;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class RelayCommandAttribute : Attribute
{
	public string? CanExecute { get; set; }

	public bool AllowConcurrentExecutions { get; set; }

	public bool FlowExceptionsToTaskScheduler { get; set; }

	public bool IncludeCancelCommand { get; set; }
}
