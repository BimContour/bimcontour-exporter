using System.Windows.Input;
using CommunityToolkit.Mvvm.Input.Internals;

namespace CommunityToolkit.Mvvm.Input;

internal static class IAsyncRelayCommandExtensions
{
	public static ICommand CreateCancelCommand(this IAsyncRelayCommand command)
	{
		System.ExceptionPolyfills.ThrowIfNull(command, "command");
		if (command is ICancellationAwareCommand { IsCancellationSupported: false })
		{
			return DisabledCommand.Instance;
		}
		return new CancelCommand(command);
	}
}
