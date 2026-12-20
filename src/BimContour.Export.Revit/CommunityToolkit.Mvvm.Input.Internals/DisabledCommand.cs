using System;
using System.Windows.Input;

namespace CommunityToolkit.Mvvm.Input.Internals;

internal sealed class DisabledCommand : ICommand
{
	public static DisabledCommand Instance { get; } = new DisabledCommand();

	public event EventHandler? CanExecuteChanged
	{
		add
		{
		}
		remove
		{
		}
	}

	public bool CanExecute(object? parameter)
	{
		return false;
	}

	public void Execute(object? parameter)
	{
	}
}
